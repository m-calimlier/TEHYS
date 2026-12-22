using System.Collections.ObjectModel;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed record PaymentRouteRequest(RouteData Route, string ContractorName, ProgressPaymentInput Input);
internal sealed record PaymentDraftRequest(ContractDraftData Contract, RouteData Route, string ContractorName,
    string BankAccountNumber, ProgressPaymentInput Input, int? ProgressNumber, DateOnly? PeriodDate,
    Guid? EditingId, DateTime CreatedAt, ProgressPaymentHistoryData? MetadataSource,
    IReadOnlyList<string> SelectedRouteNumbers, bool Archived);
internal sealed record PreparedPayments(IReadOnlyList<ProgressPaymentHistoryData> Payments, IReadOnlyList<string> Errors);

/// <summary>Prepares payments without mutating live data. Existing calculator and validation rules remain authoritative.</summary>
internal static class PaymentCreationWorkflow
{
    public static PreparedPayments PrepareBatch(OehsApplicationData data, ContractDraftData contract,
        IReadOnlyList<PaymentRouteRequest> requests, DateOnly periodDate,
        ProgressPaymentCalculationConstants constants, DateTime createdAt)
    {
        var routes = requests.Select(x => x.Route).ToArray();
        var history = data.ProgressPayments ?? Array.Empty<ProgressPaymentHistoryData>();
        if (!routes.Any(route => RouteServiceChangeService.FindPeriod(contract, route.ServiceChanges, periodDate) is not null))
            return new(Array.Empty<ProgressPaymentHistoryData>(), new[]{"SeÃ§ilen ay sÃ¶zleÅŸme tarih aralÄ±ÄŸÄ±nda deÄŸil; hakediÅŸ kaydÄ± oluÅŸturulmadÄ±."});
        var requestNames = requests.ToDictionary(x => RouteKey(x.Route), x => x.ContractorName, StringComparer.Ordinal);
        Contractor? FindContractor(string identity, TransportationProgramType program) =>
            ContractSelectionPolicy.FindContractor(data.Contractors,identity,program,x=>x.TaxOrIdentityNumber,x=>x.ProgramType);
        bool IsRouteForContract(RouteData route, ContractDraftData selected) =>
            ContractSelectionPolicy.IsRouteForContract(data.Contracts ?? Array.Empty<ContractDraftData>(),route,selected);
        var batchId = Guid.NewGuid();
        var sortedRouteNumbers = routes
            .Select(x => x.RouteNumber.Trim())
            .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        // A tender can contain routes belonging to different firms. The displayed
        // batch name must describe the selected routes' actual contractor, not the
        // tender's optional/default contractor label.
        var contractorNameForBatch = routes
            .Select(route => FindContractor(route.ContractorTaxOrIdentityNumber, route.ProgramType)?.Name)
            .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))
            ?? requests.Select(request => request.ContractorName)
                .FirstOrDefault(name => !string.IsNullOrWhiteSpace(name))
            ?? contract.ContractorName
            ?? "YÃ¼klenici";
        var batchDisplayName = MonthlyProgressPaymentIdentityService.BuildDisplayName(
            contract.ProgramType,
            contract.TenderNumber,
            contract.ContractNumber,
            contractorNameForBatch,
            sortedRouteNumbers,
            periodDate);
        var batchRouteNumbers = string.Join("+", sortedRouteNumbers);
        var entriesByKey = requests.ToDictionary(x => RouteKey(x.Route), x => x.Input, StringComparer.Ordinal);
        var batch = new List<ProgressPaymentHistoryData>();
        var errors = new List<string>();
        var hasGuide = contract.ProgramType == TransportationProgramType.SpecialEducation;

        foreach (var route in routes)
        {
            if (route.ProgramType != contract.ProgramType || !IsRouteForContract(route, contract))
            {
                errors.Add($"Hat {route.RouteNumber}: seÃ§ilen sÃ¶zleÅŸmenin programÄ±na baÄŸlÄ± deÄŸil.");
                continue;
            }

            var routeKey = OehsIdentityService.BuildRouteKey(
                route.TenderNumber,
                route.RouteNumber,
                route.ContractorTaxOrIdentityNumber,
                route.ContractNumber,
                route.ProgramType);
            if (!entriesByKey.TryGetValue(routeKey, out var row))
            {
                errors.Add($"Hat {route.RouteNumber}: hat bazlÄ± giriÅŸ satÄ±rÄ± bulunamadÄ±.");
                continue;
            }

            if (row.WorkDays < 0 || row.DailyPrice < 0m || row.DiscountAmount < 0m ||
                row.TaxDebt < 0m || row.SocialSecurityDebt < 0m ||
                row.MinimumWageSupport < 0m || row.InspectionPenalty < 0m ||
                (hasGuide && (row.GuideWorkDays < 0 || row.GuideDailyPrice < 0m || row.GuideDiscountAmount < 0m)))
            {
                errors.Add($"Hat {route.RouteNumber}: gÃ¼n, gÃ¼nlÃ¼k fiyat, iskonto ve kesinti alanlarÄ± negatif olamaz. Fiyat farkÄ± iÅŸaretli olabilir.");
                continue;
            }

            var routePeriod = RouteServiceChangeService.FindPeriod(contract, route.ServiceChanges, periodDate);
            var calendarCapacityError = routePeriod is null ? "Dönem bu hattın sözleşme tarihleri dışında." :
                ProgressPaymentMonthService.GetCalendarCapacityError(routePeriod, row.WorkDays, hasGuide ? row.GuideWorkDays : 0m);
            if (calendarCapacityError is not null)
            {
                errors.Add($"Hat {route.RouteNumber}: {calendarCapacityError}");
                continue;
            }

            var identity = OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber);
            var contractor = FindContractor(identity, route.ProgramType);
            var input = TransportIncomeTaxPolicy.ForNewPayment(row) with
            {
                ContractAmount = route.ContractAmount ?? contract.ContractAmount,
                IsVatExempt = contractor?.VatExempt ?? contract.VatExempt,
                ProgramType = contract.ProgramType,
                GuideWorkDays = hasGuide ? row.GuideWorkDays : 0,
                GuideDailyPrice = hasGuide ? row.GuideDailyPrice : 0,
                GuideDiscountAmount = hasGuide ? row.GuideDiscountAmount : 0,
                GuidePriceDifference = hasGuide ? row.GuidePriceDifference : 0,
                GuidePeriods = hasGuide ? row.GuidePeriods : null,
                Increase = route.Increase is { } increase && increase.EffectiveDate <= routePeriod!.EndDate ? increase : null
            };
            var changes = RouteServiceChangeService.Snapshot(route, routePeriod!.EndDate);
            var rateError = RouteServiceChangeService.ApplyRates(input, route, routePeriod, changes, out input);
            if (rateError is not null)
            {
                errors.Add($"{route.Name}: {rateError}");
                continue;
            }

            var routeDate = periodDate > routePeriod.EndDate ? routePeriod.EndDate : periodDate;
            var calculation = ProgressPaymentCalculator.Calculate(input, constants);
            var routeProgressNumber = MonthlyProgressPaymentIdentityService.SuggestNextRouteNumber(
                history,
                contract.TenderNumber,
                contract.ContractNumber,
                identity,
                route.RouteNumber,
                contract.ProgramType,
                routeDate);
            var item = new ProgressPaymentHistoryData(
                Guid.NewGuid(), createdAt, input, calculation,
                routeProgressNumber, routeDate,
                route.RouteNumber, route.Name,
                contract.WorkName, contractor?.Name ?? requestNames[routeKey],
                contract.TenderNumber, contract.ContractNumber,
                contract.TenderDate, route.ContractDate ?? contract.ContractDate,
                contract.StartDate, contract.EndDate,
                contractor?.BankAccountNumber ?? string.Empty,
                identity,
                BatchId: batchId,
                BatchDisplayName: batchDisplayName,
                BatchRouteNumbers: batchRouteNumbers, Extension: contract.Extension, RouteChanges: changes,
                BaseTransportDailyPrice: route.DailyPrice, BaseGuideDailyPrice: hasGuide ? route.GuideDailyPrice : null,
                OfficialContractNumber: contract.DocumentContractNumber ?? string.Empty);

            var validationErrors = ProgressPaymentValidationService.ValidateCreation(
                data, contract,
                route with { ContractorTaxOrIdentityNumber = identity },
                item, editingExisting: false);
            errors.AddRange(validationErrors.Select(error => $"Hat {route.RouteNumber}: {error}"));
            batch.Add(item);
        }

        return errors.Count > 0 || batch.Count != routes.Length
            ? new(Array.Empty<ProgressPaymentHistoryData>(), errors.Distinct().ToArray())
            : new(batch, Array.Empty<string>());
    }

    public static PreparedPayments PrepareSingle(OehsApplicationData data, PaymentDraftRequest request,
        ProgressPaymentCalculationConstants constants)
    {
        var contract = request.Contract;
        var route = request.Route;
        var metadata = request.MetadataSource;
        var numbers = request.SelectedRouteNumbers.Select(number => number.Trim())
            .OrderBy(number => number, StringComparer.OrdinalIgnoreCase).ToArray();
        if (numbers.Length == 0) numbers = new[]{route.RouteNumber.Trim()};
        var batchId = metadata?.BatchId ?? metadata?.Id ?? Guid.NewGuid();
        var batchNumbers = metadata?.BatchRouteNumbers ?? string.Join("+", numbers);
        var batchName = metadata?.BatchDisplayName ?? MonthlyProgressPaymentIdentityService.BuildDisplayName(
            contract.ProgramType, contract.TenderNumber, contract.ContractNumber, request.ContractorName,
            numbers, request.PeriodDate ?? DateOnly.FromDateTime(request.CreatedAt));
        var candidate = new ProgressPaymentHistoryData(
            request.EditingId ?? Guid.NewGuid(), request.CreatedAt, request.Input,
            new ProgressPaymentCalculation(0m,0m,0m,0m,0m,0m,0m,0m,0m,0m,0m,
                new DeductionBreakdown(0m,0m,0m,0m,0m,0m,0m)),
            request.ProgressNumber, request.PeriodDate, route.RouteNumber, route.Name, contract.WorkName,
            request.ContractorName, route.TenderNumber, contract.ContractNumber, contract.TenderDate,
            route.ContractDate ?? contract.ContractDate, contract.StartDate, contract.EndDate,
            request.BankAccountNumber, OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber),
            BatchId: batchId, BatchDisplayName: batchName, BatchRouteNumbers: batchNumbers, Extension: metadata is null ? contract.Extension : metadata.Extension, RouteChanges: metadata?.RouteChanges,
            BaseTransportDailyPrice: metadata?.BaseTransportDailyPrice, BaseGuideDailyPrice: metadata?.BaseGuideDailyPrice,
            OfficialContractNumber: metadata is null ? contract.DocumentContractNumber ?? string.Empty : metadata.OfficialContractNumber);
        var originalCalculation = (request.EditingId.HasValue || request.Archived) && metadata is not null &&
            metadata.Input == request.Input && (metadata.Calculation.Deductions.IncomeTax != 0m ||
                metadata.Input.AdditionalDeductions is { IncomeTaxRate: not 0m } ||
                metadata.Input.CentAdjustments is { IncomeTax: not 0m })
            ? metadata.Calculation
            : null;
        return PrepareSingle(data, contract, route, candidate, constants, request.EditingId.HasValue, request.Archived,
            originalCalculation);
    }

    public static PreparedPayments PrepareSingle(OehsApplicationData data, ContractDraftData contract, RouteData route,
        ProgressPaymentHistoryData candidate, ProgressPaymentCalculationConstants constants, bool editing, bool archived,
        ProgressPaymentCalculation? originalCalculation = null)
    {
        if (!editing && !archived)
            candidate = candidate with { Input = TransportIncomeTaxPolicy.ForNewPayment(candidate.Input) };

        if (!editing && !archived && candidate.PeriodDate is { } date)
        {
            var month = RouteServiceChangeService.FindPeriod(contract, route.ServiceChanges, date);
            if (month is not null)
            {
                var changes = RouteServiceChangeService.Snapshot(route, month.EndDate);
                var input = candidate.Input with
                {
                    Increase = route.Increase is { } increase && increase.EffectiveDate <= month.EndDate ? increase : null
                };
                var error = ProgressPaymentMonthService.GetCalendarCapacityError(month, input.WorkDays, input.GuideWorkDays)
                    ?? RouteServiceChangeService.ApplyRates(input, route, month, changes, out input);
                if (error is not null)
                    return new(Array.Empty<ProgressPaymentHistoryData>(), new[] { error });
                candidate = candidate with
                {
                    Input = input, RouteChanges = changes,
                    BaseTransportDailyPrice = route.DailyPrice,
                    BaseGuideDailyPrice = route.ProgramType == TransportationProgramType.SpecialEducation ? route.GuideDailyPrice : null,
                    PeriodDate = date > month.EndDate ? month.EndDate : date
                };
            }
        }

        var errors = archived ? Array.Empty<string>()
            : ProgressPaymentValidationService.ValidateCreation(data, contract, route, candidate, editing);
        return errors.Count > 0 ? new(Array.Empty<ProgressPaymentHistoryData>(), errors)
            : new(new[]{candidate with { Calculation = originalCalculation ?? ProgressPaymentCalculator.Calculate(candidate.Input, constants) }}, Array.Empty<string>());
    }

    public static bool Commit(ObservableCollection<ProgressPaymentHistoryData> history,
        IReadOnlyList<ProgressPaymentHistoryData> changes, Func<bool> save)
    {
        var before = history.ToArray();
        try
        {
            foreach (var item in changes)
            {
                var previous = history.FirstOrDefault(x => x.Id == item.Id && x.Input.ProgramType == item.Input.ProgramType);
                if (previous is null) history.Add(item);
                else history[history.IndexOf(previous)] = item;
            }
            if (save()) return true;
        }
        catch { Restore(); throw; }
        Restore();
        return false;
        void Restore()
        {
            history.Clear();
            foreach (var item in before) history.Add(item);
        }
    }

    private static string RouteKey(RouteData route) => OehsIdentityService.BuildRouteKey(
        route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber, route.ContractNumber, route.ProgramType);

}
