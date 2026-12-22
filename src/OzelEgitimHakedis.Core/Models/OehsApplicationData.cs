namespace OzelEgitimHakedis.Core.Models;

public sealed record OehsApplicationData(
    ContractDraftData? Contract,
    IReadOnlyList<RouteData> Routes,
    IReadOnlyList<Contractor> Contractors,
    IReadOnlyList<ProgressPaymentHistoryData>? ProgressPayments = null,
    IReadOnlyList<ContractDraftData>? Contracts = null,
    ProgressPaymentCalculationConstants? CalculationConstants = null,
    IReadOnlyList<ProgressPaymentCalculationConstantsChange>? CalculationConstantsHistory = null,
    IReadOnlyList<HybridPaymentDraftData>? HybridPaymentDrafts = null)
{
    public static OehsApplicationData Empty =>
        new(
            null,
            Array.Empty<RouteData>(),
            Array.Empty<Contractor>(),
            Array.Empty<ProgressPaymentHistoryData>(),
            Array.Empty<ContractDraftData>(),
            CalculationConstants: null,
            CalculationConstantsHistory: Array.Empty<ProgressPaymentCalculationConstantsChange>());
}

public sealed record ContractDraftData(
    string TenderNumber,
    string ContractNumber,
    string WorkName,
    string ContractorName,
    decimal ContractAmount,
    DateOnly StartDate,
    DateOnly EndDate,
    bool VatExempt,
    DateOnly? TenderDate = null,
    DateOnly? ContractDate = null,
    string ContractorTaxOrIdentityNumber = "",
    string BankAccountNumber = "",
    int ContractWorkDays = 0,
    decimal TransportDailyPrice = 0m,
    TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
    ContractExtension? Extension = null,
    string? OfficialContractNumber = null)
{
    [System.Text.Json.Serialization.JsonIgnore]
    public string? DocumentContractNumber => OfficialContractNumber
        ?? (string.IsNullOrWhiteSpace(ContractNumber) || ContractNumber.StartsWith("INTERNAL-", StringComparison.OrdinalIgnoreCase)
            ? null : ContractNumber.Trim());
    public DateOnly EffectiveEndDate => Extension?.ApprovedEndDate ?? EndDate;
    public bool HasApprovedExtension => Extension is not null;
    public string ProgramDisplayText => ProgramType == TransportationProgramType.BasicOrSecondary
        ? "Temel Eğitim/Ortaöğretim Taşıma" : "Özel Eğitim Taşıma";
    public string DisplayText => $"{TenderNumber} • {ProgramDisplayText}";
}

public sealed record ContractExtension(DateOnly ApprovalDate, string ApprovalNumber, int WorkDays, DateOnly ApprovedEndDate,
    string? ApprovalAuthority = null);

public sealed record RouteIncrease(DateOnly ApprovalDate, string ApprovalNumber, decimal DailyPrice, decimal AnnualIncrease, DateOnly EffectiveDate,
    string? ApprovalAuthority = null);

public sealed record RouteData(
    string RouteNumber,
    string Name,
    decimal DailyPrice,
    decimal GuideDailyPrice = 0m,
    decimal TransportWorkDays = 0m,
    string TenderNumber = "",
    string ContractorTaxOrIdentityNumber = "",
    string ContractNumber = "",
    TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
    decimal? ContractAmount = null,
    DateOnly? ContractDate = null, RouteIncrease? Increase = null,
    IReadOnlyList<RouteServiceChange>? ServiceChanges = null);

public sealed record ProgressPaymentHistoryData(
    Guid Id,
    DateTime CreatedAt,
    ProgressPaymentInput Input,
    ProgressPaymentCalculation Calculation,
    int? ProgressPaymentNumber = null,
    DateOnly? PeriodDate = null,
    string? RouteNumber = null,
    string? RouteName = null,
    string? WorkName = null,
    string? ContractorName = null,
    string? TenderNumber = null,
    string? ContractNumber = null,
    DateOnly? TenderDate = null,
    DateOnly? ContractDate = null,
    DateOnly? ContractStartDate = null,
    DateOnly? ContractEndDate = null,
    string? BankAccountNumber = null,
    string? ContractorTaxOrIdentityNumber = null,
    Guid? BatchId = null,
    string? BatchDisplayName = null,
    string? BatchRouteNumbers = null,
    ContractExtension? Extension = null,
    IReadOnlyList<RouteServiceChange>? RouteChanges = null,
    decimal? BaseTransportDailyPrice = null,
    decimal? BaseGuideDailyPrice = null,
    string? OfficialContractNumber = null);
/// <summary>Confirmed, period-specific grid input; never an issued payment or archive.</summary>
public sealed record HybridPaymentDraftData(
    string RouteKey,
    DateOnly PeriodMonth,
    ProgressPaymentInput Input,
    bool MinimumWageSupportEnabled = true,
    RouteData? SourceRoute = null,
    DateTime SavedAt = default);
