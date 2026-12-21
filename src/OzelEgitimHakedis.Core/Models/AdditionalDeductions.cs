namespace OzelEgitimHakedis.Core.Models;

public sealed record AdditionalDeductions(
    decimal IncomeTaxRate = 0m,
    decimal AdministrationRent = 0m,
    decimal DelayPenalty = 0m,
    decimal AdvanceRecovery = 0m,
    decimal EnforcementDebt = 0m,
    decimal OtherDeductions = 0m,
    decimal? VatWithholdingShare = null);
