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
/// <summary>Archive creation/restore transactions; record listing and editor state rendering are separate capabilities.</summary>
internal sealed class ArchiveActionsController
{
    private readonly IArchiveActionsView _view;
    private readonly IArchiveActionsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal ArchiveActionsCapabilities Capabilities {private get;set;}=null!;
    internal ArchiveActionsController(IArchiveActionsView view,IArchiveActionsState state,WorkspaceNotifications notifications)
    {_view=view;_state=state;_notifications=notifications;}
    private Window View=>_view.Owner;



    internal void ArchiveCurrentProgressButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsArchiveCorrectionFor(ArchiveCorrectionSection.ProgressPayment) &&
            _editingArchiveSnapshot is not null &&
            !string.IsNullOrWhiteSpace(_editingArchiveSourcePath))
        {
            SaveArchiveCorrectionSnapshot(_editingArchiveSnapshot, "Arşiv");
            return;
        }

        var item = GetLastCalculatedProgress();
        if (item is null)
        {
            NightMessageBox.Show("Arşivlenecek tamamlanmış bir hakediş bulunamadı. Önce HAKEDİŞ HESAPLA/KAYDET düğmesine basın.", "TEHYS",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        // Multi-route calculations share an exact CreatedAt, contract, period and
        // payment number. Archive every route snapshot in one click, independently.
        var batch = _progressHistory
            .Where(x => item.BatchId.HasValue
                ? x.BatchId == item.BatchId
                : x.CreatedAt == item.CreatedAt &&
                  string.Equals(x.TenderNumber, item.TenderNumber, StringComparison.OrdinalIgnoreCase) &&
                  string.Equals(x.ContractNumber, item.ContractNumber, StringComparison.OrdinalIgnoreCase) &&
                  x.ProgressPaymentNumber == item.ProgressPaymentNumber &&
                  x.PeriodDate == item.PeriodDate &&
                  x.Input.ProgramType == item.Input.ProgramType)
            .OrderBy(x => x.RouteNumber, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (batch.Length == 0)
            batch = new[] { item };

        var archiveResult = ProgressPaymentArchiveBatchService.Execute(
            batch,
            payment =>
            {
                if (TryArchiveProgressItem(payment, out var path, out _))
                    return (Success: true, Path: (string?)path, Error: (string?)null);

                return (Success: false, Path: (string?)null,
                    Error: $"Hat {payment.RouteNumber}: arşiv kaydı oluşturulamadı.");
            },
            path => File.Delete(path));

        if (!archiveResult.Success)
        {
            ArchiveStatusTextBlock.Text = archiveResult.RollbackFailures.Count == 0
                ? "ARŞİV İŞLEMİ GERİ ALINDI"
                : "KISMİ ARŞİV HATASI";

            if (archiveResult.RollbackFailures.Count > 0)
            {
                var rollbackDetails = string.Join(Environment.NewLine, archiveResult.RollbackFailures);
                var rollbackMessage = "Çoklu hat arşivleme tamamlanamadı. Bazı yeni dosyalar geri alınamadı; lütfen arşiv klasörünü kontrol edin."
                    + Environment.NewLine + rollbackDetails;
                CalculationStatusTextBlock.Text = rollbackMessage;
                NightMessageBox.Show(rollbackMessage, "OEHS — Arşiv Geri Alma Uyarısı",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                CalculationStatusTextBlock.Text =
                    "Çoklu hat arşivleme tamamlanamadı. Bu işlemde oluşturulan önceki arşiv dosyaları geri alındı.";
            }

            UpdateArchiveView();
            return;
        }

        var archivedPaths = archiveResult.WrittenPaths.ToList();

        _lastCalculatedHistoryId = null;
        UpdateArchiveView();
        NavigateToArchives();

        var routeSummary = string.Join(", ", batch.Select(x => x.RouteNumber).Where(x => !string.IsNullOrWhiteSpace(x)));
        var batchTitle = item.BatchDisplayName ?? $"Hakediş No {item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}";
        var message = batch.Length == 1
            ? $"{batchTitle} arşive eklendi.\n\n{Path.GetFileName(archivedPaths[0])}"
            : $"{batch.Length} hatlık aylık kayıt arşivlendi.\n{batchTitle}\nHatlar: {routeSummary}\n\nHat ayrıntıları arşivde korunmuştur. Resmî çıktılar seçili hatların toplamıyla tek belge takımı olarak hazırlanır.";
        ArchiveStatusTextBlock.Text = "ARŞİV OLUŞTURULDU";
        ClearProgressEntryFields();
        SetProgressEditorMode(false);
        CalculationStatusTextBlock.Text = message;
        NightMessageBox.Show(message, "OEHS — Arşiv Bilgisi", MessageBoxButton.OK, MessageBoxImage.Information);
        _editingArchiveSourcePath = null;
    }

    private System.Windows.Controls.TextBlock ArchiveStatusTextBlock => _view.ArchiveStatusTextBlock;

    private void BeginProgressHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginProgressHistoryEdit(item);

    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;

    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();

    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);

    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);

    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);

    private ProgressPaymentHistoryData? GetLastCalculatedProgress() => Capabilities.GetLastCalculatedProgress();

    private bool HasLegacyContractVatExemption(string taxOrIdentityNumber, TransportationProgramType programType) => Capabilities.HasLegacyContractVatExemption(taxOrIdentityNumber, programType);

    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);




    internal void LoadArchiveButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ArchiveRow row })
            return;

        var chosen=ChooseArchiveMember(row);
        if(chosen is null)return;
        row=chosen;

        if (sender is Button loadButton &&
            string.Equals(loadButton.Content?.ToString(), "ÇAĞIR", StringComparison.OrdinalIgnoreCase))
        {
            ClearArchiveCorrectionState();
        }

        ProgressPaymentArchive archive;
        try
        {
            archive = ProgressPaymentArchiveStore.Load(row.FullPath);
        }
        catch (ProgressPaymentArchiveException ex)
        {
            NightMessageBox.Show(ex.Message, "TEHYS", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var contractsBeforeRestore = _contracts.ToArray();
            var contractorsBeforeRestore = _contractors.ToArray();
            var routesBeforeRestore = _routes.ToArray();
            var historyBeforeRestore = _progressHistory.ToArray();

            var currentData = new OehsApplicationData(
                _contracts.FirstOrDefault(),
                _routes.Select(x => new RouteData(
                    x.RouteNumber,
                    x.Name,
                    x.DailyPrice,
                    x.GuideDailyPrice,
                    x.TransportWorkDays,
                    x.TenderNumber,
                    x.ContractorTaxOrIdentityNumber,
                    x.ContractNumber, x.ProgramType, x.ContractAmount, x.ContractDate, x.Increase, x.ServiceChanges)).ToArray(),
                _contractors.Select(x => new Contractor(
                    x.Name,
                    OehsIdentityService.NormalizeIdentity(x.TaxOrIdentityNumber),
                    x.Address,
                    x.Phone,
                    x.Email,
                    x.BankAccountNumber,
                    x.ContactPerson,
                    x.ProgramType,
                    x.VatExempt)).ToArray(),
                _progressHistory.ToArray(),
                _contracts.ToArray());

            var restored = ProgressPaymentArchiveRestoreService.Restore(currentData, archive);

            _contracts.Clear();
            foreach (var contract in restored.Data.Contracts ?? Array.Empty<ContractDraftData>())
                _contracts.Add(contract);

            _contractors.Clear();
            foreach (var contractor in restored.Data.Contractors ?? Array.Empty<Contractor>())
                _contractors.Add(new ContractorDraft(
                    contractor.Name,
                    OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber),
                    contractor.Address,
                    contractor.Phone,
                    contractor.Email,
                    contractor.BankAccountNumber,
                    contractor.ContactPerson,
                    contractor.ProgramType,
                    contractor.VatExempt ?? HasLegacyContractVatExemption(contractor.TaxOrIdentityNumber, contractor.ProgramType)));

            _routes.Clear();
            foreach (var route in restored.Data.Routes ?? Array.Empty<RouteData>())
            {
                var contractor = FindContractor(route.ContractorTaxOrIdentityNumber, route.ProgramType);
                _routes.Add(new RouteDraft(
                    route.RouteNumber,
                    route.Name,
                    route.DailyPrice,
                    route.GuideDailyPrice,
                    route.TransportWorkDays,
                    route.TenderNumber,
                    OehsIdentityService.NormalizeIdentity(route.ContractorTaxOrIdentityNumber),
                    contractor?.Name ?? archive.Contractor.Name,
                    route.ContractNumber,
                    route.ProgramType,
                    route.ContractAmount ?? FindContract(route.TenderNumber, route.ContractNumber, route.ProgramType)?.ContractAmount,
                    route.ContractDate ?? FindContract(route.TenderNumber, route.ContractNumber, route.ProgramType)?.ContractDate)
                    { Increase = route.Increase, ServiceChanges = route.ServiceChanges });
            }

            _progressHistory.Clear();
            foreach (var item in restored.Data.ProgressPayments ?? Array.Empty<ProgressPaymentHistoryData>())
                _progressHistory.Add(item);

            if (!SavePersistedData())
            {
                RestoreLiveDataCollections(
                    contractsBeforeRestore,
                    contractorsBeforeRestore,
                    routesBeforeRestore,
                    historyBeforeRestore);
                RefreshViewsAfterPersistenceRollback();
                NightMessageBox.Show(
                    "Arşiv dosyası okundu ancak aktif OEHS verisi diske kaydedilemedi. Birleştirme geri alındı; mevcut aktif kayıtlar korundu.",
                    "OEHS — Arşiv Geri Yükleme Tamamlanamadı",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Refresh master lists before selecting the editor context. Refreshing
            // afterwards clears its contractor, route and period selections.
            RefreshViews(ScreenRegion.ContractSelection, ScreenRegion.History, ScreenRegion.Archives, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
            BeginProgressHistoryEdit(archive.ProgressPayment);
            _lastCalculatedHistoryId = archive.ProgressPayment.Id;

            CalculationStatusTextBlock.Text =
                restored.AddedAnything
                    ? $"Arşiv çağrıldı ve aktif veriyle birleştirildi. {restored.Message} Kaydetmeden önce ön kontrol yapılacaktır."
                    : $"Arşiv çağrıldı. {restored.Message} Kaydetmeden önce ön kontrol yapılacaktır.";
        }
        catch (Exception ex) when (ex is ProgressPaymentArchiveException or IOException or UnauthorizedAccessException)
        {
            NightMessageBox.Show($"Arşiv geri yüklenemedi.\n\n{ex.Message}", "TEHYS", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }




    internal void OpenArchiveFolderButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: ArchiveRow row })
            return;

        var folder = Path.GetDirectoryName(row.FullPath);
        OpenRecordsFolder(folder, archive: true);
    }

    private void RefreshViews(params ScreenRegion[] views)=>_notifications.Refresh(views);

    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();

    private void RestoreLiveDataCollections(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history) => Capabilities.RestoreLiveDataCollections(contracts, contractors, routes, history);

    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);

    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);

    private void SetProgressEditorMode(bool editing, bool archiveCorrection = false) => Capabilities.SetProgressEditorMode(editing, archiveCorrection);




    internal bool TryArchiveProgressItem(
        ProgressPaymentHistoryData item,
        out string archivePath,
        out int revision)
    {
        archivePath = string.Empty;
        revision = 0;

        var contract = FindContract(item.TenderNumber, item.ContractNumber, item.Input.ProgramType);
        var route = _routes.FirstOrDefault(x =>
            string.Equals(
                OehsIdentityService.BuildRouteKey(
                    x.TenderNumber, x.RouteNumber, x.ContractorTaxOrIdentityNumber, x.ContractNumber, x.ProgramType),
                OehsIdentityService.BuildRouteKey(
                    item.TenderNumber ?? string.Empty, item.RouteNumber ?? string.Empty,
                    item.ContractorTaxOrIdentityNumber ?? string.Empty, item.ContractNumber ?? string.Empty,
                    item.Input.ProgramType),
                StringComparison.Ordinal));

        var contractor = route is null
            ? FindContractor(item.ContractorTaxOrIdentityNumber ?? string.Empty, item.Input.ProgramType)
            : FindContractor(route.ContractorTaxOrIdentityNumber, route.ProgramType);
        if (contract is null || route is null || contractor is null)
        {
            NightMessageBox.Show($"Hat {item.RouteNumber}: arşiv için ihale, hat ve yüklenici snapshot'ı çözümlenemedi. Kaydı kontrol edin.",
                "TEHYS", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        var routeData = new RouteData(
            route.RouteNumber, route.Name, route.DailyPrice, route.GuideDailyPrice, route.TransportWorkDays, route.TenderNumber,
            route.ContractorTaxOrIdentityNumber, route.ContractNumber, route.ProgramType, route.ContractAmount, route.ContractDate, route.Increase, route.ServiceChanges);

        var prior = _progressHistory
            .Where(x => x.Input.ProgramType == item.Input.ProgramType)
            .Where(x => string.Equals(
                OehsIdentityService.BuildRouteKey(
                    x.TenderNumber ?? string.Empty, x.RouteNumber ?? string.Empty,
                    x.ContractorTaxOrIdentityNumber ?? string.Empty, x.ContractNumber ?? string.Empty,
                    x.Input.ProgramType),
                OehsIdentityService.BuildRouteKey(
                    route.TenderNumber, route.RouteNumber, route.ContractorTaxOrIdentityNumber,
                    route.ContractNumber, route.ProgramType),
                StringComparison.Ordinal))
            .Where(x => x.Id != item.Id)
            .Where(x => x.PeriodDate.HasValue && (!item.PeriodDate.HasValue || x.PeriodDate.Value < item.PeriodDate.Value))
            .OrderBy(x => x.PeriodDate)
            .ThenBy(x => x.CreatedAt)
            .ToArray();

        var archive = new ProgressPaymentArchive(
            "1.0", 1, DateTime.UtcNow, "ActiveRecord", contract,
            new Contractor(
                contractor.Name,
                OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber),
                contractor.Address, contractor.Phone, contractor.Email,
                contractor.BankAccountNumber, contractor.ContactPerson, contractor.ProgramType, contractor.VatExempt),
            routeData, item, prior,
            OehsFileNameService.BuildProgressPdfFileName(
                item.TenderNumber ?? string.Empty, item.ContractNumber ?? string.Empty,
                route.RouteNumber, item.ProgressPaymentNumber ?? 1,
                item.PeriodDate ?? DateOnly.FromDateTime(DateTime.Today)),
            ProgressPaymentReportService.RequiredDocumentNames);

        try
        {
            archivePath = _archiveStore.Save(archive);
            revision = ExtractArchiveRevision(archivePath);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ProgressPaymentArchiveException)
        {
            ArchiveStatusTextBlock.Text = "ARŞİV HATASI";
            CalculationStatusTextBlock.Text = $"Hat {item.RouteNumber}: {ex.Message}";
            NightMessageBox.Show(CalculationStatusTextBlock.Text, "OEHS — Arşiv Hatası",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }

    private ProgressPaymentArchiveStore _archiveStore {get=>_state._archiveStore;}

    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}

    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}

    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}

    private string? _editingArchiveSourcePath {get=>_state._editingArchiveSourcePath;set=>_state._editingArchiveSourcePath=value;}

    private Guid? _lastCalculatedHistoryId {get=>_state._lastCalculatedHistoryId;set=>_state._lastCalculatedHistoryId=value;}

    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}

    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}

    private ArchiveRow? ChooseArchiveMember(ArchiveRow row) => Capabilities.ChooseArchiveMember(row);
    private void NavigateToArchives() => Capabilities.NavigateToArchives();
    private void OpenRecordsFolder(string? folder, bool archive) => Capabilities.OpenRecordsFolder(folder, archive);
    private void UpdateArchiveView() => Capabilities.UpdateArchiveView();
}
