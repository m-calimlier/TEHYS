using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

/// <summary>Builds official report inputs from explicit snapshots, without consulting UI selection or controls.</summary>
internal static class OfficialDocumentContextBuilder
{
    public static OehsOfficialDocumentContext? BuildCombined(OehsApplicationData data, ProgressPaymentHistoryData latest,
        OehsOfficialDocumentSignatories signatories, DateOnly generatedDate)
    {
        var members = ScreenModels.OutputScreenModel.BatchMembers(data.ProgressPayments ?? Array.Empty<ProgressPaymentHistoryData>(), latest);
        var contexts = members.Select(member => BuildSingle(data, member, signatories, generatedDate)).ToArray();
        return contexts.Any(context => context is null) ? null
            : OehsCombinedDocumentContext.Combine(contexts.Select(context => context!).ToArray());
    }

    public static OehsOfficialDocumentContext? BuildSingle(OehsApplicationData data, ProgressPaymentHistoryData latest,
        OehsOfficialDocumentSignatories signatories, DateOnly generatedDate)
    {
        ArgumentNullException.ThrowIfNull(latest);

        var routeKey = OehsIdentityService.BuildRouteKey(
            latest.TenderNumber ?? string.Empty,
            latest.RouteNumber ?? string.Empty,
            latest.ContractorTaxOrIdentityNumber ?? string.Empty,
            latest.ContractNumber ?? string.Empty,
            latest.Input.ProgramType);
        var route = data.Routes.FirstOrDefault(candidate => string.Equals(
            OehsIdentityService.BuildRouteKey(
                candidate.TenderNumber,
                candidate.RouteNumber,
                candidate.ContractorTaxOrIdentityNumber,
                candidate.ContractNumber,
                candidate.ProgramType),
            routeKey,
            StringComparison.Ordinal));
        if (route is null)
            return null;

        var payments = (data.ProgressPayments ?? Array.Empty<ProgressPaymentHistoryData>())
            .Where(x => string.Equals(
                OehsIdentityService.BuildRouteKey(
                    x.TenderNumber ?? string.Empty,
                    x.RouteNumber ?? string.Empty,
                    x.ContractorTaxOrIdentityNumber ?? string.Empty,
                    x.ContractNumber ?? string.Empty,
                    x.Input.ProgramType),
                routeKey,
                StringComparison.Ordinal))
            .OrderBy(x => x.PeriodDate ?? DateOnly.MinValue)
            .ThenBy(x => x.CreatedAt)
            .ToList();
        if (!payments.Any(x => x.Id == latest.Id))
            payments.Add(latest);
        payments = ProgressPaymentReportService.OrderByPaymentPeriod(payments).ToList();

        var reportTotals = ProgressPaymentReportService.Calculate(latest, payments);
        var reportNetPayable = ProgressPaymentReportService.CalculateReportNetPayable(latest, reportTotals);
        var previousDeduction = ProgressPaymentIcmalService.FindPreviousDeduction(payments, latest);
        var cumulativeAdvanceRecovery = latest.Calculation.Deductions.AdvanceRecovery + payments
            .Where(payment => payment.Id != latest.Id)
            .Where(payment => payment.PeriodDate.HasValue && payment.PeriodDate < latest.PeriodDate)
            .DistinctBy(payment => payment.Id)
            .Sum(payment => payment.Calculation.Deductions.AdvanceRecovery);

        var contract = ContractSelectionPolicy.FindContract(data.Contracts ?? Array.Empty<ContractDraftData>(),
            latest.TenderNumber ?? route.TenderNumber,
            latest.ContractNumber ?? route.ContractNumber,
            latest.Input.ProgramType);

        var contractStartDate = latest.ContractStartDate ?? contract?.StartDate;
        var contractEndDate = latest.ContractEndDate ?? contract?.EndDate;
        var tenderDate = latest.TenderDate ?? contract?.TenderDate;
        var contractDate = latest.ContractDate ?? contract?.ContractDate;
        var archivedContractNumber = latest.ContractNumber?.Trim();
        var officialContractNumber = latest.OfficialContractNumber ??
            (!string.IsNullOrEmpty(archivedContractNumber) &&
             !archivedContractNumber.StartsWith("INTERNAL-", StringComparison.OrdinalIgnoreCase)
                ? archivedContractNumber
                : contract?.DocumentContractNumber);

        // Do not label a calendar-day subtraction as contract workdays.
        // If the authoritative workday count is absent, official forms show "-".
        var duration = contract?.ContractWorkDays ?? 0;
        var contractorName = string.IsNullOrWhiteSpace(latest.ContractorName)
            ? (string.IsNullOrWhiteSpace(contract?.ContractorName) ? "-" : contract.ContractorName.Trim())
            : latest.ContractorName.Trim();

        return new OehsOfficialDocumentContext(
            WorkName: OfficialTemplateProfile.DeriveWorkName(
                string.IsNullOrWhiteSpace(latest.RouteName) ? route.Name : latest.RouteName,
                string.IsNullOrWhiteSpace(latest.WorkName) ? contract?.WorkName : latest.WorkName),
            TenderNumber: latest.TenderNumber ?? route.TenderNumber,
            RouteNumber: latest.RouteNumber ?? route.RouteNumber,
            ContractorName: contractorName,
            ContractNumber: latest.ContractNumber ?? contract?.ContractNumber ?? string.Empty,
            ContractAmount: latest.Input.ContractAmount,
            TenderDate: tenderDate,
            ContractDate: contractDate,
            ContractStartDate: contractStartDate,
            ContractEndDate: contractEndDate,
            ContractWorkDays: duration,
            Extension: latest.Extension,
            Increases: latest.Input.Increase is { } increase ? new[] { increase } : null,
            RouteChanges: latest.RouteChanges,
            PeriodDate: latest.PeriodDate,
            ProgressPaymentNumber: latest.ProgressPaymentNumber,
            Calculation: latest.Calculation,
            Payments: payments,
            ReportTotals: reportTotals,
            ReportNetPayable: reportNetPayable,
            PreviousDeduction: previousDeduction,
            GeneratedDate: generatedDate,
            PreparerName: signatories.PreparerName,
            PreparerRole: signatories.PreparerRole,
            ControllerName: signatories.ControllerName,
            ControllerRole: signatories.ControllerRole,
            ApproverName: signatories.ApproverName,
            ApproverRole: signatories.ApproverRole,
            ProgramType: latest.Input.ProgramType,
            RouteName: string.IsNullOrWhiteSpace(latest.RouteName) ? route.Name : latest.RouteName.Trim(),
            CumulativeAdvanceRecovery: cumulativeAdvanceRecovery,
            OfficialContractNumber: officialContractNumber);
    }
}
