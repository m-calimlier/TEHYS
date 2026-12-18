using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed class ApprovedPaymentChangesTests
{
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
        var november = new ProgressPaymentMonthOption(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30));
        Assert.False(PaymentCreationWorkflow.TryApplyIncrease(input, 100m, november, out _));

        var split = input with
        {
            TransportPeriods = new[] { new PaymentRatePeriod(5m, 100m), new PaymentRatePeriod(7m, 120m) },
            DailyPrice = 120m,
            HasPeriodChanges = true
        };
        Assert.True(PaymentCreationWorkflow.TryApplyIncrease(split, 100m, november, out var prepared));
        Assert.Equal(1340m, ProgressPaymentCalculator.Calculate(prepared).ServiceAmount);

        var december = new ProgressPaymentMonthOption(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
        Assert.True(PaymentCreationWorkflow.TryApplyIncrease(input, 100m, december, out prepared));
        Assert.Equal(1440m, ProgressPaymentCalculator.Calculate(prepared).ServiceAmount);
    }
}
