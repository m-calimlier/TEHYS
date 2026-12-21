using Microsoft.Win32;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using OzelEgitimHakedis.Wpf.Modules;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows;
using static OzelEgitimHakedis.Wpf.ControlInputRules;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
using static OzelEgitimHakedis.Wpf.OutputDocumentOperations;
using static OzelEgitimHakedis.Wpf.RecordFormatting;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
namespace OzelEgitimHakedis.Wpf;
internal static class WorkspaceIdentity
{

    internal static string BuildContractorKey(ContractorDraft contractor) =>
        $"{contractor.ProgramType}|{OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber)}";


    internal static bool HasGuideStaff(TransportationProgramType programType) =>
        programType == TransportationProgramType.SpecialEducation;

    internal static readonly CultureInfo PanelSearchCulture = CultureInfo.GetCultureInfo("tr-TR");

    internal static readonly StringComparer PanelNameComparer = StringComparer.Create(PanelSearchCulture, ignoreCase: true);

    internal static bool IsBeforePayment(ProgressPaymentHistoryData item, ProgressPaymentHistoryData current)
    {
        if (current.PeriodDate.HasValue && item.PeriodDate.HasValue)
            return item.PeriodDate.Value < current.PeriodDate.Value;

        return item.CreatedAt < current.CreatedAt;
    }


    internal static DateTime PeriodChangeTimestamp(DateTime value) => value == default ? DateTime.MinValue : value.ToUniversalTime();


    internal static string HybridRouteKey(RouteDraft route) => OehsIdentityService.BuildRouteKey(
        route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber,
        route.ContractNumber, route.ProgramType);

    internal static RouteData ToCoreRoute(RouteDraft r) => new(r.RouteNumber,r.Name,r.DailyPrice,
        r.GuideDailyPrice,r.TransportWorkDays,r.TenderNumber,r.ContractorTaxOrIdentityNumber,r.ContractNumber,r.ProgramType,r.ContractAmount,r.ContractDate);


    internal static bool IsOutputPaymentForRoute(ProgressPaymentHistoryData payment, RouteDraft route) =>
        payment.Input.ProgramType==route.ProgramType &&
        OehsIdentityService.BuildContractKey(payment.TenderNumber ?? "",payment.ContractNumber ?? "",payment.Input.ProgramType)==
        OehsIdentityService.BuildContractKey(route.TenderNumber,route.ContractNumber,route.ProgramType) &&
        (!string.IsNullOrWhiteSpace(route.ContractorTaxOrIdentityNumber)
            ? OehsIdentityService.NormalizeIdentity(payment.ContractorTaxOrIdentityNumber)==OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber)
            : PaymentOperationsService.RouteKey(payment)==HybridRouteKey(route));


    internal static RouteData ToRouteData(RouteDraft x) => new(
        x.RouteNumber, x.Name, x.DailyPrice, x.GuideDailyPrice, x.TransportWorkDays,
        x.TenderNumber, x.ContractorTaxOrIdentityNumber, x.ContractNumber, x.ProgramType, x.ContractAmount, x.ContractDate, x.Increase, x.ServiceChanges);


    internal static Contractor ToContractorData(ContractorDraft x) => new(
        x.Name, x.TaxOrIdentityNumber, x.Address, x.Phone, x.Email,
        x.BankAccountNumber, x.ContactPerson, x.ProgramType, x.VatExempt);

    internal static string ProgramLabel(TransportationProgramType? program) => program==TransportationProgramType.BasicOrSecondary?"Temel Eğitim/Ortaöğretim Taşıma":"Özel Eğitim Taşıma";


    internal static (string? LastMonthKey, bool ResetMonthlyDraft) ResolveMonthlyDraftPeriodTransition(
        string? previousMonthKey, string? selectedMonthKey)
    {
        if (selectedMonthKey is null)
            return (previousMonthKey, false);

        var changed = previousMonthKey is not null &&
            !string.Equals(previousMonthKey, selectedMonthKey, StringComparison.Ordinal);
        return (selectedMonthKey, changed);
    }


    internal static bool ProgressPeriodDiffers(ComboBox comboBox, DateOnly? expected)
    {
        if (!expected.HasValue)
            return comboBox.SelectedItem is not null;

        if (comboBox.SelectedItem is not ProgressPaymentMonthOption actual)
            return true;

        // Historical records can carry any day in a month. The UI is month-based,
        // so compare the calendar month rather than the clipped period end date.
        return actual.StartDate.Year != expected.Value.Year
               || actual.StartDate.Month != expected.Value.Month;
    }

}
