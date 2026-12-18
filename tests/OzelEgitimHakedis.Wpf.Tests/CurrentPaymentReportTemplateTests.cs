using System.IO;
using System.Windows.Documents;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;
namespace OzelEgitimHakedis.Wpf.Tests;

public sealed partial class OfficialDocumentOutputTests
{
    [Theory]
    [InlineData(TransportationProgramType.SpecialEducation)]
    [InlineData(TransportationProgramType.BasicOrSecondary)]
    public void CurrentScannedReport_ShouldUseCleanFormAndKeepCalculatedAmounts(TransportationProgramType program)
    {
        RunOnSta(()=>
        {
            var payment=CreatePayment(new ProgressPaymentInput(16m,19539.1608m,0m,7365.35m,2640320m,
                true,0m,0m,719.61m,ProgramType:program));
            var context=CreateDocumentContext(payment) with
            {
                RouteNumber="2",RouteName="Ketenlik Köyü Merkez-Cinoğlu Köyü Merkez-Eldeniz Köyü Merkez-Merkez-Akıncılar Mh.-Merkez-Evrenli Mh.",
                ContractorName="Örnek Yüklenici",ProgressPaymentNumber=2
            };
            var report=OehsOfficialDocumentFactory.BuildSeparate(context).Single(x=>x.Kind==OehsOfficialDocumentKind.HakedisRaporu);
            var page=(FixedPage)report.Document.Pages[0].Child;
            var text=GetPageText(page);
            Assert.DoesNotContain("Hat No",text);
            Assert.DoesNotContain("Excel",text);
            Assert.Contains("M.Y.H.B.Y. Örnek No :4/10",text);
            Assert.Equal(context.ReportNetPayable.ToString("N2",System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))+" TL",GetCellTextAt(page,495,777));
            var titleCell=page.Children.OfType<Border>().Single(b=>FixedPage.GetLeft(b)==84&&FixedPage.GetTop(b)==58&&b.Width==411);
            var title=Assert.IsType<TextBlock>(titleCell.Child);
            Assert.DoesNotContain("2 Numaralı",title.Text);
            Assert.EndsWith("Hattı Taşıma İşi",title.Text);
            Assert.True(title.FontSize>=12,"The long work title must remain readable.");
            Assert.All(page.Children.OfType<Border>().Select(b=>b.Child).OfType<TextBlock>(),t=>Assert.Equal(Colors.Black,Assert.IsType<SolidColorBrush>(t.Foreground).Color));
            var directory=Environment.GetEnvironmentVariable("OEHS_PDF_SMOKE_OUTPUT_DIR");
            if(!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
                PdfVectorWriter.Save(report.Document,Path.Combine(directory,$"Guncel_Hakedis_Raporu_{program}.pdf"));
                var combined=OehsOfficialDocumentFactory.BuildCombined(context);
                Assert.Equal(4,combined.Pages.Count);
                Assert.Contains("M.Y.H.B.Y. Örnek No :4/10",GetPageText((FixedPage)combined.Pages[0].Child));
                PdfVectorWriter.Save(combined,Path.Combine(directory,$"Guncel_Dort_Belge_{program}.pdf"));
            }
        });
    }

    [Fact]
    public void CurrentReportLabels_ShouldUseAppliedRatesRatherThanScanValues()
    {
        RunOnSta(()=>
        {
            var input=new ProgressPaymentInput(10,1000,0,0,100000,false,0,0,0);
            var rates=ProgressPaymentCalculationConstants.Defaults with {TransportVatRate=.12m,GuideVatRate=.22m,StampTaxRate=.00759m};
            var payment=CreatePayment(input) with {Calculation=ProgressPaymentCalculator.Calculate(input,rates)};
            var page=(FixedPage)OehsOfficialDocumentFactory.BuildSeparate(CreateDocumentContext(payment))[0].Document.Pages[0].Child;
            var text=GetPageText(page);
            Assert.Contains("KDV %12 + %22",text);
            Assert.Contains("‰ 7,59",text);
            Assert.DoesNotContain("‰ 9,48",text);
        });
    }

    [Fact]
    public void OfficialPdf_ShouldPresentAccumulatedDifferencesWithoutChangingPaymentTotals()
    {
        RunOnSta(()=>
        {
            var previous=CreatePayment(new ProgressPaymentInput(13,1894,0,1145.85m,687523.97m,true,0,0,0,
                GuideWorkDays:17,GuideDailyPrice:1362.49m)) with {PeriodDate=new DateOnly(2026,9,30),ProgressPaymentNumber=1};
            var current=CreatePayment(new ProgressPaymentInput(22,1894,0,2858,687523.97m,true,0,0,719.61m,
                GuideWorkDays:30,GuideDailyPrice:1362.49m)) with {ProgressPaymentNumber=2};
            var savedCalculation=current.Calculation;
            var irrelevant=previous with {Id=Guid.NewGuid(),RouteNumber="other-route"};
            var future=current with {Id=Guid.NewGuid(),PeriodDate=new DateOnly(2026,11,30)};
            var oldYear=previous with {Id=Guid.NewGuid(),PeriodDate=new DateOnly(2025,9,30)};
            var history=new[]{previous,current,irrelevant,future,oldYear};
            var totals=ProgressPaymentReportService.Calculate(current,history);
            Assert.Equal(131472.88m,totals.CumulativeServiceAmount); // source-workbook mapping preserved
            Assert.Equal(2858m,totals.CurrentPriceDifference);
            Assert.Equal(4003.85m,totals.CumulativePriceDifferenceForDisplay);
            var context=CreateDocumentContext(current) with {Payments=history,ReportTotals=totals,
                ReportNetPayable=ProgressPaymentReportService.CalculateReportNetPayable(current,totals)};
            foreach(var document in new[]{OehsOfficialDocumentFactory.BuildSeparate(context)[0].Document,
                         OehsOfficialDocumentFactory.BuildCombined(context)})
            {
                var page=(FixedPage)document.Pages[0].Child;
                Assert.Equal("130.327,03 TL",GetCellTextAt(page,495,175));
                Assert.Equal("4.003,85 TL",GetCellTextAt(page,495,203));
                Assert.Equal("134.330,88 TL",GetCellTextAt(page,495,231));
                Assert.Equal("48.930,18 TL",GetCellTextAt(page,495,293));
                Assert.Equal("85.400,70 TL",GetCellTextAt(page,495,321));
                Assert.Equal("1.700,69 TL",GetCellTextAt(page,495,749));
                Assert.Equal("83.700,01 TL",GetCellTextAt(page,495,777));
            }
            Assert.Equal(savedCalculation,current.Calculation);
        });
    }
}
