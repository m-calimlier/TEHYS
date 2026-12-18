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
internal sealed class HomeController
{
    private readonly IHomeView _view;
    private readonly IHomeState _state;
    private readonly WorkspaceNotifications _notifications;
    internal HomeCapabilities Capabilities {private get;set;}=null!;
    internal HomeController(IHomeView view,IHomeState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBlock BackupStatusText => _view.BackupStatusText;
    private System.Windows.Controls.TextBlock HomeDeductionsValue => _view.HomeDeductionsValue;
    private System.Windows.Controls.TextBlock HomeDifferenceValue => _view.HomeDifferenceValue;
    private System.Windows.Controls.TextBlock HomeFinanceScopeText => _view.HomeFinanceScopeText;
    private System.Windows.Controls.TextBlock HomeFirmsValue => _view.HomeFirmsValue;
    private System.Windows.Controls.TextBlock HomeGrossValue => _view.HomeGrossValue;
    private System.Windows.Controls.ItemsControl HomeIssuesList => _view.HomeIssuesList;
    private System.Windows.Controls.TextBlock HomeListMessage => _view.HomeListMessage;
    private System.Windows.Controls.DataGrid HomeMonthlyGrid => _view.HomeMonthlyGrid;
    private System.Windows.Controls.TextBlock HomeNetValue => _view.HomeNetValue;
    private System.Windows.Controls.Button HomeNextActionButton => _view.HomeNextActionButton;
    private System.Windows.Controls.TextBlock HomePaymentAmounts => _view.HomePaymentAmounts;
    private System.Windows.Controls.TextBlock HomePaymentDetails => _view.HomePaymentDetails;
    private System.Windows.Controls.TextBlock HomePaymentSummary => _view.HomePaymentSummary;
    private System.Windows.Controls.ComboBox HomePeriodMonthComboBox => _view.HomePeriodMonthComboBox;
    private System.Windows.Controls.ComboBox HomeProgramComboBox => _view.HomeProgramComboBox;
    private System.Windows.Controls.TextBlock HomeRoutesCaption => _view.HomeRoutesCaption;
    private System.Windows.Controls.TextBlock HomeRoutesValue => _view.HomeRoutesValue;
    private System.Windows.Controls.Button HomeSavePdfsButton => _view.HomeSavePdfsButton;
    private System.Windows.Controls.TextBox HomeSearchBox => _view.HomeSearchBox;
    private System.Windows.Controls.TextBlock HomeSelectedTenderSummaryTextBlock => _view.HomeSelectedTenderSummaryTextBlock;
    private System.Windows.Controls.Button HomeSetupButton => _view.HomeSetupButton;
    private System.Windows.Controls.ComboBox HomeStatusComboBox => _view.HomeStatusComboBox;
    private System.Windows.Controls.ComboBox HomeTenderListBox => _view.HomeTenderListBox;
    private System.Windows.Controls.TextBlock HomeTransportValue => _view.HomeTransportValue;
    private System.Windows.Controls.TextBlock HomeVatValue => _view.HomeVatValue;
    private System.Windows.Controls.ComboBox ProgressContractorComboBox => _view.ProgressContractorComboBox;
    private System.Windows.Controls.ListBox ProgressRouteComboBox => _view.ProgressRouteComboBox;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.ComboBox TransportProgramTypeComboBox => _view.TransportProgramTypeComboBox;
    private bool IsArchiveCorrection {get=>_state.IsArchiveCorrection;}
    private ProgressPaymentCalculationConstants _calculationConstants {get=>_state._calculationConstants;set=>_state._calculationConstants=value;}
    private ObservableCollection<ContractorDraft> _contractors {get=>_state._contractors;}
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private string? _editingContractTender {get=>_state._editingContractTender;set=>_state._editingContractTender=value;}
    private string? _editingContractorKey {get=>_state._editingContractorKey;set=>_state._editingContractorKey=value;}
    private Guid? _editingHistoryId {get=>_state._editingHistoryId;set=>_state._editingHistoryId=value;}
    private RouteDraft? _editingRoute {get=>_state._editingRoute;set=>_state._editingRoute=value;}
    private TransportationProgramType? _historyOperationProgram {get=>_state._historyOperationProgram;set=>_state._historyOperationProgram=value;}
    private ProgressPaymentHistoryData? _homeOutputPayment {get=>_state._homeOutputPayment;set=>_state._homeOutputPayment=value;}
    private bool _operationsReady {get=>_state._operationsReady;set=>_state._operationsReady=value;}
    private ObservableCollection<ProgressPaymentHistoryData> _progressHistory {get=>_state._progressHistory;}
    private ObservableCollection<RouteDraft> _routes {get=>_state._routes;}
    private void BeginHistoryOrArchiveCorrection(ProgressPaymentHistoryData item) => Capabilities.BeginHistoryOrArchiveCorrection(item);
    private OehsOfficialDocumentContext? BuildOfficialDocumentContextForPayment(ProgressPaymentHistoryData latest) => Capabilities.BuildOfficialDocumentContextForPayment(latest);
    private void CreateSaveAllRouteDocumentsButton_Click(object sender, RoutedEventArgs e) => Capabilities.CreateSaveAllRouteDocumentsButton_Click(sender, e);
    private void EditContractButton_Click(object sender, RoutedEventArgs e) => Capabilities.EditContractButton_Click(sender, e);
    private void EditContractorButton_Click(object sender, RoutedEventArgs e) => Capabilities.EditContractorButton_Click(sender, e);
    private void EditRouteButton_Click(object sender, RoutedEventArgs e) => Capabilities.EditRouteButton_Click(sender, e);
    private bool EnsurePaymentPreflight(ProgressPaymentHistoryData payment) => Capabilities.EnsurePaymentPreflight(payment);
    private bool HasCurrentOutput(ProgressPaymentHistoryData payment) => Capabilities.HasCurrentOutput(payment);
    private bool HasOpenWorkForRestore() => Capabilities.HasOpenWorkForRestore();
    private bool IsRouteForContract(RouteDraft route, ContractDraftData contract) => Capabilities.IsRouteForContract(route, contract);
    private List<ProgressPaymentArchive> ReadOperationArchives() => Capabilities.ReadOperationArchives();
    private void RefreshRecordFilters() => Capabilities.RefreshRecordFilters();
    private void SelectProgressPeriod(DateOnly? periodDate) => Capabilities.SelectProgressPeriod(periodDate);
    private OehsApplicationData SnapshotData() => Capabilities.SnapshotData();
    private bool TryGetSelectedTransportationProgramType(out TransportationProgramType programType) => Capabilities.TryGetSelectedTransportationProgramType(out programType);

    internal void UpdateHomeFinanceCards(IReadOnlyList<MonthlyPaymentRow> rows)
    {
        // BuildMonth already selects the latest payment per full route identity and month.
        // The table's search/status filters intentionally do not change these period totals.
        var payments = rows.Where(row => row.Payment is not null).Select(row => row.Payment!).ToArray();
        HomeNetValue.Text = FormatMoney(payments.Sum(p => p.Calculation.NetPayable));
        HomeGrossValue.Text = FormatMoney(payments.Sum(p => p.Calculation.GrossAmount));
        HomeDeductionsValue.Text = FormatMoney(payments.Sum(p => p.Calculation.TotalDeductions));
        HomeVatValue.Text = FormatMoney(payments.Sum(p => p.Calculation.Vat));
        HomeTransportValue.Text = FormatMoney(payments.Sum(p => p.Calculation.ServiceAmount));
        // Show exactly the entered transport difference, independently of discounts and guide inputs.
        HomeDifferenceValue.Text = FormatMoney(payments.Sum(p => p.Input.PriceDifference));
        HomeRoutesValue.Text = $"{payments.Length} / {rows.Count}";
        var missing = rows.Count - payments.Length;
        HomeRoutesCaption.Text = rows.Count == 0 ? "Dönem kapsamında hat yok" : missing == 0
            ? "Tüm hatların hakedişi kayıtlı" : $"{missing} hat için kayıt yok";
        var firms = rows.Select(row => OehsIdentityService.NormalizeIdentity(row.Route.ContractorTaxOrIdentityNumber))
            .Where(key => key.Length > 0).Distinct(StringComparer.Ordinal).Count();
        HomeFirmsValue.Text = $"{firms} firma";
        HomeFinanceScopeText.Text = HomeProgram is null || HomeSelectedPeriod is null
            ? "Program ve hakediş dönemini seçin."
            : payments.Length == 0 ? "Seçili dönemde kayıtlı hakediş yok."
            : "Program · İKN · dönem toplamı — kayıtlı hakedişler";
    }


    internal DateOnly? HomeSelectedPeriod => (HomePeriodMonthComboBox.SelectedItem as ProgressPaymentMonthOption)?.PeriodDate;



    internal void UpdateHomePeriodOptions()
    {
        var previous=HomeSelectedPeriod;
        var contracts=_contracts.Where(c=>c.ProgramType==HomeProgram);
        if(HomeTenderListBox.SelectedItem is ContractDraftData selected && selected.ProgramType==HomeProgram)
            contracts=contracts.Where(c=>c==selected);
        var options=contracts.SelectMany(c=>ProgressPaymentMonthService.BuildOptions(c.StartDate, c.EffectiveEndDate))
            .GroupBy(p=>(p.StartDate.Year,p.StartDate.Month))
            .Select(g=>new ProgressPaymentMonthOption(g.Min(p=>p.StartDate),g.Max(p=>p.EndDate)))
            .OrderBy(p=>p.StartDate).ToArray();
        HomePeriodMonthComboBox.ItemsSource=options;
        HomePeriodMonthComboBox.SelectedItem=previous.HasValue?ProgressPaymentMonthService.FindForPeriod(options,previous.Value):null;
    }


    internal bool IsOperationPayment(ProgressPaymentHistoryData p, Guid id) => p.Id == id && (!_historyOperationProgram.HasValue || p.Input.ProgramType == _historyOperationProgram);


    internal bool _homeRefreshing;


    internal List<MonthlyPaymentRow> _monthlyRows = new();


    internal TransportationProgramType? HomeProgram => Enum.TryParse<TransportationProgramType>(Choice(HomeProgramComboBox),out var p) ? p : null;



    internal void InitializeOperations()
    {
        if(TryGetSelectedTransportationProgramType(out var program)) HomeProgramComboBox.SelectedIndex=program==TransportationProgramType.SpecialEducation?0:1;
        else if(_contracts.Select(c=>c.ProgramType).Distinct().Count()==1)
            HomeProgramComboBox.SelectedIndex=_contracts[0].ProgramType==TransportationProgramType.SpecialEducation?0:1;
        _operationsReady=true;
        RefreshViews(ScreenRegion.HomeOperations, ScreenRegion.History, ScreenRegion.Archives);
        var lastBackup=Path.Combine(OehsRuntimePaths.DataRoot,"last-backup.txt");
        if(File.Exists(lastBackup)) BackupStatusText.Text=File.ReadAllText(lastBackup);
    }


    internal void RefreshHomeOperations()
    {
        if(!_operationsReady || _homeRefreshing || HomeMonthlyGrid is null) return;
        _homeRefreshing=true;
        try
        {
            var selectedKey=(HomeMonthlyGrid.SelectedItem as MonthlyPaymentRow) is {} selected?PaymentOperationsService.RouteKey(selected.Route):null;
            var program=HomeProgram;
            var previousTender=HomeTenderListBox.SelectedItem as ContractDraftData;
            HomeTenderListBox.ItemsSource=_contracts.Where(c=>c.ProgramType==program).ToArray();
            HomeTenderListBox.SelectedItem=previousTender is not null && previousTender.ProgramType==program?previousTender:null;
            UpdateHomePeriodOptions();
            var month=HomeSelectedPeriod;
            _monthlyRows=program.HasValue && month.HasValue?PaymentOperationsService.BuildMonth(SnapshotData(),program.Value,
                month.Value,ReadOperationArchives(),HasCurrentOutput).ToList():new();
            if(HomeTenderListBox.SelectedItem is ContractDraftData c)
                _monthlyRows=_monthlyRows.Where(r=>r.Contract==c).ToList();
            UpdateHomeFinanceCards(_monthlyRows);
            var status=Choice(HomeStatusComboBox);
            var visible=_monthlyRows.Where(r=>(status.Length==0 || r.Group==status) &&
                PaymentOperationsService.Contains(r.Firm+" "+r.RouteTitle+" "+r.Tender,HomeSearchBox.Text)).ToArray();
            HomeMonthlyGrid.ItemsSource=visible;
            HomeMonthlyGrid.SelectedItem=visible.FirstOrDefault(r=>PaymentOperationsService.RouteKey(r.Route)==selectedKey);
            HomeListMessage.Text=program is null?"Önce bir taşıma programı seçin.":month is null?"Bir hakediş dönemi seçin.":
                visible.Length==0?(_monthlyRows.Count==0?"Bu dönemde beklenen hat yok. Sözleşme ve hat tanımlarını kontrol edin.":"Filtreye uyan kayıt yok."):
                $"{month:MMMM yyyy} · {visible.Length} hat gösteriliyor / {_monthlyRows.Count} hat";
            HomeSetupButton.Visibility=program.HasValue&&_monthlyRows.Count==0?Visibility.Visible:Visibility.Collapsed;
            HomeSetupButton.Content=_contracts.Any(c=>c.ProgramType==program)?"Hatları ve sözleşme tarihlerini kontrol et":"Sözleşme oluştur";
            UpdateHomeTenderSummary(HomeTenderListBox.SelectedItem as ContractDraftData);
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            _monthlyRows.Clear();
            UpdateHomeFinanceCards(_monthlyRows);
            HomeFinanceScopeText.Text="Dönem özeti yüklenemedi. Listeyi yenileyin.";
            HomeMonthlyGrid.ItemsSource=null;HomeListMessage.Text="Aylık liste yüklenemedi: "+ex.Message;
        }
        finally {_homeRefreshing=false;RefreshSelectedPayment();}
    }


    internal void RefreshSelectedPayment()
    {
        if(!_operationsReady) return;
        HomeSavePdfsButton.IsEnabled=false;HomeNextActionButton.IsEnabled=false;
        HomePaymentAmounts.Text="";HomePaymentDetails.Text="";HomeIssuesList.ItemsSource=null;
        if(HomeMonthlyGrid.SelectedItem is not MonthlyPaymentRow row)
        {HomePaymentSummary.Text="Kontrol etmek için listeden bir hat seçin.";return;}
        HomeNextActionButton.IsEnabled=true;
        HomeNextActionButton.Content=row.Payment is null?"Hakediş oluştur":row.Issues.Count>0?"Eksik bilgiyi tamamla":row.Status=="Kontrole hazır"?"Hakedişi aç / arşivle":"Hakedişi aç";
        var p=row.Payment;
        HomePaymentSummary.Text=$"{row.Firm} · {row.RouteTitle}\nİKN: {row.Tender} · "+(p is null?"Bu ay için hakediş yok.":$"{p.PeriodDate:MMMM yyyy} · Hakediş {p.ProgressPaymentNumber}");
        HomeIssuesList.ItemsSource=row.Issues;
        if(p is null) return;
        try
        {
            var context=BuildOfficialDocumentContextForPayment(p);
            var guide=p.Input.ProgramType==TransportationProgramType.SpecialEducation?$"\nRehber: {p.Input.GuideWorkDays} gün × {p.Input.GuideDailyPrice} ₺":"";
            HomePaymentAmounts.Text=$"Taşıma: {p.Input.WorkDays} gün × {p.Input.DailyPrice} ₺{guide}\n"+
                $"Fiyat farkı: {FormatMoney(p.Calculation.CombinedPriceDifferenceExcludingVat)} · Kesinti: {FormatMoney(p.Calculation.TotalDeductions)}\n"+
                $"PDF net ödeme: {(context is null?"Bağlam eksik":FormatMoney(context.ReportNetPayable))}";
            var s=OehsOfficialDocumentSettingsStore.Load();
            HomePaymentDetails.Text=$"Düzenleyen: {s.PreparerName} · {s.PreparerRole}\nKontrol: {s.ControllerName} · {s.ControllerRole}\nOnay: {s.ApproverName} · {s.ApproverRole}\n"+
                "Hesaplanan net: "+FormatMoney(p.Calculation.NetPayable)+"\nKullanılan oranlar: "+DescribeRates(p.Calculation.AppliedConstants??_calculationConstants);
            HomeSavePdfsButton.IsEnabled=row.Issues.Count==0 && context is not null;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {HomePaymentDetails.Text="Belge kontrolü tamamlanamadı: "+ex.Message;}
    }


    internal void HomeFilter_Changed(object sender,SelectionChangedEventArgs e)
    {
        RefreshHomeOperations();
        if(_operationsReady && ReferenceEquals(sender,HomeProgramComboBox)) RefreshRecordFilters();
    }


    internal void HomeSearch_Changed(object sender,TextChangedEventArgs e) => RefreshHomeOperations();


    internal void HomeMonthlyGrid_SelectionChanged(object sender,SelectionChangedEventArgs e) {if(!_homeRefreshing) RefreshSelectedPayment();}


    internal void HomeRefresh_Click(object sender,RoutedEventArgs e) => RefreshHomeOperations();


    internal void HomeSetup_Click(object sender,RoutedEventArgs e)
    {
        if(HomeProgram is not {} program || IsArchiveCorrection) return;
        if(HasOpenWorkForRestore()) {NightMessageBox.Show(View,"Önce açık formu kaydedin veya temizleyin.","TEHYS",MessageBoxButton.OK,MessageBoxImage.Information);return;}
        TransportProgramTypeComboBox.SelectedItem=TransportProgramTypeComboBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i=>i.Tag?.ToString()==program.ToString());
        NavigateTo(_contracts.Any(c=>c.ProgramType==program)?"Lines":"Contract");
    }


    internal void HomeAllTenders_Click(object sender,RoutedEventArgs e) {HomeTenderListBox.SelectedItem=null;RefreshHomeOperations();}


    internal void HomeIssue_Click(object sender,RoutedEventArgs e)
    {if(sender is Button {Tag:PaymentIssue issue}) OpenHomeTarget(issue.Target);}


    internal void HomeNextAction_Click(object sender,RoutedEventArgs e)
    {if(HomeMonthlyGrid.SelectedItem is MonthlyPaymentRow row) OpenHomeTarget(row.Issues.Count > 0 ? row.Issues[0].Target : "Progress");}


    internal void OpenHomeTarget(string target)
    {
        if(HomeMonthlyGrid.SelectedItem is not MonthlyPaymentRow row || IsArchiveCorrection) return;
        if(_editingHistoryId.HasValue || _editingRoute is not null || _editingContractTender is not null || _editingContractorKey is not null)
        {NightMessageBox.Show(View,"Önce açık düzenlemeyi kaydedin veya iptal edin.","TEHYS",MessageBoxButton.OK,MessageBoxImage.Information);return;}
        if(target=="Contract" && row.Contract is not null) {EditContractButton_Click(new Button{Tag=row.Contract},new RoutedEventArgs());return;}
        if(target=="Lines")
        {
            var route=_routes.FirstOrDefault(r=>PaymentOperationsService.RouteKey(ToCoreRoute(r))==PaymentOperationsService.RouteKey(row.Route));
            if(route is not null) {EditRouteButton_Click(new Button{Tag=route},new RoutedEventArgs());NavigateTo("Lines");return;}
        }
        if(target=="Contractors" && row.Contractor is not null)
        {
            var firm=_contractors.FirstOrDefault(f=>f.ProgramType==row.Route.ProgramType && f.TaxOrIdentityNumber==row.Contractor.TaxOrIdentityNumber);
            if(firm is not null) {EditContractorButton_Click(new Button{Tag=firm},new RoutedEventArgs());NavigateTo("Contractors");return;}
        }
        if(target=="Progress" && row.Payment is not null)
        {BeginHistoryOrArchiveCorrection(row.Payment);return;}
        NavigateTo(target);
        if(target=="Progress")
        {
            ProgressTenderListBox.SelectedItem=row.Contract;
            ProgressContractorComboBox.SelectedItem=_contractors.FirstOrDefault(c=>c.ProgramType==row.Route.ProgramType&&c.TaxOrIdentityNumber==row.Route.ContractorTaxOrIdentityNumber);
            ProgressRouteComboBox.SelectedItem=_routes.FirstOrDefault(r=>PaymentOperationsService.RouteKey(ToCoreRoute(r))==PaymentOperationsService.RouteKey(row.Route));
            if(HomeSelectedPeriod.HasValue) SelectProgressPeriod(HomeSelectedPeriod.Value);
        }
    }


    internal void HomeOutput_Click(object sender,RoutedEventArgs e)
    {
        if(HomeMonthlyGrid.SelectedItem is not MonthlyPaymentRow {Payment:{} selected}) return;
        var payment=_progressHistory.FirstOrDefault(p=>p.Id==selected.Id&&p.Input.ProgramType==selected.Input.ProgramType);
        if(payment is not null && payment!=selected)
        {NightMessageBox.Show(View,"Seçili hakediş değişmiş. Güncel tutarları yeniden kontrol edin.","TEHYS",MessageBoxButton.OK,MessageBoxImage.Information);RefreshHomeOperations();return;}
        if(payment is null || !EnsurePaymentPreflight(payment)) {RefreshHomeOperations();return;}
        _homeOutputPayment=payment;
        try {CreateSaveAllRouteDocumentsButton_Click(sender,e);}
        finally {_homeOutputPayment=null;RefreshHomeOperations();}
    }



    internal void UpdateHomeTenderSummary(ContractDraftData? contract)
    {
        if (contract is null)
        {
            HomeSelectedTenderSummaryTextBlock.Text = "İhale/sözleşme seçiniz.";
            return;
        }
        HomeSelectedTenderSummaryTextBlock.Text =
            $"İKN {contract.TenderNumber} • {contract.ProgramDisplayText} • " +
            $"{contract.StartDate:dd.MM.yyyy}–{contract.EndDate:dd.MM.yyyy} • " +
            $"{_routes.Count(x => IsRouteForContract(x, contract))} hat";
    }

}
