namespace OzelEgitimHakedis.Core.Models;

public enum RouteServiceChangeKind
{
    WorkIncrease,
    TimeExtension,
    GuideWorkIncrease
}

public sealed record RouteServiceChange(
    RouteServiceChangeKind Kind, DateOnly StartDate, DateOnly? EndDate,
    decimal TransportDailyPrice, decimal GuideDailyPrice, decimal PriceDifference,
    decimal GuidePriceDifference, DateOnly? ApprovalDate, string ApprovalNumber,
    decimal AdditionalAmount, decimal? ApprovedWorkDays = null, bool SeparatePriceType = false,
    string? ApprovalAuthority = null);
