namespace OzelEgitimHakedis.Core.Models;

public sealed record PaymentCentAdjustments(
    decimal Gross = 0m,
    decimal Withholding = 0m,
    decimal StampTax = 0m,
    decimal TaxDebt = 0m,
    decimal InspectionPenalty = 0m,
    decimal SocialSecurityDebt = 0m,
    decimal MinimumWageSupport = 0m,
    decimal AdditionalGuarantee = 0m,
    decimal NetRounding = 0m,
    decimal IncomeTax = 0m,
    decimal AdministrationRent = 0m,
    decimal DelayPenalty = 0m,
    decimal AdvanceRecovery = 0m,
    decimal EnforcementDebt = 0m,
    decimal OtherDeductions = 0m);
