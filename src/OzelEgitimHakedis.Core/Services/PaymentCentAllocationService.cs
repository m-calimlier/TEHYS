using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public sealed record PaymentCentTotals(
    decimal Gross, decimal Withholding, decimal StampTax, decimal TaxDebt,
    decimal InspectionPenalty, decimal SocialSecurityDebt, decimal MinimumWageSupport,
    decimal AdditionalGuarantee, decimal Net, decimal IncomeTax = 0m, decimal AdministrationRent = 0m,
    decimal DelayPenalty = 0m, decimal AdvanceRecovery = 0m, decimal EnforcementDebt = 0m, decimal OtherDeductions = 0m)
{
    public decimal[] Components() =>
    [
        Gross, Withholding, StampTax, TaxDebt, InspectionPenalty, SocialSecurityDebt, MinimumWageSupport,
        AdditionalGuarantee, IncomeTax, AdministrationRent, DelayPenalty, AdvanceRecovery, EnforcementDebt, OtherDeductions
    ];
}

public static class PaymentCentAllocationService
{
    private static readonly PaymentCentAdjustments Zero = new();

    public static PaymentCentAdjustments? Reset(PaymentCentAdjustments? adjustments) =>
        adjustments is { IncomeTax: not 0m } ? new(IncomeTax: adjustments.IncomeTax) : null;

    public static PaymentCentTotals Totals(
        IReadOnlyList<ProgressPaymentInput> inputs, ProgressPaymentCalculationConstants constants)
    {
        var calculations = Calculate(inputs, constants);
        decimal Sum(Func<ProgressPaymentCalculation, decimal> field) => calculations.Sum(field);
        decimal Deduction(Func<DeductionBreakdown, decimal> field) => Sum(c => field(c.Deductions));
        return new(
            Sum(c => c.GrossAmount), Deduction(d => d.Withholding), Deduction(d => d.StampTax),
            Deduction(d => d.TaxDebt), Deduction(d => d.InspectionPenalty), Deduction(d => d.SocialSecurityDebt),
            Deduction(d => d.MinimumWageSupport), Deduction(d => d.AdditionalGuarantee), Sum(c => c.NetPayable),
            Deduction(d => d.IncomeTax), Deduction(d => d.AdministrationRent), Deduction(d => d.DelayPenalty),
            Deduction(d => d.AdvanceRecovery), Deduction(d => d.EnforcementDebt), Deduction(d => d.OtherDeductions));
    }

    public static IReadOnlyList<PaymentCentAdjustments?> Allocate(
        IReadOnlyList<ProgressPaymentInput> inputs, PaymentCentTotals target, ProgressPaymentCalculationConstants constants)
    {
        if (inputs.Count == 0)
            throw new ArgumentException("Hesaplanmış hat bulunamadı.", nameof(inputs));

        var calculations = Calculate(inputs, constants);
        var baseline = Calculate(inputs.Select(input => input with { CentAdjustments = Zero }).ToArray(), constants);
        var amounts = calculations.Select(Components).ToArray();
        var floors = baseline.Select(c => Components(c).Select(amount => Math.Min(0m, amount)).ToArray()).ToArray();
        var adjustments = inputs.Select(i => Components(i.CentAdjustments ?? Zero)).ToArray();
        var net = calculations.Select(c => c.NetPayable).ToArray();
        var protectNet = calculations.Select((c, route) => c.NetPayable >= 0m || baseline[route].NetPayable >= 0m).ToArray();
        var targets = target.Components();
        var deltas = targets.Select((value, column) => value - amounts.Sum(row => row[column])).ToArray();
        if (target.IncomeTax != calculations.Sum(calculation => calculation.Deductions.IncomeTax))
            throw new ArgumentException("Gelir ve kurumlar vergisine kuruş düzeltmesi uygulanamaz.", nameof(target));
        var netDelta = target.Net - net.Sum() - deltas[0] + deltas.Skip(1).Sum();
        if (targets.Append(target.Net).Any(value => decimal.Round(value, 2) != value))
            throw new ArgumentException("Tutarlar en fazla iki ondalık içermelidir.", nameof(target));

        const int netColumn = 14;
        decimal NetEffect(int column, decimal delta) => column == 0 || column == netColumn ? delta : -delta;
        var steps = deltas.Append(netDelta).Select((delta, column) => (Column: column, Delta: delta));
        // First free up net capacity, then apply changes which consume it.
        foreach (var (column, delta) in steps.Where(step => step.Delta != 0m)
                     .OrderByDescending(step => NetEffect(step.Column, step.Delta))
                     .ThenBy(step => step.Column))
        {
            var step = Math.Sign(delta) * 0.01m;
            var netStep = NetEffect(column, step);
            var remaining = Math.Abs(delta);
            var nextRoute = 0;
            while (remaining > 0m)
            {
                var placed = false;
                for (var attempt = 0; attempt < inputs.Count; attempt++)
                {
                    var route = nextRoute;
                    nextRoute = (nextRoute + 1) % inputs.Count;
                    var next = adjustments[route][column] + step;
                    if (next is <= -1m or >= 1m ||
                        column != netColumn && amounts[route][column] + step < floors[route][column] ||
                        protectNet[route] && net[route] + netStep < 0m)
                        continue;

                    adjustments[route][column] = next;
                    if (column != netColumn)
                        amounts[route][column] += step;
                    net[route] += netStep;
                    remaining -= 0.01m;
                    placed = true;
                    break;
                }
                if (!placed)
                    throw new ArgumentException("Düzeltme dağıtılamadı. Bir kalem negatif olur veya hat başına 0,99 TL sınırı aşılır.", nameof(target));
            }
        }

        return adjustments.Select<decimal[], PaymentCentAdjustments?>(a => new(
            a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7], a[14],
            a[8], a[9], a[10], a[11], a[12], a[13])).ToArray();
    }

    private static ProgressPaymentCalculation[] Calculate(
        IReadOnlyList<ProgressPaymentInput> inputs, ProgressPaymentCalculationConstants constants) =>
        inputs.Select(i => ProgressPaymentCalculator.Calculate(
            i with { CentAdjustments = i.CentAdjustments ?? Zero }, constants)).ToArray();

    private static decimal[] Components(ProgressPaymentCalculation c) =>
    [
        c.GrossAmount, c.Deductions.Withholding, c.Deductions.StampTax, c.Deductions.TaxDebt,
        c.Deductions.InspectionPenalty, c.Deductions.SocialSecurityDebt, c.Deductions.MinimumWageSupport,
        c.Deductions.AdditionalGuarantee, c.Deductions.IncomeTax, c.Deductions.AdministrationRent,
        c.Deductions.DelayPenalty, c.Deductions.AdvanceRecovery, c.Deductions.EnforcementDebt, c.Deductions.OtherDeductions
    ];

    private static decimal[] Components(PaymentCentAdjustments a) =>
    [
        a.Gross, a.Withholding, a.StampTax, a.TaxDebt, a.InspectionPenalty, a.SocialSecurityDebt,
        a.MinimumWageSupport, a.AdditionalGuarantee, a.IncomeTax, a.AdministrationRent, a.DelayPenalty,
        a.AdvanceRecovery, a.EnforcementDebt, a.OtherDeductions, a.NetRounding
    ];
}
