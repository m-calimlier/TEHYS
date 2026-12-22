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
internal interface IContractorsView { Window Owner { get; }
    System.Windows.Controls.Button CancelContractorEditButton { get; }
    System.Windows.Controls.Button ClearContractorButton { get; }
    System.Windows.Controls.TextBox ContractorBankTextBox { get; }
    System.Windows.Controls.TextBlock ContractorCountTextBlock { get; }
    System.Windows.Controls.TextBlock ContractorEditingProgramTextBlock { get; }
    System.Windows.Controls.TextBlock ContractorEditorTitleTextBlock { get; }
    System.Windows.Controls.Border ContractorListEmptyBorder { get; }
    System.Windows.Controls.TextBlock ContractorListEmptyTextBlock { get; }
    System.Windows.Controls.TextBox ContractorNameTextBox { get; }
    System.Windows.Controls.ComboBox ContractorProgramComboBox { get; }
    System.Windows.Controls.TextBox ContractorSearchTextBox { get; }
    System.Windows.Controls.TextBlock ContractorStatusTextBlock { get; }
    System.Windows.Controls.TextBox ContractorTaxTextBox { get; }
    System.Windows.Controls.Border ContractorValidationBanner { get; }
    System.Windows.Controls.TextBlock ContractorValidationMessageTextBlock { get; }
    System.Windows.Controls.CheckBox ContractorVatExemptCheckBox { get; }
    System.Windows.Controls.ItemsControl ContractorsListBox { get; }
    System.Windows.Controls.ComboBox ProgressContractorComboBox { get; }
    System.Windows.Controls.Button SaveContractorButton { get; }
}
internal sealed class ContractorsView(MainWindow window) : IContractorsView
{
    public Window Owner=>window;
    public System.Windows.Controls.Button CancelContractorEditButton => window.CancelContractorEditButton;
    public System.Windows.Controls.Button ClearContractorButton => window.ClearContractorButton;
    public System.Windows.Controls.TextBox ContractorBankTextBox => window.ContractorBankTextBox;
    public System.Windows.Controls.TextBlock ContractorCountTextBlock => window.ContractorCountTextBlock;
    public System.Windows.Controls.TextBlock ContractorEditingProgramTextBlock => window.ContractorEditingProgramTextBlock;
    public System.Windows.Controls.TextBlock ContractorEditorTitleTextBlock => window.ContractorEditorTitleTextBlock;
    public System.Windows.Controls.Border ContractorListEmptyBorder => window.ContractorListEmptyBorder;
    public System.Windows.Controls.TextBlock ContractorListEmptyTextBlock => window.ContractorListEmptyTextBlock;
    public System.Windows.Controls.TextBox ContractorNameTextBox => window.ContractorNameTextBox;
    public System.Windows.Controls.ComboBox ContractorProgramComboBox => window.ContractorProgramComboBox;
    public System.Windows.Controls.TextBox ContractorSearchTextBox => window.ContractorSearchTextBox;
    public System.Windows.Controls.TextBlock ContractorStatusTextBlock => window.ContractorStatusTextBlock;
    public System.Windows.Controls.TextBox ContractorTaxTextBox => window.ContractorTaxTextBox;
    public System.Windows.Controls.Border ContractorValidationBanner => window.ContractorValidationBanner;
    public System.Windows.Controls.TextBlock ContractorValidationMessageTextBlock => window.ContractorValidationMessageTextBlock;
    public System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => window.ContractorVatExemptCheckBox;
    public System.Windows.Controls.ItemsControl ContractorsListBox => window.ContractorsListBox;
    public System.Windows.Controls.ComboBox ProgressContractorComboBox => window.ProgressContractorComboBox;
    public System.Windows.Controls.Button SaveContractorButton => window.SaveContractorButton;
}
internal interface IContractsView { Window Owner { get; }
    System.Windows.Controls.TextBlock CalculationSheetNameTextBlock { get; }
    System.Windows.Controls.Button CancelContractEditButton { get; }
    System.Windows.Controls.Button ClearContractButton { get; }
    System.Windows.Controls.TextBlock ContractAmountSummaryTextBlock { get; }
    System.Windows.Controls.TextBox ContractAmountTextBox { get; }
    System.Windows.Controls.DatePicker ContractDatePicker { get; }
    System.Windows.Controls.TextBlock ContractEditorSubtitleTextBlock { get; }
    System.Windows.Controls.TextBlock ContractEditorTitleTextBlock { get; }
    System.Windows.Controls.TextBlock ContractEndSummaryTextBlock { get; }
    System.Windows.Controls.TextBox ContractNumberTextBox { get; }
    System.Windows.Controls.TextBox OfficialContractNumberTextBox { get; }
    System.Windows.Controls.TextBlock ContractStartSummaryTextBlock { get; }
    System.Windows.Controls.TextBlock ContractStatusSummaryTextBlock { get; }
    System.Windows.Controls.TextBlock ContractStatusTextBlock { get; }
    System.Windows.Controls.TextBlock ContractSummaryAmountTextBlock { get; }
    System.Windows.Controls.TextBlock ContractSummaryContractTextBlock { get; }
    System.Windows.Controls.TextBlock ContractSummaryTenderTextBlock { get; }
    System.Windows.Controls.TextBlock ContractSummaryVatTextBlock { get; }
    System.Windows.Controls.TextBlock ContractSummaryWorkDaysTextBlock { get; }
    System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox { get; }
    System.Windows.Controls.Border ContractValidationBanner { get; }
    System.Windows.Controls.TextBlock ContractValidationMessageTextBlock { get; }
    System.Windows.Controls.TextBox ContractWorkDaysTextBox { get; }
    System.Windows.Controls.DatePicker ExtensionApprovalDatePicker { get; }
    System.Windows.Controls.CheckBox ContractExtensionCheckBox { get; }
    System.Windows.Controls.DatePicker ExtensionEndDatePicker { get; }
    System.Windows.Controls.TextBox ExtensionApprovalNumberTextBox { get; }
    System.Windows.Controls.TextBox ExtensionApprovalAuthorityTextBox { get; }
    System.Windows.Controls.TextBox ExtensionWorkDaysTextBox { get; }
    System.Windows.Controls.CheckBox ContractorVatExemptCheckBox { get; }
    System.Windows.Controls.ItemsControl ContractsListBox { get; }
    System.Windows.Controls.DatePicker EndDatePicker { get; }
    System.Windows.Controls.TextBlock GuidePriceDifferenceLabel { get; }
    System.Windows.Controls.TextBlock GuidePriceDifferenceResultLabel { get; }
    System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock { get; }
    System.Windows.Controls.ComboBox HomeTenderListBox { get; }
    System.Windows.Controls.DataGrid MultiRoutePaymentGrid { get; }
    System.Windows.Controls.TextBlock NetControlLabel { get; }
    System.Windows.Controls.TextBlock NetPayableLabel { get; }
    System.Windows.Controls.TextBlock PriceDifferenceLabel { get; }
    System.Windows.Controls.TextBlock ProgressNetSummaryLabel { get; }
    System.Windows.Controls.TextBlock ProgressRouteNameLabel { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.ComboBox ReportRouteComboBox { get; }
    System.Windows.Controls.ComboBox RouteContractorListBox { get; }
    System.Windows.Controls.TextBlock RouteNameLabel { get; }
    System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock { get; }
    System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock { get; }
    System.Windows.Controls.ComboBox RouteTenderListBox { get; }
    System.Windows.Controls.Button SaveContractButton { get; }
    System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock { get; }
    System.Windows.Controls.DatePicker StartDatePicker { get; }
    System.Windows.Controls.DatePicker TenderDatePicker { get; }
    System.Windows.Controls.TextBlock TenderListCountTextBlock { get; }
    System.Windows.Controls.Border TenderListEmptyBorder { get; }
    System.Windows.Controls.TextBlock TenderListEmptyTextBlock { get; }
    System.Windows.Controls.TextBox TenderNumberTextBox { get; }
    System.Windows.Controls.TextBox TenderSearchTextBox { get; }
    System.Windows.Controls.TextBlock TransportPriceDifferenceResultLabel { get; }
    System.Windows.Controls.ComboBox TransportProgramTypeComboBox { get; }
}
internal sealed class ContractsView(MainWindow window) : IContractsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock CalculationSheetNameTextBlock => window.CalculationSheetNameTextBlock;
    public System.Windows.Controls.Button CancelContractEditButton => window.CancelContractEditButton;
    public System.Windows.Controls.Button ClearContractButton => window.ClearContractButton;
    public System.Windows.Controls.TextBlock ContractAmountSummaryTextBlock => window.ContractAmountSummaryTextBlock;
    public System.Windows.Controls.TextBox ContractAmountTextBox => window.ContractAmountTextBox;
    public System.Windows.Controls.DatePicker ContractDatePicker => window.ContractDatePicker;
    public System.Windows.Controls.TextBlock ContractEditorSubtitleTextBlock => window.ContractEditorSubtitleTextBlock;
    public System.Windows.Controls.TextBlock ContractEditorTitleTextBlock => window.ContractEditorTitleTextBlock;
    public System.Windows.Controls.TextBlock ContractEndSummaryTextBlock => window.ContractEndSummaryTextBlock;
    public System.Windows.Controls.TextBox ContractNumberTextBox => window.ContractNumberTextBox;
    public System.Windows.Controls.TextBox OfficialContractNumberTextBox => window.OfficialContractNumberTextBox;
    public System.Windows.Controls.TextBlock ContractStartSummaryTextBlock => window.ContractStartSummaryTextBlock;
    public System.Windows.Controls.TextBlock ContractStatusSummaryTextBlock => window.ContractStatusSummaryTextBlock;
    public System.Windows.Controls.TextBlock ContractStatusTextBlock => window.ContractStatusTextBlock;
    public System.Windows.Controls.TextBlock ContractSummaryAmountTextBlock => window.ContractSummaryAmountTextBlock;
    public System.Windows.Controls.TextBlock ContractSummaryContractTextBlock => window.ContractSummaryContractTextBlock;
    public System.Windows.Controls.TextBlock ContractSummaryTenderTextBlock => window.ContractSummaryTenderTextBlock;
    public System.Windows.Controls.TextBlock ContractSummaryVatTextBlock => window.ContractSummaryVatTextBlock;
    public System.Windows.Controls.TextBlock ContractSummaryWorkDaysTextBlock => window.ContractSummaryWorkDaysTextBlock;
    public System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox => window.ContractTransportDailyPriceTextBox;
    public System.Windows.Controls.Border ContractValidationBanner => window.ContractValidationBanner;
    public System.Windows.Controls.TextBlock ContractValidationMessageTextBlock => window.ContractValidationMessageTextBlock;
    public System.Windows.Controls.TextBox ContractWorkDaysTextBox => window.ContractWorkDaysTextBox;
    public System.Windows.Controls.DatePicker ExtensionApprovalDatePicker => window.ExtensionApprovalDatePicker;
    public System.Windows.Controls.CheckBox ContractExtensionCheckBox => window.ContractExtensionCheckBox;
    public System.Windows.Controls.DatePicker ExtensionEndDatePicker => window.ExtensionEndDatePicker;
    public System.Windows.Controls.TextBox ExtensionApprovalNumberTextBox => window.ExtensionApprovalNumberTextBox;
    public System.Windows.Controls.TextBox ExtensionApprovalAuthorityTextBox => window.ExtensionApprovalAuthorityTextBox;
    public System.Windows.Controls.TextBox ExtensionWorkDaysTextBox => window.ExtensionWorkDaysTextBox;
    public System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => window.ContractorVatExemptCheckBox;
    public System.Windows.Controls.ItemsControl ContractsListBox => window.ContractsListBox;
    public System.Windows.Controls.DatePicker EndDatePicker => window.EndDatePicker;
    public System.Windows.Controls.TextBlock GuidePriceDifferenceLabel => window.GuidePriceDifferenceLabel;
    public System.Windows.Controls.TextBlock GuidePriceDifferenceResultLabel => window.GuidePriceDifferenceResultLabel;
    public System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock => window.GuidePriceDifferenceResultTextBlock;
    public System.Windows.Controls.ComboBox HomeTenderListBox => window.HomeTenderListBox;
    public System.Windows.Controls.DataGrid MultiRoutePaymentGrid => window.MultiRoutePaymentGrid;
    public System.Windows.Controls.TextBlock NetControlLabel => window.NetControlLabel;
    public System.Windows.Controls.TextBlock NetPayableLabel => window.NetPayableLabel;
    public System.Windows.Controls.TextBlock PriceDifferenceLabel => window.PriceDifferenceLabel;
    public System.Windows.Controls.TextBlock ProgressNetSummaryLabel => window.ProgressNetSummaryLabel;
    public System.Windows.Controls.TextBlock ProgressRouteNameLabel => window.ProgressRouteNameLabel;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.ComboBox ReportRouteComboBox => window.ReportRouteComboBox;
    public System.Windows.Controls.ComboBox RouteContractorListBox => window.RouteContractorListBox;
    public System.Windows.Controls.TextBlock RouteNameLabel => window.RouteNameLabel;
    public System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock => window.RouteSelectedContractorTextBlock;
    public System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock => window.RouteSelectedTenderTextBlock;
    public System.Windows.Controls.ComboBox RouteTenderListBox => window.RouteTenderListBox;
    public System.Windows.Controls.Button SaveContractButton => window.SaveContractButton;
    public System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock => window.ServiceReportSheetNameTextBlock;
    public System.Windows.Controls.DatePicker StartDatePicker => window.StartDatePicker;
    public System.Windows.Controls.DatePicker TenderDatePicker => window.TenderDatePicker;
    public System.Windows.Controls.TextBlock TenderListCountTextBlock => window.TenderListCountTextBlock;
    public System.Windows.Controls.Border TenderListEmptyBorder => window.TenderListEmptyBorder;
    public System.Windows.Controls.TextBlock TenderListEmptyTextBlock => window.TenderListEmptyTextBlock;
    public System.Windows.Controls.TextBox TenderNumberTextBox => window.TenderNumberTextBox;
    public System.Windows.Controls.TextBox TenderSearchTextBox => window.TenderSearchTextBox;
    public System.Windows.Controls.TextBlock TransportPriceDifferenceResultLabel => window.TransportPriceDifferenceResultLabel;
    public System.Windows.Controls.ComboBox TransportProgramTypeComboBox => window.TransportProgramTypeComboBox;
}
internal interface ICorrectionsView { Window Owner { get; }
    System.Windows.Controls.TextBlock ArchiveStatusTextBlock { get; }
    System.Windows.Controls.TextBlock CalculationStatusTextBlock { get; }
    System.Windows.Controls.TextBlock ContractStatusTextBlock { get; }
    System.Windows.Controls.TextBlock ContractorStatusTextBlock { get; }
    System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock { get; }
    System.Windows.Controls.TextBlock RouteStatusTextBlock { get; }
}
internal sealed class CorrectionsView(MainWindow window) : ICorrectionsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock ArchiveStatusTextBlock => window.ArchiveStatusTextBlock;
    public System.Windows.Controls.TextBlock CalculationStatusTextBlock => window.CalculationStatusTextBlock;
    public System.Windows.Controls.TextBlock ContractStatusTextBlock => window.ContractStatusTextBlock;
    public System.Windows.Controls.TextBlock ContractorStatusTextBlock => window.ContractorStatusTextBlock;
    public System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock => window.ProgressCalculationSummaryTextBlock;
    public System.Windows.Controls.TextBlock RouteStatusTextBlock => window.RouteStatusTextBlock;
}
internal interface IDataView { Window Owner { get; }
    System.Windows.Shapes.Ellipse HeaderSaveStatusDot { get; }
    System.Windows.Controls.TextBlock HeaderSaveStatusTextBlock { get; }
}
internal sealed class DataView(MainWindow window) : IDataView
{
    public Window Owner=>window;
    public System.Windows.Shapes.Ellipse HeaderSaveStatusDot => window.HeaderSaveStatusDot;
    public System.Windows.Controls.TextBlock HeaderSaveStatusTextBlock => window.HeaderSaveStatusTextBlock;
}
internal interface IHomeView { Window Owner { get; }
    System.Windows.Controls.TextBlock BackupStatusText { get; }
    System.Windows.Controls.TextBlock HomeDeductionsValue { get; }
    System.Windows.Controls.TextBlock HomeDifferenceValue { get; }
    System.Windows.Controls.TextBlock HomeFinanceScopeText { get; }
    System.Windows.Controls.TextBlock HomeFirmsValue { get; }
    System.Windows.Controls.TextBlock HomeGrossValue { get; }
    System.Windows.Controls.ItemsControl HomeIssuesList { get; }
    System.Windows.Controls.TextBlock HomeListMessage { get; }
    System.Windows.Controls.DataGrid HomeMonthlyGrid { get; }
    System.Windows.Controls.TextBlock HomeNetValue { get; }
    System.Windows.Controls.Button HomeNextActionButton { get; }
    System.Windows.Controls.TextBlock HomePaymentAmounts { get; }
    System.Windows.Controls.TextBlock HomePaymentDetails { get; }
    System.Windows.Controls.TextBlock HomePaymentSummary { get; }
    System.Windows.Controls.ComboBox HomePeriodMonthComboBox { get; }
    System.Windows.Controls.ComboBox HomeProgramComboBox { get; }
    System.Windows.Controls.TextBlock HomeRoutesCaption { get; }
    System.Windows.Controls.TextBlock HomeRoutesValue { get; }
    System.Windows.Controls.Button HomeSavePdfsButton { get; }
    System.Windows.Controls.TextBox HomeSearchBox { get; }
    System.Windows.Controls.TextBlock HomeSelectedTenderSummaryTextBlock { get; }
    System.Windows.Controls.Button HomeSetupButton { get; }
    System.Windows.Controls.ComboBox HomeStatusComboBox { get; }
    System.Windows.Controls.ComboBox HomeTenderListBox { get; }
    System.Windows.Controls.TextBlock HomeTransportValue { get; }
    System.Windows.Controls.TextBlock HomeVatValue { get; }
    System.Windows.Controls.ComboBox ProgressContractorComboBox { get; }
    System.Windows.Controls.ListBox ProgressRouteComboBox { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.ComboBox TransportProgramTypeComboBox { get; }
}
internal sealed class HomeView(MainWindow window) : IHomeView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock BackupStatusText => window.BackupStatusText;
    public System.Windows.Controls.TextBlock HomeDeductionsValue => window.HomeDeductionsValue;
    public System.Windows.Controls.TextBlock HomeDifferenceValue => window.HomeDifferenceValue;
    public System.Windows.Controls.TextBlock HomeFinanceScopeText => window.HomeFinanceScopeText;
    public System.Windows.Controls.TextBlock HomeFirmsValue => window.HomeFirmsValue;
    public System.Windows.Controls.TextBlock HomeGrossValue => window.HomeGrossValue;
    public System.Windows.Controls.ItemsControl HomeIssuesList => window.HomeIssuesList;
    public System.Windows.Controls.TextBlock HomeListMessage => window.HomeListMessage;
    public System.Windows.Controls.DataGrid HomeMonthlyGrid => window.HomeMonthlyGrid;
    public System.Windows.Controls.TextBlock HomeNetValue => window.HomeNetValue;
    public System.Windows.Controls.Button HomeNextActionButton => window.HomeNextActionButton;
    public System.Windows.Controls.TextBlock HomePaymentAmounts => window.HomePaymentAmounts;
    public System.Windows.Controls.TextBlock HomePaymentDetails => window.HomePaymentDetails;
    public System.Windows.Controls.TextBlock HomePaymentSummary => window.HomePaymentSummary;
    public System.Windows.Controls.ComboBox HomePeriodMonthComboBox => window.HomePeriodMonthComboBox;
    public System.Windows.Controls.ComboBox HomeProgramComboBox => window.HomeProgramComboBox;
    public System.Windows.Controls.TextBlock HomeRoutesCaption => window.HomeRoutesCaption;
    public System.Windows.Controls.TextBlock HomeRoutesValue => window.HomeRoutesValue;
    public System.Windows.Controls.Button HomeSavePdfsButton => window.HomeSavePdfsButton;
    public System.Windows.Controls.TextBox HomeSearchBox => window.HomeSearchBox;
    public System.Windows.Controls.TextBlock HomeSelectedTenderSummaryTextBlock => window.HomeSelectedTenderSummaryTextBlock;
    public System.Windows.Controls.Button HomeSetupButton => window.HomeSetupButton;
    public System.Windows.Controls.ComboBox HomeStatusComboBox => window.HomeStatusComboBox;
    public System.Windows.Controls.ComboBox HomeTenderListBox => window.HomeTenderListBox;
    public System.Windows.Controls.TextBlock HomeTransportValue => window.HomeTransportValue;
    public System.Windows.Controls.TextBlock HomeVatValue => window.HomeVatValue;
    public System.Windows.Controls.ComboBox ProgressContractorComboBox => window.ProgressContractorComboBox;
    public System.Windows.Controls.ListBox ProgressRouteComboBox => window.ProgressRouteComboBox;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.ComboBox TransportProgramTypeComboBox => window.TransportProgramTypeComboBox;
}
internal interface IInitializationView { Window Owner { get; }
    System.Windows.Controls.DataGrid ArchiveItemsControl { get; }
    System.Windows.Controls.ItemsControl ContractorsListBox { get; }
    System.Windows.Controls.TextBox DiscountTextBox { get; }
    System.Windows.Controls.DatePicker EndDatePicker { get; }
    System.Windows.Controls.TextBox GuideDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox GuideDiscountTextBox { get; }
    System.Windows.Controls.TextBox GuidePriceDifferenceTextBox { get; }
    System.Windows.Controls.TextBox GuideWorkDaysTextBox { get; }
    System.Windows.Controls.DataGrid HistoryItemsControl { get; }
    System.Windows.Controls.ComboBox HomeTenderListBox { get; }
    System.Windows.Controls.TextBox InspectionPenaltyTextBox { get; }
    System.Windows.Controls.TextBox MinimumWageSupportTextBox { get; }
    System.Windows.Controls.DataGrid MultiRoutePaymentGrid { get; }
    System.Windows.Controls.ComboBox OutputTenderListBox { get; }
    System.Windows.Controls.ListBox ProgressRouteComboBox { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.ListBox ReportItemsControl { get; }
    System.Windows.Controls.ComboBox ReportRouteComboBox { get; }
    System.Windows.Controls.ComboBox RouteTenderListBox { get; }
    System.Windows.Controls.ItemsControl RoutesListBox { get; }
    System.Windows.Controls.TextBox SocialSecurityDebtTextBox { get; }
    System.Windows.Controls.DatePicker StartDatePicker { get; }
    System.Windows.Controls.ItemsControl SummaryItemsControl { get; }
    System.Windows.Controls.TextBox TaxDebtTextBox { get; }
}
internal sealed class InitializationView(MainWindow window) : IInitializationView
{
    public Window Owner=>window;
    public System.Windows.Controls.DataGrid ArchiveItemsControl => window.ArchiveItemsControl;
    public System.Windows.Controls.ItemsControl ContractorsListBox => window.ContractorsListBox;
    public System.Windows.Controls.TextBox DiscountTextBox => window.DiscountTextBox;
    public System.Windows.Controls.DatePicker EndDatePicker => window.EndDatePicker;
    public System.Windows.Controls.TextBox GuideDailyPriceTextBox => window.GuideDailyPriceTextBox;
    public System.Windows.Controls.TextBox GuideDiscountTextBox => window.GuideDiscountTextBox;
    public System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => window.GuidePriceDifferenceTextBox;
    public System.Windows.Controls.TextBox GuideWorkDaysTextBox => window.GuideWorkDaysTextBox;
    public System.Windows.Controls.DataGrid HistoryItemsControl => window.HistoryItemsControl;
    public System.Windows.Controls.ComboBox HomeTenderListBox => window.HomeTenderListBox;
    public System.Windows.Controls.TextBox InspectionPenaltyTextBox => window.InspectionPenaltyTextBox;
    public System.Windows.Controls.TextBox MinimumWageSupportTextBox => window.MinimumWageSupportTextBox;
    public System.Windows.Controls.DataGrid MultiRoutePaymentGrid => window.MultiRoutePaymentGrid;
    public System.Windows.Controls.ComboBox OutputTenderListBox => window.OutputTenderListBox;
    public System.Windows.Controls.ListBox ProgressRouteComboBox => window.ProgressRouteComboBox;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.ListBox ReportItemsControl => window.ReportItemsControl;
    public System.Windows.Controls.ComboBox ReportRouteComboBox => window.ReportRouteComboBox;
    public System.Windows.Controls.ComboBox RouteTenderListBox => window.RouteTenderListBox;
    public System.Windows.Controls.ItemsControl RoutesListBox => window.RoutesListBox;
    public System.Windows.Controls.TextBox SocialSecurityDebtTextBox => window.SocialSecurityDebtTextBox;
    public System.Windows.Controls.DatePicker StartDatePicker => window.StartDatePicker;
    public System.Windows.Controls.ItemsControl SummaryItemsControl => window.SummaryItemsControl;
    public System.Windows.Controls.TextBox TaxDebtTextBox => window.TaxDebtTextBox;
}
internal interface IInputsView { Window Owner { get; }
    System.Windows.Controls.TextBox DailyPriceTextBox { get; }
    System.Windows.Controls.TextBox DiscountTextBox { get; }
    System.Windows.Controls.TextBox GuideDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox GuideDiscountTextBox { get; }
    System.Windows.Controls.TextBox GuidePriceDifferenceTextBox { get; }
    System.Windows.Controls.TextBox GuideWorkDaysTextBox { get; }
    System.Windows.Controls.TextBox InspectionPenaltyTextBox { get; }
    System.Windows.Controls.TextBox MinimumWageSupportTextBox { get; }
    System.Windows.Controls.TextBox PriceDifferenceTextBox { get; }
    System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox SocialSecurityDebtTextBox { get; }
    System.Windows.Controls.TextBox TaxDebtTextBox { get; }
    System.Windows.Controls.TextBox WorkDaysTextBox { get; }
    System.Windows.Controls.TextBox ContractAmountTextBox { get; }
    System.Windows.Controls.DatePicker ContractDatePicker { get; }
    System.Windows.Controls.TextBox ContractNumberTextBox { get; }
    System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox ContractWorkDaysTextBox { get; }
    System.Windows.Controls.TextBox ContractorBankTextBox { get; }
    System.Windows.Controls.TextBox ContractorNameTextBox { get; }
    System.Windows.Controls.TextBox ContractorTaxTextBox { get; }
    System.Windows.Controls.CheckBox ContractorVatExemptCheckBox { get; }
    System.Windows.Controls.DatePicker EndDatePicker { get; }
    System.Windows.Controls.TextBox ProgressNumberTextBox { get; }
    System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox { get; }
    System.Windows.Controls.TextBox RouteContractAmountTextBox { get; }
    System.Windows.Controls.DatePicker RouteContractDatePicker { get; }
    System.Windows.Controls.TextBox RouteDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox RouteNameTextBox { get; }
    System.Windows.Controls.TextBox RouteNumberTextBox { get; }
    System.Windows.Controls.CheckBox RouteIncreaseCheckBox { get; }
    System.Windows.Controls.DatePicker IncreaseApprovalDatePicker { get; }
    System.Windows.Controls.TextBox IncreaseApprovalNumberTextBox { get; }
    System.Windows.Controls.TextBox IncreaseDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox IncreaseAnnualTextBox { get; }
    System.Windows.Controls.DatePicker IncreaseEffectiveDatePicker { get; }
    System.Windows.Controls.DatePicker StartDatePicker { get; }
    System.Windows.Controls.DatePicker TenderDatePicker { get; }
    System.Windows.Controls.TextBox TenderNumberTextBox { get; }
}
internal sealed class InputsView(MainWindow window) : IInputsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBox DailyPriceTextBox => window.DailyPriceTextBox;
    public System.Windows.Controls.TextBox DiscountTextBox => window.DiscountTextBox;
    public System.Windows.Controls.TextBox GuideDailyPriceTextBox => window.GuideDailyPriceTextBox;
    public System.Windows.Controls.TextBox GuideDiscountTextBox => window.GuideDiscountTextBox;
    public System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => window.GuidePriceDifferenceTextBox;
    public System.Windows.Controls.TextBox GuideWorkDaysTextBox => window.GuideWorkDaysTextBox;
    public System.Windows.Controls.TextBox InspectionPenaltyTextBox => window.InspectionPenaltyTextBox;
    public System.Windows.Controls.TextBox MinimumWageSupportTextBox => window.MinimumWageSupportTextBox;
    public System.Windows.Controls.TextBox PriceDifferenceTextBox => window.PriceDifferenceTextBox;
    public System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => window.RouteGuideDailyPriceTextBox;
    public System.Windows.Controls.TextBox SocialSecurityDebtTextBox => window.SocialSecurityDebtTextBox;
    public System.Windows.Controls.TextBox TaxDebtTextBox => window.TaxDebtTextBox;
    public System.Windows.Controls.TextBox WorkDaysTextBox => window.WorkDaysTextBox;
    public System.Windows.Controls.TextBox ContractAmountTextBox => window.ContractAmountTextBox;
    public System.Windows.Controls.DatePicker ContractDatePicker => window.ContractDatePicker;
    public System.Windows.Controls.TextBox ContractNumberTextBox => window.ContractNumberTextBox;
    public System.Windows.Controls.TextBox ContractTransportDailyPriceTextBox => window.ContractTransportDailyPriceTextBox;
    public System.Windows.Controls.TextBox ContractWorkDaysTextBox => window.ContractWorkDaysTextBox;
    public System.Windows.Controls.TextBox ContractorBankTextBox => window.ContractorBankTextBox;
    public System.Windows.Controls.TextBox ContractorNameTextBox => window.ContractorNameTextBox;
    public System.Windows.Controls.TextBox ContractorTaxTextBox => window.ContractorTaxTextBox;
    public System.Windows.Controls.CheckBox ContractorVatExemptCheckBox => window.ContractorVatExemptCheckBox;
    public System.Windows.Controls.DatePicker EndDatePicker => window.EndDatePicker;
    public System.Windows.Controls.TextBox ProgressNumberTextBox => window.ProgressNumberTextBox;
    public System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox => window.ProgressPeriodMonthComboBox;
    public System.Windows.Controls.TextBox RouteContractAmountTextBox => window.RouteContractAmountTextBox;
    public System.Windows.Controls.DatePicker RouteContractDatePicker => window.RouteContractDatePicker;
    public System.Windows.Controls.TextBox RouteDailyPriceTextBox => window.RouteDailyPriceTextBox;
    public System.Windows.Controls.TextBox RouteNameTextBox => window.RouteNameTextBox;
    public System.Windows.Controls.TextBox RouteNumberTextBox => window.RouteNumberTextBox;
    public System.Windows.Controls.CheckBox RouteIncreaseCheckBox => window.RouteIncreaseCheckBox;
    public System.Windows.Controls.DatePicker IncreaseApprovalDatePicker => window.IncreaseApprovalDatePicker;
    public System.Windows.Controls.TextBox IncreaseApprovalNumberTextBox => window.IncreaseApprovalNumberTextBox;
    public System.Windows.Controls.TextBox IncreaseDailyPriceTextBox => window.IncreaseDailyPriceTextBox;
    public System.Windows.Controls.TextBox IncreaseAnnualTextBox => window.IncreaseAnnualTextBox;
    public System.Windows.Controls.DatePicker IncreaseEffectiveDatePicker => window.IncreaseEffectiveDatePicker;
    public System.Windows.Controls.DatePicker StartDatePicker => window.StartDatePicker;
    public System.Windows.Controls.DatePicker TenderDatePicker => window.TenderDatePicker;
    public System.Windows.Controls.TextBox TenderNumberTextBox => window.TenderNumberTextBox;
}
internal interface IMaintenanceView { Window Owner { get; }
    System.Windows.Controls.TextBlock BackupStatusText { get; }
    System.Windows.Controls.TextBox ClosingPeriodTextBox { get; }
    System.Windows.Controls.TextBox NewPeriodTextBox { get; }
    System.Windows.Controls.TextBlock PeriodManagementStatusText { get; }
    System.Windows.Controls.CheckBox PreservePeriodSettingsCheckBox { get; }
    System.Windows.Controls.Button StartNewPeriodButton { get; }
    WindowLayoutPreference WindowPreference {get;set;}
}
internal sealed class MaintenanceView(MainWindow window) : IMaintenanceView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock BackupStatusText => window.BackupStatusText;
    public System.Windows.Controls.TextBox ClosingPeriodTextBox => window.ClosingPeriodTextBox;
    public System.Windows.Controls.TextBox NewPeriodTextBox => window.NewPeriodTextBox;
    public System.Windows.Controls.TextBlock PeriodManagementStatusText => window.PeriodManagementStatusText;
    public System.Windows.Controls.CheckBox PreservePeriodSettingsCheckBox => window.PreservePeriodSettingsCheckBox;
    public System.Windows.Controls.Button StartNewPeriodButton => window.StartNewPeriodButton;
    public WindowLayoutPreference WindowPreference {get=>window._windowLayoutPreference;set=>window._windowLayoutPreference=value;}
}
internal interface IModesView { Window Owner { get; }
}
internal sealed class ModesView(MainWindow window) : IModesView
{
    public Window Owner=>window;
}
internal interface INavigationView { Window Owner { get; }
}
internal sealed class NavigationView(MainWindow window) : INavigationView
{
    public Window Owner=>window;
}
internal interface IOutputsView { Window Owner { get; }
    System.Windows.Controls.TextBlock AcceptanceContractTextBlock { get; }
    System.Windows.Controls.TextBlock AcceptanceDetailTextBlock { get; }
    System.Windows.Controls.TextBlock AcceptanceNetTextBlock { get; }
    System.Windows.Controls.TextBlock AcceptanceProgressTextBlock { get; }
    System.Windows.Controls.TextBlock CalculationStatusTextBlock { get; }
    System.Windows.Controls.Button OpenReportsFolderButton { get; }
    System.Windows.Controls.ComboBox OutputTenderListBox { get; }
    System.Windows.Controls.Button PrintReportsButton { get; }
    System.Windows.Controls.ListBox ProgressRouteComboBox { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.TextBlock ReportCountTextBlock { get; }
    System.Windows.Controls.TextBlock ReportDetailMetaTextBlock { get; }
    System.Windows.Controls.TextBlock ReportDetailTitleTextBlock { get; }
    System.Windows.Controls.Border ReportEmptyStateBorder { get; }
    System.Windows.Controls.TextBlock ReportEmptyStateTextBlock { get; }
    System.Windows.Controls.TextBlock ReportGrossTextBlock { get; }
    System.Windows.Controls.ListBox ReportItemsControl { get; }
    System.Windows.Controls.TextBlock ReportNetTextBlock { get; }
    System.Windows.Controls.TextBlock ReportOperationStatusTextBlock { get; }
    System.Windows.Controls.TextBlock ReportPdfTargetTextBlock { get; }
    System.Windows.Controls.Border ReportReadinessBorder { get; }
    System.Windows.Controls.TextBlock ReportReadinessTextBlock { get; }
    System.Windows.Controls.ComboBox ReportRouteComboBox { get; }
    System.Windows.Controls.Button SaveReportsPdfsButton { get; }
    System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryCountTextBlock { get; }
    System.Windows.Controls.Border SummaryEmptyStateBorder { get; }
    System.Windows.Controls.TextBlock SummaryGrossTotalTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryLatestPeriodTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryNetTotalTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryOtherDeductionsTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryStampTextBlock { get; }
    System.Windows.Controls.TextBlock SummaryWithholdingTextBlock { get; }
}
internal sealed class OutputsView(MainWindow window) : IOutputsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock AcceptanceContractTextBlock => window.AcceptanceContractTextBlock;
    public System.Windows.Controls.TextBlock AcceptanceDetailTextBlock => window.AcceptanceDetailTextBlock;
    public System.Windows.Controls.TextBlock AcceptanceNetTextBlock => window.AcceptanceNetTextBlock;
    public System.Windows.Controls.TextBlock AcceptanceProgressTextBlock => window.AcceptanceProgressTextBlock;
    public System.Windows.Controls.TextBlock CalculationStatusTextBlock => window.CalculationStatusTextBlock;
    public System.Windows.Controls.Button OpenReportsFolderButton => window.OpenReportsFolderButton;
    public System.Windows.Controls.ComboBox OutputTenderListBox => window.OutputTenderListBox;
    public System.Windows.Controls.Button PrintReportsButton => window.PrintReportsButton;
    public System.Windows.Controls.ListBox ProgressRouteComboBox => window.ProgressRouteComboBox;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.TextBlock ReportCountTextBlock => window.ReportCountTextBlock;
    public System.Windows.Controls.TextBlock ReportDetailMetaTextBlock => window.ReportDetailMetaTextBlock;
    public System.Windows.Controls.TextBlock ReportDetailTitleTextBlock => window.ReportDetailTitleTextBlock;
    public System.Windows.Controls.Border ReportEmptyStateBorder => window.ReportEmptyStateBorder;
    public System.Windows.Controls.TextBlock ReportEmptyStateTextBlock => window.ReportEmptyStateTextBlock;
    public System.Windows.Controls.TextBlock ReportGrossTextBlock => window.ReportGrossTextBlock;
    public System.Windows.Controls.ListBox ReportItemsControl => window.ReportItemsControl;
    public System.Windows.Controls.TextBlock ReportNetTextBlock => window.ReportNetTextBlock;
    public System.Windows.Controls.TextBlock ReportOperationStatusTextBlock => window.ReportOperationStatusTextBlock;
    public System.Windows.Controls.TextBlock ReportPdfTargetTextBlock => window.ReportPdfTargetTextBlock;
    public System.Windows.Controls.Border ReportReadinessBorder => window.ReportReadinessBorder;
    public System.Windows.Controls.TextBlock ReportReadinessTextBlock => window.ReportReadinessTextBlock;
    public System.Windows.Controls.ComboBox ReportRouteComboBox => window.ReportRouteComboBox;
    public System.Windows.Controls.Button SaveReportsPdfsButton => window.SaveReportsPdfsButton;
    public System.Windows.Controls.TextBlock ServiceReportSheetNameTextBlock => window.ServiceReportSheetNameTextBlock;
    public System.Windows.Controls.TextBlock SummaryCountTextBlock => window.SummaryCountTextBlock;
    public System.Windows.Controls.Border SummaryEmptyStateBorder => window.SummaryEmptyStateBorder;
    public System.Windows.Controls.TextBlock SummaryGrossTotalTextBlock => window.SummaryGrossTotalTextBlock;
    public System.Windows.Controls.TextBlock SummaryLatestPeriodTextBlock => window.SummaryLatestPeriodTextBlock;
    public System.Windows.Controls.TextBlock SummaryNetTotalTextBlock => window.SummaryNetTotalTextBlock;
    public System.Windows.Controls.TextBlock SummaryOtherDeductionsTextBlock => window.SummaryOtherDeductionsTextBlock;
    public System.Windows.Controls.TextBlock SummaryStampTextBlock => window.SummaryStampTextBlock;
    public System.Windows.Controls.TextBlock SummaryWithholdingTextBlock => window.SummaryWithholdingTextBlock;
}
internal interface IPaymentView { Window Owner { get; }
    System.Windows.Controls.TextBlock AdditionalGuaranteeResultTextBlock { get; }
    System.Windows.Controls.Button ArchiveCurrentProgressButton { get; }
    System.Windows.Controls.Button CalculateProgressButton { get; }
    System.Windows.Controls.TextBlock CalculationStatusTextBlock { get; }
    System.Windows.Controls.TextBox CalculationTraceLiveTextBox { get; }
    System.Windows.Controls.Button CancelProgressEditButton { get; }
    System.Windows.Controls.TextBlock CombinedPriceDifferenceResultTextBlock { get; }
    System.Windows.Controls.Button CorrectCurrentProgressButton { get; }
    System.Windows.Controls.TextBlock DailyPriceLabel { get; }
    System.Windows.Controls.TextBox DailyPriceTextBox { get; }
    System.Windows.Controls.TextBlock DeductionsResultTextBlock { get; }
    System.Windows.Controls.TextBlock DiscountLabel { get; }
    System.Windows.Controls.TextBox DiscountTextBox { get; }
    System.Windows.Controls.TextBlock GrossResultTextBlock { get; }
    System.Windows.Controls.TextBlock GuaranteeRuleHintTextBlock { get; }
    System.Windows.Controls.TextBox GuideDailyPriceTextBox { get; }
    System.Windows.Controls.TextBlock GuideDiscountLabel { get; }
    System.Windows.Controls.TextBox GuideDiscountTextBox { get; }
    System.Windows.Controls.TextBlock GuidePriceDifferenceLabel { get; }
    System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock { get; }
    System.Windows.Controls.TextBox GuidePriceDifferenceTextBox { get; }
    System.Windows.Controls.TextBlock GuideServiceAmountResultTextBlock { get; }
    System.Windows.Controls.TextBox GuideWorkDaysTextBox { get; }
    System.Windows.Controls.ComboBox HybridColumnView { get; }
    System.Windows.Controls.TextBlock HybridSelectionSummaryTextBlock { get; }
    System.Windows.Controls.TextBlock InspectionPenaltyLabel { get; }
    System.Windows.Controls.TextBlock InspectionPenaltyResultTextBlock { get; }
    System.Windows.Controls.TextBox InspectionPenaltyTextBox { get; }
    System.Windows.Controls.TextBlock ManualAdditionalGuaranteeLabel { get; }
    System.Windows.Controls.TextBox ManualAdditionalGuaranteeTextBox { get; }
    System.Windows.Controls.CheckBox MinimumWageSupportEnabledCheckBox { get; }
    System.Windows.Controls.TextBlock MinimumWageSupportLabel { get; }
    System.Windows.Controls.TextBlock MinimumWageSupportResultTextBlock { get; }
    System.Windows.Controls.TextBox MinimumWageSupportTextBox { get; }
    System.Windows.Controls.Border MultiRouteEntryBorder { get; }
    System.Windows.Controls.DataGrid MultiRoutePaymentGrid { get; }
    System.Windows.Controls.TextBlock NetControlResultTextBlock { get; }
    System.Windows.Controls.TextBlock NetResultTextBlock { get; }
    System.Windows.Controls.TextBlock PriceDifferenceLabel { get; }
    System.Windows.Controls.TextBox PriceDifferenceTextBox { get; }
    System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock { get; }
    System.Windows.Controls.ComboBox ProgressContractorComboBox { get; }
    System.Windows.Controls.TextBlock ProgressContractorTextBlock { get; }
    System.Windows.Controls.TextBlock ProgressEditorTitleTextBlock { get; }
    System.Windows.Controls.TextBlock ProgressGuideDailyPriceLabel { get; }
    System.Windows.Controls.TextBlock ProgressGuideWorkDaysLabel { get; }
    System.Windows.Controls.TextBlock ProgressNetSummaryTextBlock { get; }
    System.Windows.Controls.TextBox ProgressNumberTextBox { get; }
    System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox { get; }
    System.Windows.Controls.ListBox ProgressRouteComboBox { get; }
    System.Windows.Controls.TextBlock ProgressRouteRelationTextBlock { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.Border ProgressValidationBanner { get; }
    System.Windows.Controls.TextBlock ProgressValidationMessageTextBlock { get; }
    System.Windows.Controls.TextBlock ProgressWorkDaysCardTextBlock { get; }
    System.Windows.Controls.TextBlock ProgressWorkDaysSummaryTextBlock { get; }
    System.Windows.Controls.TextBox RouteDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox RouteNameTextBox { get; }
    System.Windows.Controls.TextBlock ServiceAmountResultTextBlock { get; }
    System.Windows.Controls.Grid SinglePaymentFieldsGrid { get; }
    System.Windows.Controls.TextBlock SocialSecurityDebtLabel { get; }
    System.Windows.Controls.TextBlock SocialSecurityDebtResultTextBlock { get; }
    System.Windows.Controls.TextBox SocialSecurityDebtTextBox { get; }
    System.Windows.Controls.TextBlock StampTaxResultTextBlock { get; }
    System.Windows.Controls.TextBlock TaxDebtLabel { get; }
    System.Windows.Controls.TextBlock TaxDebtResultTextBlock { get; }
    System.Windows.Controls.TextBox TaxDebtTextBox { get; }
    System.Windows.Controls.TextBlock TotalAmountResultTextBlock { get; }
    System.Windows.Controls.TextBlock TransportPriceDifferenceResultTextBlock { get; }
    System.Windows.Controls.Button UpdateHybridRoutesButton { get; }
    System.Windows.Controls.TextBlock VatResultTextBlock { get; }
    System.Windows.Controls.TextBlock WithholdingResultTextBlock { get; }
    System.Windows.Controls.TextBlock WorkDaysLabel { get; }
    System.Windows.Controls.TextBox WorkDaysTextBox { get; }
}
internal sealed class PaymentView(MainWindow window) : IPaymentView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock AdditionalGuaranteeResultTextBlock => window.AdditionalGuaranteeResultTextBlock;
    public System.Windows.Controls.Button ArchiveCurrentProgressButton => window.ArchiveCurrentProgressButton;
    public System.Windows.Controls.Button CalculateProgressButton => window.CalculateProgressButton;
    public System.Windows.Controls.TextBlock CalculationStatusTextBlock => window.CalculationStatusTextBlock;
    public System.Windows.Controls.TextBox CalculationTraceLiveTextBox => window.CalculationTraceLiveTextBox;
    public System.Windows.Controls.Button CancelProgressEditButton => window.CancelProgressEditButton;
    public System.Windows.Controls.TextBlock CombinedPriceDifferenceResultTextBlock => window.CombinedPriceDifferenceResultTextBlock;
    public System.Windows.Controls.Button CorrectCurrentProgressButton => window.CorrectCurrentProgressButton;
    public System.Windows.Controls.TextBlock DailyPriceLabel => window.DailyPriceLabel;
    public System.Windows.Controls.TextBox DailyPriceTextBox => window.DailyPriceTextBox;
    public System.Windows.Controls.TextBlock DeductionsResultTextBlock => window.DeductionsResultTextBlock;
    public System.Windows.Controls.TextBlock DiscountLabel => window.DiscountLabel;
    public System.Windows.Controls.TextBox DiscountTextBox => window.DiscountTextBox;
    public System.Windows.Controls.TextBlock GrossResultTextBlock => window.GrossResultTextBlock;
    public System.Windows.Controls.TextBlock GuaranteeRuleHintTextBlock => window.GuaranteeRuleHintTextBlock;
    public System.Windows.Controls.TextBox GuideDailyPriceTextBox => window.GuideDailyPriceTextBox;
    public System.Windows.Controls.TextBlock GuideDiscountLabel => window.GuideDiscountLabel;
    public System.Windows.Controls.TextBox GuideDiscountTextBox => window.GuideDiscountTextBox;
    public System.Windows.Controls.TextBlock GuidePriceDifferenceLabel => window.GuidePriceDifferenceLabel;
    public System.Windows.Controls.TextBlock GuidePriceDifferenceResultTextBlock => window.GuidePriceDifferenceResultTextBlock;
    public System.Windows.Controls.TextBox GuidePriceDifferenceTextBox => window.GuidePriceDifferenceTextBox;
    public System.Windows.Controls.TextBlock GuideServiceAmountResultTextBlock => window.GuideServiceAmountResultTextBlock;
    public System.Windows.Controls.TextBox GuideWorkDaysTextBox => window.GuideWorkDaysTextBox;
    public System.Windows.Controls.ComboBox HybridColumnView => window.HybridColumnView;
    public System.Windows.Controls.TextBlock HybridSelectionSummaryTextBlock => window.HybridSelectionSummaryTextBlock;
    public System.Windows.Controls.TextBlock InspectionPenaltyLabel => window.InspectionPenaltyLabel;
    public System.Windows.Controls.TextBlock InspectionPenaltyResultTextBlock => window.InspectionPenaltyResultTextBlock;
    public System.Windows.Controls.TextBox InspectionPenaltyTextBox => window.InspectionPenaltyTextBox;
    public System.Windows.Controls.TextBlock ManualAdditionalGuaranteeLabel => window.ManualAdditionalGuaranteeLabel;
    public System.Windows.Controls.TextBox ManualAdditionalGuaranteeTextBox => window.ManualAdditionalGuaranteeTextBox;
    public System.Windows.Controls.CheckBox MinimumWageSupportEnabledCheckBox => window.MinimumWageSupportEnabledCheckBox;
    public System.Windows.Controls.TextBlock MinimumWageSupportLabel => window.MinimumWageSupportLabel;
    public System.Windows.Controls.TextBlock MinimumWageSupportResultTextBlock => window.MinimumWageSupportResultTextBlock;
    public System.Windows.Controls.TextBox MinimumWageSupportTextBox => window.MinimumWageSupportTextBox;
    public System.Windows.Controls.Border MultiRouteEntryBorder => window.MultiRouteEntryBorder;
    public System.Windows.Controls.DataGrid MultiRoutePaymentGrid => window.MultiRoutePaymentGrid;
    public System.Windows.Controls.TextBlock NetControlResultTextBlock => window.NetControlResultTextBlock;
    public System.Windows.Controls.TextBlock NetResultTextBlock => window.NetResultTextBlock;
    public System.Windows.Controls.TextBlock PriceDifferenceLabel => window.PriceDifferenceLabel;
    public System.Windows.Controls.TextBox PriceDifferenceTextBox => window.PriceDifferenceTextBox;
    public System.Windows.Controls.TextBlock ProgressCalculationSummaryTextBlock => window.ProgressCalculationSummaryTextBlock;
    public System.Windows.Controls.ComboBox ProgressContractorComboBox => window.ProgressContractorComboBox;
    public System.Windows.Controls.TextBlock ProgressContractorTextBlock => window.ProgressContractorTextBlock;
    public System.Windows.Controls.TextBlock ProgressEditorTitleTextBlock => window.ProgressEditorTitleTextBlock;
    public System.Windows.Controls.TextBlock ProgressGuideDailyPriceLabel => window.ProgressGuideDailyPriceLabel;
    public System.Windows.Controls.TextBlock ProgressGuideWorkDaysLabel => window.ProgressGuideWorkDaysLabel;
    public System.Windows.Controls.TextBlock ProgressNetSummaryTextBlock => window.ProgressNetSummaryTextBlock;
    public System.Windows.Controls.TextBox ProgressNumberTextBox => window.ProgressNumberTextBox;
    public System.Windows.Controls.ComboBox ProgressPeriodMonthComboBox => window.ProgressPeriodMonthComboBox;
    public System.Windows.Controls.ListBox ProgressRouteComboBox => window.ProgressRouteComboBox;
    public System.Windows.Controls.TextBlock ProgressRouteRelationTextBlock => window.ProgressRouteRelationTextBlock;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.Border ProgressValidationBanner => window.ProgressValidationBanner;
    public System.Windows.Controls.TextBlock ProgressValidationMessageTextBlock => window.ProgressValidationMessageTextBlock;
    public System.Windows.Controls.TextBlock ProgressWorkDaysCardTextBlock => window.ProgressWorkDaysCardTextBlock;
    public System.Windows.Controls.TextBlock ProgressWorkDaysSummaryTextBlock => window.ProgressWorkDaysSummaryTextBlock;
    public System.Windows.Controls.TextBox RouteDailyPriceTextBox => window.RouteDailyPriceTextBox;
    public System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => window.RouteGuideDailyPriceTextBox;
    public System.Windows.Controls.TextBox RouteNameTextBox => window.RouteNameTextBox;
    public System.Windows.Controls.TextBlock ServiceAmountResultTextBlock => window.ServiceAmountResultTextBlock;
    public System.Windows.Controls.Grid SinglePaymentFieldsGrid => window.SinglePaymentFieldsGrid;
    public System.Windows.Controls.TextBlock SocialSecurityDebtLabel => window.SocialSecurityDebtLabel;
    public System.Windows.Controls.TextBlock SocialSecurityDebtResultTextBlock => window.SocialSecurityDebtResultTextBlock;
    public System.Windows.Controls.TextBox SocialSecurityDebtTextBox => window.SocialSecurityDebtTextBox;
    public System.Windows.Controls.TextBlock StampTaxResultTextBlock => window.StampTaxResultTextBlock;
    public System.Windows.Controls.TextBlock TaxDebtLabel => window.TaxDebtLabel;
    public System.Windows.Controls.TextBlock TaxDebtResultTextBlock => window.TaxDebtResultTextBlock;
    public System.Windows.Controls.TextBox TaxDebtTextBox => window.TaxDebtTextBox;
    public System.Windows.Controls.TextBlock TotalAmountResultTextBlock => window.TotalAmountResultTextBlock;
    public System.Windows.Controls.TextBlock TransportPriceDifferenceResultTextBlock => window.TransportPriceDifferenceResultTextBlock;
    public System.Windows.Controls.Button UpdateHybridRoutesButton => window.UpdateHybridRoutesButton;
    public System.Windows.Controls.TextBlock VatResultTextBlock => window.VatResultTextBlock;
    public System.Windows.Controls.TextBlock WithholdingResultTextBlock => window.WithholdingResultTextBlock;
    public System.Windows.Controls.TextBlock WorkDaysLabel => window.WorkDaysLabel;
    public System.Windows.Controls.TextBox WorkDaysTextBox => window.WorkDaysTextBox;
}
internal interface IRecordsView { Window Owner { get; }
    System.Windows.Controls.TextBlock ArchiveCountTextBlock { get; }
    System.Windows.Controls.Border ArchiveEmptyStateBorder { get; }
    System.Windows.Controls.TextBlock ArchiveFilterSummary { get; }
    System.Windows.Controls.TextBox ArchiveFirmFilter { get; }
    System.Windows.Controls.DataGrid ArchiveItemsControl { get; }
    System.Windows.Controls.ComboBox ArchiveMonthFilter { get; }
    System.Windows.Controls.TextBox ArchiveSearchBox { get; }
    System.Windows.Controls.CheckBox ArchiveShowRevisions { get; }
    System.Windows.Controls.ComboBox ArchiveStatusFilter { get; }
    System.Windows.Controls.TextBlock ArchiveStatusTextBlock { get; }
    System.Windows.Controls.TextBox ArchiveTenderFilter { get; }
    System.Windows.Controls.TextBlock CalculationStatusTextBlock { get; }
    System.Windows.Controls.TextBlock HistoryCountTextBlock { get; }
    System.Windows.Controls.Border HistoryEmptyStateBorder { get; }
    System.Windows.Controls.TextBlock HistoryFilterSummary { get; }
    System.Windows.Controls.TextBox HistoryFirmFilter { get; }
    System.Windows.Controls.DataGrid HistoryItemsControl { get; }
    System.Windows.Controls.ComboBox HistoryMonthFilter { get; }
    System.Windows.Controls.TextBlock HistoryNetTotalTextBlock { get; }
    System.Windows.Controls.TextBlock HistoryOperationStatusTextBlock { get; }
    System.Windows.Controls.TextBox HistorySearchBox { get; }
    System.Windows.Controls.ComboBox HistoryStatusFilter { get; }
    System.Windows.Controls.TextBox HistoryTenderFilter { get; }
    System.Windows.Controls.ComboBox RecordsProgramComboBox { get; }
    System.Windows.Controls.TabControl RecordsTabs { get; }
}
internal sealed class RecordsView(MainWindow window) : IRecordsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBlock ArchiveCountTextBlock => window.ArchiveCountTextBlock;
    public System.Windows.Controls.Border ArchiveEmptyStateBorder => window.ArchiveEmptyStateBorder;
    public System.Windows.Controls.TextBlock ArchiveFilterSummary => window.ArchiveFilterSummary;
    public System.Windows.Controls.TextBox ArchiveFirmFilter => window.ArchiveFirmFilter;
    public System.Windows.Controls.DataGrid ArchiveItemsControl => window.ArchiveItemsControl;
    public System.Windows.Controls.ComboBox ArchiveMonthFilter => window.ArchiveMonthFilter;
    public System.Windows.Controls.TextBox ArchiveSearchBox => window.ArchiveSearchBox;
    public System.Windows.Controls.CheckBox ArchiveShowRevisions => window.ArchiveShowRevisions;
    public System.Windows.Controls.ComboBox ArchiveStatusFilter => window.ArchiveStatusFilter;
    public System.Windows.Controls.TextBlock ArchiveStatusTextBlock => window.ArchiveStatusTextBlock;
    public System.Windows.Controls.TextBox ArchiveTenderFilter => window.ArchiveTenderFilter;
    public System.Windows.Controls.TextBlock CalculationStatusTextBlock => window.CalculationStatusTextBlock;
    public System.Windows.Controls.TextBlock HistoryCountTextBlock => window.HistoryCountTextBlock;
    public System.Windows.Controls.Border HistoryEmptyStateBorder => window.HistoryEmptyStateBorder;
    public System.Windows.Controls.TextBlock HistoryFilterSummary => window.HistoryFilterSummary;
    public System.Windows.Controls.TextBox HistoryFirmFilter => window.HistoryFirmFilter;
    public System.Windows.Controls.DataGrid HistoryItemsControl => window.HistoryItemsControl;
    public System.Windows.Controls.ComboBox HistoryMonthFilter => window.HistoryMonthFilter;
    public System.Windows.Controls.TextBlock HistoryNetTotalTextBlock => window.HistoryNetTotalTextBlock;
    public System.Windows.Controls.TextBlock HistoryOperationStatusTextBlock => window.HistoryOperationStatusTextBlock;
    public System.Windows.Controls.TextBox HistorySearchBox => window.HistorySearchBox;
    public System.Windows.Controls.ComboBox HistoryStatusFilter => window.HistoryStatusFilter;
    public System.Windows.Controls.TextBox HistoryTenderFilter => window.HistoryTenderFilter;
    public System.Windows.Controls.ComboBox RecordsProgramComboBox => window.RecordsProgramComboBox;
    public System.Windows.Controls.TabControl RecordsTabs => window.RecordsTabs;
}
internal interface IRoutesView { Window Owner { get; }
    System.Windows.Controls.Button AddRouteButton { get; }
    System.Windows.Controls.Button CancelRouteEditButton { get; }
    System.Windows.Controls.Button ClearRouteButton { get; }
    System.Windows.Controls.ComboBox OutputTenderListBox { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.TextBox RouteContractAmountTextBox { get; }
    System.Windows.Controls.DatePicker RouteContractDatePicker { get; }
    System.Windows.Controls.ComboBox RouteContractorListBox { get; }
    System.Windows.Controls.TextBlock RouteCountTextBlock { get; }
    System.Windows.Controls.TextBox RouteDailyPriceTextBox { get; }
    System.Windows.Controls.TextBlock RouteEditorSubtitleTextBlock { get; }
    System.Windows.Controls.TextBlock RouteEditorTitleTextBlock { get; }
    System.Windows.Controls.TextBlock RouteGuideDailyPriceLabel { get; }
    System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox { get; }
    System.Windows.Controls.StackPanel RouteGuideFieldPanel { get; }
    System.Windows.Controls.Border RouteListEmptyBorder { get; }
    System.Windows.Controls.TextBlock RouteListEmptyTextBlock { get; }
    System.Windows.Controls.TextBlock RouteNameLabel { get; }
    System.Windows.Controls.TextBox RouteNameTextBox { get; }
    System.Windows.Controls.TextBox RouteNumberTextBox { get; }
    System.Windows.Controls.CheckBox RouteIncreaseCheckBox { get; }
    System.Windows.Controls.DatePicker IncreaseApprovalDatePicker { get; }
    System.Windows.Controls.TextBox IncreaseApprovalNumberTextBox { get; }
    System.Windows.Controls.TextBox IncreaseDailyPriceTextBox { get; }
    System.Windows.Controls.TextBox IncreaseAnnualTextBox { get; }
    System.Windows.Controls.DatePicker IncreaseEffectiveDatePicker { get; }
    System.Windows.Controls.TextBox RouteSearchTextBox { get; }
    System.Windows.Controls.TextBox IncreaseApprovalAuthorityTextBox { get; }
    System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock { get; }
    System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock { get; }
    System.Windows.Controls.Border RouteSelectionCard { get; }
    System.Windows.Controls.TextBlock RouteStatusTextBlock { get; }
    System.Windows.Controls.ComboBox RouteTenderListBox { get; }
    System.Windows.Controls.Border RouteValidationBanner { get; }
    System.Windows.Controls.TextBlock RouteValidationMessageTextBlock { get; }
    System.Windows.Controls.ItemsControl RoutesListBox { get; }
}
internal sealed class RoutesView(MainWindow window) : IRoutesView
{
    public Window Owner=>window;
    public System.Windows.Controls.Button AddRouteButton => window.AddRouteButton;
    public System.Windows.Controls.Button CancelRouteEditButton => window.CancelRouteEditButton;
    public System.Windows.Controls.Button ClearRouteButton => window.ClearRouteButton;
    public System.Windows.Controls.ComboBox OutputTenderListBox => window.OutputTenderListBox;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.TextBox RouteContractAmountTextBox => window.RouteContractAmountTextBox;
    public System.Windows.Controls.DatePicker RouteContractDatePicker => window.RouteContractDatePicker;
    public System.Windows.Controls.ComboBox RouteContractorListBox => window.RouteContractorListBox;
    public System.Windows.Controls.TextBlock RouteCountTextBlock => window.RouteCountTextBlock;
    public System.Windows.Controls.TextBox RouteDailyPriceTextBox => window.RouteDailyPriceTextBox;
    public System.Windows.Controls.TextBlock RouteEditorSubtitleTextBlock => window.RouteEditorSubtitleTextBlock;
    public System.Windows.Controls.TextBlock RouteEditorTitleTextBlock => window.RouteEditorTitleTextBlock;
    public System.Windows.Controls.TextBlock RouteGuideDailyPriceLabel => window.RouteGuideDailyPriceLabel;
    public System.Windows.Controls.TextBox RouteGuideDailyPriceTextBox => window.RouteGuideDailyPriceTextBox;
    public System.Windows.Controls.StackPanel RouteGuideFieldPanel => window.RouteGuideFieldPanel;
    public System.Windows.Controls.Border RouteListEmptyBorder => window.RouteListEmptyBorder;
    public System.Windows.Controls.TextBlock RouteListEmptyTextBlock => window.RouteListEmptyTextBlock;
    public System.Windows.Controls.TextBlock RouteNameLabel => window.RouteNameLabel;
    public System.Windows.Controls.TextBox RouteNameTextBox => window.RouteNameTextBox;
    public System.Windows.Controls.TextBox RouteNumberTextBox => window.RouteNumberTextBox;
    public System.Windows.Controls.CheckBox RouteIncreaseCheckBox => window.RouteIncreaseCheckBox;
    public System.Windows.Controls.DatePicker IncreaseApprovalDatePicker => window.IncreaseApprovalDatePicker;
    public System.Windows.Controls.TextBox IncreaseApprovalNumberTextBox => window.IncreaseApprovalNumberTextBox;
    public System.Windows.Controls.TextBox IncreaseDailyPriceTextBox => window.IncreaseDailyPriceTextBox;
    public System.Windows.Controls.TextBox IncreaseAnnualTextBox => window.IncreaseAnnualTextBox;
    public System.Windows.Controls.DatePicker IncreaseEffectiveDatePicker => window.IncreaseEffectiveDatePicker;
    public System.Windows.Controls.TextBox RouteSearchTextBox => window.RouteSearchTextBox;
    public System.Windows.Controls.TextBox IncreaseApprovalAuthorityTextBox => window.IncreaseApprovalAuthorityTextBox;
    public System.Windows.Controls.TextBlock RouteSelectedContractorTextBlock => window.RouteSelectedContractorTextBlock;
    public System.Windows.Controls.TextBlock RouteSelectedTenderTextBlock => window.RouteSelectedTenderTextBlock;
    public System.Windows.Controls.Border RouteSelectionCard => window.RouteSelectionCard;
    public System.Windows.Controls.TextBlock RouteStatusTextBlock => window.RouteStatusTextBlock;
    public System.Windows.Controls.ComboBox RouteTenderListBox => window.RouteTenderListBox;
    public System.Windows.Controls.Border RouteValidationBanner => window.RouteValidationBanner;
    public System.Windows.Controls.TextBlock RouteValidationMessageTextBlock => window.RouteValidationMessageTextBlock;
    public System.Windows.Controls.ItemsControl RoutesListBox => window.RoutesListBox;
}
internal interface ISelectionsView { Window Owner { get; }
    System.Windows.Controls.TextBox ContractNumberTextBox { get; }
    System.Windows.Controls.ComboBox HomeTenderListBox { get; }
    System.Windows.Controls.ComboBox OutputTenderListBox { get; }
    System.Windows.Controls.ComboBox ProgressTenderListBox { get; }
    System.Windows.Controls.ComboBox RouteContractorListBox { get; }
    System.Windows.Controls.ComboBox RouteTenderListBox { get; }
    System.Windows.Controls.ItemsControl RoutesListBox { get; }
    System.Windows.Controls.TextBox TenderNumberTextBox { get; }
}
internal sealed class SelectionsView(MainWindow window) : ISelectionsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBox ContractNumberTextBox => window.ContractNumberTextBox;
    public System.Windows.Controls.ComboBox HomeTenderListBox => window.HomeTenderListBox;
    public System.Windows.Controls.ComboBox OutputTenderListBox => window.OutputTenderListBox;
    public System.Windows.Controls.ComboBox ProgressTenderListBox => window.ProgressTenderListBox;
    public System.Windows.Controls.ComboBox RouteContractorListBox => window.RouteContractorListBox;
    public System.Windows.Controls.ComboBox RouteTenderListBox => window.RouteTenderListBox;
    public System.Windows.Controls.ItemsControl RoutesListBox => window.RoutesListBox;
    public System.Windows.Controls.TextBox TenderNumberTextBox => window.TenderNumberTextBox;
}
internal interface ISettingsView { Window Owner { get; }
    System.Windows.Controls.TextBox AdditionalGuaranteeRateTextBox { get; }
    System.Windows.Controls.TextBlock CalculationConstantsAuditTextBlock { get; }
    System.Windows.Controls.TextBox CalculationConstantsChangedByTextBox { get; }
    System.Windows.Controls.TextBox CalculationConstantsReasonTextBox { get; }
    System.Windows.Controls.TextBox GuideVatRateTextBox { get; }
    System.Windows.Controls.TextBox GuideWithholdingShareTextBox { get; }
    System.Windows.Controls.TextBox SignatoryApproverNameTextBox { get; }
    System.Windows.Controls.TextBox SignatoryApproverRoleTextBox { get; }
    System.Windows.Controls.TextBox SignatoryControllerNameTextBox { get; }
    System.Windows.Controls.TextBox SignatoryControllerRoleTextBox { get; }
    System.Windows.Controls.TextBox SignatoryPreparerNameTextBox { get; }
    System.Windows.Controls.TextBox SignatoryPreparerRoleTextBox { get; }
    System.Windows.Controls.TextBox StampTaxRateTextBox { get; }
    System.Windows.Controls.TextBox TransportVatRateTextBox { get; }
    System.Windows.Controls.TextBox TransportWithholdingShareTextBox { get; }
}
internal sealed class SettingsView(MainWindow window) : ISettingsView
{
    public Window Owner=>window;
    public System.Windows.Controls.TextBox AdditionalGuaranteeRateTextBox => window.AdditionalGuaranteeRateTextBox;
    public System.Windows.Controls.TextBlock CalculationConstantsAuditTextBlock => window.CalculationConstantsAuditTextBlock;
    public System.Windows.Controls.TextBox CalculationConstantsChangedByTextBox => window.CalculationConstantsChangedByTextBox;
    public System.Windows.Controls.TextBox CalculationConstantsReasonTextBox => window.CalculationConstantsReasonTextBox;
    public System.Windows.Controls.TextBox GuideVatRateTextBox => window.GuideVatRateTextBox;
    public System.Windows.Controls.TextBox GuideWithholdingShareTextBox => window.GuideWithholdingShareTextBox;
    public System.Windows.Controls.TextBox SignatoryApproverNameTextBox => window.SignatoryApproverNameTextBox;
    public System.Windows.Controls.TextBox SignatoryApproverRoleTextBox => window.SignatoryApproverRoleTextBox;
    public System.Windows.Controls.TextBox SignatoryControllerNameTextBox => window.SignatoryControllerNameTextBox;
    public System.Windows.Controls.TextBox SignatoryControllerRoleTextBox => window.SignatoryControllerRoleTextBox;
    public System.Windows.Controls.TextBox SignatoryPreparerNameTextBox => window.SignatoryPreparerNameTextBox;
    public System.Windows.Controls.TextBox SignatoryPreparerRoleTextBox => window.SignatoryPreparerRoleTextBox;
    public System.Windows.Controls.TextBox StampTaxRateTextBox => window.StampTaxRateTextBox;
    public System.Windows.Controls.TextBox TransportVatRateTextBox => window.TransportVatRateTextBox;
    public System.Windows.Controls.TextBox TransportWithholdingShareTextBox => window.TransportWithholdingShareTextBox;
}

internal interface IArchiveActionsView { Window Owner {get;}
    System.Windows.Controls.TextBlock ArchiveStatusTextBlock {get;}
    System.Windows.Controls.TextBlock CalculationStatusTextBlock {get;}
}
internal sealed class ArchiveActionsView(MainWindow view):IArchiveActionsView
{
    public Window Owner=>view;
    public System.Windows.Controls.TextBlock ArchiveStatusTextBlock => view.ArchiveStatusTextBlock;
    public System.Windows.Controls.TextBlock CalculationStatusTextBlock => view.CalculationStatusTextBlock;
}
