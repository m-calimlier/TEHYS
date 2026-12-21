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
namespace OzelEgitimHakedis.Wpf.Modules;
internal sealed class DataController
{
    private readonly IDataView _view;
    private readonly IDataState _state;
    private readonly WorkspaceNotifications _notifications;
    internal DataCapabilities Capabilities {private get;set;}=null!;
    internal DataController(IDataView view,IDataState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
    private Window View=>_view.Owner;
    private bool IsInitialized=>View.IsInitialized;
    private bool IsEnabled {get=>View.IsEnabled;set=>View.IsEnabled=value;}
    private System.Windows.Threading.Dispatcher Dispatcher=>View.Dispatcher;
    private ResourceDictionary Resources=>View.Resources;
    private object FindResource(object key)=>View.FindResource(key);
    private void Close()=>View.Close();
    private void NavigateTo(string page)=>Capabilities.Navigate(page);
    private void UpdateShellText(string module)=>Capabilities.ShellText(module);
    private void RefreshViews(params ScreenRegion[] views)=>_notifications.Refresh(views);
    private System.Windows.Shapes.Ellipse HeaderSaveStatusDot => _view.HeaderSaveStatusDot;
    private System.Windows.Controls.TextBlock HeaderSaveStatusTextBlock => _view.HeaderSaveStatusTextBlock;
    private ApplicationSession<RouteDraft, ContractorDraft> Session {get=>_state.Session;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private List<ProgressPaymentCalculationConstantsChange> _calculationConstantsHistory {get=>_state._calculationConstantsHistory;set=>_state._calculationConstantsHistory=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private bool _dataLoadFailed {get=>_state._dataLoadFailed;set=>_state._dataLoadFailed=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private List<HybridPaymentDraftData> _savedHybridPaymentDrafts {get=>_state._savedHybridPaymentDrafts;set=>_state._savedHybridPaymentDrafts=value;}
    private void ClearContractFormOnly() => Capabilities.ClearContractFormOnly();
    private ContractDraftData? GetSelectedContract() => Capabilities.GetSelectedContract();
    private bool HasLegacyContractVatExemption(string taxOrIdentityNumber, TransportationProgramType programType) => Capabilities.HasLegacyContractVatExemption(taxOrIdentityNumber, programType);
    private List<HybridPaymentDraftData> SavedHybridPaymentDrafts => Capabilities.SavedHybridPaymentDrafts();

    internal ContractorDraft? FindContractor(
        string taxOrIdentityNumber,
        TransportationProgramType? programType = null)
    {
        return ContractSelectionPolicy.FindContractor(_contractors,taxOrIdentityNumber,programType,
            x=>x.TaxOrIdentityNumber,x=>x.ProgramType);
    }



    internal ContractorDraft? FindContractorByKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return null;

        var separator = key.IndexOf('|', StringComparison.Ordinal);
        if (separator < 0 || !Enum.TryParse<TransportationProgramType>(key[..separator], out var programType))
            return FindContractor(key);

        return FindContractor(key[(separator + 1)..], programType);
    }



    internal ContractDraftData? FindContract(
        string? tenderNumber,
        string? contractNumber,
        TransportationProgramType? programType = null)
    {
        return ContractSelectionPolicy.FindContract(_contracts,tenderNumber,contractNumber,programType);
    }



    internal bool IsHistoryForContract(ProgressPaymentHistoryData item, ContractDraftData contract)
    {
        if (!string.Equals(item.TenderNumber?.Trim(), contract.TenderNumber.Trim(), StringComparison.OrdinalIgnoreCase))
            return false;
        if (item.Input.ProgramType != contract.ProgramType)
            return false;
        if (!string.IsNullOrWhiteSpace(item.ContractNumber))
            return string.Equals(item.ContractNumber.Trim(), contract.ContractNumber.Trim(), StringComparison.OrdinalIgnoreCase);

        return _contracts.Count(x =>
            x.ProgramType == contract.ProgramType &&
            string.Equals(x.TenderNumber.Trim(), contract.TenderNumber.Trim(), StringComparison.OrdinalIgnoreCase)) == 1;
    }



    internal bool IsRouteForContract(RouteDraft route, ContractDraftData contract)
    {
        return ContractSelectionPolicy.IsRouteForContract(_contracts,ToRouteData(route),contract);
    }



    internal void ReconcileSavedHybridSources()
    {
        for (var i = 0; i < SavedHybridPaymentDrafts.Count; i++)
        {
            var saved = SavedHybridPaymentDrafts[i];
            var route = _routes.FirstOrDefault(route => HybridRouteKey(route) == saved.RouteKey);
            if (route is null) continue;
            var source = ToCoreRoute(route);
            var old = saved.SourceRoute;
            var input = saved.Input with
            {
                DailyPrice = (!saved.Input.HasPeriodChanges && saved.Input.TransportPeriods is null) && old is not null && old.DailyPrice != source.DailyPrice ? source.DailyPrice : saved.Input.DailyPrice,
                GuideDailyPrice = (!saved.Input.HasPeriodChanges && saved.Input.GuidePeriods is null) && old is not null && old.GuideDailyPrice != source.GuideDailyPrice ? source.GuideDailyPrice : saved.Input.GuideDailyPrice
            };
            SavedHybridPaymentDrafts[i] = saved with { Input = input, SourceRoute = source };
        }
    }


    internal OehsApplicationData SnapshotData() => new(GetSelectedContract(),
        _routes.Select(ToCoreRoute).ToArray(),_contractors.Select(c=>new Contractor(c.Name,c.TaxOrIdentityNumber,
            c.Address,c.Phone,c.Email,c.BankAccountNumber,c.ContactPerson,c.ProgramType,c.VatExempt)).ToArray(),
        _progressHistory.ToArray(),_contracts.ToArray(),_calculationConstants,_calculationConstantsHistory.ToArray(),SavedHybridPaymentDrafts.ToArray());


    internal IReadOnlyList<PaymentIssue> PaymentIssues(ProgressPaymentHistoryData payment)
    {
        var c=FindContract(payment.TenderNumber??"",payment.ContractNumber??"",payment.Input.ProgramType);
        var r=_routes.FirstOrDefault(r=>PaymentOperationsService.RouteKey(ToCoreRoute(r))==PaymentOperationsService.RouteKey(payment));
        var f=_contractors.FirstOrDefault(f=>f.ProgramType==payment.Input.ProgramType &&
            OehsIdentityService.NormalizeIdentity(f.TaxOrIdentityNumber)==OehsIdentityService.NormalizeIdentity(payment.ContractorTaxOrIdentityNumber??""));
        return PaymentOperationsService.Validate(payment,c,r is null?null:ToCoreRoute(r),f is null?null:new Contractor(f.Name,f.TaxOrIdentityNumber,ProgramType:f.ProgramType));
    }


    internal void LoadPersistedData()
    {
        try
        {
            var data = Session.Load();

            _contracts.Clear();
            var persistedContracts = data.Contracts ?? Array.Empty<ContractDraftData>();
            if (persistedContracts.Count > 0)
            {
                foreach (var contract in persistedContracts) _contracts.Add(contract);
            }
            else if (data.Contract is not null)
            {
                _contracts.Add(data.Contract);
            }

            _contractors.Clear();
            foreach (var contractor in data.Contractors ?? Array.Empty<Contractor>())
            {
                // The program-scoped store performs legacy migration once, then
                // returns each contractor in exactly one program partition.
                _contractors.Add(new ContractorDraft(
                    contractor.Name,
                    OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber),
                    contractor.Address, contractor.Phone, contractor.Email,
                    contractor.BankAccountNumber, contractor.ContactPerson, contractor.ProgramType,
                    contractor.VatExempt ?? HasLegacyContractVatExemption(contractor.TaxOrIdentityNumber, contractor.ProgramType)));
            }

            _routes.Clear();
            foreach (var route in data.Routes ?? Array.Empty<RouteData>())
            {
                var tender = string.IsNullOrWhiteSpace(route.TenderNumber)
                    ? _contracts.FirstOrDefault()?.TenderNumber ?? string.Empty
                    : route.TenderNumber;
                var tenderContracts = _contracts.Where(x =>
                    x.ProgramType == route.ProgramType &&
                    string.Equals(x.TenderNumber, tender, StringComparison.OrdinalIgnoreCase)).ToArray();

                var contractorTax = OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber);
                var routeContract = !string.IsNullOrWhiteSpace(route.ContractNumber)
                    ? FindContract(tender, route.ContractNumber, route.ProgramType)
                    : tenderContracts.Where(x => x.ProgramType == route.ProgramType).ToArray() is var programContracts && programContracts.Length == 1
                        ? programContracts[0]
                        : null;

                if (routeContract is null && string.IsNullOrWhiteSpace(route.ContractNumber) && !string.IsNullOrWhiteSpace(contractorTax))
                {
                    var contractorMatches = tenderContracts.Where(x =>
                        string.Equals(
                            OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                            contractorTax,
                            StringComparison.Ordinal)).ToArray();
                    if (contractorMatches.Length == 1)
                        routeContract = contractorMatches[0];
                }

                if (string.IsNullOrWhiteSpace(contractorTax))
                    contractorTax = OehsIdentityService.NormalizeIdentity(routeContract?.ContractorTaxOrIdentityNumber ?? string.Empty);

                var contractorName = FindContractor(contractorTax, routeContract?.ProgramType ?? route.ProgramType)?.Name ?? routeContract?.ContractorName ?? string.Empty;
                var contractNumber = !string.IsNullOrWhiteSpace(route.ContractNumber)
                    ? route.ContractNumber
                    : routeContract?.ContractNumber ?? string.Empty;

                _routes.Add(new RouteDraft(
                    route.RouteNumber, route.Name, route.DailyPrice,
                    route.GuideDailyPrice, route.TransportWorkDays,
                    tender, contractorTax, contractorName, contractNumber,
                    routeContract?.ProgramType ?? route.ProgramType,
                    route.ContractAmount ?? routeContract?.ContractAmount,
                    route.ContractDate ?? routeContract?.ContractDate)
                    { Increase = route.Increase, ServiceChanges = route.ServiceChanges });
            }

            _progressHistory.Clear();
            foreach (var history in data.ProgressPayments ?? Array.Empty<ProgressPaymentHistoryData>())
            {
                var contract = FindContract(history.TenderNumber, history.ContractNumber, history.Input.ProgramType);
                if (contract is null && string.IsNullOrWhiteSpace(history.ContractNumber))
                {
                    var tenderContracts = _contracts.Where(x =>
                        string.Equals(x.TenderNumber, history.TenderNumber, StringComparison.OrdinalIgnoreCase)).ToArray();
                    if (tenderContracts.Length == 1)
                        contract = tenderContracts[0];
                    else if (!string.IsNullOrWhiteSpace(history.ContractorTaxOrIdentityNumber))
                    {
                        var identity = OehsIdentityService.NormalizeIdentity(history.ContractorTaxOrIdentityNumber);
                        var contractorMatches = tenderContracts.Where(x =>
                            string.Equals(OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber), identity, StringComparison.Ordinal))
                            .ToArray();
                        if (contractorMatches.Length == 1)
                            contract = contractorMatches[0];
                    }
                }

                var contractorTax = OehsIdentityService.NormalizeIdentity(
                    history.ContractorTaxOrIdentityNumber ?? contract?.ContractorTaxOrIdentityNumber ?? string.Empty);
                var contractor = FindContractor(contractorTax, history.Input.ProgramType);
                var contractNumber = !string.IsNullOrWhiteSpace(history.ContractNumber)
                    ? history.ContractNumber
                    : contract?.ContractNumber ?? string.Empty;

                _progressHistory.Add(history with
                {
                    ContractNumber = contractNumber,
                    ContractorTaxOrIdentityNumber = string.IsNullOrWhiteSpace(contractorTax)
                        ? history.ContractorTaxOrIdentityNumber
                        : contractorTax,
                    ContractorName = contractor?.Name ?? history.ContractorName ?? contract?.ContractorName,
                    BankAccountNumber = contractor?.BankAccountNumber ?? history.BankAccountNumber ?? contract?.BankAccountNumber
                });
            }

            ClearContractFormOnly();
            _dataLoadFailed = false;
            SetHeaderSaveStatus("Veri yüklendi", isError: false);
            RefreshViews(ScreenRegion.ContractSelection, ScreenRegion.Routes, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary);
            }
        catch (OehsApplicationDataStoreException ex)
        {
            _dataLoadFailed = true;
            SetHeaderSaveStatus("Veri yükleme hatası", isError: true);
            _contracts.Clear();
            _contractors.Clear();
            _routes.Clear();
            _progressHistory.Clear();

            NightMessageBox.Show(
                $"{ex.Message}\n\nOEHS güvenlik nedeniyle mevcut bozuk/veri dosyasının üzerine yazmayacak.",
                "OEHS — Veri Güvenliği", MessageBoxButton.OK, MessageBoxImage.Error);
            RefreshViews(ScreenRegion.ContractSelection, ScreenRegion.Routes, ScreenRegion.ContractSummary, ScreenRegion.HomeSummary);
            }
    }



    internal void SetHeaderSaveStatus(string status, bool isError)
    {
        if (HeaderSaveStatusTextBlock is null || HeaderSaveStatusDot is null)
            return;

        var foreground = isError
            ? System.Windows.Media.Color.FromRgb(255, 190, 190)
            : System.Windows.Media.Color.FromRgb(221, 246, 231);
        var indicator = isError
            ? System.Windows.Media.Color.FromRgb(230, 65, 78)
            : System.Windows.Media.Color.FromRgb(67, 199, 122);

        HeaderSaveStatusTextBlock.Text = status;
        HeaderSaveStatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(foreground);
        HeaderSaveStatusDot.Fill = new System.Windows.Media.SolidColorBrush(indicator);
    }



    internal bool SavePersistedData(bool showErrorDialog = true)
    {
        if (_dataLoadFailed)
        {
            SetHeaderSaveStatus("Kaydetme durduruldu", isError: true);
            if (showErrorDialog) NightMessageBox.Show(
                "OEHS veri dosyası güvenli olarak yüklenemedi. Veri kaybını önlemek için kaydetme durduruldu.",
                "OEHS — Kaydetme Durduruldu", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }

        var savedDraftsBeforeSave = SavedHybridPaymentDrafts.ToArray();
        ReconcileSavedHybridSources();
        var activeContract = GetSelectedContract() ?? _contracts.FirstOrDefault();
        try
        {
            Session.Save(activeContract, ToRouteData, ToContractorData);
            SetHeaderSaveStatus("Kaydedildi", isError: false);
            return true;
        }
        catch (Exception ex) when (ex is OehsApplicationDataStoreException or IOException or UnauthorizedAccessException)
        {
            _savedHybridPaymentDrafts = savedDraftsBeforeSave.ToList();
            SetHeaderSaveStatus("Kaydetme hatası", isError: true);
            if (showErrorDialog) NightMessageBox.Show(
                $"{ex.Message}\n\nMevcut veri dosyası korunmuştur. OEHS değişikliklerinizi kaydetmedi.",
                "OEHS — Veri Kaydetme Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }



    internal void RestoreLiveDataCollections(
        IReadOnlyList<ContractDraftData> contracts,
        IReadOnlyList<ContractorDraft> contractors,
        IReadOnlyList<RouteDraft> routes,
        IReadOnlyList<ProgressPaymentHistoryData> history)
    {
        _contracts.Clear();
        foreach (var item in contracts) _contracts.Add(item);

        _contractors.Clear();
        foreach (var item in contractors) _contractors.Add(item);

        _routes.Clear();
        foreach (var item in routes) _routes.Add(item);

        _progressHistory.Clear();
        foreach (var item in history) _progressHistory.Add(item);
    }



    internal void RefreshViewsAfterPersistenceRollback()
    {
        RefreshViews(ScreenRegion.ContractSelection, ScreenRegion.Contractors, ScreenRegion.RouteSummary, ScreenRegion.Routes, ScreenRegion.ContractSummary, ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
        }



    internal static string OehsDesktopRoot => OehsOutputPathService.DesktopRoot;

}
