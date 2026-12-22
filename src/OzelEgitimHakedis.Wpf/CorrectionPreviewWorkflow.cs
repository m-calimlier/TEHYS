using static OzelEgitimHakedis.Wpf.PhoneInputFormatting;
using System.Globalization;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using static OzelEgitimHakedis.Wpf.WorkspaceModels;
using static OzelEgitimHakedis.Wpf.WorkspaceMoney;
using static OzelEgitimHakedis.Wpf.WorkspaceIdentity;
using static OzelEgitimHakedis.Wpf.CorrectionComparison;
namespace OzelEgitimHakedis.Wpf;
/// <summary>Correction previews operate on immutable data only. No window, control, file I/O or save side effect.</summary>
internal sealed class CorrectionPreviewWorkflow(CorrectionPreviewContext context,CorrectionInputSnapshot inputs)
{
    private ProgressPaymentArchive? _editingArchiveSnapshot=>context.Archive;
    private ArchiveCorrectionSection _archiveCorrectionSection=>context.ArchiveSection;
    private HistoryCorrectionSection _historyCorrectionSection=>context.HistorySection;
    private IReadOnlyList<ContractDraftData> _contracts=>context.Contracts;
    private IReadOnlyList<ContractorDraft> _contractors=>context.Contractors;
    private IReadOnlyList<RouteDraft> _routes=>context.Routes;
    private RouteDraft? _editingRoute=>context.EditingRoute;
    private ProgressPaymentCalculationConstants _calculationConstants=>context.Constants;
    private ProgressPaymentHistoryData? GetLiveHistoryCorrectionTarget()=>context.HistoryTarget;
    private ContractorDraft? FindContractor(string identity,TransportationProgramType? program=null)=>
        ContractSelectionPolicy.FindContractor(_contractors,identity,program,x=>x.TaxOrIdentityNumber,x=>x.ProgramType);
    private ContractDraftData? FindContract(string? tender,string? contract,TransportationProgramType? program=null)=>
        ContractSelectionPolicy.FindContract(_contracts,tender,contract,program);
    private ProgressPaymentInput AttachEditingPeriods(ProgressPaymentInput input)=>context.EditingPeriods is {} saved
        ?input with {TransportPeriods=saved.TransportPeriods,GuidePeriods=saved.GuidePeriods,HasPeriodChanges=saved.HasPeriodChanges}:input;
    private static bool HasValidTenderDateText(EditorFieldValue value)=>value.IsDateValid;
    private EditorFieldValue TenderNumberTextBox => inputs.Contracts.TenderNumber;
    private EditorFieldValue ContractNumberTextBox => inputs.Contracts.ContractNumber;
    private bool OfficialContractNumberChanged(ContractDraftData contract) =>
        inputs.Contracts.OfficialContractNumber is { } number && TextDiffers(number, contract.DocumentContractNumber);
    private EditorFieldValue ContractAmountTextBox => inputs.Contracts.ContractAmount;
    private EditorFieldValue ContractWorkDaysTextBox => inputs.Contracts.ContractWorkDays;
    private EditorFieldValue ContractTransportDailyPriceTextBox => inputs.Contracts.ContractTransportDailyPrice;
    private EditorFieldValue StartDatePicker => inputs.Contracts.Start;
    private EditorFieldValue EndDatePicker => inputs.Contracts.End;
    private EditorFieldValue TenderDatePicker => inputs.Contracts.Tender;
    private EditorFieldValue ContractDatePicker => inputs.Contracts.Contract;
    private EditorFieldValue ContractorNameTextBox => inputs.Contractors.ContractorName;
    private EditorFieldValue ContractorTaxTextBox => inputs.Contractors.ContractorTax;
    private EditorFieldValue ContractorBankTextBox => inputs.Contractors.ContractorBank;
    private EditorFieldValue ContractorVatExemptCheckBox => inputs.Contractors.ContractorVatExempt;
    private EditorFieldValue RouteNumberTextBox => inputs.Routes.RouteNumber;
    private EditorFieldValue RouteNameTextBox => inputs.Routes.RouteName;
    private EditorFieldValue RouteDailyPriceTextBox => inputs.Routes.RouteDailyPrice;
    private EditorFieldValue RouteContractAmountTextBox => inputs.Routes.RouteContractAmount;
    private EditorFieldValue RouteGuideDailyPriceTextBox => inputs.Routes.RouteGuideDailyPrice;
    private EditorFieldValue RouteContractDatePicker => inputs.Routes.RouteContract;
    private EditorFieldValue WorkDaysTextBox => inputs.Payment.WorkDays;
    private EditorFieldValue DailyPriceTextBox => inputs.Payment.DailyPrice;
    private EditorFieldValue GuideWorkDaysTextBox => inputs.Payment.GuideWorkDays;
    private EditorFieldValue GuideDailyPriceTextBox => inputs.Payment.GuideDailyPrice;
    private EditorFieldValue DiscountTextBox => inputs.Payment.Discount;
    private EditorFieldValue GuideDiscountTextBox => inputs.Payment.GuideDiscount;
    private EditorFieldValue PriceDifferenceTextBox => inputs.Payment.PriceDifference;
    private EditorFieldValue GuidePriceDifferenceTextBox => inputs.Payment.GuidePriceDifference;
    private EditorFieldValue TaxDebtTextBox => inputs.Payment.TaxDebt;
    private EditorFieldValue SocialSecurityDebtTextBox => inputs.Payment.SocialSecurityDebt;
    private EditorFieldValue MinimumWageSupportTextBox => inputs.Payment.MinimumWageSupport;
    private EditorFieldValue InspectionPenaltyTextBox => inputs.Payment.InspectionPenalty;
    private EditorFieldValue ProgressNumberTextBox => inputs.Payment.ProgressNumber;
    private EditorFieldValue ProgressPeriodMonthComboBox => inputs.Payment.ProgressPeriodMonth;

    internal static bool TextDiffers(EditorFieldValue textBox, string? expected) =>
        !string.Equals(textBox.Text.Trim(), expected?.Trim() ?? string.Empty, StringComparison.Ordinal);


    internal static bool DecimalDiffers(EditorFieldValue textBox, decimal expected) =>
        !TryParseDecimalOrZero(textBox.Text, out var actual) || actual != expected;


    internal static bool IntDiffers(EditorFieldValue textBox, int expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected != 0;

        return !int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var actual) ||
               actual != expected;
    }


    internal static bool DecimalWorkDaysDiffer(EditorFieldValue textBox, decimal expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected != 0m;

        return !decimal.TryParse(textBox.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var actual) ||
               actual != expected;
    }


    internal static bool NullableIntDiffers(EditorFieldValue textBox, int? expected)
    {
        if (string.IsNullOrWhiteSpace(textBox.Text))
            return expected.HasValue;

        return !int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out var actual) ||
               !expected.HasValue || actual != expected.Value;
    }


    internal static bool DatePickerDiffers(EditorFieldValue picker, DateOnly? expected)
    {
        DateOnly? actual = picker.SelectedDate.HasValue
            ? DateOnly.FromDateTime(picker.SelectedDate.Value)
            : null;
        return actual != expected;
    }


    internal static bool ProgressPeriodDiffers(EditorFieldValue comboBox, DateOnly? expected)
    {
        if (!expected.HasValue)
            return comboBox.SelectedItem is not null;

        if (comboBox.SelectedItem is not ProgressPaymentMonthOption actual)
            return true;

        // Historical records can carry any day in a month. The UI is month-based,
        // so compare the calendar month rather than the clipped period end date.
        return actual.StartDate.Year != expected.Value.Year
               || actual.StartDate.Month != expected.Value.Month;
    }


    internal bool ArchiveCorrectionInputsDiffer()
    {
        if (_editingArchiveSnapshot is not ProgressPaymentArchive archive)
            return false;

        return _archiveCorrectionSection switch
        {
            ArchiveCorrectionSection.Contract =>
                TextDiffers(TenderNumberTextBox, archive.Contract.TenderNumber) ||
                TextDiffers(ContractNumberTextBox, archive.Contract.ContractNumber) ||
                OfficialContractNumberChanged(archive.Contract) ||
                DecimalDiffers(ContractAmountTextBox, archive.Contract.ContractAmount) ||
                IntDiffers(ContractWorkDaysTextBox, archive.Contract.ContractWorkDays) ||
                DecimalDiffers(ContractTransportDailyPriceTextBox, archive.Contract.TransportDailyPrice) ||
                DatePickerDiffers(StartDatePicker, archive.Contract.StartDate) ||
                DatePickerDiffers(EndDatePicker, archive.Contract.EndDate) ||
                DatePickerDiffers(TenderDatePicker, archive.Contract.TenderDate) ||
                DatePickerDiffers(ContractDatePicker, archive.Contract.ContractDate),

            ArchiveCorrectionSection.Contractor =>
                TextDiffers(ContractorNameTextBox, archive.Contractor.Name) ||
                !string.Equals(
                    OehsIdentityService.NormalizeIdentity(ContractorTaxTextBox.Text),
                    OehsIdentityService.NormalizeIdentity(archive.Contractor.TaxOrIdentityNumber),
                    StringComparison.Ordinal) ||
                TextDiffers(ContractorBankTextBox, archive.Contractor.BankAccountNumber),

            ArchiveCorrectionSection.Route =>
                TextDiffers(RouteNumberTextBox, archive.Route.RouteNumber) ||
                TextDiffers(RouteNameTextBox, archive.Route.Name) ||
                DecimalDiffers(RouteDailyPriceTextBox, archive.Route.DailyPrice) ||
                DecimalDiffers(RouteContractAmountTextBox, archive.Route.ContractAmount ?? archive.ProgressPayment.Input.ContractAmount) ||
                DatePickerDiffers(RouteContractDatePicker, archive.Route.ContractDate ?? archive.ProgressPayment.ContractDate ?? archive.Contract.ContractDate) ||
                DecimalDiffers(RouteGuideDailyPriceTextBox, archive.Route.GuideDailyPrice),

            ArchiveCorrectionSection.ProgressPayment =>
                DecimalWorkDaysDiffer(WorkDaysTextBox, archive.ProgressPayment.Input.WorkDays) ||
                DecimalDiffers(DailyPriceTextBox, archive.ProgressPayment.Input.DailyPrice) ||
                DecimalWorkDaysDiffer(GuideWorkDaysTextBox, archive.ProgressPayment.Input.GuideWorkDays) ||
                DecimalDiffers(GuideDailyPriceTextBox, archive.ProgressPayment.Input.GuideDailyPrice) ||
                DecimalDiffers(DiscountTextBox, archive.ProgressPayment.Input.DiscountAmount) ||
                DecimalDiffers(GuideDiscountTextBox, archive.ProgressPayment.Input.GuideDiscountAmount) ||
                DecimalDiffers(PriceDifferenceTextBox, archive.ProgressPayment.Input.PriceDifference) ||
                DecimalDiffers(GuidePriceDifferenceTextBox, archive.ProgressPayment.Input.GuidePriceDifference) ||
                DecimalDiffers(TaxDebtTextBox, archive.ProgressPayment.Input.TaxDebt) ||
                DecimalDiffers(SocialSecurityDebtTextBox, archive.ProgressPayment.Input.SocialSecurityDebt) ||
                DecimalDiffers(MinimumWageSupportTextBox, archive.ProgressPayment.Input.MinimumWageSupport) ||
                DecimalDiffers(InspectionPenaltyTextBox, archive.ProgressPayment.Input.InspectionPenalty) ||
                NullableIntDiffers(ProgressNumberTextBox, archive.ProgressPayment.ProgressPaymentNumber) ||
                ProgressPeriodDiffers(ProgressPeriodMonthComboBox, archive.ProgressPayment.PeriodDate),

            _ => false
        };
    }


    internal bool TryCreateArchiveCorrectionPreview(
        out ProgressPaymentInput input,
        out ProgressPaymentCalculation calculation,
        out string message)
    {
        var archive = _editingArchiveSnapshot!;
        input = archive.ProgressPayment.Input;
        calculation = archive.ProgressPayment.Calculation;
        message = string.Empty;

        switch (_archiveCorrectionSection)
        {
            case ArchiveCorrectionSection.Contract:
                if (!HasValidTenderDateText(StartDatePicker) || !HasValidTenderDateText(EndDatePicker) || !HasValidTenderDateText(TenderDatePicker))
                {
                    message = "İhale ve hizmet tarihlerinin metnini kontrol edin.";
                    return false;
                }
                input = archive.ProgressPayment.Input;
                break;

            case ArchiveCorrectionSection.Contractor:
                // Firma bilgileri hesap girdisini değiştirmez; aynı girdilerle net tutarı yeniden göster.
                break;

            case ArchiveCorrectionSection.Route:
                if (!TurkishMoneyInput.TryParseCalculationAmount(RouteDailyPriceTextBox.Text, out var routePrice) || routePrice < 0 ||
                    !TurkishMoneyInput.TryParseCents(RouteContractAmountTextBox.Text, out var routeAmount) || routeAmount < 0 ||
                    !RouteContractDatePicker.SelectedDate.HasValue || !HasValidTenderDateText(RouteContractDatePicker))
                {
                    message = "Hat fiyatı, sözleşme bedeli ve tarihini kontrol edin.";
                    return false;
                }
                if (!TurkishMoneyInput.TryParseCalculationAmount(RouteGuideDailyPriceTextBox.Text, out var guideDailyPrice) || guideDailyPrice < 0)
                {
                    message = "Rehber günlük fiyatını geçerli bir tutar olarak girin.";
                    return false;
                }
                input = input with
                {
                    DailyPrice = (!input.HasPeriodChanges && input.TransportPeriods is null) && archive.Route.DailyPrice != routePrice ? routePrice : input.DailyPrice,
                    ContractAmount = (archive.Route.ContractAmount ?? input.ContractAmount) != routeAmount ? routeAmount : input.ContractAmount,
                    GuideDailyPrice = (!input.HasPeriodChanges && input.GuidePeriods is null) && archive.Route.GuideDailyPrice != guideDailyPrice ? guideDailyPrice : input.GuideDailyPrice
                };
                break;

            case ArchiveCorrectionSection.ProgressPayment:
                if (!TryParseWorkDays(WorkDaysTextBox.Text, out var workDays) || workDays < 0)
                {
                    message = "Taşıma iş gününü kontrol edin (0 veya daha büyük; en fazla 20 ondalık basamak).";
                    return false;
                }
                if (!TryParseWorkDays(GuideWorkDaysTextBox.Text, out var paymentGuideWorkDays) || paymentGuideWorkDays < 0)
                {
                    message = "Rehber iş gününü kontrol edin.";
                    return false;
                }
                if (!TryParseRequiredMoney(DailyPriceTextBox.Text, out var dailyPrice) || dailyPrice < 0)
                {
                    message = "Taşıma günlük fiyatını kontrol edin.";
                    return false;
                }
                if (!TryParseRequiredMoney(GuideDailyPriceTextBox.Text, out var paymentGuideDailyPrice) || paymentGuideDailyPrice < 0)
                {
                    message = "Rehber günlük fiyatını kontrol edin.";
                    return false;
                }
                if (!TryParseDecimalOrZero(DiscountTextBox.Text, out var discount) ||
                    !TryParseDecimalOrZero(GuideDiscountTextBox.Text, out var guideDiscount) ||
                    !TryParseDecimalOrZero(PriceDifferenceTextBox.Text, out var priceDifference) ||
                    !TryParseDecimalOrZero(GuidePriceDifferenceTextBox.Text, out var guidePriceDifference))
                {
                    message = "İskonto ve fiyat farkı alanlarını tutar olarak girin.";
                    return false;
                }
                if (!TryParseDecimalOrZero(TaxDebtTextBox.Text, out var taxDebt) || taxDebt < 0 ||
                    !TryParseDecimalOrZero(SocialSecurityDebtTextBox.Text, out var socialSecurityDebt) || socialSecurityDebt < 0 ||
                    !TryParseDecimalOrZero(MinimumWageSupportTextBox.Text, out var minimumWageSupport) || minimumWageSupport < 0 ||
                    !TryParseDecimalOrZero(InspectionPenaltyTextBox.Text, out var inspectionPenalty) || inspectionPenalty < 0)
                {
                    message = "Borç, destek ve ceza alanları negatif olamaz; tutarları kontrol edin.";
                    return false;
                }
                input = input with
                {
                    WorkDays = workDays,
                    DailyPrice = dailyPrice,
                    GuideWorkDays = paymentGuideWorkDays,
                    GuideDailyPrice = paymentGuideDailyPrice,
                    DiscountAmount = discount,
                    GuideDiscountAmount = guideDiscount,
                    PriceDifference = priceDifference,
                    GuidePriceDifference = guidePriceDifference,
                    TaxDebt = taxDebt,
                    SocialSecurityDebt = socialSecurityDebt,
                    MinimumWageSupport = minimumWageSupport,
                    InspectionPenalty = inspectionPenalty
                };
                break;

            default:
                message = "Düzenleme bölümü belirlenemedi.";
                return false;
        }

        try
        {
            input = AttachEditingPeriods(input);
            calculation = PaymentScreenModel.Calculate(input, _calculationConstants);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or OverflowException)
        {
            message = ex.Message;
            return false;
        }
    }


    internal bool HistoryCorrectionInputsDiffer()
    {
        var item = GetLiveHistoryCorrectionTarget();
        if (item is null)
            return false;

        return _historyCorrectionSection switch
        {
            HistoryCorrectionSection.Contract =>
                _contracts.FirstOrDefault(x =>
                    string.Equals(x.TenderNumber, item.TenderNumber, StringComparison.OrdinalIgnoreCase)) is not ContractDraftData contract ||
                TextDiffers(TenderNumberTextBox, contract.TenderNumber) ||
                TextDiffers(ContractNumberTextBox, contract.ContractNumber) ||
                OfficialContractNumberChanged(contract) ||
                DecimalDiffers(ContractAmountTextBox, contract.ContractAmount) ||
                IntDiffers(ContractWorkDaysTextBox, contract.ContractWorkDays) ||
                DecimalDiffers(ContractTransportDailyPriceTextBox, contract.TransportDailyPrice) ||
                DatePickerDiffers(StartDatePicker, contract.StartDate) ||
                DatePickerDiffers(EndDatePicker, contract.EndDate) ||
                DatePickerDiffers(TenderDatePicker, contract.TenderDate) ||
                DatePickerDiffers(ContractDatePicker, contract.ContractDate),

            HistoryCorrectionSection.Contractor =>
                FindContractor(item.ContractorTaxOrIdentityNumber ?? string.Empty, item.Input.ProgramType) is not ContractorDraft contractor ||
                TextDiffers(ContractorNameTextBox, contractor.Name) ||
                !string.Equals(
                    OehsIdentityService.NormalizeIdentity(ContractorTaxTextBox.Text),
                    OehsIdentityService.NormalizeIdentity(contractor.TaxOrIdentityNumber),
                    StringComparison.Ordinal) ||
                TextDiffers(ContractorBankTextBox, contractor.BankAccountNumber) ||
                (ContractorVatExemptCheckBox.IsChecked == true) != contractor.VatExempt,

            HistoryCorrectionSection.Route =>
                _routes.FirstOrDefault(x =>
                    string.Equals(
                        OehsIdentityService.BuildRouteKey(x.TenderNumber, x.RouteNumber, x.ContractorTaxOrIdentityNumber, x.ContractNumber, x.ProgramType),
                        OehsIdentityService.BuildRouteKey(
                            item.TenderNumber ?? string.Empty,
                            item.RouteNumber ?? string.Empty,
                            item.ContractorTaxOrIdentityNumber ?? string.Empty,
                            item.ContractNumber ?? string.Empty,
                            item.Input.ProgramType),
                        StringComparison.Ordinal)) is not RouteDraft route ||
                TextDiffers(RouteNumberTextBox, route.RouteNumber) ||
                TextDiffers(RouteNameTextBox, route.Name) ||
                DecimalDiffers(RouteDailyPriceTextBox, route.DailyPrice) ||
                DecimalDiffers(RouteContractAmountTextBox, route.ContractAmount ?? item.Input.ContractAmount) ||
                DatePickerDiffers(RouteContractDatePicker, route.ContractDate ?? item.ContractDate) ||
                DecimalDiffers(RouteGuideDailyPriceTextBox, route.GuideDailyPrice),

            HistoryCorrectionSection.ProgressPayment =>
                DecimalWorkDaysDiffer(WorkDaysTextBox, item.Input.WorkDays) ||
                DecimalDiffers(DailyPriceTextBox, item.Input.DailyPrice) ||
                DecimalWorkDaysDiffer(GuideWorkDaysTextBox, item.Input.GuideWorkDays) ||
                DecimalDiffers(GuideDailyPriceTextBox, item.Input.GuideDailyPrice) ||
                DecimalDiffers(DiscountTextBox, item.Input.DiscountAmount) ||
                DecimalDiffers(GuideDiscountTextBox, item.Input.GuideDiscountAmount) ||
                DecimalDiffers(PriceDifferenceTextBox, item.Input.PriceDifference) ||
                DecimalDiffers(GuidePriceDifferenceTextBox, item.Input.GuidePriceDifference) ||
                DecimalDiffers(TaxDebtTextBox, item.Input.TaxDebt) ||
                DecimalDiffers(SocialSecurityDebtTextBox, item.Input.SocialSecurityDebt) ||
                DecimalDiffers(MinimumWageSupportTextBox, item.Input.MinimumWageSupport) ||
                DecimalDiffers(InspectionPenaltyTextBox, item.Input.InspectionPenalty) ||
                NullableIntDiffers(ProgressNumberTextBox, item.ProgressPaymentNumber) ||
                ProgressPeriodDiffers(ProgressPeriodMonthComboBox, item.PeriodDate),

            _ => false
        };
    }


    internal bool TryCreateHistoryCorrectionPreview(
        out ProgressPaymentInput input,
        out ProgressPaymentCalculation calculation,
        out string message)
    {
        var item = GetLiveHistoryCorrectionTarget();
        input = item?.Input ?? default!;
        calculation = item?.Calculation ?? default!;
        message = string.Empty;
        if (item is null)
        {
            message = "Düzenlenen hakediş geçmişinde bulunamadı. Kayıt değiştirilmedi.";
            return false;
        }

        switch (_historyCorrectionSection)
        {
            case HistoryCorrectionSection.Contract:
                if (string.IsNullOrWhiteSpace(TenderNumberTextBox.Text))
                {
                    message = "İhale Kayıt Numarası (İKN) zorunludur.";
                    return false;
                }
                if (!HasValidTenderDateText(StartDatePicker) || !HasValidTenderDateText(EndDatePicker) || !HasValidTenderDateText(TenderDatePicker))
                {
                    message = "İhale ve hizmet tarihlerinin metnini kontrol edin.";
                    return false;
                }
                input = item.Input;
                break;

            case HistoryCorrectionSection.Contractor:
                // Contractor identity/address changes do not alter the calculation inputs.
                input = item.Input;
                break;

            case HistoryCorrectionSection.Route:
                if (string.IsNullOrWhiteSpace(RouteNumberTextBox.Text) || string.IsNullOrWhiteSpace(RouteNameTextBox.Text))
                {
                    message = "Hat No ve hat adı zorunludur.";
                    return false;
                }
                if (!TurkishMoneyInput.TryParseCalculationAmount(RouteDailyPriceTextBox.Text, out var routePrice) || routePrice < 0 ||
                    !TurkishMoneyInput.TryParseCents(RouteContractAmountTextBox.Text, out var routeAmount) || routeAmount < 0 ||
                    !RouteContractDatePicker.SelectedDate.HasValue || !HasValidTenderDateText(RouteContractDatePicker))
                {
                    message = "Hat fiyatı, sözleşme bedeli ve tarihini kontrol edin.";
                    return false;
                }
                if (!TurkishMoneyInput.TryParseCalculationAmount(RouteGuideDailyPriceTextBox.Text, out var guideDailyPrice) || guideDailyPrice < 0)
                {
                    message = "Rehber günlük fiyatını geçerli bir tutar olarak girin.";
                    return false;
                }
                input = item.Input with
                {
                    DailyPrice = (!item.Input.HasPeriodChanges && item.Input.TransportPeriods is null) && _editingRoute?.DailyPrice != routePrice ? routePrice : item.Input.DailyPrice,
                    ContractAmount = (_editingRoute?.ContractAmount ?? item.Input.ContractAmount) != routeAmount ? routeAmount : item.Input.ContractAmount,
                    GuideDailyPrice = (!item.Input.HasPeriodChanges && item.Input.GuidePeriods is null) && _editingRoute?.GuideDailyPrice != guideDailyPrice ? guideDailyPrice : item.Input.GuideDailyPrice
                };
                break;

            case HistoryCorrectionSection.ProgressPayment:
                if (!TryParseWorkDays(WorkDaysTextBox.Text, out var workDays) || workDays < 0)
                {
                    message = "Taşıma iş gününü kontrol edin (0 veya daha büyük; en fazla 20 ondalık basamak).";
                    return false;
                }
                if (!TryParseWorkDays(GuideWorkDaysTextBox.Text, out var paymentGuideWorkDays) || paymentGuideWorkDays < 0)
                {
                    message = "Rehber iş gününü kontrol edin.";
                    return false;
                }
                if (!TryParseRequiredMoney(DailyPriceTextBox.Text, out var dailyPrice) || dailyPrice < 0)
                {
                    message = "Taşıma günlük fiyatını kontrol edin.";
                    return false;
                }
                if (!TryParseRequiredMoney(GuideDailyPriceTextBox.Text, out var paymentGuideDailyPrice) || paymentGuideDailyPrice < 0)
                {
                    message = "Rehber günlük fiyatını kontrol edin.";
                    return false;
                }
                if (!TryParseDecimalOrZero(DiscountTextBox.Text, out var discount) ||
                    !TryParseDecimalOrZero(GuideDiscountTextBox.Text, out var guideDiscount) ||
                    !TryParseDecimalOrZero(PriceDifferenceTextBox.Text, out var priceDifference) ||
                    !TryParseDecimalOrZero(GuidePriceDifferenceTextBox.Text, out var guidePriceDifference))
                {
                    message = "İskonto ve fiyat farkı alanlarını tutar olarak girin.";
                    return false;
                }
                if (!TryParseDecimalOrZero(TaxDebtTextBox.Text, out var taxDebt) || taxDebt < 0 ||
                    !TryParseDecimalOrZero(SocialSecurityDebtTextBox.Text, out var socialSecurityDebt) || socialSecurityDebt < 0 ||
                    !TryParseDecimalOrZero(MinimumWageSupportTextBox.Text, out var minimumWageSupport) || minimumWageSupport < 0 ||
                    !TryParseDecimalOrZero(InspectionPenaltyTextBox.Text, out var inspectionPenalty) || inspectionPenalty < 0)
                {
                    message = "Borç, destek ve ceza alanları negatif olamaz; tutarları kontrol edin.";
                    return false;
                }
                input = item.Input with
                {
                    WorkDays = workDays,
                    DailyPrice = dailyPrice,
                    GuideWorkDays = paymentGuideWorkDays,
                    GuideDailyPrice = paymentGuideDailyPrice,
                    DiscountAmount = discount,
                    GuideDiscountAmount = guideDiscount,
                    PriceDifference = priceDifference,
                    GuidePriceDifference = guidePriceDifference,
                    TaxDebt = taxDebt,
                    SocialSecurityDebt = socialSecurityDebt,
                    MinimumWageSupport = minimumWageSupport,
                    InspectionPenalty = inspectionPenalty
                };
                break;

            default:
                message = "Düzenleme bölümü belirlenemedi.";
                return false;
        }

        try
        {
            input = AttachEditingPeriods(input);
            calculation = PaymentScreenModel.Calculate(input, _calculationConstants);
            return true;
        }
        catch (Exception ex) when (ex is ArgumentException or OverflowException)
        {
            message = ex.Message;
            return false;
        }
    }

    internal IReadOnlyList<PaymentDifference> LiveEditorDifferences(ProgressPaymentHistoryData original)
    {
        if(_historyCorrectionSection==HistoryCorrectionSection.Contract)
        {
            var c=FindContract(original.TenderNumber??"",original.ContractNumber??"",original.Input.ProgramType);
            if(c is not null)
            {
                var next=c with {TenderNumber=TenderNumberTextBox.Text.Trim(),
                    OfficialContractNumber=OfficialContractNumberChanged(c) ? inputs.Contracts.OfficialContractNumber!.Text.Trim() : c.OfficialContractNumber,
                    TenderDate=TenderDatePicker.SelectedDate is {} td?DateOnly.FromDateTime(td):null,
                    ContractDate=ContractDatePicker.SelectedDate is {} cd?DateOnly.FromDateTime(cd):null,
                    StartDate=StartDatePicker.SelectedDate is {} sd?DateOnly.FromDateTime(sd):c.StartDate,
                    EndDate=EndDatePicker.SelectedDate is {} ed?DateOnly.FromDateTime(ed):c.EndDate,
                    ContractWorkDays=int.TryParse(ContractWorkDaysTextBox.Text,out var days)?days:c.ContractWorkDays};
                return PaymentOperationsService.CompareFields(c,next,"Sözleşme");
            }
        }
        if(_historyCorrectionSection==HistoryCorrectionSection.Contractor)
        {
            var firm=_contractors.FirstOrDefault(f=>f.ProgramType==original.Input.ProgramType &&
                OehsIdentityService.NormalizeIdentity(f.TaxOrIdentityNumber)==OehsIdentityService.NormalizeIdentity(original.ContractorTaxOrIdentityNumber??""));
            if(firm is not null)
            {
                var old=new Contractor(firm.Name,firm.TaxOrIdentityNumber,firm.Address,NormalizePhoneNumber(firm.Phone),firm.Email,firm.BankAccountNumber,firm.ContactPerson,firm.ProgramType,firm.VatExempt);
                var next=old with {Name=ContractorNameTextBox.Text.Trim(),TaxOrIdentityNumber=ContractorTaxTextBox.Text.Trim(),
                    BankAccountNumber=ContractorBankTextBox.Text.Trim(),VatExempt=ContractorVatExemptCheckBox.IsChecked==true};
                return PaymentOperationsService.CompareFields(old,next,"Firma");
            }
        }
        return Array.Empty<PaymentDifference>();
    }

}
