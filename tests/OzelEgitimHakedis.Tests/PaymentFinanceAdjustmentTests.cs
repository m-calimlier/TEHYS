using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class PaymentFinanceAdjustmentTests
{
    private static readonly ProgressPaymentCalculationConstants Rates = ProgressPaymentCalculationConstants.Defaults;

    [Fact]
    public void AdvanceRecoveryKeepsStampTaxAtZeroOnScreenAndReport()
    {
        foreach (var program in Enum.GetValues<TransportationProgramType>())
        {
            var input = Input(100m) with
            {
                ProgramType = program,
                AdditionalDeductions = new(AdvanceRecovery: 101m),
                DeductionAdjustments = new(0m, -0.01m, 0m, 0m, 0m, 0m, 0m)
            };
            var calculation = ProgressPaymentCalculator.Calculate(input);

            Assert.Equal(0m, calculation.StampTax);
            Assert.Equal(0m, ProgressPaymentReportService.CalculateReportStampTax(calculation, program));
            Assert.Equal(101m, calculation.Deductions.AdvanceRecovery);
        }
    }

    [Fact]
    public void LegacyBasicWorkbookKeepsSignedScreenStampAndSeparateReportFormula()
    {
        var input = Input(20m) with
        {
            ProgramType = TransportationProgramType.BasicOrSecondary,
            PriceDifference = -40m,
            DeductionAdjustments = new(0m, 0.01m, 0m, 0m, 0m, 0m, 0m)
        };
        var calculation = ProgressPaymentCalculator.Calculate(input);

        Assert.Equal(-20m * Rates.StampTaxRate + 0.01m, calculation.StampTax);
        Assert.Equal(0.01m, ProgressPaymentReportService.CalculateReportStampTax(calculation, input.ProgramType));
    }

    [Fact]
    public void NewDeductionsAndCentChangesIncludeTheLegacyOffsetsAndReachReport()
    {
        var input = Input(100m) with
        {
            ProgramType = TransportationProgramType.BasicOrSecondary,
            IsVatExempt = false,
            TaxDebt = 5m,
            DeductionAdjustments = new(0m, 0m, 0.01m, 0m, 0m, 0m, 0m),
            AdditionalDeductions = new(0.05m, 2m, 3m, 20m, 4m, 5m, 0.7m),
            CentAdjustments = new(Gross: 0.01m, TaxDebt: 0.01m, StampTax: 0.01m)
        };
        var calculation = ProgressPaymentCalculator.Calculate(input);
        var payment = new ProgressPaymentHistoryData(Guid.NewGuid(), DateTime.UtcNow, input, calculation);
        var reportTotals = ProgressPaymentReportService.Calculate(payment, [payment]);

        Assert.Equal(110.01m, calculation.GrossAmount);
        Assert.Equal(0.77m, calculation.StampTax);
        Assert.Equal(7m, calculation.Withholding);
        Assert.Equal(5m, calculation.Deductions.IncomeTax);
        Assert.Equal(5.02m, calculation.Deductions.TaxDebt);
        Assert.Equal(51.79m, calculation.TotalDeductions);
        Assert.Equal(calculation.StampTax, ProgressPaymentReportService.CalculateReportStampTax(calculation, input.ProgramType));
        Assert.Equal(calculation.NetPayable, ProgressPaymentReportService.CalculateReportNetPayable(payment, reportTotals));
    }

    [Fact]
    public void AllocationSkipsAZeroNetRouteWhenAddingACentOfDeductions()
    {
        ProgressPaymentInput[] inputs = [Input(0m), Input(10m)];
        var initial = PaymentCentAllocationService.Totals(inputs, Rates);
        var target = initial with { TaxDebt = initial.TaxDebt + 0.01m, Net = initial.Net - 0.01m };
        var result = PaymentCentAllocationService.Allocate(inputs, target, Rates);
        var adjusted = inputs.Select((input, index) => input with { CentAdjustments = result[index] }).ToArray();

        Assert.Equal(0m, ProgressPaymentCalculator.Calculate(adjusted[0]).NetPayable);
        Assert.Equal(0.01m, result[1]!.TaxDebt);
        Assert.Equal(target, PaymentCentAllocationService.Totals(adjusted, Rates));
    }

    [Fact]
    public void AllocationRejectsNetReductionWhenTheRoutesHaveNoCapacity()
    {
        ProgressPaymentInput[] inputs = [Input(0m), Input(0m)];
        var initial = PaymentCentAllocationService.Totals(inputs, Rates);

        Assert.Throws<ArgumentException>(() =>
            PaymentCentAllocationService.Allocate(inputs, initial with { Net = -0.01m }, Rates));
        Assert.Throws<ArgumentException>(() =>
            ProgressPaymentCalculator.Calculate(inputs[0] with { CentAdjustments = new(NetRounding: -0.01m) }));
        Assert.Throws<ArgumentException>(() =>
            PaymentCentAllocationService.Allocate(inputs, initial with { Gross = 0.001m }, Rates));
    }

    private static ProgressPaymentInput Input(decimal dailyPrice) => new(1m, dailyPrice, 0m, 0m, 1000m, true, 0m, 0m, 0m);
}
