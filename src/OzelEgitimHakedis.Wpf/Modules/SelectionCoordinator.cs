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
internal sealed class SelectionCoordinator
{
    private readonly ISelectionsView _view;
    private readonly ISelectionsState _state;
    private readonly WorkspaceNotifications _notifications;
    internal SelectionsCapabilities Capabilities {private get;set;}=null!;
    internal SelectionCoordinator(ISelectionsView view,ISelectionsState state,WorkspaceNotifications notifications) {_view=view;_state=state;_notifications=notifications;}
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
    private System.Windows.Controls.TextBox ContractNumberTextBox => _view.ContractNumberTextBox;
    private System.Windows.Controls.ComboBox HomeTenderListBox => _view.HomeTenderListBox;
    private System.Windows.Controls.ComboBox OutputTenderListBox => _view.OutputTenderListBox;
    private System.Windows.Controls.ComboBox ProgressTenderListBox => _view.ProgressTenderListBox;
    private System.Windows.Controls.ComboBox RouteContractorListBox => _view.RouteContractorListBox;
    private System.Windows.Controls.ComboBox RouteTenderListBox => _view.RouteTenderListBox;
    private System.Windows.Controls.ItemsControl RoutesListBox => _view.RoutesListBox;
    private System.Windows.Controls.TextBox TenderNumberTextBox => _view.TenderNumberTextBox;
    private ObservableCollection<ContractDraftData> _contracts {get=>_state._contracts;}
    private bool _suppressSelectionEvents {get=>_state._suppressSelectionEvents;set=>_state._suppressSelectionEvents=value;}
    private ContractDraftData? FindContract(

        string? tenderNumber,

        string? contractNumber,

        TransportationProgramType? programType = null) => Capabilities.FindContract(tenderNumber, contractNumber, programType);
    private TransportationProgramType GetSelectedTransportationProgramType() => Capabilities.GetSelectedTransportationProgramType();
    private void RefreshContractWorkNameDisplays() => Capabilities.RefreshContractWorkNameDisplays();
    private void RefreshContractorList() => Capabilities.RefreshContractorList();
    private void RefreshTenderList() => Capabilities.RefreshTenderList();
    private void UpdateContractorSummary() => Capabilities.UpdateContractorSummary();
    private void UpdateHomeTenderSummary(ContractDraftData? contract) => Capabilities.UpdateHomeTenderSummary(contract);
    private void UpdateOutputRoutesForContract(ContractDraftData? contract) => Capabilities.UpdateOutputRoutesForContract(contract);
    private void UpdateProgressContractorAndRoutes(ContractDraftData? contract, bool preserveSelection = true) => Capabilities.UpdateProgressContractorAndRoutes(contract, preserveSelection);
    private void UpdateRouteContractorSelector(ContractDraftData? contract) => Capabilities.UpdateRouteContractorSelector(contract);


    internal ContractDraftData? GetSelectedContract()
    {
        return HomeTenderListBox.SelectedItem as ContractDraftData
            ?? RouteTenderListBox.SelectedItem as ContractDraftData
            ?? ProgressTenderListBox.SelectedItem as ContractDraftData
            ?? FindContract(TenderNumberTextBox.Text, ContractNumberTextBox.Text, GetSelectedTransportationProgramType())
            ?? _contracts.FirstOrDefault();
    }


    internal void UpdateContractSelectors()
    {
        RefreshContractWorkNameDisplays();
        var selectedProgram = GetSelectedTransportationProgramType();
        var scopedContracts = _contracts.Where(x => x.ProgramType == selectedProgram).ToArray();
        var selectedTender = TenderNumberTextBox.Text.Trim();
        var selectedContractNumber = ContractNumberTextBox.Text.Trim();
        var previousHome = HomeTenderListBox.SelectedItem as ContractDraftData;
        var previousRoute = RouteTenderListBox.SelectedItem as ContractDraftData;
        var previousProgress = ProgressTenderListBox.SelectedItem as ContractDraftData;
        var previousOutput = OutputTenderListBox.SelectedItem as ContractDraftData;

        var contract = FindContract(selectedTender, selectedContractNumber, selectedProgram)
                       ?? (previousRoute is null ? null : FindContract(previousRoute.TenderNumber, previousRoute.ContractNumber, selectedProgram))
                       ?? scopedContracts.FirstOrDefault();
        var homeContract = previousHome is null
            ? contract
            : FindContract(previousHome.TenderNumber, previousHome.ContractNumber, previousHome.ProgramType) ?? contract;
        var progressContract = previousProgress is null
            ? null
            : FindContract(previousProgress.TenderNumber, previousProgress.ContractNumber, previousProgress.ProgramType);
        var outputContract = previousOutput is null
            ? contract
            : FindContract(previousOutput.TenderNumber, previousOutput.ContractNumber, previousOutput.ProgramType) ?? contract;

        _suppressSelectionEvents = true;
        try
        {
            HomeTenderListBox.ItemsSource = _contracts.ToArray();
            RouteTenderListBox.ItemsSource = _contracts.ToArray();
            ProgressTenderListBox.ItemsSource = _contracts.ToArray();
            OutputTenderListBox.ItemsSource = _contracts.ToArray();
            RefreshTenderList();
            RefreshContractorList();

            HomeTenderListBox.SelectedItem = homeContract;
            RouteTenderListBox.SelectedItem = contract;
            ProgressTenderListBox.SelectedItem = progressContract;
            OutputTenderListBox.SelectedItem = outputContract;
        }
        finally
        {
            _suppressSelectionEvents = false;
        }

        UpdateContractorSummary();
        if (contract is not null)
            UpdateRouteContractorSelector(contract);
        else
        {
            RouteContractorListBox.ItemsSource = Array.Empty<ContractorDraft>();
            RoutesListBox.ItemsSource = Array.Empty<RouteDraft>();
        }

        UpdateOutputRoutesForContract(outputContract);
        UpdateHomeTenderSummary(homeContract);
        UpdateProgressContractorAndRoutes(progressContract, preserveSelection: false);
    }

}
