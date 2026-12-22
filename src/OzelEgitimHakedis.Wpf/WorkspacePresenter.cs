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
internal sealed class WorkspacePresenter
{
    private readonly ArchiveActionsController _archives;
    private readonly MainWindow _view;
    internal MainWindow View=>_view;
    internal WorkspaceState State {get;}
    internal IReadOnlyList<object> Modules {get;}
    private readonly WorkspaceNotifications _notifications=new();
    private readonly ContractorsController _contractors;
    private readonly ContractsController _contracts;
    private readonly CorrectionController _corrections;
    private readonly DataController _data;
    private readonly HomeController _home;
    private readonly WorkspaceInitializer _initialization;
    private readonly InputBehaviorInstaller _inputs;
    private readonly MaintenanceController _maintenance;
    private readonly EditorPresentationCoordinator _modes;
    private readonly NavigationCoordinator _navigation;
    private readonly OutputsController _outputs;
    private readonly PaymentController _payment;
    private readonly RecordsController _records;
    private readonly RoutesController _routes;
    private readonly SelectionCoordinator _selections;
    private readonly SettingsController _settings;
    internal WorkspacePresenter(MainWindow view,WorkspaceState? state=null)
    {
        _view=view;State=state??new();
        _contractors=new(new ContractorsView(view),State,_notifications);
        _contracts=new(new ContractsView(view),State,_notifications);
        _corrections=new(new CorrectionsView(view),State,_notifications);
        _data=new(new DataView(view),State,_notifications);
        _home=new(new HomeView(view),State,_notifications);
        _initialization=new(new InitializationView(view),State,_notifications);
        _inputs=new(new InputsView(view),State,_notifications);
        _maintenance=new(new MaintenanceView(view),State,_notifications);
        _modes=new(new ModesView(view),State,_notifications);
        _navigation=new(new NavigationView(view),State,_notifications);
        _outputs=new(new OutputsView(view),State,_notifications);
        _payment=new(new PaymentView(view),State,_notifications);
        _records=new(new RecordsView(view),State,_notifications);
        _routes=new(new RoutesView(view),State,_notifications);
        _selections=new(new SelectionsView(view),State,_notifications);
        _settings=new(new SettingsView(view),State,_notifications);
        _archives=new(new ArchiveActionsView(view),State,_notifications);
        Modules=new object[]{_archives,_contractors, _contracts, _corrections, _data, _home, _initialization, _inputs, _maintenance, _modes, _navigation, _outputs, _payment, _records, _routes, _selections, _settings};
        _contractors.Capabilities=new()
        {
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ConfirmLiveHistoryCorrection=_corrections.ConfirmLiveHistoryCorrection,
            FindContractor=_data.FindContractor,
            FindContractorByKey=_data.FindContractorByKey,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            NavigateToArchives=_records.NavigateToArchives,
            RefreshViewsAfterHistoryCorrection=_payment.RefreshViewsAfterHistoryCorrection,
            RefreshViewsAfterPersistenceRollback=_data.RefreshViewsAfterPersistenceRollback,
            RekeyHybridDrafts=_payment.RekeyHybridDrafts,
            RestoreHybridDraftIdentitySnapshot=_payment.RestoreHybridDraftIdentitySnapshot,
            RestoreLiveDataCollections=_data.RestoreLiveDataCollections,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetLiveHistoryCorrectionContext=_corrections.SetLiveHistoryCorrectionContext,
            TryGetSelectedTransportationProgramType=_contracts.TryGetSelectedTransportationProgramType,
            SavedHybridPaymentDrafts=()=>_payment.SavedHybridPaymentDrafts,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _contracts.Capabilities=new()
        {
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ClearProgressEntryFields=_payment.ClearProgressEntryFields,
            ConfirmLiveHistoryCorrection=_corrections.ConfirmLiveHistoryCorrection,
            FindContract=_data.FindContract,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            IsHistoryForContract=_data.IsHistoryForContract,
            IsOperationPayment=_home.IsOperationPayment,
            IsRouteForContract=_data.IsRouteForContract,
            NavigateToArchives=_records.NavigateToArchives,
            RefreshHomeOperations=_home.RefreshHomeOperations,
            RefreshViewsAfterHistoryCorrection=_payment.RefreshViewsAfterHistoryCorrection,
            RefreshViewsAfterPersistenceRollback=_data.RefreshViewsAfterPersistenceRollback,
            RekeyHybridDrafts=_payment.RekeyHybridDrafts,
            RestoreHybridDraftIdentitySnapshot=_payment.RestoreHybridDraftIdentitySnapshot,
            RestoreLiveDataCollections=_data.RestoreLiveDataCollections,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetLiveHistoryCorrectionContext=_corrections.SetLiveHistoryCorrectionContext,
            UpdateContractSelectors=_selections.UpdateContractSelectors,
            UpdateHomeTenderSummary=_home.UpdateHomeTenderSummary,
            UpdateProgressContractorAndRoutes=_payment.UpdateProgressContractorAndRoutes,
            UpdateRouteContractorSelector=_routes.UpdateRouteContractorSelector,
            UpdateRouteListView=_routes.UpdateRouteListView,
            UpdateRouteSummary=_routes.UpdateRouteSummary,
            SavedHybridPaymentDrafts=()=>_payment.SavedHybridPaymentDrafts,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _corrections.Capabilities=new()
        {
            ClearArchivedContractInputs=_contracts.ClearArchivedContractInputs,
            ClearArchivedContractorInputs=_contractors.ClearArchivedContractorInputs,
            ClearArchivedRouteInputs=_routes.ClearArchivedRouteInputs,
            ClearArchivedPaymentInputs=_payment.ClearArchivedPaymentInputs,

            ReadInputs=()=>new CorrectionInputSnapshot(_contracts.ReadCorrectionInput(),_contractors.ReadCorrectionInput(),_routes.ReadCorrectionInput(),_payment.ReadCorrectionInput()),
            ReadEditingPeriods=()=>_payment.EditingPeriodInput,
            AskHistoryEditTarget=_records.AskHistoryEditTarget,
            AttachEditingPeriods=_payment.AttachEditingPeriods,
            BeginContractHistoryEdit=_contracts.BeginContractHistoryEdit,
            BeginContractorHistoryEdit=_contractors.BeginContractorHistoryEdit,
            BeginHistoryOrArchiveCorrection=_records.BeginHistoryOrArchiveCorrection,
            BeginProgressHistoryEdit=_payment.BeginProgressHistoryEdit,
            BeginRouteHistoryEdit=_routes.BeginRouteHistoryEdit,
            ClearContractFormOnly=_contracts.ClearContractFormOnly,
            ClearContractValidationVisuals=_contracts.ClearContractValidationVisuals,
            ClearProgressEntryFields=_payment.ClearProgressEntryFields,
            ClearRouteValidationVisuals=_routes.ClearRouteValidationVisuals,
            FindContract=_data.FindContract,
            FindContractor=_data.FindContractor,
            GetLastCalculatedProgress=_payment.GetLastCalculatedProgress,
            IsOperationPayment=_home.IsOperationPayment,
            NavigateToArchives=_records.NavigateToArchives,
            ResetEditorUiToCreateMode=_modes.ResetEditorUiToCreateMode,
            RestoreLiveProgressEditorSelectorContext=_payment.RestoreLiveProgressEditorSelectorContext,
            SavePersistedData=_data.SavePersistedData,
            SetProgressEditorMode=_payment.SetProgressEditorMode,
            UpdateArchiveView=_records.UpdateArchiveView,
            UpdateProgressCalculationDisplay=_payment.UpdateProgressCalculationDisplay,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _data.Capabilities=new()
        {
            ClearContractFormOnly=_contracts.ClearContractFormOnly,
            GetSelectedContract=_selections.GetSelectedContract,
            HasLegacyContractVatExemption=_contractors.HasLegacyContractVatExemption,
            SavedHybridPaymentDrafts=()=>_payment.SavedHybridPaymentDrafts,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _home.Capabilities=new()
        {
            BeginHistoryOrArchiveCorrection=_records.BeginHistoryOrArchiveCorrection,
            BuildOfficialDocumentContextForPayment=_outputs.BuildOfficialDocumentContextForPayment,
            CreateSaveAllRouteDocumentsButton_Click=_outputs.CreateSaveAllRouteDocumentsButton_Click,
            EditContractButton_Click=_contracts.EditContractButton_Click,
            EditContractorButton_Click=_contractors.EditContractorButton_Click,
            EditRouteButton_Click=_routes.EditRouteButton_Click,
            EnsurePaymentPreflight=_outputs.EnsurePaymentPreflight,
            HasCurrentOutput=_outputs.HasCurrentOutput,
            HasOpenWorkForRestore=_maintenance.HasOpenWorkForRestore,
            IsRouteForContract=_data.IsRouteForContract,
            ReadOperationArchives=_records.ReadOperationArchives,
            RefreshRecordFilters=_records.RefreshRecordFilters,
            SelectProgressPeriod=_payment.SelectProgressPeriod,
            SnapshotData=_data.SnapshotData,
            TryGetSelectedTransportationProgramType=_contracts.TryGetSelectedTransportationProgramType,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _initialization.Capabilities=new()
        {
            ClearContractFormOnly=_contracts.ClearContractFormOnly,
            ClearProgressEntryFields=_payment.ClearProgressEntryFields,
            ConfigureArchiveCorrectionChangeTracking=_inputs.ConfigureArchiveCorrectionChangeTracking,
            ConfigureContractDisplay=_contracts.ConfigureContractDisplay,
            ConfigureContractValidationInputs=_contracts.ConfigureContractValidationInputs,
            ConfigureLiveCalculationTrace=_payment.ConfigureLiveCalculationTrace,
            ConfigureZeroValueInputs=_inputs.ConfigureZeroValueInputs,
            InitializeOperations=_home.InitializeOperations,
            LoadPersistedData=_data.LoadPersistedData,
            PopulateCalculationConstantsPanel=_settings.PopulateCalculationConstantsPanel,
            RefreshPeriodManagementStatus=_maintenance.RefreshPeriodManagementStatus,
            ResetEditorUiToCreateMode=_modes.ResetEditorUiToCreateMode,
            SetMinimumWageSupportInputMode=_payment.SetMinimumWageSupportInputMode,
            UpdateContractSelectors=_selections.UpdateContractSelectors,
            UpdateProgressRouteDefaults=_payment.UpdateProgressRouteDefaults,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _inputs.Capabilities=new()
        {
            InputChanged=_corrections.RefreshArchiveCorrectionStatus,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _maintenance.Capabilities=new()
        {
            ReadPaymentAmounts=_payment.PaymentAmountFields,
            ReadDefinitionFields=()=>_contracts.ReadOpenDefinitionFields().Concat(_routes.ReadOpenDefinitionFields()).Concat(_contractors.ReadOpenDefinitionFields()),
            CreateFreshWindow=()=>new WorkspaceWindowHandle(new MainWindow()),
            LoadPersistedData=_data.LoadPersistedData,
            LoadSignatoriesIntoFields=_settings.LoadSignatoriesIntoFields,
            PopulateCalculationConstantsPanel=_settings.PopulateCalculationConstantsPanel,
            SetHeaderSaveStatus=_data.SetHeaderSaveStatus,
            UpdateContractSelectors=_selections.UpdateContractSelectors,
            UpdateRouteSummary=_routes.UpdateRouteSummary,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
            ApplyWindowPreference=view.ApplyWindowLayoutPreference,
        };
        _modes.Capabilities=new()
        {
            ResetContractPresentation=_contracts.ResetContractPresentation,
            ResetPaymentPresentation=_payment.ResetPaymentPresentation,
            ResetRoutePresentation=_routes.ResetRoutePresentation,
            SetContractorEditorMode=_contractors.SetContractorEditorMode,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _navigation.Capabilities=new()
        {
            LoadSignatoriesIntoFields=_settings.LoadSignatoriesIntoFields,
            RefreshCalculationTraceLive=_payment.RefreshCalculationTraceLive,
            SelectRecordsSection=_records.SelectRecordsSection,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _outputs.Capabilities=new()
        {
            GetSelectedTransportationProgramType=_contracts.GetSelectedTransportationProgramType,
            IsRouteForContract=_data.IsRouteForContract,
            PaymentIssues=_data.PaymentIssues,
            RefreshHomeOperations=_home.RefreshHomeOperations,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _payment.Capabilities=new()
        {
            ObserveDefinitionTraceChanges=refresh=>{_contracts.ObserveContractTraceChanges(refresh);_contractors.ObserveContractorTraceChanges(refresh);},
            ClearContractAmountValidation=_contracts.ClearContractAmountValidation,
            BuildRoutePropagation=_routes.BuildRoutePropagation,
            ChooseHistoryMember=_records.ChooseHistoryMember,
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ClearLiveHistoryCorrectionContext=_corrections.ClearLiveHistoryCorrectionContext,
            ConfirmLiveHistoryCorrection=_corrections.ConfirmLiveHistoryCorrection,
            FindContract=_data.FindContract,
            FindContractor=_data.FindContractor,
            GetSelectedProgressLatestPayment=_outputs.GetSelectedProgressLatestPayment,
            GetSelectedTransportationProgramType=_contracts.GetSelectedTransportationProgramType,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            IsOperationPayment=_home.IsOperationPayment,
            IsRouteForContract=_data.IsRouteForContract,
            IsVatExemptForCurrentFirm=_contractors.IsVatExemptForCurrentFirm,
            NavigateToArchives=_records.NavigateToArchives,
            ReconcileSavedHybridSources=_data.ReconcileSavedHybridSources,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetLiveHistoryCorrectionContext=_corrections.SetLiveHistoryCorrectionContext,
            UpdateArchiveView=_records.UpdateArchiveView,
            UpdateOfficialTemplateLabels=_contracts.UpdateOfficialTemplateLabels,
            UpdateOutputRoutesForContract=_outputs.UpdateOutputRoutesForContract,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _records.Capabilities=new()
        {
            BeginProgressHistoryEdit=_payment.BeginProgressHistoryEdit,
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ClearLiveHistoryCorrectionContext=_corrections.ClearLiveHistoryCorrectionContext,
            ClearProgressEntryFields=_payment.ClearProgressEntryFields,
            EditProgressWithTarget=_corrections.EditProgressWithTarget,
            FindContract=_data.FindContract,
            FindContractor=_data.FindContractor,
            GetLastCalculatedProgress=_payment.GetLastCalculatedProgress,
            GetOutputBatchPayments=_outputs.GetOutputBatchPayments,
            GetSelectedTransportationProgramType=_contracts.GetSelectedTransportationProgramType,
            HasLegacyContractVatExemption=_contractors.HasLegacyContractVatExemption,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            RefreshViewsAfterPersistenceRollback=_data.RefreshViewsAfterPersistenceRollback,
            RestoreLiveDataCollections=_data.RestoreLiveDataCollections,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetProgressEditorMode=_payment.SetProgressEditorMode,
            HomeProgram=()=>_home.HomeProgram,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _routes.Capabilities=new()
        {
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ConfirmLiveHistoryCorrection=_corrections.ConfirmLiveHistoryCorrection,
            FindContract=_data.FindContract,
            FindContractor=_data.FindContractor,
            GetSelectedTransportationProgramType=_contracts.GetSelectedTransportationProgramType,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            IsOperationPayment=_home.IsOperationPayment,
            IsRouteForContract=_data.IsRouteForContract,
            NavigateToArchives=_records.NavigateToArchives,
            RefreshContractWorkNameDisplays=_contracts.RefreshContractWorkNameDisplays,
            RefreshViewsAfterHistoryCorrection=_payment.RefreshViewsAfterHistoryCorrection,
            RefreshViewsAfterPersistenceRollback=_data.RefreshViewsAfterPersistenceRollback,
            RekeyHybridDrafts=_payment.RekeyHybridDrafts,
            RestoreHybridDraftIdentitySnapshot=_payment.RestoreHybridDraftIdentitySnapshot,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetLiveHistoryCorrectionContext=_corrections.SetLiveHistoryCorrectionContext,
            UpdateHomeSummaryView=_contracts.UpdateHomeSummaryView,
            UpdateOutputRoutesForContract=_outputs.UpdateOutputRoutesForContract,
            UpdateProgressContractorAndRoutes=_payment.UpdateProgressContractorAndRoutes,
            SavedHybridPaymentDrafts=()=>_payment.SavedHybridPaymentDrafts,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _selections.Capabilities=new()
        {
            FindContract=_data.FindContract,
            GetSelectedTransportationProgramType=_contracts.GetSelectedTransportationProgramType,
            RefreshContractWorkNameDisplays=_contracts.RefreshContractWorkNameDisplays,
            RefreshContractorList=_contractors.RefreshContractorList,
            RefreshTenderList=_contracts.RefreshTenderList,
            UpdateContractorSummary=_contractors.UpdateContractorSummary,
            UpdateHomeTenderSummary=_home.UpdateHomeTenderSummary,
            UpdateOutputRoutesForContract=_outputs.UpdateOutputRoutesForContract,
            UpdateProgressContractorAndRoutes=_payment.UpdateProgressContractorAndRoutes,
            UpdateRouteContractorSelector=_routes.UpdateRouteContractorSelector,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _settings.Capabilities=new()
        {
            RefreshCalculationTraceLive=_payment.RefreshCalculationTraceLive,
            SavePersistedData=_data.SavePersistedData,
            Navigate=page=>view.NavigationButton_Click(new Button{Tag=page},new RoutedEventArgs()),ShellText=view.UpdateShellText,
        };
        _archives.Capabilities=new()
        {
            BeginProgressHistoryEdit=_payment.BeginProgressHistoryEdit,
            ChooseArchiveMember=_records.ChooseArchiveMember,
            ClearArchiveCorrectionState=_corrections.ClearArchiveCorrectionState,
            ClearProgressEntryFields=_payment.ClearProgressEntryFields,
            FindContract=_data.FindContract,
            FindContractor=_data.FindContractor,
            GetLastCalculatedProgress=_payment.GetLastCalculatedProgress,
            HasLegacyContractVatExemption=_contractors.HasLegacyContractVatExemption,
            IsArchiveCorrectionFor=_corrections.IsArchiveCorrectionFor,
            NavigateToArchives=_records.NavigateToArchives,
            OpenRecordsFolder=_records.OpenRecordsFolder,
            RefreshViewsAfterPersistenceRollback=_data.RefreshViewsAfterPersistenceRollback,
            RestoreLiveDataCollections=_data.RestoreLiveDataCollections,
            SaveArchiveCorrectionSnapshot=_corrections.SaveArchiveCorrectionSnapshot,
            SavePersistedData=_data.SavePersistedData,
            SetProgressEditorMode=_payment.SetProgressEditorMode,
            UpdateArchiveView=_records.UpdateArchiveView,
        };
        _notifications.Subscribe(ScreenRegion.HomeOperations,_home.RefreshHomeOperations);
        _notifications.Subscribe(ScreenRegion.Acceptance,_outputs.UpdateAcceptanceView);
        _notifications.Subscribe(ScreenRegion.Archives,_records.UpdateArchiveView);
        _notifications.Subscribe(ScreenRegion.ContractSelection,_selections.UpdateContractSelectors);
        _notifications.Subscribe(ScreenRegion.ContractSummary,_contracts.UpdateContractSummaryView);
        _notifications.Subscribe(ScreenRegion.Contractors,_contractors.UpdateContractorSummary);
        _notifications.Subscribe(ScreenRegion.History,_records.UpdateHistoryView);
        _notifications.Subscribe(ScreenRegion.HomeSummary,_contracts.UpdateHomeSummaryView);
        _notifications.Subscribe(ScreenRegion.Reports,_outputs.UpdateReportView);
        _notifications.Subscribe(ScreenRegion.Routes,_routes.UpdateRouteListView);
        _notifications.Subscribe(ScreenRegion.RouteSummary,_routes.UpdateRouteSummary);
        _notifications.Subscribe(ScreenRegion.Summary,_outputs.UpdateSummaryView);
    }
    internal bool _dataLoadFailed=>State._dataLoadFailed;
    internal void Initialize()=>_initialization.Initialize();
    internal bool TryNavigate(string page)=>_navigation.TryNavigate(page);
    internal void AfterNavigation(string page)=>_navigation.AfterNavigation(page);
    internal void AddRouteButton_Click(object sender, RoutedEventArgs e) => _routes.AddRouteButton_Click(sender, e);
    internal void ArchiveCurrentProgressButton_Click(object sender, RoutedEventArgs e) => _archives.ArchiveCurrentProgressButton_Click(sender, e);
    internal void BackupCreate_Click(object sender,RoutedEventArgs e) => _maintenance.BackupCreate_Click(sender, e);
    internal void BackupRestore_Click(object sender,RoutedEventArgs e) => _maintenance.BackupRestore_Click(sender, e);
    internal void CalculateProgressButton_Click(object sender, RoutedEventArgs e) => _payment.CalculateProgressButton_Click(sender, e);
    internal void CancelContractEditButton_Click(object sender, RoutedEventArgs e) => _contracts.CancelContractEditButton_Click(sender, e);
    internal void CancelContractorEditButton_Click(object sender, RoutedEventArgs e) => _contractors.CancelContractorEditButton_Click(sender, e);
    internal void CancelProgressEditButton_Click(object sender, RoutedEventArgs e) => _payment.CancelProgressEditButton_Click(sender, e);
    internal void CancelRouteEditButton_Click(object sender, RoutedEventArgs e) => _routes.CancelRouteEditButton_Click(sender, e);
    internal void ClearContractButton_Click(object sender, RoutedEventArgs e) => _contracts.ClearContractButton_Click(sender, e);
    internal void ClearContractorButton_Click(object sender, RoutedEventArgs e) => _contractors.ClearContractorButton_Click(sender, e);
    internal void ClearRecordFilters_Click(object sender,RoutedEventArgs e) => _records.ClearRecordFilters_Click(sender, e);
    internal void ClearRouteButton_Click(object sender, RoutedEventArgs e) => _routes.ClearRouteButton_Click(sender, e);
    internal void ClearTenderDate_Click(object sender, RoutedEventArgs e) => _contracts.ClearTenderDate_Click(sender, e);
    internal void ContractorSearch_TextChanged(object sender, TextChangedEventArgs e) => _contractors.ContractorSearch_TextChanged(sender, e);
    internal void ContractorVatExemptCheckBox_Changed(object sender, RoutedEventArgs e) => _contractors.ContractorVatExemptCheckBox_Changed(sender, e);
    internal void CorrectCurrentProgressButton_Click(object sender, RoutedEventArgs e) => _corrections.CorrectCurrentProgressButton_Click(sender, e);
    internal void CreateSaveAllRouteDocumentsButton_Click(object sender, RoutedEventArgs e) => _outputs.CreateSaveAllRouteDocumentsButton_Click(sender, e);
    internal void DeleteContractButton_Click(object sender, RoutedEventArgs e) => _contracts.DeleteContractButton_Click(sender, e);
    internal void DeleteContractorButton_Click(object sender, RoutedEventArgs e) => _contractors.DeleteContractorButton_Click(sender, e);
    internal void DeleteHistoryButton_Click(object sender, RoutedEventArgs e) => _records.DeleteHistoryButton_Click(sender, e);
    internal void DeleteRecords_Click(object sender, bool all = false, bool byPeriod = false) =>
        _records.DeleteRecords_Click(sender, all, byPeriod);
    internal void EditArchiveButton_Click(object sender, RoutedEventArgs e) => _records.EditArchiveButton_Click(sender, e);
    internal void EditContractButton_Click(object sender, RoutedEventArgs e) => _contracts.EditContractButton_Click(sender, e);
    internal void EditContractorButton_Click(object sender, RoutedEventArgs e) => _contractors.EditContractorButton_Click(sender, e);
    internal void EditHistoryButton_Click(object sender, RoutedEventArgs e) => _records.EditHistoryButton_Click(sender, e);
    internal void EditRouteButton_Click(object sender, RoutedEventArgs e) => _routes.EditRouteButton_Click(sender, e);
    internal void RouteServiceChanges_Click(object sender, RoutedEventArgs e) => _routes.RouteServiceChanges_Click(sender, e);
    internal void HomeAllTenders_Click(object sender,RoutedEventArgs e) => _home.HomeAllTenders_Click(sender, e);
    internal void HomeFilter_Changed(object sender,SelectionChangedEventArgs e) => _home.HomeFilter_Changed(sender, e);
    internal void HomeIssue_Click(object sender,RoutedEventArgs e) => _home.HomeIssue_Click(sender, e);
    internal void HomeMonthlyGrid_SelectionChanged(object sender,SelectionChangedEventArgs e) => _home.HomeMonthlyGrid_SelectionChanged(sender, e);
    internal void HomeNextAction_Click(object sender,RoutedEventArgs e) => _home.HomeNextAction_Click(sender, e);
    internal void HomeOutput_Click(object sender,RoutedEventArgs e) => _home.HomeOutput_Click(sender, e);
    internal void HomeRefresh_Click(object sender,RoutedEventArgs e) => _home.HomeRefresh_Click(sender, e);
    internal void HomeSearch_Changed(object sender,TextChangedEventArgs e) => _home.HomeSearch_Changed(sender, e);
    internal void HomeSetup_Click(object sender,RoutedEventArgs e) => _home.HomeSetup_Click(sender, e);
    internal void HomeTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _contracts.HomeTenderListBox_SelectionChanged(sender, e);
    internal void HybridColumnView_SelectionChanged(object sender,SelectionChangedEventArgs e) => _payment.HybridColumnView_SelectionChanged(sender, e);
    internal void HybridExportExcelButton_Click(object sender, RoutedEventArgs e) => _payment.HybridExportExcelButton_Click(sender, e);
    internal void HybridGrid_BeginningEdit(object sender, DataGridBeginningEditEventArgs e) => _payment.HybridGrid_BeginningEdit(sender, e);
    internal void HybridGrid_CellEditEnding(object sender,DataGridCellEditEndingEventArgs e) => _payment.HybridGrid_CellEditEnding(sender, e);
    internal void HybridGrid_Loaded(object sender, System.Windows.RoutedEventArgs e) => _payment.HybridGrid_Loaded(sender, e);
    internal void HybridGrid_LoadingRow(object sender,DataGridRowEventArgs e) => _payment.HybridGrid_LoadingRow(sender, e);
    internal void DeductionAdjustments_Click(object sender, RoutedEventArgs e) => _payment.DeductionAdjustments_Click();
    internal void AdditionalDeductions_Click(object sender) => _payment.AdditionalDeductions_Click(sender);
    internal void CentCorrection_Click() => _payment.CentCorrection_Click();
    internal void HybridPeriodChange_Click(object sender, RoutedEventArgs e) => _payment.HybridPeriodChange_Click(sender, e);
    internal void LoadArchiveButton_Click(object sender, RoutedEventArgs e) => _archives.LoadArchiveButton_Click(sender, e);
    internal void LoadSignatoriesButton_Click(object sender, RoutedEventArgs e) => _settings.LoadSignatoriesButton_Click(sender, e);
    internal void MinimumWageSupportEnabledCheckBox_Changed(object sender, RoutedEventArgs e) => _payment.MinimumWageSupportEnabledCheckBox_Changed(sender, e);
    internal void OpenArchiveFolderButton_Click(object sender, RoutedEventArgs e) => _archives.OpenArchiveFolderButton_Click(sender, e);
    internal void OpenHistoryFolderButton_Click(object sender, RoutedEventArgs e) => _records.OpenHistoryFolderButton_Click(sender, e);
    internal void OpenReportsFolder_Click(object sender, RoutedEventArgs e) => _outputs.OpenReportsFolder_Click(sender, e);
    internal void OutputTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _outputs.OutputTenderListBox_SelectionChanged(sender, e);
    internal void PrintAllRouteDocumentsButton_Click(object sender, RoutedEventArgs e) => _outputs.PrintAllRouteDocumentsButton_Click(sender, e);
    internal void ProgressContractorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _payment.ProgressContractorComboBox_SelectionChanged(sender, e);
    internal void ProgressPeriodMonthComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _payment.ProgressPeriodMonthComboBox_SelectionChanged(sender, e);
    internal void ProgressRouteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _payment.ProgressRouteComboBox_SelectionChanged(sender, e);
    internal void ProgressTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _contracts.ProgressTenderListBox_SelectionChanged(sender, e);
    internal void RecordsDateFilter_Changed(object sender,SelectionChangedEventArgs e) => _records.RecordsDateFilter_Changed(sender, e);
    internal void RecordsFilter_Changed(object sender,TextChangedEventArgs e) => _records.RecordsFilter_Changed(sender, e);
    internal void RecordsGrid_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e) => _records.RecordsGrid_IsVisibleChanged(sender, e);
    internal void RecordsGrid_SizeChanged(object sender, SizeChangedEventArgs e) => _records.RecordsGrid_SizeChanged(sender, e);
    internal void RecordsTabs_SelectionChanged(object sender, SelectionChangedEventArgs e) => _records.RecordsTabs_SelectionChanged(sender, e);
    internal void RecordsToggleFilter_Changed(object sender,RoutedEventArgs e) => _records.RecordsToggleFilter_Changed(sender, e);
    internal void RemoveRouteButton_Click(object sender, RoutedEventArgs e) => _routes.RemoveRouteButton_Click(sender, e);
    internal void ReportPayment_SelectionChanged(object sender, SelectionChangedEventArgs e) => _outputs.ReportPayment_SelectionChanged(sender, e);
    internal void ReportRouteComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _outputs.ReportRouteComboBox_SelectionChanged(sender, e);
    internal void ResetCalculationConstantsFieldsButton_Click(object sender, RoutedEventArgs e) => _settings.ResetCalculationConstantsFieldsButton_Click(sender, e);
    internal void RouteContractorListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _contracts.RouteContractorListBox_SelectionChanged(sender, e);
    internal void RouteDate_InvalidInput(object? sender, DatePickerDateValidationErrorEventArgs e) => _routes.RouteDate_InvalidInput(sender, e);
    internal void RouteSearch_TextChanged(object sender, TextChangedEventArgs e) => _routes.RouteSearch_TextChanged(sender, e);
    internal void RouteTenderListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _contracts.RouteTenderListBox_SelectionChanged(sender, e);
    internal void SaveCalculationConstantsButton_Click(object sender, RoutedEventArgs e) => _settings.SaveCalculationConstantsButton_Click(sender, e);
    internal void SaveContractButton_Click(object sender, RoutedEventArgs e) => _contracts.SaveContractButton_Click(sender, e);
    internal void SaveContractorButton_Click(object sender, RoutedEventArgs e) => _contractors.SaveContractorButton_Click(sender, e);
    internal void SaveSignatoriesButton_Click(object sender, RoutedEventArgs e) => _settings.SaveSignatoriesButton_Click(sender, e);
    internal void StartNewPeriod_Click(object sender, RoutedEventArgs e) => _maintenance.StartNewPeriod_Click(sender, e);
    internal void TemporaryCalculationTraceButton_Click(object sender, RoutedEventArgs e) => _payment.TemporaryCalculationTraceButton_Click(sender, e);
    internal void TenderDate_Changed(object? sender, SelectionChangedEventArgs e) => _contracts.TenderDate_Changed(sender, e);
    internal void TenderDate_InvalidInput(object? sender, DatePickerDateValidationErrorEventArgs e) => _contracts.TenderDate_InvalidInput(sender, e);
    internal void TenderSearch_TextChanged(object sender, TextChangedEventArgs e) => _contracts.TenderSearch_TextChanged(sender, e);
    internal void TransportProgramTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => _contractors.TransportProgramTypeComboBox_SelectionChanged(sender, e);
    internal void UpdateHybridRoutesButton_Click(object sender, RoutedEventArgs e) => _payment.UpdateHybridRoutesButton_Click(sender, e);
    internal void ViewHistoryCalculationButton_Click(object sender, RoutedEventArgs e) => _payment.ViewHistoryCalculationButton_Click(sender, e);
}
