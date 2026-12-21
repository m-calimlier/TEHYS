namespace OzelEgitimHakedis.Core.Models;

public sealed record DeductionBreakdown(
    decimal Withholding,
    decimal StampTax,
    decimal TaxDebt,
    decimal InspectionPenalty,
    decimal SocialSecurityDebt,
    decimal MinimumWageSupport,
    decimal AdditionalGuarantee,
    decimal RoundingAdjustment = 0m,
    decimal IncomeTax = 0m,
    decimal AdministrationRent = 0m,
    decimal DelayPenalty = 0m,
    decimal AdvanceRecovery = 0m,
    decimal EnforcementDebt = 0m,
    decimal OtherDeductions = 0m)
{
    public decimal Total =>
        Withholding
        + StampTax
        + TaxDebt
        + InspectionPenalty
        + SocialSecurityDebt
        + MinimumWageSupport
        + AdditionalGuarantee
        + RoundingAdjustment
        + IncomeTax
        + AdministrationRent
        + DelayPenalty
        + AdvanceRecovery
        + EnforcementDebt
        + OtherDeductions;
}
