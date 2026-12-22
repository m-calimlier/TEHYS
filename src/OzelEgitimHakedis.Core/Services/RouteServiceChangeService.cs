using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public static class RouteServiceChangeService
{
    public static DateOnly EffectiveEnd(ContractDraftData contract, IReadOnlyList<RouteServiceChange>? changes) =>
        Extensions(contract.Extension, changes).Select(change => change.EndDate ?? contract.EndDate)
            .Append(contract.EndDate).Max();

    public static ProgressPaymentMonthOption? FindPeriod(
        ContractDraftData contract, IReadOnlyList<RouteServiceChange>? changes, DateOnly date) =>
        ProgressPaymentMonthService.FindForPeriod(
            ProgressPaymentMonthService.BuildOptions(contract.StartDate, EffectiveEnd(contract, changes)), date);

    public static IReadOnlyList<RouteServiceChange> Snapshot(RouteData route, DateOnly end)
    {
        var result = (route.ServiceChanges ?? Array.Empty<RouteServiceChange>())
            .Where(change => change.StartDate <= end ||
                (change.Kind == RouteServiceChangeKind.TimeExtension && change.ApprovalDate <= end))
            .ToList();
        if (route.Increase is { } old && old.EffectiveDate <= end &&
            !result.Any(change => change.Kind == RouteServiceChangeKind.WorkIncrease && change.StartDate == old.EffectiveDate))
        {
            result.Add(new(RouteServiceChangeKind.WorkIncrease, old.EffectiveDate, null,
                old.DailyPrice, 0, 0, 0, old.ApprovalDate, old.ApprovalNumber, old.AnnualIncrease,
                SeparatePriceType: true, ApprovalAuthority: old.ApprovalAuthority));
        }
        return result.OrderBy(change => change.StartDate).ToArray();
    }

    public static IReadOnlyList<RouteServiceChange> Extensions(
        ContractExtension? legacy, IReadOnlyList<RouteServiceChange>? changes)
    {
        var result = (changes ?? Array.Empty<RouteServiceChange>())
            .Where(change => change.Kind == RouteServiceChangeKind.TimeExtension && change.EndDate.HasValue)
            .ToList();
        if (legacy is not null && !result.Any(change => change.ApprovalDate == legacy.ApprovalDate &&
            change.ApprovalNumber == legacy.ApprovalNumber && change.EndDate == legacy.ApprovedEndDate))
        {
            result.Add(new(RouteServiceChangeKind.TimeExtension, legacy.ApprovalDate, legacy.ApprovedEndDate,
                0, 0, 0, 0, legacy.ApprovalDate, legacy.ApprovalNumber, 0, legacy.WorkDays,
                ApprovalAuthority: legacy.ApprovalAuthority));
        }
        return result.OrderBy(change => change.EndDate).ToArray();
    }

    public sealed record RateSegment(DateOnly Start, DateOnly End, decimal Price)
    {
        public int Capacity => End.DayNumber - Start.DayNumber + 1;
        public string Label => $"{Start:dd.MM.yyyy}–{End:dd.MM.yyyy}";
    }

    public static IReadOnlyList<RateSegment> Rates(ProgressPaymentMonthOption period, decimal basePrice,
        IReadOnlyList<RouteServiceChange> changes, bool guide)
    {
        var relevant = changes.Where(change => AppliesToRate(change, guide)).ToArray();
        var starts = relevant.Select(change => change.StartDate)
            .Concat(relevant.Where(change => change.EndDate.HasValue && change.EndDate.Value < period.EndDate)
                .Select(change => change.EndDate!.Value.AddDays(1)))
            .Where(date => date > period.StartDate && date <= period.EndDate)
            .Append(period.StartDate).Distinct().Order().ToArray();
        return starts.Select((start, index) =>
        {
            var active = relevant.Where(change => change.StartDate <= start &&
                    (!change.EndDate.HasValue || change.EndDate.Value >= start))
                .OrderBy(change => change.StartDate).ThenBy(change => change.Kind).LastOrDefault();
            return new RateSegment(start, index + 1 < starts.Length ? starts[index + 1].AddDays(-1) : period.EndDate,
                active is null ? basePrice : guide ? active.GuideDailyPrice : active.TransportDailyPrice);
        }).ToArray();
    }

    public static bool AppliesToRate(RouteServiceChange change, bool guide) => guide
        ? change.Kind == RouteServiceChangeKind.GuideWorkIncrease ||
          (change.Kind == RouteServiceChangeKind.WorkIncrease && !change.SeparatePriceType && change.GuideDailyPrice > 0)
        : change.Kind == RouteServiceChangeKind.WorkIncrease;

    public sealed record RateIncrease(DateOnly EffectiveDate, decimal? PreviousPrice, decimal NewPrice);

    public static IReadOnlyList<RateIncrease> RateIncreases(ProgressPaymentMonthOption period, decimal? basePrice,
        IReadOnlyList<RouteServiceChange> changes, bool guide)
    {
        var relevant = changes.Where(change => AppliesToRate(change, guide) && change.StartDate <= period.EndDate)
            .OrderBy(change => change.StartDate).ThenBy(change => change.Kind).ToArray();
        var active = relevant.LastOrDefault(change => IsActive(change, period.StartDate));
        return relevant.Where(change => ReferenceEquals(change, active) || change.StartDate >= period.StartDate)
            .Select(change =>
            {
                var prior = change.StartDate == DateOnly.MinValue ? null :
                    relevant.LastOrDefault(item => IsActive(item, change.StartDate.AddDays(-1)));
                return new RateIncrease(change.StartDate, prior is null ? basePrice : Price(prior), Price(change));
            }).ToArray();

        static bool IsActive(RouteServiceChange change, DateOnly date) =>
            change.StartDate <= date && (!change.EndDate.HasValue || change.EndDate.Value >= date);
        decimal Price(RouteServiceChange change) => guide ? change.GuideDailyPrice : change.TransportDailyPrice;
    }

    public static string? ValidateRates(IReadOnlyList<RateSegment> rates, IReadOnlyList<PaymentRatePeriod>? parts,
        decimal workDays, string service)
    {
        if (workDays == 0 || rates.Count <= 1) return null;
        if (parts is null || parts.Count != rates.Count)
            return $"{service} için iş günlerini yürürlük tarihine göre Dönem içi değişiklik ekranında ayırın.";
        for (var index = 0; index < rates.Count; index++)
        {
            var rate = rates[index];
            if (parts[index].DailyPrice != rate.Price || parts[index].WorkDays < 0 || parts[index].WorkDays > rate.Capacity)
                return $"{service} {rate.Label}: onaylı günlük bedel {rate.Price:N4} TL ve en fazla {rate.Capacity} gün kullanılabilir.";
        }
        return null;
    }

    public static string? ApplyRates(ProgressPaymentInput input, RouteData route, ProgressPaymentMonthOption period,
        IReadOnlyList<RouteServiceChange> changes, out ProgressPaymentInput result)
    {
        result = input;
        foreach (var guide in new[] { false, true })
        {
            if (guide && input.ProgramType != TransportationProgramType.SpecialEducation) break;
            var basePrice = guide ? route.GuideDailyPrice : route.DailyPrice;
            var rates = Rates(period, basePrice, changes, guide);
            var parts = guide ? input.GuidePeriods : input.TransportPeriods;
            var days = guide ? input.GuideWorkDays : input.WorkDays;
            var error = ValidateRates(rates, parts, days, guide ? "Rehber personel" : "Taşıma");
            if (error is not null) return error;
            if (rates.Count != 1 || rates[0].Price == basePrice) continue;
            var activePrice = rates[0].Price;
            var priced = parts?.Select(part => part with { DailyPrice = activePrice }).ToArray();
            result = guide ? result with { GuideDailyPrice = activePrice, GuidePeriods = priced }
                : result with { DailyPrice = activePrice, TransportPeriods = priced };
        }
        return null;
    }
}
