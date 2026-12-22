using System.IO;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class WorkflowExtractionTests
{
    [Fact]
    public void SessionSnapshot_IsDetachedAndIncludesBothProgramsAndSettings()
    {
        var session = new ApplicationSession<RouteData, Contractor>();
        var archive = ArchiveProgressEditorContextTests.CreateArchive();
        session.Contracts.Add(archive.Contract);
        session.Contracts.Add(archive.Contract with { ProgramType = TransportationProgramType.BasicOrSecondary });
        session.Routes.Add(archive.Route);
        session.Contractors.Add(archive.Contractor);
        session.Payments.Add(archive.ProgressPayment);
        var snapshot = session.Capture(archive.Contract, x => x, x => x);
        session.Contracts.Clear(); session.Payments.Clear();
        Assert.Equal(2, snapshot.Contracts!.Count);
        Assert.Single(snapshot.ProgressPayments!);
        Assert.Equal(session.Constants, snapshot.CalculationConstants);
    }

    [Fact]
    public void FailedLoad_BlocksSavingExistingFile()
    {
        var dir = Directory.CreateTempSubdirectory("tehys-session-");
        try
        {
            var path = Path.Combine(dir.FullName, "oehs-special-education.json");
            File.WriteAllText(path, "invalid");
            var session = new ApplicationSession<RouteData, Contractor> { Store = new(dir.FullName) };
            Assert.Throws<OehsApplicationDataStoreException>(() => session.Load());
            Assert.True(session.LoadFailed);
            Assert.Throws<InvalidOperationException>(() => session.Save(null, x => x, x => x));
            Assert.Equal("invalid", File.ReadAllText(path));
        }
        finally { dir.Delete(true); }
    }

    [Theory]
    [InlineData(TransportationProgramType.SpecialEducation)]
    [InlineData(TransportationProgramType.BasicOrSecondary)]
    public void PaymentPreparation_UsesExistingCalculatorWithoutMutatingHistory(TransportationProgramType program)
    {
        var archive = ArchiveProgressEditorContextTests.CreateArchive();
        var contract = archive.Contract with
        {
            ProgramType = program, ContractNumber = "INTERNAL-payment-test", OfficialContractNumber = "2026-45"
        };
        var route = archive.Route with { ProgramType = program, ContractNumber = contract.ContractNumber, TenderNumber = contract.TenderNumber, ContractorTaxOrIdentityNumber = archive.Contractor.TaxOrIdentityNumber };
        var firm = archive.Contractor with { ProgramType = program };
        var input = archive.ProgressPayment.Input with { ProgramType = program, GuideWorkDays = program == TransportationProgramType.SpecialEducation ? 10 : 0, GuideDailyPrice = program == TransportationProgramType.SpecialEducation ? 125 : 0 };
        var data = new OehsApplicationData(contract, new[]{route}, new[]{firm}, Array.Empty<ProgressPaymentHistoryData>(), new[]{contract});
        var prepared = PaymentCreationWorkflow.PrepareBatch(data, contract,
            new[]{new PaymentRouteRequest(route, firm.Name, input)}, archive.ProgressPayment.PeriodDate!.Value,
            ProgressPaymentCalculationConstants.Defaults, new DateTime(2026,10,31));
        Assert.Empty(prepared.Errors);
        var payment = Assert.Single(prepared.Payments);
        Assert.Equal(ProgressPaymentCalculator.Calculate(payment.Input), payment.Calculation);
        Assert.Equal("INTERNAL-payment-test", payment.ContractNumber);
        Assert.Equal("2026-45", payment.OfficialContractNumber);
        Assert.Empty(data.ProgressPayments!);
    }

    [Fact]
    public void PaymentPreparationOmitsLegacyIncomeTaxForNewPaymentsAndKeepsIssuedCalculation()
    {
        var archive = ArchiveProgressEditorContextTests.CreateArchive();
        var contract = archive.Contract;
        var firm = archive.Contractor;
        var route = archive.Route with
        {
            TenderNumber = contract.TenderNumber, ContractNumber = contract.ContractNumber,
            ContractorTaxOrIdentityNumber = firm.TaxOrIdentityNumber
        };
        var input = archive.ProgressPayment.Input with
        {
            AdditionalDeductions = new(IncomeTaxRate: 0.05m, DelayPenalty: 2m),
            CentAdjustments = new(IncomeTax: 0.01m)
        };
        var constants = ProgressPaymentCalculationConstants.Defaults;
        var original = archive.ProgressPayment with { Input = input, Calculation = ProgressPaymentCalculator.Calculate(input, constants) };
        var data = new OehsApplicationData(contract, [route], [firm], [], [contract]);
        var request = new PaymentDraftRequest(contract, route, firm.Name, firm.BankAccountNumber, input,
            original.ProgressPaymentNumber, original.PeriodDate, null, original.CreatedAt, null, [route.RouteNumber], Archived: false);

        var single = PaymentCreationWorkflow.PrepareSingle(data, request, constants);
        Assert.Empty(single.Errors);
        Assert.Equal(0m, Assert.Single(single.Payments).Calculation.Deductions.IncomeTax);
        var batch = PaymentCreationWorkflow.PrepareBatch(data, contract, [new(route, firm.Name, input)],
            original.PeriodDate!.Value, constants, original.CreatedAt);
        Assert.Empty(batch.Errors);
        Assert.Equal(0m, Assert.Single(batch.Payments).Calculation.Deductions.IncomeTax);

        var correction = PaymentCreationWorkflow.PrepareSingle(data,
            request with { MetadataSource = original, EditingId = original.Id, Archived = true },
            constants with { StampTaxRate = 0m });
        Assert.Empty(correction.Errors);
        var corrected = Assert.Single(correction.Payments);
        Assert.Equal(input, corrected.Input);
        Assert.Equal(original.Calculation, corrected.Calculation);
    }

    [Fact]
    public void HistoryCommit_RestoresOriginalOrderAndValueWhenSaveFails()
    {
        var original = ArchiveProgressEditorContextTests.CreateArchive().ProgressPayment;
        var history = new System.Collections.ObjectModel.ObservableCollection<ProgressPaymentHistoryData> { original };
        Assert.False(PaymentCreationWorkflow.Commit(history, new[]{original with { WorkName = "Changed" }}, () => false));
        Assert.Same(original, Assert.Single(history));
        Assert.False(PaymentCreationWorkflow.Commit(history, new[]{original with { Id = Guid.NewGuid() }}, () => false));
        Assert.Same(original, Assert.Single(history));
    }

    [Fact]
    public void PdfPublication_RestoresExistingFileAndSkipsMetadataWhenWriterFails()
    {
        var dir = Directory.CreateTempSubdirectory("tehys-pdf-");
        try
        {
            var path = Path.Combine(dir.FullName, "output.pdf");
            File.WriteAllText(path, "original");
            var metadataCalled = false;
            var publisher = new OfficialPdfPublicationService();
            Assert.ThrowsAny<IOException>(() => publisher.Publish(path, Path.Combine(dir.FullName,"work"),
                staged => { File.WriteAllText(staged, "partial"); throw new IOException("writer failed"); },
                _ => metadataCalled = true));
            Assert.Equal("original", File.ReadAllText(path));
            Assert.False(metadataCalled);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void PdfPublication_KeepsValidPdfWhenMetadataFails()
    {
        var dir = Directory.CreateTempSubdirectory("tehys-pdf-");
        try
        {
            var path = Path.Combine(dir.FullName, "output.pdf");
            var result = new OfficialPdfPublicationService().Publish(path, Path.Combine(dir.FullName,"work"),
                staged => File.WriteAllText(staged, new string('x',600)),
                _ => throw new IOException("metadata failed"));
            Assert.True(File.Exists(path));
            Assert.False(result.MetadataSaved);
            Assert.Equal("metadata failed", result.MetadataError);
        }
        finally { dir.Delete(true); }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PdfReplacement_RollsBackOrPreservesRecoveryCopy(bool failRollback)
    {
        var dir = Directory.CreateTempSubdirectory("tehys-pdf-rollback-");
        try
        {
            var target = Path.Combine(dir.FullName,"payment.pdf");
            File.WriteAllText(target,"original bytes");
            var publisher = new OfficialPdfPublicationService(
                (source,destination,overwrite) => { File.Move(source,destination,overwrite); throw new IOException("move failed after replacement"); },
                (source,destination,overwrite) =>
                {
                    if (overwrite && failRollback) throw new IOException("rollback failed");
                    File.Copy(source,destination,overwrite);
                });
            var error = Assert.Throws<OfficialPdfPublicationException>(() => publisher.Publish(target,
                Path.Combine(dir.FullName,"work"), staged => File.WriteAllText(staged,new string('p',600)),
                _ => throw new InvalidOperationException("metadata must not run")));
            if (failRollback)
            {
                Assert.NotNull(error.RecoveryDirectory);
                Assert.Equal("original bytes",File.ReadAllText(Path.Combine(error.RecoveryDirectory!,"originals","0.pdf")));
            }
            else
            {
                Assert.Null(error.RecoveryDirectory);
                Assert.Equal("original bytes",File.ReadAllText(target));
            }
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void InvalidBatch_DoesNotReturnPartiallyPreparedPayments()
    {
        var a = ArchiveProgressEditorContextTests.CreateArchive();
        var route = a.Route with { TenderNumber=a.Contract.TenderNumber, ContractNumber=a.Contract.ContractNumber,
            ContractorTaxOrIdentityNumber=a.Contractor.TaxOrIdentityNumber };
        var other = route with { RouteNumber="02" };
        var data = new OehsApplicationData(a.Contract,new[]{route,other},new[]{a.Contractor},
            Array.Empty<ProgressPaymentHistoryData>(),new[]{a.Contract});
        var result = PaymentCreationWorkflow.PrepareBatch(data,a.Contract,new[]{
            new PaymentRouteRequest(route,a.Contractor.Name,a.ProgressPayment.Input),
            new PaymentRouteRequest(other,a.Contractor.Name,a.ProgressPayment.Input with { WorkDays=-1 })},
            a.ProgressPayment.PeriodDate!.Value,ProgressPaymentCalculationConstants.Defaults,DateTime.Now);
        Assert.NotEmpty(result.Errors);
        Assert.Empty(result.Payments);
        Assert.Empty(data.ProgressPayments!);
    }

    [Fact]
    public void HistoryCommit_RestoresWhenPersistenceThrows()
    {
        var payment=ArchiveProgressEditorContextTests.CreateArchive().ProgressPayment;
        var history=new System.Collections.ObjectModel.ObservableCollection<ProgressPaymentHistoryData>{payment};
        Assert.Throws<IOException>(() => PaymentCreationWorkflow.Commit(history,
            new[]{payment with { Id=Guid.NewGuid() }},() => throw new IOException("disk failed")));
        Assert.Same(payment,Assert.Single(history));
    }

    [Fact]
    public void PdfPublication_RejectsIncompleteFileWithoutTouchingOriginal()
    {
        var dir=Directory.CreateTempSubdirectory("tehys-pdf-small-");
        try
        {
            var path=Path.Combine(dir.FullName,"payment.pdf");
            File.WriteAllText(path,"original");
            Assert.Throws<OfficialPdfPublicationException>(() => new OfficialPdfPublicationService().Publish(
                path,Path.Combine(dir.FullName,"work"),staged=>File.WriteAllText(staged,"small"),_=>Assert.Fail("metadata must not run")));
            Assert.Equal("original",File.ReadAllText(path));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void SessionRoundTrip_KeepsDataAndCustomConstants()
    {
        var dir=Directory.CreateTempSubdirectory("tehys-session-roundtrip-");
        try
        {
            var a=ArchiveProgressEditorContextTests.CreateArchive();
            var session=new ApplicationSession<RouteData,Contractor>{Store=new(dir.FullName)};
            session.Contracts.Add(a.Contract);
            session.Routes.Add(a.Route);
            session.Contractors.Add(a.Contractor);
            session.Payments.Add(a.ProgressPayment);
            session.Save(a.Contract,x=>x,x=>x);
            var loaded=new ApplicationSession<RouteData,Contractor>{Store=new(dir.FullName)}.Load();
            Assert.Equal(a.Contract,Assert.Single(loaded.Contracts!));
            Assert.Equal(a.ProgressPayment,Assert.Single(loaded.ProgressPayments!));
            Assert.Equal(session.Constants,loaded.CalculationConstants);
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void CombinedContext_IncludesOnlyPreparedSelectionAndKeepsPeriodCalculations()
    {
        var a=ArchiveProgressEditorContextTests.CreateArchive();
        var route=a.Route with { TenderNumber=a.Contract.TenderNumber,ContractNumber=a.Contract.ContractNumber,
            ContractorTaxOrIdentityNumber=a.Contractor.TaxOrIdentityNumber };
        var second=route with { RouteNumber="02",Name="İkinci Hat" };
        var unselected=route with { RouteNumber="03",Name="Seçilmemiş" };
        var input=PaymentRatePeriodService.Apply(a.ProgressPayment.Input,
            new[]{new PaymentRatePeriod(10,1000,100),new PaymentRatePeriod(10,1200,200)},
            new[]{new PaymentRatePeriod(20,100,50)});
        var data=new OehsApplicationData(a.Contract,new[]{route,second,unselected},new[]{a.Contractor},
            Array.Empty<ProgressPaymentHistoryData>(),new[]{a.Contract});
        var batch=PaymentCreationWorkflow.PrepareBatch(data,a.Contract,new[]{
            new PaymentRouteRequest(route,a.Contractor.Name,input),new PaymentRouteRequest(second,a.Contractor.Name,input)},
            a.ProgressPayment.PeriodDate!.Value,ProgressPaymentCalculationConstants.Defaults,DateTime.Now);
        Assert.Empty(batch.Errors);
        data=data with { ProgressPayments=batch.Payments };
        var context=OfficialDocumentContextBuilder.BuildCombined(data,batch.Payments[0],
            OehsOfficialDocumentSignatories.Defaults,new DateOnly(2026,10,31));
        Assert.NotNull(context);
        Assert.Equal(batch.Payments.Sum(p=>p.Calculation.NetPayable),context!.Calculation.NetPayable);
        Assert.DoesNotContain("Seçilmemiş",context.WorkName,StringComparison.Ordinal);
        Assert.All(batch.Payments,p=>
        {
            Assert.Equal(2,p.Input.TransportPeriods!.Count);
            Assert.Equal(22000m,p.Calculation.ServiceAmount);
            Assert.Equal(300m,p.Input.PriceDifference);
            Assert.Equal(50m,p.Input.GuidePriceDifference);
        });
        Assert.Equal(new DateOnly(2026,10,31),context.GeneratedDate);
        Assert.Null(OfficialDocumentContextBuilder.BuildSingle(data with { Routes=Array.Empty<RouteData>() },
            batch.Payments[0],OehsOfficialDocumentSignatories.Defaults,new DateOnly(2026,10,31)));
    }

    [Fact]
    public void SingleCorrection_PreservesIdentityBatchAndOriginalTimestamp()
    {
        var a=ArchiveProgressEditorContextTests.CreateArchive();
        var route=a.Route with { TenderNumber=a.Contract.TenderNumber,ContractNumber=a.Contract.ContractNumber,
            ContractorTaxOrIdentityNumber=a.Contractor.TaxOrIdentityNumber };
        var original=a.ProgressPayment with { BatchId=Guid.NewGuid(),BatchDisplayName="Stored batch",BatchRouteNumbers="01+02" };
        var request=new PaymentDraftRequest(a.Contract,route,a.Contractor.Name,"TR-test",original.Input,
            original.ProgressPaymentNumber,original.PeriodDate,original.Id,original.CreatedAt,original,
            new[]{"02","01"},Archived:true);
        var prepared=PaymentCreationWorkflow.PrepareSingle(OehsApplicationData.Empty,request,ProgressPaymentCalculationConstants.Defaults);
        Assert.Empty(prepared.Errors);
        var payment=Assert.Single(prepared.Payments);
        Assert.Equal(original.Id,payment.Id);
        Assert.Equal(original.CreatedAt,payment.CreatedAt);
        Assert.Equal(original.BatchId,payment.BatchId);
        Assert.Equal(original.BatchDisplayName,payment.BatchDisplayName);
        Assert.Equal(original.BatchRouteNumbers,payment.BatchRouteNumbers);
        Assert.Equal(ProgressPaymentCalculator.Calculate(original.Input),payment.Calculation);
    }

    [Fact]
    public void OfficialPdfWorkflow_WritesFourPagesFromUnchangedTemplate()
    {
        Exception? error=null;
        var thread=new Thread(() =>
        {
            var dir=Directory.CreateTempSubdirectory("tehys-workflow-pdf-");
            try
            {
                var a=ArchiveProgressEditorContextTests.CreateArchive();
                var route=a.Route with { TenderNumber=a.Contract.TenderNumber,ContractNumber=a.Contract.ContractNumber,
                    ContractorTaxOrIdentityNumber=a.Contractor.TaxOrIdentityNumber };
                var payment=a.ProgressPayment with { TenderNumber=route.TenderNumber,ContractNumber=route.ContractNumber,
                    ContractorTaxOrIdentityNumber=route.ContractorTaxOrIdentityNumber };
                var data=new OehsApplicationData(a.Contract,new[]{route},new[]{a.Contractor},new[]{payment},new[]{a.Contract});
                var context=OfficialDocumentContextBuilder.BuildCombined(data,payment,OehsOfficialDocumentSignatories.Defaults,new DateOnly(2026,10,31));
                Assert.NotNull(context);
                var document=OfficialPdfPublicationService.Prepare(context!);
                Assert.Equal(4,document.Pages.Count);
                var target=Path.Combine(dir.FullName,"official.pdf");
                var result=new OfficialPdfPublicationService().Publish(document,target,Path.Combine(dir.FullName,"work"),
                    paths=>Assert.Equal(target,Assert.Single(paths)));
                Assert.True(result.MetadataSaved);
                using var pdf=UglyToad.PdfPig.PdfDocument.Open(target);
                Assert.Equal(4,pdf.NumberOfPages);
            }
            catch (Exception ex) { error=ex; }
            finally { dir.Delete(true); }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(45)),"PDF workflow timed out");
        if(error is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
    }

}
