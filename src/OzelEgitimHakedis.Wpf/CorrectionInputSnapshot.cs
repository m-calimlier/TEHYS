using System.Globalization;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
namespace OzelEgitimHakedis.Wpf;
internal sealed record EditorFieldValue(string Text="",DateTime? SelectedDate=null,bool? IsChecked=null,
    ProgressPaymentMonthOption? SelectedItem=null,bool IsDateValid=true);
internal sealed record ContractsEditorInput(EditorFieldValue TenderNumber, EditorFieldValue ContractNumber, EditorFieldValue ContractAmount, EditorFieldValue ContractWorkDays, EditorFieldValue ContractTransportDailyPrice, EditorFieldValue Start, EditorFieldValue End, EditorFieldValue Tender, EditorFieldValue Contract, EditorFieldValue? OfficialContractNumber = null);
internal sealed record ContractorsEditorInput(EditorFieldValue ContractorName, EditorFieldValue ContractorTax, EditorFieldValue ContractorBank, EditorFieldValue ContractorVatExempt);
internal sealed record RoutesEditorInput(EditorFieldValue RouteNumber, EditorFieldValue RouteName, EditorFieldValue RouteDailyPrice, EditorFieldValue RouteContractAmount, EditorFieldValue RouteGuideDailyPrice, EditorFieldValue RouteContract);
internal sealed record PaymentEditorInput(EditorFieldValue WorkDays, EditorFieldValue DailyPrice, EditorFieldValue GuideWorkDays, EditorFieldValue GuideDailyPrice, EditorFieldValue Discount, EditorFieldValue GuideDiscount, EditorFieldValue PriceDifference, EditorFieldValue GuidePriceDifference, EditorFieldValue TaxDebt, EditorFieldValue SocialSecurityDebt, EditorFieldValue MinimumWageSupport, EditorFieldValue InspectionPenalty, EditorFieldValue ProgressNumber, EditorFieldValue ProgressPeriodMonth);
internal sealed record CorrectionInputSnapshot(ContractsEditorInput Contracts,ContractorsEditorInput Contractors,RoutesEditorInput Routes,PaymentEditorInput Payment);
internal sealed record CorrectionPreviewContext(ProgressPaymentArchive? Archive,ArchiveCorrectionSection ArchiveSection,
    ProgressPaymentHistoryData? HistoryTarget,HistoryCorrectionSection HistorySection,
    IReadOnlyList<ContractDraftData> Contracts,IReadOnlyList<ContractorDraft> Contractors,IReadOnlyList<RouteDraft> Routes,
    RouteDraft? EditingRoute,ProgressPaymentCalculationConstants Constants,ProgressPaymentInput? EditingPeriods);
