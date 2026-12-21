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
internal sealed class RecordsController
{
    private readonly IRecordsView _view;
    private readonly IRecordsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal RecordsCapabilities Capabilities {private get;set;}=null!;
    internal RecordsController(IRecordsView view,IRecordsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock ArchiveCountTextBlock => _view.ArchiveCountTextBlock;
    private System.Windows.Controls.Border ArchiveEmptyStateBorder => _view.ArchiveEmptyStateBorder;
    private System.Windows.Controls.TextBlock ArchiveFilterSummary => _view.ArchiveFilterSummary;
    private System.Windows.Controls.TextBox ArchiveFirmFilter => _view.ArchiveFirmFilter;
    private System.Windows.Controls.DataGrid ArchiveItemsControl => _view.ArchiveItemsControl;
    private System.Windows.Controls.ComboBox ArchiveMonthFilter => _view.ArchiveMonthFilter;
    private System.Windows.Controls.TextBox ArchiveSearchBox => _view.ArchiveSearchBox;
    private System.Windows.Controls.CheckBox ArchiveShowRevisions => _view.ArchiveShowRevisions;
    private System.Windows.Controls.ComboBox ArchiveStatusFilter => _view.ArchiveStatusFilter;
    private System.Windows.Controls.TextBlock ArchiveStatusTextBlock => _view.ArchiveStatusTextBlock;
    private System.Windows.Controls.TextBox ArchiveTenderFilter => _view.ArchiveTenderFilter;
    private System.Windows.Controls.TextBlock CalculationStatusTextBlock => _view.CalculationStatusTextBlock;
    private System.Windows.Controls.TextBlock HistoryCountTextBlock => _view.HistoryCountTextBlock;
    private System.Windows.Controls.Border HistoryEmptyStateBorder => _view.HistoryEmptyStateBorder;
    private System.Windows.Controls.TextBlock HistoryFilterSummary => _view.HistoryFilterSummary;
    private System.Windows.Controls.TextBox HistoryFirmFilter => _view.HistoryFirmFilter;
    private System.Windows.Controls.DataGrid HistoryItemsControl => _view.HistoryItemsControl;
    private System.Windows.Controls.ComboBox HistoryMonthFilter => _view.HistoryMonthFilter;
    private System.Windows.Controls.TextBlock HistoryNetTotalTextBlock => _view.HistoryNetTotalTextBlock;
    private System.Windows.Controls.TextBlock HistoryOperationStatusTextBlock => _view.HistoryOperationStatusTextBlock;
    private System.Windows.Controls.TextBox HistorySearchBox => _view.HistorySearchBox;
    private System.Windows.Controls.ComboBox HistoryStatusFilter => _view.HistoryStatusFilter;
    private System.Windows.Controls.TextBox HistoryTenderFilter => _view.HistoryTenderFilter;
    private System.Windows.Controls.ComboBox RecordsProgramComboBox => _view.RecordsProgramComboBox;
    private System.Windows.Controls.TabControl RecordsTabs => _view.RecordsTabs;
    private ArchiveCorrectionSection _archiveCorrectionSection {get=>_state._archiveCorrectionSection;set=>_state._archiveCorrectionSection=value;}
    private ObservableCollection<ArchiveRow> _archiveRows {get=>_state._archiveRows;}
    private ProgressPaymentArchiveStore _archiveStore {get=>_state._archiveStore;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private ProgressPaymentArchive? _editingArchiveSnapshot {get=>_state._editingArchiveSnapshot;set=>_state._editingArchiveSnapshot=value;}
    private string? _editingArchiveSourcePath {get=>_state._editingArchiveSourcePath;set=>_state._editingArchiveSourcePath=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private TransportationProgramType? _historyOperationProgram {get=>_state._historyOperationProgram;set=>_state._historyOperationProgram=value;}
    private ObservableCollection<HistoryRow> _historyRows {get=>_state._historyRows;}
    private Guid? _lastCalculatedHistoryId {get=>_state._lastCalculatedHistoryId;set=>_state._lastCalculatedHistoryId=value;}
    private bool _operationsReady {get=>_state._operationsReady;set=>_state._operationsReady=value;}
    private Guid? _periodEditingId {get=>_state._periodEditingId;set=>_state._periodEditingId=value;}
    private ProgressPaymentInput? _periodEditingInput {get=>_state._periodEditingInput;set=>_state._periodEditingInput=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private void BeginProgressHistoryEdit(ProgressPaymentHistoryData item) => Capabilities.BeginProgressHistoryEdit(item);
    private void ClearArchiveCorrectionState() => Capabilities.ClearArchiveCorrectionState();
    private void ClearLiveHistoryCorrectionContext() => Capabilities.ClearLiveHistoryCorrectionContext();
    private void ClearProgressEntryFields(bool clearTenderSelection = true) => Capabilities.ClearProgressEntryFields(clearTenderSelection);
    private void EditProgressWithTarget(ProgressPaymentHistoryData item) => Capabilities.EditProgressWithTarget(item);
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private ContractorDraft? FindContractor(

        string taxOrIdentityNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContractor(taxOrIdentityNumber, programType);
    private ProgressPaymentHistoryData? GetLastCalculatedProgress() => Capabilities.GetLastCalculatedProgress();
    private ProgressPaymentHistoryData[] GetOutputBatchPayments(ProgressPaymentHistoryData selected) => Capabilities.GetOutputBatchPayments(selected);
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private bool HasLegacyContractVatExemption(string taxOrIdentityNumber, TransportationProgramType programType) => Capabilities.HasLegacyContractVatExemption(taxOrIdentityNumber, programType);
    private bool IsArchiveCorrectionFor(ArchiveCorrectionSection section) => Capabilities.IsArchiveCorrectionFor(section);
    private void RefreshViewsAfterPersistenceRollback() => Capabilities.RefreshViewsAfterPersistenceRollback();
    private void RestoreLiveDataCollections(

        IReadOnlyList<ContractDraftData> contracts,

        IReadOnlyList<ContractorDraft> contractors,

        IReadOnlyList<RouteDraft> routes,

        IReadOnlyList<ProgressPaymentHistoryData> history) => Capabilities.RestoreLiveDataCollections(contracts, contractors, routes, history);
    private bool SaveArchiveCorrectionSnapshot(ProgressPaymentArchive updatedArchive, string sectionName) => Capabilities.SaveArchiveCorrectionSnapshot(updatedArchive, sectionName);
    private bool SavePersistedData(bool showErrorDialog = true) => Capabilities.SavePersistedData(showErrorDialog);
    private void SetProgressEditorMode(bool editing, bool archiveCorrection = false) => Capabilities.SetProgressEditorMode(editing, archiveCorrection);
    private TransportationProgramType? HomeProgram => Capabilities.HomeProgram();

    internal List<ProgressPaymentArchive> ReadOperationArchives()
    {
        var result=new List<ProgressPaymentArchive>();
        foreach(var file in _archiveStore.List())
        {
            try {result.Add(ProgressPaymentArchiveStore.Load(file.FullName));}
            catch(ProgressPaymentArchiveException) { /* Invalid files stay visible on the archive page. */ }
        }
        return result;
    }


    internal bool _clearingRecordFilters;


    internal PaymentFilter ReadRecordFilter(bool archive)
    {
        var date=((archive?ArchiveMonthFilter:HistoryMonthFilter).SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
        return new((archive?ArchiveSearchBox:HistorySearchBox).Text,date,
            (archive?ArchiveTenderFilter:HistoryTenderFilter).Text,(archive?ArchiveFirmFilter:HistoryFirmFilter).Text,
            RecordsProgram,Choice(archive?ArchiveStatusFilter:HistoryStatusFilter)=="Undated");
    }


    internal IReadOnlyList<ProgressPaymentHistoryData> FilterHistory()
    {
        if(!_operationsReady) return ProgressPaymentReportService.OrderByPaymentPeriod(_progressHistory);
        UpdateRecordPeriodOptions(false);
        var filter=ReadRecordFilter(false);var status=Choice(HistoryStatusFilter);
        var archived=ReadOperationArchives().Select(a=>(a.ProgressPayment.Id,a.ProgressPayment.Input.ProgramType)).ToHashSet();
        var items=_progressHistory.GroupBy(ProgressPaymentBatchService.GroupKey).Where(g=>g.Any(p=>PaymentOperationsService.Matches(p,filter) &&
            (status!="Archived" || archived.Contains((p.Id,p.Input.ProgramType))) && (status!="Unarchived" || !archived.Contains((p.Id,p.Input.ProgramType))))).SelectMany(g=>g).ToArray();
        HistoryFilterSummary.Text=$"{ProgramLabel(filter.Program)} · {items.GroupBy(ProgressPaymentBatchService.GroupKey).Count()} / {_progressHistory.GroupBy(ProgressPaymentBatchService.GroupKey).Count()} kayıt"+
            (items.Length==0?(_progressHistory.Count==0?" · Henüz kayıt yok.":" · Filtreye uyan kayıt yok."):"");
        return ProgressPaymentReportService.OrderByPaymentPeriod(items);
    }


    internal IReadOnlyList<ArchiveDisplayRow> FilterArchives()
    {
        var rows=ArchiveDisplayService.BuildRows(_archiveStore);
        if(!_operationsReady) return rows;
        UpdateRecordPeriodOptions(true);
        var filter=ReadRecordFilter(true);var status=Choice(ArchiveStatusFilter);
        var valid=new List<(ArchiveDisplayRow Row,ProgressPaymentArchive Archive)>();
        var invalid=new List<ArchiveDisplayRow>();
        foreach(var row in rows)
        {
            try {valid.Add((row,ProgressPaymentArchiveStore.Load(row.FullPath)));}
            catch(ProgressPaymentArchiveException) {invalid.Add(row);}
        }
        var latest=ArchiveShowRevisions.IsChecked==true?valid:valid.GroupBy(x=>(x.Archive.ProgressPayment.Id,x.Archive.ProgressPayment.Input.ProgramType))
            .Select(g=>g.OrderByDescending(x=>x.Archive.Revision).First()).ToList();
        var result=latest.GroupBy(x=>ProgressPaymentBatchService.GroupKey(x.Archive.ProgressPayment))
            .Where(g=>g.Any(x=>PaymentOperationsService.Matches(x.Archive.ProgressPayment,filter))&&status!="Invalid")
            .SelectMany(g=>g.Select(x=>x.Row)).ToList();
        // Unknown identities cannot safely be assigned to a program. Keep errors visible.
        if(status!="Valid") result.AddRange(invalid);
        var visibleCount=result.Count==0?0:GroupArchiveRows(result).Count;
        ArchiveFilterSummary.Text=$"{ProgramLabel(filter.Program)} · {visibleCount} sonuç · {invalid.Count} okunamayan dosya"+
            (result.Count==0?(rows.Count==0?" · Henüz arşiv yok.":" · Filtreye uyan arşiv yok."):"");
        return result;
    }


    internal void RecordsFilter_Changed(object sender,TextChangedEventArgs e) => RefreshRecordFilters();


    internal void RecordsDateFilter_Changed(object sender,SelectionChangedEventArgs e) => RefreshRecordFilters();


    internal void RecordsToggleFilter_Changed(object sender,RoutedEventArgs e) => RefreshRecordFilters();


    internal void RefreshRecordFilters()
    {if(_operationsReady&&!_clearingRecordFilters&&!_updatingRecordPeriods) {UpdateHistoryView();UpdateArchiveView();}}


    internal void ClearRecordFilters_Click(object sender,RoutedEventArgs e)
    {
        var archive=sender is Button{Tag:"Archive"};_clearingRecordFilters=true;
        try
        {
            (archive?ArchiveSearchBox:HistorySearchBox).Clear();(archive?ArchiveTenderFilter:HistoryTenderFilter).Clear();
            (archive?ArchiveFirmFilter:HistoryFirmFilter).Clear();(archive?ArchiveMonthFilter:HistoryMonthFilter).SelectedItem=null;
            (archive?ArchiveStatusFilter:HistoryStatusFilter).SelectedIndex=0;
            if(archive) ArchiveShowRevisions.IsChecked=false;
        }
        finally {_clearingRecordFilters=false;RefreshRecordFilters();}
    }


    internal RecordListProjection? _recordLists;


    internal RecordListProjection RecordLists => _recordLists ??= new();


    internal Dictionary<string,ArchiveDisplayRow[]> _archiveGroupMembers => RecordLists.ArchiveGroups;


    internal List<ArchiveDisplayRow> GroupArchiveRows(IReadOnlyList<ArchiveDisplayRow> rows) =>
        RecordLists.BuildArchives(rows,ArchiveShowRevisions.IsChecked==true,OutputPeriodText);



    internal ProgressPaymentHistoryData? ChooseHistoryMember(object? tag)
    {
        var payment=GetHistoryItemFromRow(tag);
        if(payment is null)return null;
        return PickRecordMember(GetOutputBatchPayments(payment),p=>$"Hat {p.RouteNumber} — {p.RouteName}");
    }



    internal ArchiveRow? ChooseArchiveMember(ArchiveRow row)
    {
        if(_archiveGroupMembers is null || !_archiveGroupMembers.TryGetValue(row.FullPath,out var members) || members.Length<2)return row;
        var chosen=PickRecordMember(members,r=>
        {
            var p=ProgressPaymentArchiveStore.Load(r.FullPath).ProgressPayment;
            return $"Hat {p.RouteNumber} — {p.RouteName} ({r.RevisionText})";
        });
        return chosen is null?null:new ArchiveRow(chosen.FullPath,chosen.DisplayTitle,chosen.DetailText,chosen.NetPayableText,chosen.RevisionText);
    }



    internal T? PickRecordMember<T>(IReadOnlyList<T> members,Func<T,string> title) where T:class
    {
        if(members.Count==1)return members[0];
        if(members.Count==0)return null;
        var dialog=new Window {Title="Hat ayrıntısını seç",Width=650,Height=380,MinWidth=450,MinHeight=280,
            WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=new SolidColorBrush(Color.FromRgb(6,28,50)),Owner = View};
        var panel=new DockPanel {Margin=new Thickness(18)};
        var heading=new TextBlock {Text="Bu kayıttaki hangi hat için işlem yapmak istiyorsunuz?",Foreground=Brushes.White,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)};
        DockPanel.SetDock(heading,Dock.Top);panel.Children.Add(heading);
        var buttons=new StackPanel {Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,12,0,0)};
        var cancel=new Button {Content="Vazgeç",IsCancel=true,Padding=new Thickness(16,7,16,7),Margin=new Thickness(0,0,8,0)};
        var open=new Button {Content="Seçili hatla devam et",IsDefault=true,Padding=new Thickness(16,7,16,7)};
        buttons.Children.Add(cancel);buttons.Children.Add(open);DockPanel.SetDock(buttons,Dock.Bottom);panel.Children.Add(buttons);
        var list=new ListBox {ItemsSource=members.Select(title).ToArray(),SelectedIndex=0, Background=NightTheme.Surface, Foreground=NightTheme.Text};panel.Children.Add(list);
        open.Click+=(_,_)=>{if(list.SelectedIndex>=0)dialog.DialogResult=true;};
        dialog.Content=panel;
        return dialog.ShowDialog()==true?members[list.SelectedIndex]:null;
    }


    internal bool _updatingRecordPeriods;



    internal void UpdateRecordPeriodOptions(bool archive)
    {
        var box=archive?ArchiveMonthFilter:HistoryMonthFilter;
        var previous=(box.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
        var program=RecordsProgram;
        var tender=(archive?ArchiveTenderFilter:HistoryTenderFilter).Text;
        var periods=new List<ProgressPaymentMonthOption>();
        foreach(var contract in _contracts.Where(c=>c.EndDate>=c.StartDate && c.ProgramType==program && PaymentOperationsService.Contains(c.TenderNumber,tender)))
            periods.AddRange(ProgressPaymentMonthService.BuildOptions(contract.StartDate, contract.EffectiveEndDate));
        IEnumerable<ProgressPaymentHistoryData> payments=_progressHistory;
        if(archive)
        {
            var snapshots=ReadOperationArchives().Where(a=>a.Contract.ProgramType==program && PaymentOperationsService.Contains(a.Contract.TenderNumber,tender)).ToArray();
            foreach(var snapshot in snapshots.Where(a=>a.Contract.EndDate>=a.Contract.StartDate))
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(snapshot.Contract.StartDate, snapshot.Contract.EffectiveEndDate));
            payments=snapshots.Select(a=>a.ProgressPayment);
        }
        foreach(var payment in payments.Where(p=>p.Input.ProgramType==program && PaymentOperationsService.Contains(p.TenderNumber,tender)))
        {
            if(payment.ContractStartDate is {} start && payment.ContractEndDate is {} end && end>=start)
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(start,end));
            // A legacy payment with no contract dates must still be filterable.
            if(payment.PeriodDate is {} period && !periods.Any(p=>p.StartDate.Year==period.Year && p.StartDate.Month==period.Month))
                periods.AddRange(ProgressPaymentMonthService.BuildOptions(new DateOnly(period.Year,period.Month,1),new DateOnly(period.Year,period.Month,DateTime.DaysInMonth(period.Year,period.Month))));
        }
        var options=periods.GroupBy(p=>(p.StartDate.Year,p.StartDate.Month))
            .Select(g=>new ProgressPaymentMonthOption(g.Min(p=>p.StartDate),g.Max(p=>p.EndDate)))
            .OrderBy(p=>p.StartDate).ToArray();
        _updatingRecordPeriods=true;
        try
        {
            box.ItemsSource=options;
            box.SelectedItem=previous.HasValue?ProgressPaymentMonthService.FindForPeriod(options,previous.Value):null;
        }
        finally {_updatingRecordPeriods=false;}
    }



    internal void UpdateArchiveView()
    {
        var selectedPath = (ArchiveItemsControl.SelectedItem as ArchiveRow)?.FullPath;
        _archiveRows.Clear();

        foreach (var row in GroupArchiveRows(FilterArchives()))
        {
            _archiveRows.Add(new ArchiveRow(
                row.FullPath,
                row.DisplayTitle,
                row.DetailText,
                row.NetPayableText,
                row.RevisionText));
        }

        ArchiveCountTextBlock.Text = _archiveRows.Count.ToString(CultureInfo.CurrentCulture);

        ArchiveItemsControl.SelectedItem = _archiveRows.FirstOrDefault(row => row.FullPath == selectedPath);
        ArchiveStatusTextBlock.Text = "İşlem yapmak için bir arşiv satırı seçin. Önceki revizyonlar korunur.";
        ArchiveEmptyStateBorder.Visibility = _archiveRows.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }



    internal void EditArchiveButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: ArchiveRow row } && ChooseArchiveMember(row) is {} chosen)
            BeginCorrectionFromArchive(chosen);
    }



    internal void BeginCorrectionFromArchive(ArchiveRow row)
    {
        try
        {
            var archive = ProgressPaymentArchiveStore.Load(row.FullPath);
            ClearLiveHistoryCorrectionContext();
            _editingArchiveSourcePath = row.FullPath;
            _periodEditingId = null; _periodEditingInput = null;
            _editingArchiveSnapshot = archive;
            _archiveCorrectionSection = ArchiveCorrectionSection.None;

            EditProgressWithTarget(archive.ProgressPayment);
        }
        catch (ProgressPaymentArchiveException ex)
        {
            ClearArchiveCorrectionState();
            NightMessageBox.Show(ex.Message, "TEHYS", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }



    internal void UpdateHistoryView()
    {
        var selected = HistoryItemsControl.SelectedItem as HistoryRow;
        _historyRows.Clear();

        var orderedHistory = FilterHistory();

        foreach(var row in RecordListProjection.BuildHistory(orderedHistory,
            (Guid id,string title,string period,string total,string net,TransportationProgramType program)=>
                new HistoryRow(id,title,period,total,net,program))) _historyRows.Add(row);

        HistoryCountTextBlock.Text = _historyRows.Count.ToString(CultureInfo.CurrentCulture);
        HistoryNetTotalTextBlock.Text = FormatMoney(orderedHistory.Sum(x => x.Calculation.NetPayable));
        HistoryItemsControl.SelectedItem = _historyRows.FirstOrDefault(row => selected is not null && row.Id == selected.Id && row.ProgramType == selected.ProgramType);
        HistoryOperationStatusTextBlock.Text = string.Empty;
        HistoryOperationStatusTextBlock.Visibility = Visibility.Collapsed;
        HistoryEmptyStateBorder.Visibility = orderedHistory.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;
    }



    internal ProgressPaymentHistoryData? GetHistoryItemFromRow(object? tag)
    {
        return tag is HistoryRow row
            ? _progressHistory.FirstOrDefault(x => x.Id == row.Id && x.Input.ProgramType == row.ProgramType)
            : null;
    }



    internal void OpenHistoryFolderButton_Click(object sender, RoutedEventArgs e)
    {
        var item = GetHistoryItemFromRow((sender as Button)?.Tag);
        if (item is null)
            return;

        OpenRecordsFolder(GetHistoryArchiveFolder(item), archive: false);
    }



    internal void EditHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        ClearArchiveCorrectionState();
        if (sender is Button { Tag: HistoryRow row })
        {
            var item = ChooseHistoryMember(row);
            if (item is not null)
                BeginHistoryOrArchiveCorrection(item);
        }
    }



    internal void BeginHistoryOrArchiveCorrection(ProgressPaymentHistoryData item)
    {
        _historyOperationProgram = item.Input.ProgramType;
        ClearLiveHistoryCorrectionContext();
        ArchiveRow? matchingArchiveRow = null;
        var matchingRevision = 0;

        try
        {
            foreach (var file in _archiveStore.List())
            {
                ProgressPaymentArchive archive;
                try
                {
                    archive = ProgressPaymentArchiveStore.Load(file.FullName);
                }
                catch (ProgressPaymentArchiveException)
                {
                    // Invalid archives remain visible in the archive panel, but cannot be edited as a snapshot.
                    continue;
                }

                if (archive.ProgressPayment.Id != item.Id || archive.ProgressPayment.Input.ProgramType != item.Input.ProgramType || archive.Revision <= matchingRevision)
                    continue;

                matchingRevision = archive.Revision;
                var payment = archive.ProgressPayment;
                matchingArchiveRow = new ArchiveRow(
                    file.FullName,
                    $"İhale/Dosya: {payment.TenderNumber ?? "-"} • Hat {payment.RouteNumber ?? "-"} • Hakediş {payment.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}",
                    $"Dönem: {payment.PeriodDate?.ToString("dd.MM.yyyy", CultureInfo.CurrentCulture) ?? "-"} • Yüklenici: {archive.Contractor.Name}",
                    FormatMoney(payment.Calculation.NetPayable),
                    $"v{archive.Revision:00}");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ProgressPaymentArchiveException)
        {
            NightMessageBox.Show(
                $"Hakedişin arşiv kaydı aranamadı; herhangi bir kayıt değiştirilmedi.\n\n{ex.Message}",
                "OEHS — Arşiv Arama Hatası",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        if (matchingArchiveRow is not null)
        {
            BeginCorrectionFromArchive(matchingArchiveRow);
            return;
        }

        // If this history row has never been archived, keep the regular live-record editing flow.
        EditProgressWithTarget(item);
    }



    internal ProgressCorrectionTarget? AskHistoryEditTarget(ProgressPaymentHistoryData item)
    {
        ProgressCorrectionTarget? selected = null;
        var dialog = new Window
        {
            Title = !string.IsNullOrWhiteSpace(_editingArchiveSourcePath) ? "Arşiv Kaydı Düzelt" : "Hakediş Düzelt",
            Owner = View,
            Width = 500,
            Height = 430,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            ResizeMode = ResizeMode.NoResize,
            Background = NightTheme.Surface
        };

        var panel = new StackPanel { Margin = new Thickness(24) };
        panel.Children.Add(new TextBlock
        {
            Text = !string.IsNullOrWhiteSpace(_editingArchiveSourcePath)
                ? "Arşiv kaydında hangi bölümü düzeltmek istiyorsunuz?"
                : "Hangi bölümde düzeltme yapmak istiyorsunuz?",
            FontSize = 19,
            FontWeight = FontWeights.Bold,
            Foreground = NightTheme.Text,
            Margin = new Thickness(0, 0, 0, 6)
        });
        panel.Children.Add(new TextBlock
        {
            Text = $"İhale/Dosya: {item.TenderNumber ?? "-"} • Hat: {item.RouteNumber ?? "-"} • Hakediş: {item.ProgressPaymentNumber?.ToString(CultureInfo.CurrentCulture) ?? "-"}",
            FontSize = 12.5,
            Foreground = NightTheme.Muted,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 16)
        });

        foreach (var option in new[]
        {
            ("İHALE BİLGİLERİ", ProgressCorrectionTarget.Tender),
            ("YÜKLENİCİ FİRMA", ProgressCorrectionTarget.Contractor),
            ("HAT BİLGİLERİ", ProgressCorrectionTarget.Route),
            ("HAKEDİŞ GİRDİLERİ", ProgressCorrectionTarget.ProgressPayment),
            ("VAZGEÇ", ProgressCorrectionTarget.Cancel)
        })
        {
            var button = new Button
            {
                Content = option.Item1,
                Width = 420,
                Height = 42,
                Margin = new Thickness(0, 4, 0, 4),
                Style = (Style)FindResource(option.Item2 == ProgressCorrectionTarget.Cancel ? "SecondaryButton" : "ModernButton")
            };
            button.Click += (_, _) =>
            {
                selected = option.Item2;
                dialog.DialogResult = true;
                dialog.Close();
            };
            panel.Children.Add(button);
        }

        dialog.Content = panel;
        dialog.ShowDialog();
        return selected;
    }



    internal void DeleteHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: HistoryRow row }) return;
        var payment = GetHistoryItemFromRow(row);
        if (payment is null) return;
        var members = GetOutputBatchPayments(payment);
        var selected = members.Length > 1 ? PickHistoryMembersToDelete(members) : members;
        if (selected.Count == 0) return;

        var description = string.Join(", ", selected.Select(item => $"Hat {item.RouteNumber}"));
        DeleteHistory(selected, $"Seçilen {selected.Count} hakediş kaydı silinsin mi? {description}.");
    }

    internal void DeleteRecords_Click(object sender, bool all = false, bool byPeriod = false)
    {
        if (sender is not Button { Tag: string section } || section is not ("History" or "Archive"))
            return;
        if (!Enum.TryParse<TransportationProgramType>(Choice(RecordsProgramComboBox), out var program) ||
            !Enum.IsDefined(program))
        {
            NightMessageBox.Show("Önce eğitim türünü seçin.", "Kayıtları sil");
            return;
        }

        var history = section == "History";
        var programName = (RecordsProgramComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? program.ToString();
        var title = history ? "Hakediş kayıtlarını sil" : "Arşiv revizyonlarını sil";
        var payments = history
            ? _progressHistory.Where(payment => payment.Input?.ProgramType == program).ToArray()
            : Array.Empty<ProgressPaymentHistoryData>();
        var records = new List<RecordDeletionItem>();
        try
        {
            if (history)
            {
                records.AddRange(payments.Select((payment, index) => new RecordDeletionItem(
                    index.ToString(CultureInfo.InvariantCulture), payment.PeriodDate,
                    DescribeDeletionItem(payment, payment.RouteName))));
            }
            else
            {
                records.AddRange(_archiveStore.ListForDeletion(program).Select(item => new RecordDeletionItem(
                    item.File.FullName, item.Payment.PeriodDate, DescribeDeletionItem(item.Payment, item.File.Name))));
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            NightMessageBox.Show($"Arşiv listesi okunamadı. {error.Message}", title, MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (byPeriod)
            records.RemoveAll(item => !item.Period.HasValue);
        if (records.Count == 0)
        {
            NightMessageBox.Show(byPeriod ? "Dönemi belirlenebilen kayıt bulunamadı." :
                "Bu eğitim türünde silinebilir kayıt bulunamadı.", title);
            return;
        }

        string[] keys;
        if (all)
        {
            keys = records.Select(item => item.Key).ToArray();
        }
        else
        {
            var month = ((history ? HistoryMonthFilter : ArchiveMonthFilter).SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;
            var dialog = new RecordDeletionWindow($"{title} — {programName}", records, byPeriod, month) { Owner = View };
            if (dialog.ShowDialog() != true)
                return;
            keys = dialog.SelectedKeys;
        }

        var scope = all ? $"{programName} için tüm dönemlerdeki" : $"{programName} için seçilen";
        if (history)
        {
            var selected = keys.Select(key => payments[int.Parse(key, CultureInfo.InvariantCulture)]).ToArray();
            DeleteHistory(selected, $"{scope} {selected.Length} hakediş kaydı silinsin mi?");
            return;
        }

        var editing = _editingArchiveSourcePath is { } path && keys.Contains(path, StringComparer.OrdinalIgnoreCase);
        var warning = editing ? " Açık arşiv düzeltmesi kapatılacak." : string.Empty;
        if (NightMessageBox.Show(
            $"{scope} {keys.Length} arşiv revizyonu Silinenler klasörüne taşınsın mı?{warning}",
            title, MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        try
        {
            var count = _archiveStore.MoveToDeleted(program, keys);
            if (editing)
                ClearArchiveCorrectionState();
            RefreshViews(ScreenRegion.History, ScreenRegion.Archives);
            ArchiveStatusTextBlock.Text = $"{count} arşiv revizyonu Silinenler klasörüne taşındı.";
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ProgressPaymentArchiveException)
        {
            RefreshViews(ScreenRegion.History, ScreenRegion.Archives);
            NightMessageBox.Show($"Arşiv işlemi tamamlanamadı. {error.Message}", title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private static string DescribeDeletionItem(ProgressPaymentHistoryData payment, string? detail) =>
        $"{payment.PeriodDate?.ToString("MM.yyyy", CultureInfo.InvariantCulture) ?? "Dönem belirsiz"} · {payment.TenderNumber} · " +
        $"{payment.ContractorName} · Hat {payment.RouteNumber} · No {payment.ProgressPaymentNumber} · {detail}";

    private void DeleteHistory(IReadOnlyList<ProgressPaymentHistoryData> selected, string confirmation)
    {
        var result = NightMessageBox.Show(
            $"{confirmation} Bu işlem geri alınamaz.",
            "Hakediş Kaydını Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;

        var indexed = selected.Select(item => (Item: item, Index: _progressHistory.IndexOf(item)))
            .OrderBy(entry => entry.Index).ToArray();
        if (indexed.Any(entry => entry.Index < 0)) return;
        var previousEditingHistoryId = _editingHistoryId;
        foreach (var entry in indexed.Reverse())
            _progressHistory.RemoveAt(entry.Index);
        if (selected.Any(item => item.Id == _editingHistoryId)) _editingHistoryId = null;

        if (!SavePersistedData())
        {
            foreach (var entry in indexed) _progressHistory.Insert(entry.Index, entry.Item);
            _editingHistoryId = previousEditingHistoryId;
            RefreshViewsAfterPersistenceRollback();
            CalculationStatusTextBlock.Text =
                "Hakediş silinmedi: disk kaydı başarısız oldu; kayıt tekrar listeye alındı.";
            HistoryOperationStatusTextBlock.Visibility = Visibility.Visible;
            HistoryOperationStatusTextBlock.Text = CalculationStatusTextBlock.Text;
            return;
        }

        RefreshViews(ScreenRegion.History, ScreenRegion.Summary, ScreenRegion.Reports, ScreenRegion.HomeSummary, ScreenRegion.Acceptance);
        CalculationStatusTextBlock.Text = $"{selected.Count} hakediş kaydı silindi.";
        HistoryOperationStatusTextBlock.Visibility = Visibility.Visible;
        HistoryOperationStatusTextBlock.Text = CalculationStatusTextBlock.Text;
    }


    private IReadOnlyList<ProgressPaymentHistoryData> PickHistoryMembersToDelete(
        IReadOnlyList<ProgressPaymentHistoryData> members)
    {
        var dialog = new Window
        {
            Title = "Silinecek hatları seç", Owner = View, Width = 630, Height = 380,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = NightTheme.Surface
        };
        var panel = new DockPanel { Margin = new Thickness(18) };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(buttons, Dock.Bottom);
        panel.Children.Add(buttons);
        var choices = members.Select(item => new CheckBox
        {
            Content = $"Hat {item.RouteNumber} — {item.RouteName}", Foreground = NightTheme.Text,
            Margin = new Thickness(3, 5, 3, 5)
        }).ToArray();
        var list = new StackPanel();
        foreach (var choice in choices) list.Children.Add(choice);
        panel.Children.Add(new ScrollViewer { Content = list, VerticalScrollBarVisibility = ScrollBarVisibility.Auto });
        var cancel = new Button { Content = "Vazgeç", IsCancel = true, Style = (Style)FindResource("SecondaryButton") };
        var confirm = new Button { Content = "Seçilenleri sil", Style = (Style)FindResource("ModernButton"), IsEnabled = false };
        foreach (var choice in choices)
        {
            choice.Checked += (_, _) => confirm.IsEnabled = true;
            choice.Unchecked += (_, _) => confirm.IsEnabled = choices.Any(box => box.IsChecked == true);
        }
        confirm.Click += (_, _) => dialog.DialogResult = true;
        buttons.Children.Add(cancel);
        buttons.Children.Add(confirm);
        dialog.Content = panel;
        return dialog.ShowDialog() == true
            ? members.Where((_, index) => choices[index].IsChecked == true).ToArray()
            : Array.Empty<ProgressPaymentHistoryData>();
    }

    internal bool _changingRecordsTab;



    internal TransportationProgramType? RecordsProgram =>
        Enum.TryParse<TransportationProgramType>(Choice(RecordsProgramComboBox), out var program)
            ? program
            : HomeProgram ?? GetSelectedTransportationProgramType();



    internal void SelectRecordsSection(string page)
    {
        if (page is not ("History" or "Archives")) return;
        _changingRecordsTab = true;
        try { RecordsTabs.SelectedIndex = page == "Archives" ? 1 : 0; }
        finally { _changingRecordsTab = false; }
    }



    internal void RecordsTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsInitialized || _changingRecordsTab || !ReferenceEquals(e.OriginalSource, RecordsTabs)) return;
        if (RecordsTabs.SelectedItem is TabItem { Tag: string page })
            NavigateTo(page);
    }



    internal void NavigateToArchives() =>
        NavigateTo("Archives");



    internal void RecordsGrid_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is DataGrid grid) FitRecordColumns(grid);
    }



    internal void RecordsGrid_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (sender is DataGrid grid && grid.IsVisible) FitRecordColumns(grid);
    }



    internal void OpenRecordsFolder(string? folder, bool archive)
    {
        var status = archive ? ArchiveStatusTextBlock : HistoryOperationStatusTextBlock;
        status.Visibility = Visibility.Visible;
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            status.Text = archive ? "Arşiv klasörü bulunamadı. Listeyi yenileyip kaydı kontrol edin."
                : "Bu hakediş için çıktı klasörü henüz yok. Çıktılar ekranından PDF'leri kaydedebilirsiniz.";
            return;
        }
        try { Process.Start(new ProcessStartInfo { FileName = folder, UseShellExecute = true }); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception or InvalidOperationException)
        { status.Text = $"Klasör açılamadı: {error.Message}"; }
    }

}
