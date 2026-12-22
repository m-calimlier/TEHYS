using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class ApprovedPaymentChangesTests
{
    [Fact]
    public void BatchIncreaseKeepsIndividualPricesAndOnlyAppliesWhenAllSelectedRoutesAreValid()
    {
        var archive = ArchiveProgressEditorContextTests.CreateArchive();
        var contract = archive.Contract;
        var first = archive.Route with { DailyPrice = 100m };
        var second = first with { RouteNumber = "02", DailyPrice = 180m };
        var date = contract.StartDate.AddDays(10);
        var kind = RouteServiceChangeKind.WorkIncrease;

        var failed = RouteServiceChangeBatchWindow.Prepare(contract, kind, date, null, date, "OLUR-1", "Örnek Makam",
            [new(first, 120m, 450m), new(second, 170m, 600m)], out var invalid);
        Assert.NotNull(failed);
        Assert.Empty(invalid);
        Assert.Null(first.ServiceChanges);
        Assert.Null(second.ServiceChanges);

        Assert.Null(RouteServiceChangeBatchWindow.Prepare(contract, kind, date, null, date, "OLUR-1", "Örnek Makam",
            [new(first, 120m, 450m), new(second, 200m, 600m)], out var valid));
        Assert.Equal(2, valid.Count);
        var firstChange = Assert.Single(valid[first]);
        var secondChange = Assert.Single(valid[second]);
        Assert.Equal(date, firstChange.StartDate);
        Assert.Equal(date, secondChange.StartDate);
        Assert.Equal("Örnek Makam", secondChange.ApprovalAuthority);
        Assert.Equal(120m, firstChange.TransportDailyPrice);
        Assert.Equal(200m, secondChange.TransportDailyPrice);
    }

    [Theory]
    [InlineData(TransportationProgramType.SpecialEducation)]
    [InlineData(TransportationProgramType.BasicOrSecondary)]
    public void NextPeriodShowsPreviousApprovedRateAndDateAndKeepsCorrectCalculation(TransportationProgramType program)
    {
        var effective = new DateOnly(2026, 12, 31);
        var old = new RouteIncrease(effective, "OLUR-1", 1200m, 1000m, effective);
        var route = new RouteData("01", "Hat", 1000m, ProgramType: program, Increase: old);
        var dates = new ProgressPaymentMonthOption(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31));
        var changes = RouteServiceChangeService.Snapshot(route, dates.EndDate);
        var rates = RouteServiceChangeService.RateIncreases(dates, route.DailyPrice, changes, guide: false);
        Assert.Equal(new RouteServiceChangeService.RateIncrease(effective, 1000m, 1200m), Assert.Single(rates));
        var draft = new ProgressPaymentInput(3, 1000m, 0, 0, 100000m, true, 0, 0, 0, ProgramType: program);
        Assert.Null(RouteServiceChangeService.ApplyRates(draft, route, dates, changes, out var applied));
        Assert.Equal(3600m, ProgressPaymentCalculator.Calculate(applied).ServiceAmount);
    }

    [Fact]
    public void ApprovedExtensionAddsJulyAndClipsAugustToTheApprovedDate()
    {
        var extension = new ContractExtension(new DateOnly(2026, 6, 25), "1", 25, new DateOnly(2026, 8, 5));
        var contract = new ContractDraftData("1", "1", "", "", 0m,
            new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 30), true, Extension: extension);

        var periods = ProgressPaymentMonthService.BuildOptions(contract.StartDate, contract.EffectiveEndDate);
        Assert.Equal(new[] { 6, 7, 8 }, periods.Select(period => period.StartDate.Month));
        Assert.Equal(extension.ApprovedEndDate, periods[^1].EndDate);
        Assert.NotNull(ProgressPaymentMonthService.GetCalendarCapacityError(periods[^1], 6m, 0m));
    }

    [Fact]
    public void WorkIncreaseRequiresTwoActualDayCountsInTheTransitionMonth()
    {
        var increase = new RouteIncrease(new DateOnly(2026, 11, 1), "1", 120m, 1000m, new DateOnly(2026, 11, 16));
        var input = new ProgressPaymentInput(12m, 100m, 0m, 0m, 2000m, true, 0m, 0m, 0m, Increase: increase);
        var route = new RouteData("1", "", 100m, Increase: increase);
        var november = new ProgressPaymentMonthOption(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));
        var changes = RouteServiceChangeService.Snapshot(route, november.EndDate);
        Assert.NotNull(RouteServiceChangeService.ApplyRates(input, route, november, changes, out _));

        var split = input with
        {
            TransportPeriods = new[] { new PaymentRatePeriod(5m, 100m), new PaymentRatePeriod(7m, 120m) },
            DailyPrice = 120m,
            HasPeriodChanges = true
        };
        Assert.Null(RouteServiceChangeService.ApplyRates(split, route, november, changes, out var prepared));
        Assert.Equal(1340m, ProgressPaymentCalculator.Calculate(prepared).ServiceAmount);

        var december = new ProgressPaymentMonthOption(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
        Assert.Null(RouteServiceChangeService.ApplyRates(input, route, december, changes, out prepared));
        Assert.Equal(1440m, ProgressPaymentCalculator.Calculate(prepared).ServiceAmount);
    }

    [Fact]
    public void BatchRejectsDaysOutsideApprovedRateAndUsesOnlyTheExtendedRoutes()
    {
        var archive = ArchiveProgressEditorContextTests.CreateArchive();
        var start = new DateOnly(2026, 6, 1);
        var end = new DateOnly(2026, 6, 30);
        var extendedEnd = new DateOnly(2026, 7, 12);
        var contract = archive.Contract with { StartDate = start, EndDate = end };
        var extension = new RouteServiceChange(RouteServiceChangeKind.TimeExtension, end.AddDays(1), extendedEnd,
            0, 0, 0, 0, new DateOnly(2026, 6, 25), "EXT", 0, 8);
        var increase = new RouteServiceChange(RouteServiceChangeKind.WorkIncrease, new DateOnly(2026, 7, 8), null,
            140, 0, 0, 0, new DateOnly(2026, 7, 1), "ART", 1000, SeparatePriceType: true);
        var guide = new RouteServiceChange(RouteServiceChangeKind.GuideWorkIncrease, new DateOnly(2026, 7, 10), null,
            0, 65, 0, 0, new DateOnly(2026, 7, 1), "REH", 200, SeparatePriceType: true);
        var route = archive.Route with
        {
            TenderNumber = contract.TenderNumber, ContractNumber = contract.ContractNumber,
            ContractorTaxOrIdentityNumber = archive.Contractor.TaxOrIdentityNumber,
            DailyPrice = 100, GuideDailyPrice = 50, ServiceChanges = new[] { extension, increase, guide }
        };
        var other = route with { RouteNumber = "02", ServiceChanges = null };
        var data = new OehsApplicationData(contract, new[] { route, other }, new[] { archive.Contractor },
            Array.Empty<ProgressPaymentHistoryData>(), new[] { contract });
        var raw = archive.ProgressPayment.Input with { WorkDays = 8, DailyPrice = 100, GuideWorkDays = 5, GuideDailyPrice = 50 };
        var guides = new[] { new PaymentRatePeriod(3, 50), new PaymentRatePeriod(2, 65) };
        var invalid = PaymentRatePeriodService.Apply(raw,
            new[] { new PaymentRatePeriod(1, 100), new PaymentRatePeriod(7, 140) }, guides);
        var valid = PaymentRatePeriodService.Apply(raw,
            new[] { new PaymentRatePeriod(5, 100), new PaymentRatePeriod(3, 140) }, guides);

        PreparedPayments Prepare(params PaymentRouteRequest[] requests) => PaymentCreationWorkflow.PrepareBatch(data,
            contract, requests, new DateOnly(2026, 7, 31), ProgressPaymentCalculationConstants.Defaults, new DateTime(2026, 7, 31));
        PaymentRouteRequest For(RouteData item, ProgressPaymentInput input) => new(item, archive.Contractor.Name, input);

        Assert.Contains(Prepare(For(route, invalid)).Errors, error => error.Contains("en fazla 5 gün", StringComparison.Ordinal));
        Assert.Empty(Prepare(For(route, valid), For(other, valid)).Payments);
        var prepared = Prepare(For(route, valid));
        Assert.Empty(prepared.Errors);
        var payment = Assert.Single(prepared.Payments);
        Assert.Equal(extendedEnd, payment.PeriodDate);
        Assert.Equal(920m, payment.Calculation.ServiceAmount);
        Assert.Equal(280m, payment.Calculation.GuideServiceAmount);
        Assert.Equal(3, payment.RouteChanges!.Count);
        Assert.Equal(extension, Assert.Single(RouteServiceChangeService.Snapshot(route, end)));
    }
}
