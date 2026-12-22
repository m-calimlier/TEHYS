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
internal sealed class ContractsController
{
    private readonly IContractsView _view;
    private readonly IContractsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal ContractsCapabilities Capabilities {private get;set;}=null!;
    internal ContractsController(IContractsView view,IContractsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock CalculationSheetNameTextBlock => _view.CalculationSheetNameTextBlock;
    private System.Windows.Controls.Button CancelContractEditButton => _view.CancelContractEditButton;
    private System.Windows.Controls.Button ClearContractButton => _view.ClearContractButton;
    private System.Windows.Controls.TextBlock ContractAmountSummaryTextBlock => _view.ContractAmountSummaryTextBlock;
    private System.Windows.Controls.TextBox ContractAmountTextBox => _view.ContractAmountTextBox;
    private System.Windows.Controls.DatePicker ContractDatePicker => _view.ContractDatePicker;
    private System.Windows.Controls.TextBlock ContractEditorSubtitleTextBlock => _view.ContractEditorSubtitleTextBlock;
    private System.Windows.Controls.TextBlock ContractEditorTitleTextBlock => _view.ContractEditorTitleTextBlock;
    private System.Windows.Controls.TextBlock ContractEndSummaryTextBlock => _view.ContractEndSummaryTextBlock;
    private System.Windows.Controls.TextBox ContractNumberTextBox => _view.ContractNumberTextBox;
    private System.Windows.Controls.TextBox OfficialContractNumberTextBox => _view.OfficialContractNumberTextBox;
    private System.Windows.Controls.TextBlock ContractStartSummaryTextBlock => _view.ContractStartSummaryTextBlock;
    private System.Windows.Controls.TextBlock ContractStatusSummaryTextBlock => _view.ContractStatusSummaryTextBlock;
    private System.Windows.Controls.TextBlock ContractStatusTextBlock => _view.ContractStatusTextBlock;
    private System.Windows.Controls.TextBlock ContractSummaryAmountTextBlock => _view.ContractSummaryAmountTextBlock;
    private System.Windows.Controls.TextBlock ContractSummaryContractTextBlock => _view.ContractSummaryContractTextBlock;
    private System.Windows.Controls.TextBlock ContractSummaryTenderTextBlock => _view.ContractSummaryTenderTextBlock;
    private System.Windows.Controls.TextBlock ContractSummaryVatTextBlock => _view.ContractSummaryVatTextBlock;
    private System.Windows.Controls.TextBlock ContractSummaryWorkDaysTextBlock => _view.ContractSummaryWorkDaysTextBlock;
    private System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox => _view.ContractTransportDailyPriceTextBox;
    private System.Windows.Controls.Border ContractValidationBanner => _view.ContractValidationBanner;
    private System.Windows.Controls.TextBlock ContractValidationMessageTextBlock => _view.ContractValidationMessageTextBlock;
    private System.Windows.Controls.TextBox ContractWorkDaysTextBox => _view.ContractWorkDaysTextBox;
    private System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => _view.ContractorVatExemptCheckBox;
    private System.Windows.Controls.ItemsControl ContractsListBox => _view.ContractsListBox;
    private System.Windows.Controls.DatePicker EndDatePicker => _view.EndDatePicker;
    private System.Windows.Controls.TextBlock GuidePriceDifferenceLabel => _view.GuidePriceDifferenceLabel;
    private System.Windows.Controls.TextBlock GuidePriceDifferenceResultLabel => _view.GuidePriceDifferenceResultLabel;
    private System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock => _view.GuidePriceDifferenceResultTextBlock;
    private System.Windows.Controls.ComboBox HomeTenderListBox => _view.HomeTenderListBox;
    private System.Windows.Controls.DataGrid MultiRoutePaymentGrid => _view.MultiRoutePaymentGrid;
    private System.Windows.Controls.TextBlock NetControlLabel => _view.NetControlLabel;
    private System.Windows.Controls.TextBlock NetPayableLabel => _view.NetPayableLabel;
    private System.Windows.Controls.TextBlock PriceDifferenceLabel => _view.PriceDifferenceLabel;
    private System.Windows.Controls.TextBlock ProgressNetSummaryLabel => _view.ProgressNetSummaryLabel;
    private System.Windows.Controls.TextBlock ProgressRouteNameLabel => _view.ProgressRouteNameLabel;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.ComboBox ReportRouteComboBox => _view.ReportRouteComboBox;
    private System.Windows.Controls.ComboBox RouteContractorListBox => _view.RouteContractorListBox;
    private System.Windows.Controls.TextBlock RouteNameLabel => _view.RouteNameLabel;
    private System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock => _view.RouteSelectedContractorTextBlock;
    private System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock => _view.RouteSelectedTenderTextBlock;
    private System.Windows.Controls.ComboBox RouteTenderListBox => _view.RouteTenderListBox;
    private System.Windows.Controls.Button SaveContractButton => _view.SaveContractButton;
    private System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock => _view.ServiceReportSheetNameTextBlock;
    private System.Windows.Controls.DatePicker StartDatePicker => _view.StartDatePicker;
    private System.Windows.Controls.DatePicker TenderDatePicker => _view.TenderDatePicker;
    private System.Windows.Controls.TextBlock TenderListCountTextBlock => _view.TenderListCountTextBlock;
    private System.Windows.Controls.Border TenderListEmptyBorder => _view.TenderListEmptyBorder;
    private System.Windows.Controls.TextBlock TenderListEmptyTextBlock => _view.TenderListEmptyTextBlock;
    private System.Windows.Controls.TextBox TenderNumberTextBox => _view.TenderNumberTextBox;
    private System.Windows.Controls.TextBox TenderSearchTextBox => _view.TenderSearchTextBox;
    private System.Windows.Controls.TextBlock TransportPriceDifferenceResultLabel => _view.TransportPriceDifferenceResultLabel;
    private System.Windows.Controls.ComboBox TransportProgramTypeComboBox => _view.TransportProgramTypeComboBox;
    private bool IsArchiveEditing {get=>_state.IsArchiveEditing;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private string? _editingContractNumber {get=>_state._editingContractNumber;set=>_state._editingContractNumber=value;}
    private TransportationProgramType? _editingContractProgramType {get=>_state._editingContractProgramType;set=>_state._editingContractProgramType=value;}
    private string? _editingContractTender {get=>_state._editingContractTender;set=>_state._editingContractTender=value;}
    private HistoryCorrectionSection _historyCorrectionSection {get=>_state._historyCorrectionSection;set=>_state._historyCorrectionSection=value;}
    private Guid? _historyCorrectionTargetId {get=>_state._historyCorrectionTargetId;set=>_state._historyCorrectionTargetId=value;}
    private Guid? _lastCalculatedHistoryId {get=>_state._lastCalculatedHistoryId;set=>_state._lastCalculatedHistoryId=value;}
    private RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache {get=>_state._multiRouteDraftCache;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private bool _suppressArchiveDirtyTracking {get=>_state._suppressArchiveDirtyTracking;set=>_state._suppressArchiveDirtyTracking=value;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);
    private bool ConfirmLiveHistoryCorrection(string sectionName, ProgressPaymentHistoryData? proposedPayment = null) => Capabilities.ConfirmLiveHistoryCorrection(sectionName, proposedPayment);
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private bool IsHistoryForContract(ProgressPaymentHistoryData item, ContractDraftData contract) => Capabilities.IsHistoryForContract(item, contract);
    private bool IsOperationPayment(ProgressPaymentHistoryData p, Guid id) => Capabilities.IsOperationPayment(p, id);
    private bool IsRouteForContract(RouteDraft route, ContractDraftData contract) => Capabilities.IsRouteForContract(route, contract);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void RefreshHomeOperations() => Capabilities.RefreshHomeOperations();
    private void RefreshViewsAfterHistoryCorrection() => Capabilities.RefreshViewsAfterHistoryCorrection();
    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();
    private void RekeyHybridDrafts(RouteDraft oldRoute, RouteDraft updatedRoute) => Capabilities.RekeyHybridDrafts(oldRoute, updatedRoute);
    private void RestoreHybridDraftIdentitySnapshot(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes) => Capabilities.RestoreHybridDraftIdentitySnapshot(saved, cache, routes);
    private void RestoreLiveDataCollections(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history) => Capabilities.RestoreLiveDataCollections(contracts, contractors, routes, history);
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetLiveHistoryCorrectionContext(Guid targetId, HistoryCorrectionSection section) => Capabilities.SetLiveHistoryCorrectionContext(targetId, section);
    private void UpdateContractSelectors() => Capabilities.UpdateContractSelectors();
    private void UpdateHomeTenderSummary(ContractDraftData? contract) => Capabilities.UpdateHomeTenderSummary(contract);
    private void UpdateProgressContractorAndRoutes(ContractDraftData? contract, bool preserveSelection = true) => Capabilities.UpdateProgressContractorAndRoutes(contract, preserveSelection);
    private void UpdateRouteContractorSelector(ContractDraftData? contract) => Capabilities.UpdateRouteContractorSelector(contract);
    private void UpdateRouteListView() => Capabilities.UpdateRouteListView();
    private void UpdateRouteSummary() => Capabilities.UpdateRouteSummary();
    private List<HybridPaymentDraftData> SavedHybridPaymentDrafts => Capabilities.SavedHybridPaymentDrafts();


    internal void SaveArchivedContractCorrection()
    {
        var archive = _editingArchiveSnapshot!;
        ClearContractValidationVisuals();

        var errors = new List<Control>();
        if (string.IsNullOrWhiteSpace(TenderNumberTextBox.Text)) errors.Add(TenderNumberTextBox);
        if (!TryReadLegacyContractAmount(ContractAmountTextBox.Text, out var contractAmount)) errors.Add(ContractAmountTextBox);
        if (!int.TryParse(ContractWorkDaysTextBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var contractWorkDays) || contractWorkDays < 0) errors.Add(ContractWorkDaysTextBox);
        if (!TryReadLegacyContractAmount(ContractTransportDailyPriceTextBox.Text, out var transportDailyPrice)) errors.Add(ContractTransportDailyPriceTextBox);
        if (!HasValidTenderDateText(StartDatePicker)) errors.Add(StartDatePicker);
        if (!HasValidTenderDateText(EndDatePicker)) errors.Add(EndDatePicker);
        if (!HasValidTenderDateText(TenderDatePicker)) errors.Add(TenderDatePicker);

        DateOnly? startDate = StartDatePicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(StartDatePicker.SelectedDate.Value)
            : null;
        DateOnly? endDate = EndDatePicker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(EndDatePicker.SelectedDate.Value)
            : null;

        if (!startDate.HasValue) errors.Add(StartDatePicker);
        if (!endDate.HasValue) errors.Add(EndDatePicker);

        if (endDate < startDate)
        {
            errors.Add(StartDatePicker);
            errors.Add(EndDatePicker);
        }

        var archivePaymentPeriods = archive.PreviousPayments
            .Where(x => x.PeriodDate.HasValue)
            .Select(x => x.PeriodDate!.Value)
            .ToList();

        if (archive.ProgressPayment.PeriodDate is DateOnly currentPaymentPeriod)
            archivePaymentPeriods.Add(currentPaymentPeriod);

        if (startDate.HasValue && endDate.HasValue && archivePaymentPeriods.Any(paymentPeriod =>
                paymentPeriod < startDate || paymentPeriod > endDate))
        {
            errors.Add(StartDatePicker);
            errors.Add(EndDatePicker);
        }

        if (errors.Count > 0)
        {
            foreach (var control in errors) MarkInvalid(control);
            ContractStatusTextBlock.Text = "Arşiv düzeltmesi kaydedilmedi. Kırmızı alanları kontrol edin.";
            return;
        }

        var updatedContract = archive.Contract with
        {
            TenderNumber = TenderNumberTextBox.Text.Trim(),
            ContractNumber = archive.Contract.ContractNumber,
            OfficialContractNumber = ReadOfficialContractNumber(archive.Contract),
            // WorkName is a derived display; retain the archived legacy fallback.
            ContractAmount = contractAmount,
            StartDate = startDate!.Value,
            EndDate = endDate!.Value,
            VatExempt = archive.Contract.VatExempt,
            TenderDate = TenderDatePicker.SelectedDate.HasValue ? DateOnly.FromDateTime(TenderDatePicker.SelectedDate.Value) : archive.Contract.TenderDate,
            ContractDate = ContractDatePicker.SelectedDate.HasValue ? DateOnly.FromDateTime(ContractDatePicker.SelectedDate.Value) : archive.Contract.ContractDate,
            ContractWorkDays = contractWorkDays,
            TransportDailyPrice = transportDailyPrice,
            // An archive correction edits the archived contract; it must not change
            // the education program based on a possibly blank/global UI selector.
            ProgramType = archive.Contract.ProgramType
        };

        if (updatedContract with { OfficialContractNumber = archive.Contract.OfficialContractNumber } == archive.Contract)
        {
            SaveArchiveCorrectionSnapshot(archive with
            {
                Contract = updatedContract,
                ProgressPayment = archive.ProgressPayment with
                {
                    OfficialContractNumber = updatedContract.DocumentContractNumber ?? string.Empty
                }
            }, "İhale bilgileri");
            return;
        }

        var hasGuide = HasGuideStaff(updatedContract.ProgramType);
        var input = archive.ProgressPayment.Input with
        {
            IsVatExempt = archive.ProgressPayment.Input.IsVatExempt,
            GuideWorkDays = hasGuide ? archive.ProgressPayment.Input.GuideWorkDays : 0,
            GuideDailyPrice = hasGuide ? archive.ProgressPayment.Input.GuideDailyPrice : 0m,
            GuideDiscountAmount = hasGuide ? archive.ProgressPayment.Input.GuideDiscountAmount : 0m,
            GuidePriceDifference = hasGuide ? archive.ProgressPayment.Input.GuidePriceDifference : 0m,
            MinimumWageSupport = archive.ProgressPayment.Input.MinimumWageSupport,
            ProgramType = updatedContract.ProgramType
        };

        var payment = archive.ProgressPayment with
        {
            Input = input,
            Calculation = PaymentScreenModel.Calculate(input, _calculationConstants),
            WorkName = updatedContract.WorkName,
            TenderNumber = updatedContract.TenderNumber,
            ContractNumber = updatedContract.ContractNumber,
            OfficialContractNumber = updatedContract.DocumentContractNumber ?? string.Empty,
            TenderDate = updatedContract.TenderDate,
            ContractStartDate = updatedContract.StartDate,
            ContractEndDate = updatedContract.EndDate
        };

        var route = archive.Route with
        {
            TenderNumber = updatedContract.TenderNumber,
            ContractNumber = updatedContract.ContractNumber,
            GuideDailyPrice = hasGuide ? archive.Route.GuideDailyPrice : 0m,
            ProgramType = updatedContract.ProgramType
        };

        var updatedPreviousPayments = archive.PreviousPayments
            .Select(previous =>
            {
                var previousHasGuide = HasGuideStaff(updatedContract.ProgramType);
                var previousInput = previous.Input with
                {
                    IsVatExempt = archive.ProgressPayment.Input.IsVatExempt,
                    GuideWorkDays = previousHasGuide ? previous.Input.GuideWorkDays : 0,
                    GuideDailyPrice = previousHasGuide ? previous.Input.GuideDailyPrice : 0m,
                    GuideDiscountAmount = previousHasGuide ? previous.Input.GuideDiscountAmount : 0m,
                    GuidePriceDifference = previousHasGuide ? previous.Input.GuidePriceDifference : 0m,
                    MinimumWageSupport = previous.Input.MinimumWageSupport,
                    ProgramType = updatedContract.ProgramType
                };

                return previous with
                {
                    Input = previousInput,
                    Calculation = PaymentScreenModel.Calculate(previousInput, _calculationConstants),
                    WorkName = updatedContract.WorkName,
                    TenderNumber = updatedContract.TenderNumber,
                    ContractNumber = updatedContract.ContractNumber,
                    TenderDate = updatedContract.TenderDate,
                    ContractStartDate = updatedContract.StartDate,
                    ContractEndDate = updatedContract.EndDate
                };
            })
            .ToArray();

        SaveArchiveCorrectionSnapshot(
            archive with
            {
                Contract = updatedContract,
                Route = route,
                ProgressPayment = payment,
                PreviousPayments = updatedPreviousPayments,
                PdfFileName = BuildArchivePdfFileName(payment)
            },
            "İhale bilgileri");
    }



    internal void ApplyContractToForm(ContractDraftData contract)
    {
        ResetTenderDateValidation();
        _suppressSelectionEvents = true;
        try
        {
            TenderNumberTextBox.Text = contract.TenderNumber;
            ContractNumberTextBox.Text = contract.ContractNumber;
            OfficialContractNumberTextBox.Text = contract.DocumentContractNumber ?? string.Empty;
            ContractAmountTextBox.Text = FormatCalculationInput(contract.ContractAmount);
            ContractWorkDaysTextBox.Text = contract.ContractWorkDays.ToString(CultureInfo.CurrentCulture);
            FillExtension(contract.Extension);
            ContractTransportDailyPriceTextBox.Text = FormatCalculationInput(contract.TransportDailyPrice);
            StartDatePicker.SelectedDate = contract.StartDate.ToDateTime(TimeOnly.MinValue);
            EndDatePicker.SelectedDate = contract.EndDate.ToDateTime(TimeOnly.MinValue);
            TenderDatePicker.SelectedDate = contract.TenderDate?.ToDateTime(TimeOnly.MinValue);
            ContractDatePicker.SelectedDate = contract.ContractDate?.ToDateTime(TimeOnly.MinValue);
            TransportProgramTypeComboBox.SelectedItem = TransportProgramTypeComboBox.Items
                .OfType<ComboBoxItem>()
                .FirstOrDefault(item => string.Equals(
                    item.Tag?.ToString(),
                    contract.ProgramType.ToString(),
                    StringComparison.OrdinalIgnoreCase));

        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateContractSummaryView();
    }



    internal void ClearContractFormOnly()
    {
        ResetTenderDateValidation();
        TenderNumberTextBox.Clear();
        ContractNumberTextBox.Clear();
        OfficialContractNumberTextBox.Clear();
        ContractWorkDaysTextBox.Clear();
        FillExtension(null);
        ContractTransportDailyPriceTextBox.Clear();
        ContractAmountTextBox.Clear();
        StartDatePicker.SelectedDate = null;
        EndDatePicker.SelectedDate = null;
        TenderDatePicker.SelectedDate = null;
        ContractDatePicker.SelectedDate = null;
    }



    internal bool TryGetSelectedTransportationProgramType(out TransportationProgramType programType)
    {
        var tag = (TransportProgramTypeComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        return Enum.TryParse<TransportationProgramType>(tag, ignoreCase: true, out programType);
    }



    internal TransportationProgramType GetSelectedTransportationProgramType()
    {
        // Existing selector/summary code needs a stable value during initial view
        // setup. Save handlers use TryGetSelectedTransportationProgramType and
        // explicitly reject missing selection before creating official records.
        return TryGetSelectedTransportationProgramType(out var programType)
            ? programType
            : TransportationProgramType.SpecialEducation;
    }



    internal string GetContractWorkName(ContractDraftData contract)
    {
        if (_editingArchiveSnapshot is { } archive && ReferenceEquals(contract, archive.Contract))
            return OfficialTemplateProfile.DeriveWorkName(archive.Route.Name, contract.WorkName);

        return ContractScreenModel.WorkName(contract,
            _routes.Where(route => IsRouteForContract(route, contract)).Select(route => route.Name));
    }



    internal void RefreshContractWorkNameDisplays()
    {
        // Keep selectors bound to the original contracts; only presentation changes.
        _contractWorkNameConverter.UpdateTitles(_contracts.Distinct()
            .ToDictionary(contract => contract, GetContractWorkName));
        UpdateHomeTenderSummary(HomeTenderListBox.SelectedItem as ContractDraftData);
    }



    internal void UpdateOfficialTemplateLabels(TransportationProgramType programType)
    {
        var profile = OfficialTemplateProfile.For(programType);
        CalculationSheetNameTextBlock.Text = profile.CalculationSheetName;
        ServiceReportSheetNameTextBlock.Text = OfficialTemplateProfile.For(
            (ReportRouteComboBox.SelectedItem as RouteDraft)?.ProgramType ?? programType).ServiceReportSheetName;
        RouteNameLabel.Text = profile.RouteNameLabel;
        ProgressRouteNameLabel.Text = profile.RouteNameLabel;
        PriceDifferenceLabel.Text = profile.TransportPriceDifferenceLabel;
        TransportPriceDifferenceResultLabel.Text = profile.TransportPriceDifferenceLabel;
        GuidePriceDifferenceLabel.Text = profile.GuidePriceDifferenceLabel ?? string.Empty;
        GuidePriceDifferenceResultLabel.Text = profile.GuidePriceDifferenceLabel ?? string.Empty;
        var guideVisibility = profile.GuidePriceDifferenceLabel is null ? Visibility.Collapsed : Visibility.Visible;
        GuidePriceDifferenceResultLabel.Visibility = guideVisibility;
        GuidePriceDifferenceResultTextBlock.Visibility = guideVisibility;
        NetPayableLabel.Text = profile.NetPayableLabel;
        NetControlLabel.Text = profile.NetPayableLabel;
        ProgressNetSummaryLabel.Text = profile.NetPayableLabel;

        foreach (var column in MultiRoutePaymentGrid.Columns.OfType<DataGridBoundColumn>())
        {
            var path = (column.Binding as System.Windows.Data.Binding)?.Path.Path;
            if (path == nameof(MultiRoutePaymentDraftRow.PriceDifference))
                column.Header = profile.TransportPriceDifferenceLabel;
            if (path == nameof(MultiRoutePaymentDraftRow.GuidePriceDifference))
            {
                column.Header = profile.GuidePriceDifferenceLabel ?? string.Empty;
                column.Visibility = guideVisibility;
            }
        }
    }


    internal void EditContractButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        if (sender is not Button { Tag: ContractDraftData contract })
            return;

        _editingContractTender = contract.TenderNumber;
        _editingContractNumber = contract.ContractNumber;
        _editingContractProgramType = contract.ProgramType;
        ApplyContractToForm(contract);
        UpdateContractSelectors();
        SetContractEditorMode(true);
        NavigateTo("Contract");
        ContractStatusTextBlock.Text = $"Düzenleme modu: İKN {contract.TenderNumber}. Değiştirip DÜZENLE'e basın.";
    }



    internal void CancelContractEditButton_Click(object sender, RoutedEventArgs e)
    {
        var archiveCorrection = IsArchiveCorrectionFor(ArchiveCorrectionSection.Contract);
        var original = !archiveCorrection && !string.IsNullOrWhiteSpace(_editingContractTender)
            ? FindContract(_editingContractTender, _editingContractNumber, _editingContractProgramType)
            : null;

        ClearArchiveCorrectionState();
        _editingContractTender = null;
        _editingContractNumber = null;
        _editingContractProgramType = null;

        if (archiveCorrection)
        {
            ClearContractFormOnly();
            NavigateToArchives();
            return;
        }

        if (original is not null) ApplyContractToForm(original);
        else ClearContractFormOnly();
        ContractStatusTextBlock.Text = "Sözleşme düzenlemesi iptal edildi; kayıt değiştirilmedi.";
    }



    internal void DeleteContractButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ContractDraftData contract })
            return;

        var routeCount = _routes.Count(x => IsRouteForContract(x, contract));
        var historyCount = _progressHistory.Count(x => IsHistoryForContract(x, contract));

        // Do not orphan legacy data that couldn't be assigned safely during migration.
        // If a tender has multiple contract parts and a legacy row lacks ContractNumber,
        // the UI cannot determine which part owns it, so deletion must be blocked.
        var ambiguousRouteCount = _routes.Count(x =>
            string.IsNullOrWhiteSpace(x.ContractNumber) &&
            string.Equals(x.TenderNumber.Trim(), contract.TenderNumber.Trim(), StringComparison.OrdinalIgnoreCase));
        var ambiguousHistoryCount = _progressHistory.Count(x =>
            string.IsNullOrWhiteSpace(x.ContractNumber) &&
            string.Equals(x.TenderNumber?.Trim(), contract.TenderNumber.Trim(), StringComparison.OrdinalIgnoreCase));

        if (routeCount > 0 || historyCount > 0 || ambiguousRouteCount > 0 || ambiguousHistoryCount > 0)
        {
            var ambiguous = ambiguousRouteCount + ambiguousHistoryCount;
            var ambiguityNote = ambiguous > 0
                ? $" Ayrıca {ambiguous} eski hat/hakediş kaydının sözleşme bağı belirsiz; önce bu kayıtların bağı netleştirilmelidir."
                : string.Empty;
            NightMessageBox.Show(
                $"İKN '{contract.TenderNumber}' / '{contract.WorkName}' kaydı {routeCount} bağlı hat ve {historyCount} bağlı hakedişle ilişkili. Önce ilişkili kayıtları düzeltin; kayıt silinmedi.{ambiguityNote}",
                "TEHYS", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = NightMessageBox.Show(
            $"İKN '{contract.TenderNumber}' / '{contract.WorkName}' kaydı silinsin mi?",
            "Sözleşme Kaydını Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes)
            return;

        var index = _contracts.IndexOf(contract);
        if (index < 0) return;
        _contracts.RemoveAt(index);
        if (!SavePersistedData())
        {
            _contracts.Insert(index, contract);
            RefreshViewsAfterPersistenceRollback();
            ContractStatusTextBlock.Text =
                "Sözleşme silinemedi: disk kaydı başarısız oldu; sözleşme tekrar listeye alındı.";
            return;
        }
        _notifications.Publish(WorkspaceChange.ContractCommitted);
        }



    internal void SaveContractButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.Contract))
            {
                SaveArchivedContractCorrection();
            }
            else
            {
                ShowAlreadyRegistered("Arşiv düzeltmesi devam ediyor. Önce ilgili düzenleme panelindeki DÜZENLEME İPTAL işlemini tamamlayın.");
            }
            return;
        }

        ClearContractValidationVisuals();

        // A new contract must be explicitly assigned to a transport program.
        // Do not let the legacy fallback in GetSelectedTransportationProgramType()
        // silently classify an unselected program as Special Education.
        if (_editingContractTender is null &&
            !TryGetSelectedTransportationProgramType(out _))
        {
            ShowContractValidation("Önce TAŞIMA PROGRAMI alanından Özel Eğitim Taşıma veya Temel Eğitim/Ortaöğretim Taşıma programını seçin.");
            return;
        }

        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(TenderNumberTextBox.Text))
        {
            errors.Add("İhale / Dosya No");
            MarkInvalid(TenderNumberTextBox);
        }
        if (!TryReadLegacyContractAmount(ContractAmountTextBox.Text, out var contractAmount))
        {
            errors.Add("Eski sözleşme bedeli");
            MarkInvalid(ContractAmountTextBox);
        }
        var contractWorkDays = 0;
        if (!string.IsNullOrWhiteSpace(ContractWorkDaysTextBox.Text) &&
            (!int.TryParse(ContractWorkDaysTextBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out contractWorkDays) || contractWorkDays < 0))
        {
            errors.Add("Sözleşme İş Günü");
            MarkInvalid(ContractWorkDaysTextBox);
        }
        if (!TryReadLegacyContractAmount(ContractTransportDailyPriceTextBox.Text, out var transportDailyPrice))
        {
            errors.Add("Eski taşıma günlük fiyatı");
            MarkInvalid(ContractTransportDailyPriceTextBox);
        }
        if (!HasValidTenderDateText(StartDatePicker)) { errors.Add("Başlangıç tarihi metni"); MarkInvalid(StartDatePicker); }
        if (!HasValidTenderDateText(EndDatePicker)) { errors.Add("Bitiş tarihi metni"); MarkInvalid(EndDatePicker); }
        if (!HasValidTenderDateText(TenderDatePicker)) { errors.Add("İhale tarihi metni"); MarkInvalid(TenderDatePicker); }
        var startDate = StartDatePicker.SelectedDate;
        var endDate = EndDatePicker.SelectedDate;
        if (!startDate.HasValue)
        {
            errors.Add("Başlangıç Tarihi");
            MarkInvalid(StartDatePicker);
        }
        if (!endDate.HasValue)
        {
            errors.Add("Bitiş Tarihi");
            MarkInvalid(EndDatePicker);
        }
        if (startDate.HasValue && endDate.HasValue && endDate.Value.Date < startDate.Value.Date)
        {
            errors.Add("Başlangıç / Bitiş Tarihi");
            MarkInvalid(StartDatePicker);
            MarkInvalid(EndDatePicker);
        }

        if (errors.Count > 0)
        {
            ShowContractValidation("Lütfen şu alanları kontrol edin: " + string.Join(", ", errors) + ".");
            return;
        }

        if (!TryReadExtension(DateOnly.FromDateTime(endDate!.Value), out var extension))
        {
            ShowContractValidation("Süre uzatımı için olur tarihi, sayısı, pozitif iş günü ve sözleşme bitişinden sonraki onaylı bitiş tarihini girin.");
            return;
        }

        var sourceTenderForEdit = _editingContractTender ?? TenderNumberTextBox.Text.Trim();
        var sourceContractNumberForEdit = _editingContractNumber ?? string.Empty;
        var oldContract = _editingContractTender is null
            ? null
            : FindContract(sourceTenderForEdit, sourceContractNumberForEdit, _editingContractProgramType ?? GetSelectedTransportationProgramType());

        if (_editingContractTender is not null && oldContract is null)
        {
            ShowAlreadyRegistered("Düzenlenen sözleşme artık bulunamıyor. Değişiklik uygulanmadı.");
            return;
        }

        var internalContractNumber = oldContract?.ContractNumber ?? "INTERNAL-" + Guid.NewGuid().ToString("N");
        ContractNumberTextBox.Text = internalContractNumber;

        var proposedContract = new ContractDraftData(
            TenderNumberTextBox.Text.Trim(),
            internalContractNumber,
            // Derived titles belong to presentation/output, not stored contracts.
            oldContract?.WorkName ?? string.Empty,
            // A new contract/part must not silently inherit a sibling contract's contractor.
            // Contractor identity is associated with the route and is entered/selected there.
            oldContract?.ContractorName ?? string.Empty,
            contractAmount,
            DateOnly.FromDateTime(startDate!.Value),
            DateOnly.FromDateTime(endDate!.Value),
            oldContract?.VatExempt ?? false,
            TenderDatePicker.SelectedDate.HasValue ? DateOnly.FromDateTime(TenderDatePicker.SelectedDate.Value) : null,
            ContractDatePicker.SelectedDate.HasValue ? DateOnly.FromDateTime(ContractDatePicker.SelectedDate.Value) : null,
            oldContract?.ContractorTaxOrIdentityNumber ?? string.Empty,
            oldContract?.BankAccountNumber ?? string.Empty,
            contractWorkDays,
            transportDailyPrice,
            oldContract?.ProgramType ??
                (TryGetSelectedTransportationProgramType(out var selectedProgramType)
                    ? selectedProgramType
                    : throw new InvalidOperationException("Yeni sözleşme için taşıma programı seçilmelidir.")), extension,
            ReadOfficialContractNumber(oldContract));

        var duplicateTarget = _contracts.FirstOrDefault(x =>
            string.Equals(
                OehsIdentityService.NormalizeIdentity(x.TenderNumber),
                OehsIdentityService.NormalizeIdentity(proposedContract.TenderNumber),
                StringComparison.Ordinal) &&
            !ReferenceEquals(x, oldContract));

        if (duplicateTarget is not null && !ReferenceEquals(duplicateTarget, oldContract))
        {
            ShowAlreadyRegistered(
                $"İKN '{proposedContract.TenderNumber}' zaten kayıtlı. Aynı ihale için yeni kayıt açmayın; farklı yüklenicileri Hatlar bölümünde bu İKN'ye bağlayın.");
            return;
        }

        var contractsBeforeSave = _contracts.ToArray();
        var routesBeforeSave = _routes.ToArray();
        var hybridDraftsBeforeSave = SavedHybridPaymentDrafts.ToArray();
        var hybridKeysBeforeSave = _multiRouteDraftCache.ToArray();
        var historyBeforeSave = _progressHistory.ToArray();
        var editingContractTenderBeforeSave = _editingContractTender;
        var editingContractNumberBeforeSave = _editingContractNumber;

        if (oldContract is null)
        {
            _contracts.Add(proposedContract);
        }
        else
        {
            var numberOnly = proposedContract.OfficialContractNumber != oldContract.OfficialContractNumber &&
                proposedContract with { OfficialContractNumber = oldContract.OfficialContractNumber } == oldContract;
            var affectedPayments = _progressHistory
                .Where(x => IsHistoryForContract(x, oldContract))
                .Where(x => x.PeriodDate.HasValue)
                .ToArray();

            if (!numberOnly && affectedPayments.Any(payment => payment.PeriodDate!.Value < proposedContract.StartDate ||
                payment.PeriodDate.Value > RouteServiceChangeService.EffectiveEnd(proposedContract, payment.RouteChanges)))
            {
                ShowContractValidation(
                    "Sözleşme tarih aralığı bu sözleşmeye bağlı mevcut hakediş dönemlerini kapsamalıdır. " +
                    "Dönem aralığı dışına çıkan en az bir hakediş var.");
                MarkInvalid(StartDatePicker);
                MarkInvalid(EndDatePicker);
                return;
            }

            var routeData = _routes.Select(x => new RouteData(
                x.RouteNumber,
                x.Name,
                x.DailyPrice,
                x.GuideDailyPrice,
                x.TransportWorkDays,
                x.TenderNumber,
                x.ContractorTaxOrIdentityNumber,
                x.ContractNumber, x.ProgramType, x.ContractAmount, x.ContractDate)).ToArray();

            var proposedHistories = numberOnly
                ? _progressHistory.ToArray()
                : ProgressPaymentPropagationService.RecalculateForContractChange(
                    _progressHistory.ToArray(), routeData, oldContract, proposedContract, _calculationConstants);
            if (proposedContract.OfficialContractNumber != oldContract.OfficialContractNumber &&
                _historyCorrectionTargetId is Guid officialNumberCorrection)
            {
                proposedHistories = proposedHistories.Select(payment => IsOperationPayment(payment, officialNumberCorrection)
                    ? payment with { OfficialContractNumber = proposedContract.DocumentContractNumber ?? string.Empty }
                    : payment).ToArray();
            }
            var proposedTargetPayment = _historyCorrectionTargetId is Guid targetId
                ? proposedHistories.FirstOrDefault(x => IsOperationPayment(x, targetId))
                : null;
            if (!ConfirmLiveHistoryCorrection("Sözleşme bilgileri", proposedTargetPayment))
                return;

            var propagatedRoutes = TenderRoutePropagationService.UpdateContractIdentity(
                routeData, oldContract, proposedContract);
            var affectedRouteIndices = _routes
                .Select((route, routeIndex) => (route, routeIndex))
                .Where(x => IsRouteForContract(x.route, oldContract))
                .ToArray();

            var oldIndex = _contracts.IndexOf(oldContract);
            if (oldIndex < 0)
            {
                ShowAlreadyRegistered("Düzenlenen sözleşme listede bulunamadı. Değişiklik uygulanmadı.");
                return;
            }

            _contracts[oldIndex] = proposedContract;
            foreach (var entry in affectedRouteIndices)
            {
                var updatedRoute = propagatedRoutes[entry.routeIndex];
                var nextRoute = entry.route with
                {
                    TenderNumber = updatedRoute.TenderNumber,
                    ContractNumber = updatedRoute.ContractNumber,
                    DailyPrice = entry.route.DailyPrice,
                    GuideDailyPrice = updatedRoute.GuideDailyPrice,
                    ProgramType = updatedRoute.ProgramType
                };
                RekeyHybridDrafts(entry.route,nextRoute);
                _routes[entry.routeIndex] = nextRoute;
            }

            _progressHistory.Clear();
            foreach (var item in proposedHistories)
                _progressHistory.Add(item);
        }

        if (!SavePersistedData())
        {
            RestoreHybridDraftIdentitySnapshot(hybridDraftsBeforeSave,hybridKeysBeforeSave,routesBeforeSave);
            RestoreLiveDataCollections(
                contractsBeforeSave, _contractors.ToArray(), routesBeforeSave, historyBeforeSave);
            _editingContractTender = editingContractTenderBeforeSave;
            _editingContractNumber = editingContractNumberBeforeSave;
            SetContractEditorMode(!string.IsNullOrWhiteSpace(editingContractTenderBeforeSave));
            RefreshViewsAfterPersistenceRollback();
            ContractStatusTextBlock.Text =
                "Sözleşme kaydı diske yazılamadı. Bellekteki değişiklik geri alındı; form bilgileri korundu.";
            return;
        }

        _editingContractTender = null;
        _editingContractNumber = null;
        _editingContractProgramType = null;
        SetContractEditorMode(false);
        _notifications.Publish(WorkspaceChange.ContractRemoved);
        if (_historyCorrectionSection == HistoryCorrectionSection.Contract)
            RefreshViewsAfterHistoryCorrection();
        ClearContractFormOnly();
        ClearContractValidationVisuals();

        ContractStatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(36, 104, 216));
        ContractStatusTextBlock.Text = $"İhale kaydedildi: {proposedContract.TenderNumber}.";
    }



    internal void SetContractEditorMode(bool editing)
    {
        SaveContractButton.Content = editing ? "DEĞİŞİKLİKLERİ KAYDET" : "İHALEYİ KAYDET";
        CancelContractEditButton.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        ClearContractButton.IsEnabled = !editing;
        ClearContractButton.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
        ContractEditorTitleTextBlock.Text = editing ? "İhale kaydını düzenle" : "İhale bilgileri";
        ContractEditorSubtitleTextBlock.Text = editing
            ? "Mevcut kaydı düzenliyorsunuz. Vazgeçerseniz DÜZENLEME İPTAL düğmesini kullanın."
            : "Programı seçin, İKN ve hizmet tarihlerini girin.";
    }



    internal void ConfigureContractValidationInputs()
    {
        foreach (var textBox in new[]
        {
            TenderNumberTextBox,
            ContractNumberTextBox,

            ContractAmountTextBox,
            ContractWorkDaysTextBox
        })
        {
            textBox.TextChanged += ContractValidationInput_TextChanged;
        }

        StartDatePicker.SelectedDateChanged += ContractValidationDateChanged;
        EndDatePicker.SelectedDateChanged += ContractValidationDateChanged;
    }



    internal void ContractValidationInput_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is Control control)
            ClearInvalid(control);
    }



    internal void ContractTransportDailyPriceTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (TurkishMoneyInput.TryParse(ContractTransportDailyPriceTextBox.Text, out var price) && price >= 0)
            ClearInvalid(ContractTransportDailyPriceTextBox);
    }



    internal void ContractValidationDateChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is Control control)
            ClearInvalid(control);
    }



    internal void ClearContractValidationVisuals()
    {
        foreach (var control in new Control[]
        {
            TenderNumberTextBox,
            ContractNumberTextBox,

            ContractAmountTextBox,
            ContractWorkDaysTextBox,
            ContractTransportDailyPriceTextBox,
            StartDatePicker,
            EndDatePicker
        })
        {
            ClearInvalid(control);
        }

        ContractValidationBanner.Visibility = Visibility.Collapsed;
        ContractValidationMessageTextBlock.Text = string.Empty;
    }



    internal void ShowContractValidation(string message)
    {
        ContractValidationMessageTextBlock.Text = message;
        ContractValidationBanner.Visibility = Visibility.Visible;
        ContractStatusTextBlock.Text = "Kaydetme durduruldu. Kırmızı işaretli alanları tamamlayın.";
        ContractStatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(198, 40, 40));
    }



    internal void ClearContractButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        _editingContractTender = null;
        _editingContractNumber = null;
        _editingContractProgramType = null;
        ClearContractFormOnly();
        UpdateContractSummaryView();
        ContractStatusTextBlock.Text = "Yeni ihale/sözleşme kaydı için alanlar temizlendi.";
    }



    internal void BeginContractHistoryEdit(ProgressPaymentHistoryData item)
    {
        if (IsArchiveEditing)
        {
            _suppressArchiveDirtyTracking = true;
            _archiveCorrectionSection = ArchiveCorrectionSection.Contract;
            var archivedContract = _editingArchiveSnapshot!.Contract;
            _editingContractTender = null;
            ApplyContractToForm(archivedContract);
            NavigateTo("Contract");
            // Panel geçişinden sonra editör modunu son kez uygula.
            SetContractEditorMode(true);
            ContractStatusTextBlock.Text =
                "ARŞİV DÜZELTME MODU: İhale bilgilerini güncelleyin. DÜZENLE mevcut arşiv revision'ını aynı kayıt üzerinde güncelleyecektir.";
            _suppressArchiveDirtyTracking = false;
            return;
        }

        var contract = FindContract(item.TenderNumber, item.ContractNumber, item.Input.ProgramType);
        if (contract is null)
        {
            ShowAlreadyRegistered("Bu hakedişin bağlı olduğu ihale kaydı bulunamadı.");
            return;
        }

        _editingContractTender = contract.TenderNumber;
        ApplyContractToForm(contract);
        SetContractEditorMode(true);
        NavigateTo("Contract");
        ContractStatusTextBlock.Text = "Hakedişten gelen düzenleme: yalnızca İhale Bilgileri alanlarını düzeltin ve DÜZENLE'e basın.";
        SetLiveHistoryCorrectionContext(item.Id, HistoryCorrectionSection.Contract);
    }


    internal void HomeTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_suppressSelectionEvents) UpdateHomeSummaryView();
    }



    internal void UpdateHomeSummaryView()
    {
        UpdateHomeTenderSummary(HomeTenderListBox.SelectedItem as ContractDraftData);
        RefreshHomeOperations();
    }



    internal void UpdateContractSummaryView()
    {
        var lookupTender = _editingContractTender ?? TenderNumberTextBox.Text.Trim();
        var lookupContractNumber = _editingContractNumber ?? ContractNumberTextBox.Text.Trim();
        var contract = FindContract(lookupTender, lookupContractNumber, _editingContractProgramType ?? GetSelectedTransportationProgramType());
        var hasContract = contract is not null;

        ContractStatusSummaryTextBlock.Text = hasContract ? "KAYITLI" : "TASLAK";
        ContractAmountSummaryTextBlock.Text =
            TurkishMoneyInput.TryParse(ContractAmountTextBox.Text, out var amount) ? FormatMoney(amount) : FormatMoney(0);
        ContractStartSummaryTextBlock.Text =
            StartDatePicker.SelectedDate?.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture) ?? "—";
        ContractEndSummaryTextBlock.Text =
            EndDatePicker.SelectedDate?.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture) ?? "—";

        ContractSummaryTenderTextBlock.Text = string.IsNullOrWhiteSpace(TenderNumberTextBox.Text)
            ? "Bekleniyor" : TenderNumberTextBox.Text.Trim();

        ContractSummaryContractTextBlock.Text = GetSelectedTransportationProgramType() == TransportationProgramType.BasicOrSecondary
            ? "Temel Eğitim/Ortaöğretim Taşıma"
            : "Özel Eğitim Taşıma";

        ContractSummaryAmountTextBlock.Text = TurkishMoneyInput.TryParse(ContractAmountTextBox.Text, out var summaryAmount)
            ? FormatMoney(summaryAmount) : FormatMoney(0);

        var workDaysText = int.TryParse(ContractWorkDaysTextBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var workDays)
            ? workDays.ToString(CultureInfo.CurrentCulture) : "0";
        ContractSummaryWorkDaysTextBlock.Text = $"{workDaysText} gün";
        var routeCount = contract is null ? 0 : _routes.Count(x => IsRouteForContract(x, contract));
        ContractSummaryVatTextBlock.Text =
            $"{(ContractorVatExemptCheckBox.IsChecked == true ? "KDV İstisnası" : "KDV Uygulanır")} • {routeCount} hat";
    }



    internal void HomeTenderListBox_RefreshSelection()
    {
        if (HomeTenderListBox.SelectedItem is null && _contracts.Count > 0)
            HomeTenderListBox.SelectedIndex = 0;
    }



    internal void RouteTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, RouteTenderListBox) || _suppressSelectionEvents)
            return;

        var contract = RouteTenderListBox.SelectedItem as ContractDraftData;
        _suppressSelectionEvents = true;
        try
        {
            UpdateRouteContractorSelector(contract);
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateRouteSummary();
    }



    internal void RouteContractorListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, RouteContractorListBox) || _suppressSelectionEvents)
            return;

        UpdateRouteListView();
        var contract = RouteTenderListBox.SelectedItem as ContractDraftData;
        var contractor = RouteContractorListBox.SelectedItem as ContractorDraft;
        RouteSelectedTenderTextBlock.Text = contract is null ? "İhale: seçilmedi" : $"İhale: {contract.TenderNumber}";
        RouteSelectedContractorTextBlock.Text = contractor is null ? "Yüklenici: seçilmedi" : $"Yüklenici: {contractor.Name}";
    }



    internal void ProgressTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, ProgressTenderListBox) || _suppressSelectionEvents || IsArchiveEditing)
            return;

        _lastCalculatedHistoryId = null;
        ClearProgressEntryFields(clearTenderSelection: false);
        UpdateProgressContractorAndRoutes(
            ProgressTenderListBox.SelectedItem as ContractDraftData,
            preserveSelection: false);
    }



    internal void TenderDate_InvalidInput(object? sender, DatePickerDateValidationErrorEventArgs e)
    {
        if (sender is not DatePicker picker) return;
        e.ThrowException = false;
        picker.SetValue(InvalidTenderDateInputProperty, true);
        picker.SelectedDate = null;
        MarkInvalid(picker);
        ShowContractValidation("Geçerli bir tarih girin veya takvimden seçin. Hatalı tarih düzeltilmeden kayıt yapılmaz.");
    }



    internal void TenderDate_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is DatePicker { SelectedDate: not null } picker)
        {
            picker.SetValue(InvalidTenderDateInputProperty, false);
            ClearInvalid(picker);
        }
    }



    internal void ResetTenderDateValidation()
    {
        StartDatePicker.SetValue(InvalidTenderDateInputProperty, false);
        EndDatePicker.SetValue(InvalidTenderDateInputProperty, false);
        TenderDatePicker.SetValue(InvalidTenderDateInputProperty, false);
    }



    internal void ClearTenderDate_Click(object sender, RoutedEventArgs e)
    {
        TenderDatePicker.SetValue(InvalidTenderDateInputProperty, false);
        TenderDatePicker.SelectedDate = null;
        TenderDatePicker.Text = string.Empty;
        ClearInvalid(TenderDatePicker);
    }



    internal void TenderSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized && !_suppressSelectionEvents) RefreshTenderList();
    }



    internal void RefreshTenderList()
    {
        var hasProgram = TryGetSelectedTransportationProgramType(out var program);
        var scope = _contracts.Where(c => !hasProgram || c.ProgramType == program).ToArray();
        var search = TenderSearchTextBox.Text.Trim();
        var shown = scope.Where(c => search.Length == 0 ||
            c.TenderNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            c.WorkName?.Contains(search, StringComparison.OrdinalIgnoreCase) == true ||
            _routes.Any(r => IsRouteForContract(r, c) && r.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(c => c.TenderNumber, StringComparer.OrdinalIgnoreCase).ToArray();
        ContractsListBox.ItemsSource = shown;
        TenderListCountTextBlock.Text = $"{shown.Length} / {scope.Length} ihale";
        TenderListEmptyBorder.Visibility = shown.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        TenderListEmptyTextBlock.Text = scope.Length == 0
            ? "Henüz kayıt yok. İhale bilgilerini doldurup kaydedin."
            : "Aramanıza uygun ihale bulunamadı.";
    }


internal void ConfigureContractDisplay() => _contractWorkNameConverter = (ContractWorkNameConverter)Resources["ContractWorkNameConverter"];

internal void ResetContractPresentation()
{
        SaveContractButton.Content = "İHALEYİ KAYDET";
        CancelContractEditButton.Visibility = Visibility.Collapsed;
        ClearContractButton.IsEnabled = true;
        ClearContractButton.Visibility = Visibility.Visible;
        ContractEditorTitleTextBlock.Text = "İhale bilgileri";
        ContractEditorSubtitleTextBlock.Text = "Programı seçin, İKN ve hizmet tarihlerini girin.";


}

internal ContractWorkNameConverter _contractWorkNameConverter = new();

    internal ContractsEditorInput ReadCorrectionInput()=>new(
        new EditorFieldValue(TenderNumberTextBox.Text),
        new EditorFieldValue(ContractNumberTextBox.Text),
        new EditorFieldValue(ContractAmountTextBox.Text),
        new EditorFieldValue(ContractWorkDaysTextBox.Text),
        new EditorFieldValue(ContractTransportDailyPriceTextBox.Text),
        new EditorFieldValue(StartDatePicker.Text,SelectedDate:StartDatePicker.SelectedDate,IsDateValid:HasValidTenderDateText(StartDatePicker)),
        new EditorFieldValue(EndDatePicker.Text,SelectedDate:EndDatePicker.SelectedDate,IsDateValid:HasValidTenderDateText(EndDatePicker)),
        new EditorFieldValue(TenderDatePicker.Text,SelectedDate:TenderDatePicker.SelectedDate,IsDateValid:HasValidTenderDateText(TenderDatePicker)),
        new EditorFieldValue(ContractDatePicker.Text,SelectedDate:ContractDatePicker.SelectedDate,IsDateValid:HasValidTenderDateText(ContractDatePicker)),
        new EditorFieldValue(OfficialContractNumberTextBox.Text));
    internal void ClearArchivedContractInputs() { _editingContractTender=null;ClearContractFormOnly();ClearContractValidationVisuals();
ContractStatusTextBlock.Text="Arşiv sözleşmesi güncellendi; giriş alanları temizlendi."; }
    internal void ObserveContractTraceChanges(Action refresh)=>ContractAmountTextBox.TextChanged+=(_,_)=>refresh();
    internal void ClearContractAmountValidation()=>ClearInvalid(ContractAmountTextBox);
    internal IEnumerable<string?> ReadOpenDefinitionFields()=>new[]{TenderNumberTextBox.Text, OfficialContractNumberTextBox.Text};

    private string? ReadOfficialContractNumber(ContractDraftData? previous)
    {
        var entered = OfficialContractNumberTextBox.Text.Trim();
        return string.Equals(entered, previous?.DocumentContractNumber ?? string.Empty, StringComparison.Ordinal)
            ? previous?.OfficialContractNumber : entered;
    }

    private void FillExtension(ContractExtension? extension)
    {
        _view.ContractExtensionCheckBox.IsChecked = extension is not null;
        _view.ExtensionApprovalDatePicker.SelectedDate = extension?.ApprovalDate.ToDateTime(TimeOnly.MinValue);
        _view.ExtensionApprovalNumberTextBox.Text = extension?.ApprovalNumber ?? string.Empty;
        _view.ExtensionApprovalAuthorityTextBox.Text = extension?.ApprovalAuthority ?? string.Empty;
        _view.ExtensionWorkDaysTextBox.Text = extension?.WorkDays.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
        _view.ExtensionEndDatePicker.SelectedDate = extension?.ApprovedEndDate.ToDateTime(TimeOnly.MinValue);
    }

    private bool TryReadExtension(DateOnly endDate, out ContractExtension? extension)
    {
        extension = null;
        if (_view.ContractExtensionCheckBox.IsChecked != true) return true;

        var number = _view.ExtensionApprovalNumberTextBox.Text.Trim();
        if (_view.ExtensionApprovalDatePicker.SelectedDate is not { } approval ||
            _view.ExtensionEndDatePicker.SelectedDate is not { } ending ||
            number.Length == 0 ||
            !int.TryParse(_view.ExtensionWorkDaysTextBox.Text, out var days) || days <= 0 ||
            DateOnly.FromDateTime(ending) <= endDate)
            return false;

        var authority = _view.ExtensionApprovalAuthorityTextBox.Text.Trim();
        extension = new ContractExtension(DateOnly.FromDateTime(approval), number, days, DateOnly.FromDateTime(ending),
            authority.Length == 0 ? null : authority);
        return true;
    }
}
