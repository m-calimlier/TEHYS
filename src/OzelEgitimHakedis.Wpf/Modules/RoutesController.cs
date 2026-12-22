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
internal sealed class RoutesController
{
    private readonly IRoutesView _view;
    private readonly IRoutesState _state;
    private readonly WorkspaceNotifications _notifications;
    internal RoutesCapabilities Capabilities {private get;set;}=null!;
    internal RoutesController(IRoutesView view,IRoutesState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.Button AddRouteButton => _view.AddRouteButton;
    private System.Windows.Controls.Button CancelRouteEditButton => _view.CancelRouteEditButton;
    private System.Windows.Controls.Button ClearRouteButton => _view.ClearRouteButton;
    private System.Windows.Controls.ComboBox OutputTenderListBox => _view.OutputTenderListBox;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.TextBox RouteContractAmountTextBox => _view.RouteContractAmountTextBox;
    private System.Windows.Controls.DatePicker RouteContractDatePicker => _view.RouteContractDatePicker;
    private System.Windows.Controls.ComboBox RouteContractorListBox => _view.RouteContractorListBox;
    private System.Windows.Controls.TextBlock RouteCountTextBlock => _view.RouteCountTextBlock;
    private System.Windows.Controls.TextBox RouteDailyPriceTextBox => _view.RouteDailyPriceTextBox;
    private System.Windows.Controls.TextBlock RouteEditorSubtitleTextBlock => _view.RouteEditorSubtitleTextBlock;
    private System.Windows.Controls.TextBlock RouteEditorTitleTextBlock => _view.RouteEditorTitleTextBlock;
    private System.Windows.Controls.TextBlock RouteGuideDailyPriceLabel => _view.RouteGuideDailyPriceLabel;
    private System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => _view.RouteGuideDailyPriceTextBox;
    private System.Windows.Controls.StackPanel RouteGuideFieldPanel => _view.RouteGuideFieldPanel;
    private System.Windows.Controls.Border RouteListEmptyBorder => _view.RouteListEmptyBorder;
    private System.Windows.Controls.TextBlock RouteListEmptyTextBlock => _view.RouteListEmptyTextBlock;
    private System.Windows.Controls.TextBlock RouteNameLabel => _view.RouteNameLabel;
    private System.Windows.Controls.TextBox RouteNameTextBox => _view.RouteNameTextBox;
    private System.Windows.Controls.TextBox RouteNumberTextBox => _view.RouteNumberTextBox;
    private System.Windows.Controls.TextBox RouteSearchTextBox => _view.RouteSearchTextBox;
    private System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock => _view.RouteSelectedContractorTextBlock;
    private System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock => _view.RouteSelectedTenderTextBlock;
    private System.Windows.Controls.Border RouteSelectionCard => _view.RouteSelectionCard;
    private System.Windows.Controls.TextBlock RouteStatusTextBlock => _view.RouteStatusTextBlock;
    private System.Windows.Controls.ComboBox RouteTenderListBox => _view.RouteTenderListBox;
    private System.Windows.Controls.Border RouteValidationBanner => _view.RouteValidationBanner;
    private System.Windows.Controls.TextBlock RouteValidationMessageTextBlock => _view.RouteValidationMessageTextBlock;
    private System.Windows.Controls.ItemsControl RoutesListBox => _view.RoutesListBox;
    private bool IsArchiveEditing {get=>_state.IsArchiveEditing;}
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private RouteDraft? _editingRoute {get=>_state._editingRoute;set=>_state._editingRoute=value;}
    private HistoryCorrectionSection _historyCorrectionSection {get=>_state._historyCorrectionSection;set=>_state._historyCorrectionSection=value;}
    private Guid? _historyCorrectionTargetId {get=>_state._historyCorrectionTargetId;set=>_state._historyCorrectionTargetId=value;}
    private RouteDraftCache<MultiRoutePaymentDraftRow> _multiRouteDraftCache {get=>_state._multiRouteDraftCache;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private bool _suppressArchiveDirtyTracking {get=>_state._suppressArchiveDirtyTracking;set=>_state._suppressArchiveDirtyTracking=value;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private bool ConfirmLiveHistoryCorrection(string sectionName, ProgressPaymentHistoryData? proposedPayment = null) => Capabilities.ConfirmLiveHistoryCorrection(sectionName, proposedPayment);
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private bool IsOperationPayment(ProgressPaymentHistoryData p, Guid id) => Capabilities.IsOperationPayment(p, id);
    private bool IsRouteForContract(RouteDraft route, ContractDraftData contract) => Capabilities.IsRouteForContract(route, contract);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void RefreshContractWorkNameDisplays() => Capabilities.RefreshContractWorkNameDisplays();
    private void RefreshViewsAfterHistoryCorrection() => Capabilities.RefreshViewsAfterHistoryCorrection();
    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();
    private void RekeyHybridDrafts(RouteDraft oldRoute, RouteDraft updatedRoute) => Capabilities.RekeyHybridDrafts(oldRoute, updatedRoute);
    private void RestoreHybridDraftIdentitySnapshot(

        IReadOnlyList<HybridPaymentDraftData> saved,

        IReadOnlyList<KeyValuePair<string,MultiRoutePaymentDraftRow>> cache,

        IReadOnlyList<RouteDraft> routes) => Capabilities.RestoreHybridDraftIdentitySnapshot(saved, cache, routes);
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetLiveHistoryCorrectionContext(Guid targetId, HistoryCorrectionSection section) => Capabilities.SetLiveHistoryCorrectionContext(targetId, section);
    private void UpdateHomeSummaryView() => Capabilities.UpdateHomeSummaryView();
    private void UpdateOutputRoutesForContract(ContractDraftData? contract) => Capabilities.UpdateOutputRoutesForContract(contract);
    private void UpdateProgressContractorAndRoutes(ContractDraftData? contract, bool preserveSelection = true) => Capabilities.UpdateProgressContractorAndRoutes(contract, preserveSelection);
    private List<HybridPaymentDraftData> SavedHybridPaymentDrafts => Capabilities.SavedHybridPaymentDrafts();


    internal void SaveArchivedRouteCorrection()
    {
        var archive = _editingArchiveSnapshot!;
        ClearRouteValidationVisuals();

        var routeNumber = RouteNumberTextBox.Text.Trim();
        var routeName = RouteNameTextBox.Text.Trim();

        var errors = new List<Control>();
        if (string.IsNullOrWhiteSpace(routeNumber)) errors.Add(RouteNumberTextBox);
        if (string.IsNullOrWhiteSpace(routeName)) errors.Add(RouteNameTextBox);
        if (!TurkishMoneyInput.TryParseCalculationAmount(RouteDailyPriceTextBox.Text, out var routeDailyPrice) || routeDailyPrice < 0) errors.Add(RouteDailyPriceTextBox);
        if (!TurkishMoneyInput.TryParseCents(RouteContractAmountTextBox.Text, out var routeContractAmount) || routeContractAmount < 0) errors.Add(RouteContractAmountTextBox);
        if (!RouteContractDatePicker.SelectedDate.HasValue || !HasValidTenderDateText(RouteContractDatePicker)) errors.Add(RouteContractDatePicker);
        var hasGuide = HasGuideStaff(archive.Contract.ProgramType);
        var guideDailyPrice = 0m;
        if (hasGuide)
        {
            if (!TurkishMoneyInput.TryParseCalculationAmount(RouteGuideDailyPriceTextBox.Text, out guideDailyPrice) || guideDailyPrice < 0) errors.Add(RouteGuideDailyPriceTextBox);
        }

        if (errors.Count > 0)
        {
            foreach (var control in errors) MarkInvalid(control);
            RouteStatusTextBlock.Text = "Arşiv düzeltmesi kaydedilmedi. Kırmızı alanları kontrol edin.";
            return;
        }

        var updatedRoute = archive.Route with
        {
            RouteNumber = routeNumber,
            Name = routeName,
            DailyPrice = routeDailyPrice,
            ContractAmount = routeContractAmount,
            ContractDate = DateOnly.FromDateTime(RouteContractDatePicker.SelectedDate!.Value),
            GuideDailyPrice = hasGuide ? guideDailyPrice : 0m,
            ProgramType = archive.Contract.ProgramType
        };

        var input = archive.ProgressPayment.Input with
        {
            DailyPrice = (!archive.ProgressPayment.Input.HasPeriodChanges && archive.ProgressPayment.Input.TransportPeriods is null) && archive.Route.DailyPrice != routeDailyPrice ? routeDailyPrice : archive.ProgressPayment.Input.DailyPrice,
            ContractAmount = (archive.Route.ContractAmount ?? archive.ProgressPayment.Input.ContractAmount) != routeContractAmount ? routeContractAmount : archive.ProgressPayment.Input.ContractAmount,
            GuideDailyPrice = hasGuide ? ((!archive.ProgressPayment.Input.HasPeriodChanges && archive.ProgressPayment.Input.GuidePeriods is null) && archive.Route.GuideDailyPrice != guideDailyPrice ? guideDailyPrice : archive.ProgressPayment.Input.GuideDailyPrice) : 0m,
            GuideDiscountAmount = hasGuide ? archive.ProgressPayment.Input.GuideDiscountAmount : 0m,
            GuidePriceDifference = hasGuide ? archive.ProgressPayment.Input.GuidePriceDifference : 0m,
            MinimumWageSupport = archive.ProgressPayment.Input.MinimumWageSupport,
            ProgramType = archive.Contract.ProgramType
        };

        var payment = archive.ProgressPayment with
        {
            Input = input,
            Calculation = PaymentScreenModel.Calculate(input, _calculationConstants),
            RouteNumber = routeNumber,
            RouteName = routeName,
            ContractDate = (archive.Route.ContractDate ?? archive.ProgressPayment.ContractDate ?? archive.Contract.ContractDate) != DateOnly.FromDateTime(RouteContractDatePicker.SelectedDate!.Value)
                ? DateOnly.FromDateTime(RouteContractDatePicker.SelectedDate.Value) : archive.ProgressPayment.ContractDate
        };

        var updatedPreviousPayments = archive.PreviousPayments
            .Select(previous => previous with
            {
                RouteNumber = routeNumber,
                RouteName = routeName
            })
            .ToArray();

        SaveArchiveCorrectionSnapshot(
            archive with
            {
                Route = updatedRoute,
                ProgressPayment = payment,
                PreviousPayments = updatedPreviousPayments,
                PdfFileName = BuildArchivePdfFileName(payment)
            },
            "Hat bilgileri");
    }



    internal void UpdateRouteProgramTypeFields(ContractDraftData? contract)
    {
        ApplyRouteProgramFields(contract?.ProgramType);
    }



    internal void ApplyRouteProgramFields(TransportationProgramType? program)
    {
        RouteNameLabel.Text = OfficialTemplateProfile.For(program ?? GetSelectedTransportationProgramType()).RouteNameLabel;
        var visible = program.HasValue && HasGuideStaff(program.Value);
        var visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        RouteGuideDailyPriceLabel.Visibility = visibility;
        RouteGuideDailyPriceTextBox.Visibility = visibility;
        RouteGuideFieldPanel.Visibility = visibility;
        if (RouteDailyPriceTextBox.Parent is FrameworkElement pricePanel)
            Grid.SetColumnSpan(pricePanel, visible ? 1 : 3);

        if (!visible)
        {
            RouteGuideDailyPriceTextBox.Text = "0";
        }
    }



    internal void SetRouteEditorMode(bool editing, bool archiveCorrection = false)
    {
        AddRouteButton.Content = editing ? "DEĞİŞİKLİKLERİ KAYDET" : "HAT KAYDET";
        CancelRouteEditButton.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        ClearRouteButton.IsEnabled = !editing;
        ClearRouteButton.Visibility = editing ? Visibility.Collapsed : Visibility.Visible;
        RouteEditorTitleTextBlock.Text = editing
            ? (archiveCorrection ? "ARŞİVDEKİ HAT DÜZENLE" : "HAT DÜZENLE")
            : "YENİ HAT";
        RouteEditorSubtitleTextBlock.Text = editing
            ? (archiveCorrection
                ? "Bu alan yalnızca seçtiğiniz arşiv kaydını günceller; yeni hat oluşturulmaz."
                : "Mevcut hattı düzenliyorsunuz. Vazgeçerseniz DÜZENLEME İPTAL düğmesini kullanın.")
            : "Hat bilgilerini girin";
        RouteSelectionCard.Visibility = archiveCorrection ? Visibility.Collapsed : Visibility.Visible;
        RouteNumberTextBox.IsReadOnly = false;
    }



    internal void BeginRouteHistoryEdit(ProgressPaymentHistoryData item)
    {
        ResetRouteDateValidation();
        if (IsArchiveEditing)
        {
            _suppressArchiveDirtyTracking = true;
            _archiveCorrectionSection = ArchiveCorrectionSection.Route;
            var archive = _editingArchiveSnapshot!;
            RouteTenderListBox.SelectedItem = null;
            RouteContractorListBox.ItemsSource = Array.Empty<ContractorDraft>();
            RouteContractorListBox.SelectedItem = null;

            RouteNumberTextBox.Text = archive.Route.RouteNumber;
            RouteNameTextBox.Text = archive.Route.Name;
            RouteDailyPriceTextBox.Text = FormatCalculationInput(archive.Route.DailyPrice);
            RouteContractAmountTextBox.Text = FormatCalculationInput(archive.Route.ContractAmount ?? archive.ProgressPayment.Input.ContractAmount);
            RouteContractDatePicker.SelectedDate = (archive.Route.ContractDate ?? archive.ProgressPayment.ContractDate ?? archive.Contract.ContractDate)?.ToDateTime(TimeOnly.MinValue);
            RouteGuideDailyPriceTextBox.Text = FormatCalculationInput(archive.Route.GuideDailyPrice);
            ApplyRouteProgramFields(archive.Contract.ProgramType);
            RouteNumberTextBox.IsReadOnly = false;
            RouteSelectedTenderTextBlock.Text = $"Arşiv ihale: {archive.Route.TenderNumber}";
            RouteSelectedContractorTextBlock.Text = $"Arşiv yüklenici: {archive.Contractor.Name}";

            _editingRoute = null;
            NavigateTo("Lines");
            // Panel açıldıktan sonra editör modunu son kez uygula. Böylece panel geçişi
            // veya seçim olayları DÜZENLE / DÜZENLEME İPTAL durumunu bozamaz.
            SetRouteEditorMode(true, archiveCorrection: true);
            RouteStatusTextBlock.Text =
                "ARŞİV DÜZELTME MODU: Hat No dahil ilgili alanları değiştirebilirsiniz. Değişiklikleri kaydettiğinizde yeni arşiv revizyonu oluşturulur; yeni hat oluşturulmaz.";
            _suppressArchiveDirtyTracking = false;
            return;
        }

        var historyRouteKey = OehsIdentityService.BuildRouteKey(
            item.TenderNumber ?? string.Empty,
            item.RouteNumber ?? string.Empty,
            item.ContractorTaxOrIdentityNumber ?? string.Empty,
            item.ContractNumber ?? string.Empty,
            item.Input.ProgramType);

        var route = _routes.FirstOrDefault(x =>
            string.Equals(
                OehsIdentityService.BuildRouteKey(
                    x.TenderNumber,
                    x.RouteNumber,
                    x.ContractorTaxOrIdentityNumber,
                    x.ContractNumber,
                    x.ProgramType),
                historyRouteKey,
                StringComparison.Ordinal));

        if (route is null)
        {
            ShowAlreadyRegistered("Bu hakedişin bağlı olduğu hat bulunamadı.");
            return;
        }

        _editingRoute = route;

        var contract = FindContract(route.TenderNumber, route.ContractNumber, route.ProgramType);
        var contractor = FindContractor(route.ContractorTaxOrIdentityNumber, route.ProgramType);

        _suppressSelectionEvents = true;
        try
        {
            RouteTenderListBox.SelectedItem = contract;
            RouteContractorListBox.ItemsSource = contractor is null
                ? Array.Empty<ContractorDraft>()
                : new[] { contractor };
            RouteContractorListBox.SelectedItem = contractor;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        RouteNumberTextBox.Text = route.RouteNumber;
        FillIncrease(route.Increase);
        RouteNumberTextBox.IsReadOnly = false;
        RouteNameTextBox.Text = route.Name;
        RouteDailyPriceTextBox.Text = FormatCalculationInput(route.DailyPrice);
        RouteContractAmountTextBox.Text = FormatCalculationInput(route.ContractAmount ?? item.Input.ContractAmount);
        RouteContractDatePicker.SelectedDate = (route.ContractDate ?? item.ContractDate)?.ToDateTime(TimeOnly.MinValue);
        RouteGuideDailyPriceTextBox.Text = FormatCalculationInput(route.GuideDailyPrice);
        SetRouteEditorMode(true);
        ApplyRouteProgramFields(route.ProgramType);
        NavigateTo("Lines");
        RouteStatusTextBlock.Text = "Hakedişten gelen düzenleme: Hat bilgilerini değiştirin ve DÜZENLE'e basın.";
        SetLiveHistoryCorrectionContext(item.Id, HistoryCorrectionSection.Route);
    }


    internal void AddRouteButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            if (IsArchiveCorrectionFor(ArchiveCorrectionSection.Route))
                SaveArchivedRouteCorrection();
            else
                ShowAlreadyRegistered("Arşiv düzeltmesi devam ediyor. Önce ilgili düzenleme panelindeki DÜZENLEME İPTAL işlemini tamamlayın.");
            return;
        }

        ClearRouteValidationVisuals();
        var contract = RouteTenderListBox.SelectedItem as ContractDraftData;
        var contractor = RouteContractorListBox.SelectedItem as ContractorDraft;
        var routeNumber = RouteNumberTextBox.Text.Trim();
        var routeName = RouteNameTextBox.Text.Trim();
        var errors = new List<string>();

        if (contract is null) errors.Add("İhale / Sözleşme seçimi");
        if (contractor is null) errors.Add("Yüklenici firma seçimi");
        if (_editingRoute is not null && !_routes.Contains(_editingRoute))
        {
            ShowRouteValidation("Düzenlenen hat bulunamadı. Düzenlemeyi iptal edip yeni kayıt açın; işlem kaydedilmedi.");
            return;
        }
        if (contract is not null && contractor is not null && contractor.ProgramType != contract.ProgramType)
        {
            errors.Add("İhale ile yüklenicinin taşıma programı aynı olmalıdır");
            MarkInvalid(RouteContractorListBox);
        }
        if (_editingRoute is not null && contract is not null && _editingRoute.ProgramType != contract.ProgramType)
        {
            errors.Add("Kayıtlı hat farklı taşıma programına taşınamaz; diğer program için yeni hat açın");
            MarkInvalid(RouteTenderListBox);
        }
        if (routeNumber.Length == 0)
        {
            errors.Add("Hat No");
            MarkInvalid(RouteNumberTextBox);
        }
        if (string.IsNullOrWhiteSpace(routeName))
        {
            errors.Add("Hat Adı");
            MarkInvalid(RouteNameTextBox);
        }
        if (!TurkishMoneyInput.TryParseCalculationAmount(RouteDailyPriceTextBox.Text, out var routeDailyPrice) || routeDailyPrice < 0)
        {
            errors.Add("Taşıma Günlük Fiyatı");
            MarkInvalid(RouteDailyPriceTextBox);
        }
        if (!TurkishMoneyInput.TryParseCents(RouteContractAmountTextBox.Text, out var routeContractAmount) || routeContractAmount < 0)
        {
            errors.Add("Sözleşme Bedeli");
            MarkInvalid(RouteContractAmountTextBox);
        }
        if (!RouteContractDatePicker.SelectedDate.HasValue || !HasValidTenderDateText(RouteContractDatePicker))
        {
            errors.Add("Sözleşme Tarihi");
            MarkInvalid(RouteContractDatePicker);
        }
        var hasGuide = HasGuideStaff(contract?.ProgramType ?? TransportationProgramType.SpecialEducation);
        var guideDailyPrice = 0m;
        if (hasGuide)
        {
            if (!TurkishMoneyInput.TryParseCalculationAmount(RouteGuideDailyPriceTextBox.Text, out guideDailyPrice) || guideDailyPrice < 0)
            {
                errors.Add("Rehber Personel Günlük Fiyat");
                MarkInvalid(RouteGuideDailyPriceTextBox);
            }
        }
        if (errors.Count > 0)
        {
            ShowRouteValidation("Lütfen kırmızı işaretli alanları tamamlayın: " + string.Join(", ", errors) + ".");
            return;
        }

        if (!TryReadIncrease(contract!, routeDailyPrice, out var increase))
        {
            ShowRouteValidation("İş artışı için olur tarihi ve sayısı, daha yüksek günlük bedel, pozitif yıllık artış ve sözleşme içindeki yürürlük tarihini girin.");
            return;
        }

        var proposed = new RouteDraft(
            routeNumber,
            routeName,
            routeDailyPrice,
            hasGuide ? guideDailyPrice : 0m,
            _editingRoute?.TransportWorkDays ?? 0m,
            contract!.TenderNumber,
            OehsIdentityService.NormalizeIdentity(contractor!.TaxOrIdentityNumber),
            contractor.Name,
            contract.ContractNumber,
            contract.ProgramType,
            routeContractAmount,
            DateOnly.FromDateTime(RouteContractDatePicker.SelectedDate!.Value))
            { Increase = increase, ServiceChanges = _editingRoute?.ServiceChanges };

        var duplicate = _routes.FirstOrDefault(x =>
            x.ProgramType == proposed.ProgramType &&
            string.Equals(x.TenderNumber, proposed.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(x.ContractNumber, proposed.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(
                OehsIdentityService.NormalizeIdentity(x.ContractorTaxOrIdentityNumber),
                OehsIdentityService.NormalizeIdentity(proposed.ContractorTaxOrIdentityNumber),
                StringComparison.Ordinal) &&
            string.Equals(x.RouteNumber, proposed.RouteNumber, StringComparison.OrdinalIgnoreCase) &&
            !ReferenceEquals(x, _editingRoute));
        if (duplicate is not null)
        {
            MarkInvalid(RouteNameTextBox);
            ShowRouteValidation($"Bu hat zaten kayıtlı: {proposed.Name}. Listeden DÜZENLE düğmesini kullanın.");
            return;
        }

        var proposedRouteData = new RouteData(
            proposed.RouteNumber,
            proposed.Name,
            proposed.DailyPrice,
            proposed.GuideDailyPrice,
            proposed.TransportWorkDays,
            proposed.TenderNumber,
            proposed.ContractorTaxOrIdentityNumber,
            proposed.ContractNumber, proposed.ProgramType, proposed.ContractAmount, proposed.ContractDate);
        var existingRouteData = _routes
            .Where(x => !ReferenceEquals(x, _editingRoute))
            .Select(x => new RouteData(
                x.RouteNumber,
                x.Name,
                x.DailyPrice,
                x.GuideDailyPrice,
                x.TransportWorkDays,
                x.TenderNumber,
                x.ContractorTaxOrIdentityNumber,
                x.ContractNumber, x.ProgramType, x.ContractAmount, x.ContractDate))
            .ToArray();
        var ownerConflict = RouteAssignmentValidationService.FindOwnerConflict(
            existingRouteData,
            proposedRouteData);
        if (ownerConflict is not null)
        {
            var existingOwner = FindContractor(ownerConflict.ContractorTaxOrIdentityNumber, ownerConflict.ProgramType)?.Name;
            var ownerLabel = string.IsNullOrWhiteSpace(existingOwner)
                ? "başka bir yüklenici"
                : $"'{existingOwner}'";
            ShowRouteValidation(
                $"Aynı İKN ve Hat No farklı yüklenicilere atanamaz. İKN: {proposed.TenderNumber}, " +
                $"Hat No: {proposed.RouteNumber}; mevcut yüklenici: {ownerLabel}.");
            return;
        }

        var routesBeforeSave = _routes.ToArray();
        var historyBeforeSave = _progressHistory.ToArray();
        var editingRouteBeforeSave = _editingRoute;
        var routeDraftsBeforeSave = SavedHybridPaymentDrafts.ToArray();
        var hybridRouteKeysBeforeSave = _multiRouteDraftCache.ToArray();

        if (_editingRoute is null)
        {
            _routes.Add(proposed);
        }
        else
        {
            var old = _editingRoute;
            var index = _routes.IndexOf(old);
            if (index >= 0)
            {
                try
                {
                    var propagated = BuildRoutePropagation(old, proposed);
                    var proposedTargetPayment = _historyCorrectionTargetId is Guid targetId
                        ? propagated.FirstOrDefault(x => IsOperationPayment(x, targetId))
                        : null;
                    if (!ConfirmLiveHistoryCorrection("Hat bilgileri", proposedTargetPayment))
                        return;

                    RekeyHybridDrafts(old,proposed);
                    _routes[index] = proposed;
                    _progressHistory.Clear();
                    foreach (var item in propagated)
                        _progressHistory.Add(item);
                }
                catch (ProgressPaymentPropagationException ex)
                {
                    RouteStatusTextBlock.Text = $"Hat kaydedilmedi: {ex.Message}";
                    return;
                }
            }
            _editingRoute = null;
        }

        if (!SavePersistedData())
        {
            _routes.Clear();
            foreach (var item in routesBeforeSave) _routes.Add(item);
            _progressHistory.Clear();
            foreach (var item in historyBeforeSave) _progressHistory.Add(item);
            RestoreHybridDraftIdentitySnapshot(routeDraftsBeforeSave,hybridRouteKeysBeforeSave,routesBeforeSave);
            _editingRoute = editingRouteBeforeSave;
            RefreshViewsAfterPersistenceRollback();
            SetRouteEditorMode(editingRouteBeforeSave is not null);
            RouteStatusTextBlock.Text =
                "Hat kaydı diske yazılamadı. Bellekteki değişiklik geri alındı; form bilgileri korundu.";
            return;
        }

        _notifications.Publish(WorkspaceChange.RouteCommitted);
        UpdateProgressContractorAndRoutes(ProgressTenderListBox.SelectedItem as ContractDraftData, preserveSelection: false);
        UpdateOutputRoutesForContract(contract);
        RefreshViews(ScreenRegion.ContractSummary, ScreenRegion.HomeSummary);
        if (_historyCorrectionSection == HistoryCorrectionSection.Route)
            RefreshViewsAfterHistoryCorrection();
        ClearRouteButton_Click(sender, e);
        RouteStatusTextBlock.Text = $"Hat kaydedildi: {routeName}.";
    }



    internal IReadOnlyList<ProgressPaymentHistoryData> BuildRoutePropagation(RouteDraft oldRoute, RouteDraft updatedRoute)
    {
        var oldData = new RouteData(
            oldRoute.RouteNumber, oldRoute.Name, oldRoute.DailyPrice,
            oldRoute.GuideDailyPrice, oldRoute.TransportWorkDays,
            oldRoute.TenderNumber, oldRoute.ContractorTaxOrIdentityNumber, oldRoute.ContractNumber, oldRoute.ProgramType, oldRoute.ContractAmount, oldRoute.ContractDate);
        var newData = new RouteData(
            updatedRoute.RouteNumber, updatedRoute.Name, updatedRoute.DailyPrice,
            updatedRoute.GuideDailyPrice, updatedRoute.TransportWorkDays,
            updatedRoute.TenderNumber, updatedRoute.ContractorTaxOrIdentityNumber, updatedRoute.ContractNumber, updatedRoute.ProgramType, updatedRoute.ContractAmount, updatedRoute.ContractDate);

        var contractor = FindContractor(updatedRoute.ContractorTaxOrIdentityNumber, updatedRoute.ProgramType);
        var contractorSnapshot = contractor is null
            ? new Contractor(updatedRoute.ContractorName, updatedRoute.ContractorTaxOrIdentityNumber, ProgramType: updatedRoute.ProgramType)
            : new Contractor(
                contractor.Name,
                contractor.TaxOrIdentityNumber,
                contractor.Address,
                contractor.Phone,
                contractor.Email,
                contractor.BankAccountNumber,
                contractor.ContactPerson,
                contractor.ProgramType,
                contractor.VatExempt);

        return ProgressPaymentPropagationService.RecalculateForRouteChange(
            _progressHistory.ToArray(), oldData, newData, contractorSnapshot, _calculationConstants);
    }



    internal void ShowRouteValidation(string message)
    {
        RouteValidationMessageTextBlock.Text = message;
        RouteValidationBanner.Visibility = Visibility.Visible;
        RouteStatusTextBlock.Text = "İşlem tamamlanamadı; yukarıdaki açıklamayı kontrol edin.";
        RouteStatusTextBlock.Foreground = System.Windows.Media.Brushes.LightSteelBlue;
    }



    internal void ClearRouteValidationVisuals()
    {
        RouteStatusTextBlock.Foreground = System.Windows.Media.Brushes.LightSteelBlue;
        foreach (var control in new Control[]
        {
            RouteNumberTextBox,
            RouteNameTextBox,
            RouteDailyPriceTextBox,
            RouteContractAmountTextBox,
            RouteContractDatePicker,

            RouteGuideDailyPriceTextBox
        })
            ClearInvalid(control);
        ClearInvalid(RouteTenderListBox);
        ClearInvalid(RouteContractorListBox);

        RouteValidationBanner.Visibility = Visibility.Collapsed;
        RouteValidationMessageTextBlock.Text = string.Empty;
    }



    internal void RemoveRouteButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            ShowRouteValidation("Arşiv düzeltmesi sürerken kayıtlı hat silinemez. Önce düzenlemeyi tamamlayın veya iptal edin.");
            return;
        }
        if (sender is not Button { Tag: RouteDraft route })
            return;

        var historyCount = CountRouteHistoryReferences(route);

        if (historyCount > 0)
        {
            ShowRouteValidation($"Bu hat için {historyCount} hakediş kaydı bulunduğu için hat silinmedi.");
            return;
        }

        var result = NightMessageBox.Show(
            $"'{route.RouteNumber} — {route.Name}' hattı silinsin mi? Bu işlem geri alınamaz.",
            "Hat Kaydını Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;

        RemoveRouteAfterConfirmation(route);
    }



    internal void RemoveRouteAfterConfirmation(RouteDraft route)
    {
        var index = _routes.IndexOf(route);
        if (index < 0) return;
        var routesBefore = _routes.ToArray();
        var draftsBefore = SavedHybridPaymentDrafts.ToArray();
        var cacheBefore = _multiRouteDraftCache.ToArray();
        var wasEditing = ReferenceEquals(_editingRoute, route);
        var key = HybridRouteKey(route);
        _routes.RemoveAt(index);
        SavedHybridPaymentDrafts.RemoveAll(draft => draft.RouteKey == key);
        _multiRouteDraftCache.Remove(key);

        if (!SavePersistedData(showErrorDialog: false))
        {
            _routes.Insert(index, route);
            RestoreHybridDraftIdentitySnapshot(draftsBefore, cacheBefore, routesBefore);
            RefreshViewsAfterPersistenceRollback();
            ShowRouteValidation($"Hat silinemedi: {route.RouteNumber}; disk kaydı başarısız, hat ve taslakları geri alındı.");
            return;
        }

        if (wasEditing) ClearRouteButton_Click(this, new RoutedEventArgs());
        _notifications.Publish(WorkspaceChange.RouteCommitted);
        UpdateProgressContractorAndRoutes(ProgressTenderListBox.SelectedItem as ContractDraftData);
        UpdateOutputRoutesForContract(OutputTenderListBox.SelectedItem as ContractDraftData);
        UpdateHomeSummaryView();
        RouteStatusTextBlock.Text = $"Hat silindi: {route.RouteNumber}.";
    }



    internal void EditRouteButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveEditing)
        {
            ShowRouteValidation("Arşiv düzeltmesi sürüyor. Önce değişiklikleri kaydedin veya düzenlemeyi iptal edin.");
            return;
        }
        if (sender is not System.Windows.Controls.Button { Tag: RouteDraft route })
            return;
        ClearArchiveCorrectionState();
        ResetRouteDateValidation();
        ClearRouteValidationVisuals();

        _editingRoute = route;
        SetRouteEditorMode(true);
        var contract = FindContract(route.TenderNumber, route.ContractNumber, route.ProgramType);
        var contractor = FindContractor(route.ContractorTaxOrIdentityNumber, route.ProgramType);

        _suppressSelectionEvents = true;
        try
        {
            RouteTenderListBox.SelectedItem = contract;
            RouteContractorListBox.ItemsSource = contractor is null ? Array.Empty<ContractorDraft>() : new[] { contractor };
            RouteContractorListBox.SelectedItem = contractor;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        RouteNumberTextBox.Text = route.RouteNumber;
        FillIncrease(route.Increase);
        RouteNameTextBox.Text = route.Name;
        RouteDailyPriceTextBox.Text = FormatCalculationInput(route.DailyPrice);
        RouteContractAmountTextBox.Text = FormatCalculationInput(route.ContractAmount ?? 0m);
        RouteContractDatePicker.SelectedDate = route.ContractDate?.ToDateTime(TimeOnly.MinValue);
        RouteGuideDailyPriceTextBox.Text = FormatCalculationInput(route.GuideDailyPrice);
        ApplyRouteProgramFields(route.ProgramType);
        RouteSelectedTenderTextBlock.Text = contract is null ? "İhale bulunamadı" : $"İKN: {contract.TenderNumber}";
        RouteSelectedContractorTextBlock.Text = contractor is null ? "Yüklenici bulunamadı" : $"Yüklenici: {contractor.Name}";
        RouteStatusTextBlock.Text = $"Düzenleme modu: İKN {route.TenderNumber} / Hat {route.RouteNumber}. DÜZENLE ile kaydedin.";
    }



    internal void CancelRouteEditButton_Click(object sender, RoutedEventArgs e)
    {
        var archiveCorrection = IsArchiveCorrectionFor(ArchiveCorrectionSection.Route);
        ClearArchiveCorrectionState();
        _editingRoute = null;
        ClearRouteEditorFields();
        SetRouteEditorMode(false);
        if (archiveCorrection)
        {
            NavigateToArchives();
            return;
        }
        RouteStatusTextBlock.Text = "Hat düzenlemesi iptal edildi; kayıt değiştirilmedi.";
    }



    internal void ClearRouteButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        _editingRoute = null;
        RouteNumberTextBox.IsReadOnly = false;
        ClearRouteEditorFields();
        // Keep the chosen tender/contractor filters so the saved route remains
        // visible in the saved-record list; only the entry fields are reset.
        RefreshViews(ScreenRegion.Routes, ScreenRegion.RouteSummary);
        SetRouteEditorMode(false);
    }



    internal void UpdateRouteSummary()
    {
        RefreshRoutePanelList();
    }


    internal void RouteSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized && !_suppressSelectionEvents) UpdateRouteListView();
    }



    internal void RefreshRoutePanelList()
    {
        var contract = RouteTenderListBox.SelectedItem as ContractDraftData;
        var firm = RouteContractorListBox.SelectedItem as ContractorDraft;
        var scope = _routes.Where(route => contract is not null && IsRouteForContract(route, contract)).ToArray();
        var search = RouteSearchTextBox.Text.Trim();
        var shown = scope.Where(route => (firm is null ||
                OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber) == OehsIdentityService.NormalizeIdentity(firm.TaxOrIdentityNumber)) &&
            (search.Length == 0 || route.RouteNumber.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                PanelSearchCulture.CompareInfo.IndexOf(route.Name, search, CompareOptions.IgnoreCase) >= 0 ||
                PanelSearchCulture.CompareInfo.IndexOf(route.ContractorName, search, CompareOptions.IgnoreCase) >= 0))
            .OrderBy(route => route.RouteNumber, PanelNameComparer).ThenBy(route => route.Name, PanelNameComparer).ToArray();
        RoutesListBox.ItemsSource = shown;
        RouteCountTextBlock.Text = $"{shown.Length} / {scope.Length} hat";
        RouteListEmptyBorder.Visibility = shown.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        RouteListEmptyTextBlock.Text = contract is null ? "Hatları görmek ve yeni hat eklemek için önce ihale seçin."
            : scope.Length == 0 ? "Bu ihalede henüz hat yok. Yükleniciyi seçip hat bilgilerini kaydedin."
            : "Seçili yükleniciye veya aramanıza uygun hat bulunamadı.";
    }



    internal void RouteDate_InvalidInput(object? sender, DatePickerDateValidationErrorEventArgs e)
    {
        if (sender is not DatePicker picker) return;
        e.ThrowException = false;
        picker.SetValue(InvalidTenderDateInputProperty, true);
        picker.SelectedDate = null;
        MarkInvalid(picker);
        ShowRouteValidation("Geçerli bir sözleşme tarihi girin veya takvimden seçin; hatalı tarih düzeltilmeden kayıt yapılmaz.");
    }



    internal void ResetRouteDateValidation() => RouteContractDatePicker.SetValue(InvalidTenderDateInputProperty, false);




    internal void ClearRouteEditorFields()
    {
        RouteNumberTextBox.Clear(); RouteNameTextBox.Clear(); RouteDailyPriceTextBox.Clear();
        FillIncrease(null);
        RouteContractAmountTextBox.Clear(); RouteGuideDailyPriceTextBox.Clear();
        RouteContractDatePicker.Text = string.Empty; RouteContractDatePicker.SelectedDate = null;
        ResetRouteDateValidation();
        ClearRouteValidationVisuals();
    }



    internal int CountRouteHistoryReferences(RouteDraft route) => _progressHistory.Count(payment =>
        payment.Input.ProgramType == route.ProgramType &&
        string.Equals(payment.TenderNumber, route.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(payment.ContractNumber, route.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(payment.RouteNumber, route.RouteNumber, StringComparison.OrdinalIgnoreCase) &&
        OehsIdentityService.NormalizeIdentity(payment.ContractorTaxOrIdentityNumber) == OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber));



    internal void UpdateRouteContractorSelector(ContractDraftData? contract)
    {
        _suppressSelectionEvents = true;
        try
        {
            RouteContractorListBox.ItemsSource = contract is null
                ? Array.Empty<ContractorDraft>()
                : _contractors.Where(x => x.ProgramType == contract.ProgramType).ToArray();
            RouteContractorListBox.SelectedIndex = -1;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateRouteProgramTypeFields(contract);
        UpdateRouteListView();
        RouteSelectedTenderTextBlock.Text = contract is null ? "İhale: seçilmedi" : $"İhale: {contract.TenderNumber}";
        RouteSelectedContractorTextBlock.Text = "Yüklenici: firma seçilmemiş";
    }



    internal void UpdateRouteListView()
    {
        RefreshContractWorkNameDisplays();
        RefreshRoutePanelList();
    }


internal void ResetRoutePresentation()
{
        AddRouteButton.Content = "HAT EKLE";
        CancelRouteEditButton.Visibility = Visibility.Collapsed;
        ClearRouteButton.IsEnabled = true;
        ClearRouteButton.Visibility = Visibility.Visible;
        RouteEditorTitleTextBlock.Text = "YENİ HAT";
        RouteEditorSubtitleTextBlock.Text = "Hat bilgilerini girin";
        RouteSelectionCard.Visibility = Visibility.Visible;
        RouteNumberTextBox.IsReadOnly = false;


}

    internal RoutesEditorInput ReadCorrectionInput()=>new(
        new EditorFieldValue(RouteNumberTextBox.Text),
        new EditorFieldValue(RouteNameTextBox.Text),
        new EditorFieldValue(RouteDailyPriceTextBox.Text),
        new EditorFieldValue(RouteContractAmountTextBox.Text),
        new EditorFieldValue(RouteGuideDailyPriceTextBox.Text),
        new EditorFieldValue(RouteContractDatePicker.Text,SelectedDate:RouteContractDatePicker.SelectedDate,IsDateValid:HasValidTenderDateText(RouteContractDatePicker)));
    internal void ClearArchivedRouteInputs() { _editingRoute=null;RouteNumberTextBox.Clear();RouteNameTextBox.Clear();RouteGuideDailyPriceTextBox.Clear();ClearRouteValidationVisuals();
RouteStatusTextBlock.Text="Arşiv hattı güncellendi; giriş alanları temizlendi."; }
    internal IEnumerable<string?> ReadOpenDefinitionFields()=>new[]{RouteNumberTextBox.Text,RouteNameTextBox.Text};

    internal void RouteServiceChanges_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: RouteDraft route } action || IsArchiveEditing || _editingRoute is not null)
            return;
        var index = _routes.IndexOf(route);
        var contract = FindContract(route.TenderNumber, route.ContractNumber, route.ProgramType);
        if (index < 0 || contract is null) return;

        var routeData = ToRouteData(route);
        var identity = OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber);
        var candidates = _routes.Select((item, position) => (Item: item, Position: position))
            .Where(candidate => candidate.Position == index || (identity.Length > 0 &&
                candidate.Item.ProgramType == route.ProgramType && IsRouteForContract(candidate.Item, contract) &&
                OehsIdentityService.NormalizeIdentity(candidate.Item.ContractorTaxOrIdentityNumber) == identity))
            .OrderBy(candidate => candidate.Item.RouteNumber, PanelNameComparer)
            .ToDictionary(candidate => ToRouteData(candidate.Item), candidate => candidate.Position);
        var extension = action.CommandParameter as string == "Extension";
        var dialog = new RouteServiceChangesWindow(routeData, contract, extension, candidates.Keys.ToArray()) { Owner = View };
        if (dialog.ShowDialog() != true) return;

        var changes = dialog.BatchResult ??
            new Dictionary<RouteData, IReadOnlyList<RouteServiceChange>> { [routeData] = dialog.Result };
        var updates = changes.Select(change =>
        {
            var position = candidates[change.Key];
            return (Position: position, Original: _routes[position], Changes: change.Value);
        }).ToArray();
        foreach (var update in updates)
            _routes[update.Position] = update.Original with { ServiceChanges = update.Changes };

        if (!SavePersistedData())
        {
            foreach (var update in updates)
                _routes[update.Position] = update.Original;
            RefreshViewsAfterPersistenceRollback();
            return;
        }

        _notifications.Publish(WorkspaceChange.RouteCommitted);
        RefreshRoutePanelList();
        UpdateProgressContractorAndRoutes(ProgressTenderListBox.SelectedItem as ContractDraftData);
        var title = extension ? "Süre uzatımı" : "Artış";
        RouteStatusTextBlock.Text = $"{title} kayıtları {updates.Length} hat için kaydedildi.";
    }

    private void FillIncrease(RouteIncrease? increase)
    {
        _view.RouteIncreaseCheckBox.IsChecked = increase is not null;
        _view.IncreaseApprovalDatePicker.SelectedDate = increase?.ApprovalDate.ToDateTime(TimeOnly.MinValue);
        _view.IncreaseApprovalNumberTextBox.Text = increase?.ApprovalNumber ?? string.Empty;
        _view.IncreaseApprovalAuthorityTextBox.Text = increase?.ApprovalAuthority ?? string.Empty;
        _view.IncreaseDailyPriceTextBox.Text = increase is null ? "" : TurkishMoneyInput.Format(increase.DailyPrice);
        _view.IncreaseAnnualTextBox.Text = increase is null ? "" : TurkishMoneyInput.Format(increase.AnnualIncrease);
        _view.IncreaseEffectiveDatePicker.SelectedDate = increase?.EffectiveDate.ToDateTime(TimeOnly.MinValue);
    }

    private bool TryReadIncrease(ContractDraftData contract, decimal originalDailyPrice, out RouteIncrease? increase)
    {
        increase = null;
        if (_view.RouteIncreaseCheckBox.IsChecked != true) return true;

        var number = _view.IncreaseApprovalNumberTextBox.Text.Trim();
        if (_view.IncreaseApprovalDatePicker.SelectedDate is not { } approval ||
            _view.IncreaseEffectiveDatePicker.SelectedDate is not { } effective ||
            number.Length == 0 ||
            !TurkishMoneyInput.TryParseCalculationAmount(_view.IncreaseDailyPriceTextBox.Text, out var price) ||
            price <= originalDailyPrice ||
            !TurkishMoneyInput.TryParseCents(_view.IncreaseAnnualTextBox.Text, out var annual) || annual <= 0m)
            return false;

        var effectiveDate = DateOnly.FromDateTime(effective);
        if (effectiveDate < contract.StartDate || effectiveDate > contract.EffectiveEndDate) return false;
        var authority = _view.IncreaseApprovalAuthorityTextBox.Text.Trim();
        increase = new RouteIncrease(DateOnly.FromDateTime(approval), number, price, annual, effectiveDate,
            authority.Length == 0 ? null : authority);
        return true;
    }
}
