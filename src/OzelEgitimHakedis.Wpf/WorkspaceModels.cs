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
internal static partial class WorkspaceModels
{
    internal enum ArchiveCorrectionSection
    {
        None,
        Contract,
        Contractor,
        Route,
        ProgressPayment
    }


    internal enum HistoryCorrectionSection
    {
        None,
        Contract,
        Contractor,
        Route,
        ProgressPayment
    }


    internal sealed record RouteDraft(
        string RouteNumber,
        string Name,
        decimal DailyPrice,
        decimal GuideDailyPrice = 0m,
        decimal TransportWorkDays = 0,
        string TenderNumber = "",
        string ContractorTaxOrIdentityNumber = "",
        string ContractorName = "",
        string ContractNumber = "",
        TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
        decimal? ContractAmount = null,
        DateOnly? ContractDate = null)
    {
        public RouteIncrease? Increase { get; init; }
        public IReadOnlyList<RouteServiceChange>? ServiceChanges { get; init; }
        public bool HasApprovedIncrease => Increase is not null || ServiceChanges?.Any(change => change.Kind is
            RouteServiceChangeKind.WorkIncrease or RouteServiceChangeKind.GuideWorkIncrease) == true;
        public bool HasApprovedExtension => ServiceChanges?.Any(change => change.Kind == RouteServiceChangeKind.TimeExtension) == true;
        public string TransportWorkDaysText => $"Döneme Esas THGS: {TransportWorkDays}";
        public decimal TransportAnnualPrice => TransportWorkDays * DailyPrice;
        public string TransportAnnualPriceText => $"Döneme Esas Taşıma: {TransportAnnualPrice:N2} ₺";
        public string DailyPriceText => $"Taşıma Günlük: {DailyPrice:N2} ₺";
        public string GuideDailyPriceText => $"Rehber: {GuideDailyPrice:N2} ₺";
        public string TransportSummaryText => $"Döneme Esas THGS: {TransportWorkDays} gün × {DailyPrice:N2} ₺";
        public string GuideSummaryText => $"Rehber Personel Günlük Fiyat: {GuideDailyPrice:N2} ₺";
        public string ServiceSummaryText => $"Taşıma {TransportWorkDays} gün • Rehber günlük {GuideDailyPrice:N2} ₺";
        public string RelationshipText => $"İKN: {TenderNumber} • Yüklenici: {ContractorName}";
        public string PanelTitleText => Name;
        public string PanelTransportText => $"Taşıma günlük fiyatı: {FormatCalculationInput(DailyPrice)} ₺ / gün";
        public string PanelGuideText => HasGuideStaff(ProgramType) ? $"Rehber günlük: {FormatCalculationInput(GuideDailyPrice)} ₺" : string.Empty;
        public string PanelContractText => $"Sözleşme: {(ContractAmount.HasValue ? FormatMoney(ContractAmount.Value) : "belirtilmedi")} • Tarih: {ContractDate?.ToString("dd.MM.yyyy", CultureInfo.GetCultureInfo("tr-TR")) ?? "belirtilmedi"}";
        public string DisplayText => string.IsNullOrWhiteSpace(ContractorName)
            ? $"Hat {RouteNumber} — {Name}"
            : $"Hat {RouteNumber} — {Name} • {ContractorName}";
    }


    internal sealed record ContractorDraft(
        string Name,
        string TaxOrIdentityNumber,
        string Address = "",
        string Phone = "",
        string Email = "",
        string BankAccountNumber = "",
        string ContactPerson = "",
        TransportationProgramType ProgramType = TransportationProgramType.SpecialEducation,
        bool VatExempt = false)
    {
        public string VatExemptText => VatExempt ? "KDV İstisnası: VAR" : "KDV İstisnası: YOK";
        public string ProgramDisplayText => ProgramType == TransportationProgramType.BasicOrSecondary ? "Temel Eğitim/Ortaöğretim Taşıma" : "Özel Eğitim Taşıma";
        public string BankDisplayText => string.IsNullOrWhiteSpace(BankAccountNumber) ? "Banka bilgisi girilmedi" : $"Banka / IBAN: {BankAccountNumber}";
    }


    internal sealed record ArchiveRow(
        string FullPath,
        string DisplayTitle,
        string DetailText,
        string NetPayableText,
        string RevisionText)
    {
        public bool IsReadable => !string.Equals(RevisionText, "GEÇERSİZ", StringComparison.OrdinalIgnoreCase);
    }


    internal sealed record HistoryRow(
        Guid Id,
        string DisplayTitle,
        string CreatedAtText,
        string TotalAmountText,
        string NetPayableText,
        TransportationProgramType ProgramType);


    internal sealed record SummaryRow(
        string Title,
        string PeriodText,
        string GrossText,
        string NetText);


    internal sealed record ReportRow(
        ProgressPaymentHistoryData Payment,
        string Title,
        string PeriodText,
        string GrossText,
        string NetText);

    internal sealed partial class MultiRoutePaymentDraftRow
    {
        private PaymentRatePeriod[]? _transportPeriods, _guidePeriods, _acceptedTransportPeriods, _acceptedGuidePeriods;
        private bool _hasPeriodChanges, _acceptedPeriodChanges;
        private DeductionBreakdown? _deductionAdjustments, _acceptedDeductionAdjustments;
        private PaymentCentAdjustments? _centAdjustments, _acceptedCentAdjustments;
        private AdditionalDeductions? _additionalDeductions, _acceptedAdditionalDeductions;
        public IReadOnlyList<PaymentRatePeriod>? TransportPeriods => _transportPeriods;
        public IReadOnlyList<PaymentRatePeriod>? GuidePeriods => _guidePeriods;
        public bool HasTransportPeriods => _transportPeriods is { Length: > 1 };
        public bool HasGuidePeriods => _guidePeriods is { Length: > 1 };
        public bool HasPeriodChanges => _hasPeriodChanges || HasTransportPeriods || HasGuidePeriods;
        public string PeriodChangeButtonText => HasPeriodChanges ? "Değişiklikleri göster" : "Dönem içi değişiklik";
        public string PeriodCalculationText => $"Taşıma: {PaymentRatePeriodService.Formula(_transportPeriods,WorkDays,DailyPrice)} · Fiyat farkı: {PriceDifference:N2} TL" +
            (_program==TransportationProgramType.SpecialEducation?$" | Rehber: {PaymentRatePeriodService.Formula(_guidePeriods,GuideWorkDays,GuideDailyPrice)} · Fiyat farkı: {GuidePriceDifference:N2} TL":"");
        public string PeriodSummary => HasTransportPeriods || HasGuidePeriods
            ? $"Taşıma: {_transportPeriods?.Length ?? 1} bölüm · {WorkDays} gün · {FormatMoney(Preview?.ServiceAmount ?? 0)}\nRehber: {_guidePeriods?.Length ?? 1} bölüm · {GuideWorkDays} gün · {FormatMoney(Preview?.GuideServiceAmount ?? 0)}\nTabloda son günlük fiyat gösterilir. Bölüm gün, fiyat ve fiyat farkını bu pencereden düzenleyin."
            : "Bu hattın dönem içindeki gün, günlük fiyat ve fiyat farkı değişikliklerini düzenleyin.";
        private bool PeriodChangesDiffer() => _hasPeriodChanges != _acceptedPeriodChanges || _deductionAdjustments != _acceptedDeductionAdjustments ||
            _centAdjustments != _acceptedCentAdjustments || _additionalDeductions != _acceptedAdditionalDeductions ||
            !(_transportPeriods ?? Array.Empty<PaymentRatePeriod>()).SequenceEqual(_acceptedTransportPeriods ?? Array.Empty<PaymentRatePeriod>()) ||
            !(_guidePeriods ?? Array.Empty<PaymentRatePeriod>()).SequenceEqual(_acceptedGuidePeriods ?? Array.Empty<PaymentRatePeriod>());
        private void AcceptPeriodChanges()
        {
            _acceptedTransportPeriods = _transportPeriods?.ToArray();
            _acceptedGuidePeriods = _guidePeriods?.ToArray();
            _acceptedPeriodChanges = _hasPeriodChanges;
            _acceptedDeductionAdjustments = _deductionAdjustments;
            _acceptedCentAdjustments = _centAdjustments;
            _acceptedAdditionalDeductions = _additionalDeductions;
        }
        public void ClearPeriodChanges()
        {
            _transportPeriods = null; _guidePeriods = null; _hasPeriodChanges = false;
            _centAdjustments = null; _additionalDeductions = null;
            Changed(string.Empty);
        }
        public void SetCentAdjustments(PaymentCentAdjustments? value)
        {
            _centAdjustments = value;
            Changed(string.Empty);
        }
        public void SetAdditionalDeductions(AdditionalDeductions? value)
        {
            _additionalDeductions = value;
            Changed(string.Empty);
        }
        public void ApplyPeriodInput(ProgressPaymentInput input)
        { PaymentRatePeriodService.Validate(input); LoadInput(input, MinimumWageSupportEnabled); }
        public bool ControlsPeriodField(string? name) =>
            HasTransportPeriods && name is nameof(WorkDays) or nameof(DailyPrice) or nameof(PriceDifference) ||
            HasGuidePeriods && name is nameof(GuideWorkDays) or nameof(GuideDailyPrice) or nameof(GuidePriceDifference);
    }

    internal sealed partial class MultiRoutePaymentDraftRow : INotifyPropertyChanged
    {
        private readonly decimal[] _amounts = new decimal[11];
        private bool _minimumWageSupportEnabled = true;
        private decimal _minimumWageSupport;
        private TransportationProgramType _program = TransportationProgramType.SpecialEducation;
        private decimal _contractAmount;
        private bool _vatExempt;
        private ProgressPaymentCalculationConstants _constants = ProgressPaymentCalculationConstants.Defaults;
        private decimal[]? _acceptedAmounts;
        private decimal _acceptedSupport;
        private bool _acceptedSupportEnabled;
        private string _acceptedName = string.Empty;
        private string _routeName = string.Empty;
        public bool HasChanges => _acceptedAmounts is not null &&
            (!_amounts.SequenceEqual(_acceptedAmounts) || _minimumWageSupport != _acceptedSupport ||
             _minimumWageSupportEnabled != _acceptedSupportEnabled || RouteName != _acceptedName || PeriodChangesDiffer());
        private bool _hasSource;
        private string _sourceName = string.Empty;
        private decimal _sourcePrice, _sourceGuidePrice;
        public void ReconcileSource(string name, decimal price, decimal guidePrice)
        {
            if (_hasSource)
            {
                void Merge(int index, decimal oldSource, decimal nextSource, Action<decimal> set)
                {
                    if (oldSource == nextSource) return;
                    var edited = _acceptedAmounts is not null && _amounts[index] != _acceptedAmounts[index];
                    if (!edited) set(nextSource);
                    if (_acceptedAmounts is not null) _acceptedAmounts[index] = nextSource;
                }
                // Work days belong to the monthly hybrid draft, never to route master data.
                if (!HasPeriodChanges) Merge(1, _sourcePrice, price, value => DailyPrice = value);
                if (!HasPeriodChanges) Merge(5, _sourceGuidePrice, guidePrice, value => GuideDailyPrice = value);
                if (_sourceName != name)
                {
                    if (RouteName == _acceptedName) RouteName = name;
                    _acceptedName = name;
                }
            }
            _sourceName = name; _sourcePrice = price; _sourceGuidePrice = guidePrice;
            _hasSource = true;
            Changed(nameof(HasChanges));
        }
        public void AcceptChanges()
        {
            _acceptedAmounts = (decimal[])_amounts.Clone();
            _acceptedSupport = _minimumWageSupport;
            _acceptedSupportEnabled = _minimumWageSupportEnabled;
            _acceptedName = RouteName;
            AcceptPeriodChanges();
            Changed(nameof(HasChanges));
        }
        public void LoadInput(ProgressPaymentInput input, bool minimumWageSupportEnabled)
        {
            _transportPeriods = null; _guidePeriods = null;
            WorkDays = input.WorkDays; DailyPrice = input.DailyPrice;
            DiscountAmount = input.DiscountAmount; PriceDifference = input.PriceDifference;
            GuideWorkDays = input.GuideWorkDays; GuideDailyPrice = input.GuideDailyPrice;
            GuideDiscountAmount = input.GuideDiscountAmount; GuidePriceDifference = input.GuidePriceDifference;
            TaxDebt = input.TaxDebt; SocialSecurityDebt = input.SocialSecurityDebt;
            InspectionPenalty = input.InspectionPenalty;
            MinimumWageSupportEnabled = minimumWageSupportEnabled;
            MinimumWageSupport = input.MinimumWageSupport;
            _deductionAdjustments = input.DeductionAdjustments;
            _centAdjustments = input.CentAdjustments;
            _additionalDeductions = input.AdditionalDeductions;
            _transportPeriods = input.TransportPeriods?.ToArray(); _guidePeriods = input.GuidePeriods?.ToArray();
            _hasPeriodChanges = input.HasPeriodChanges;
            Changed(string.Empty);
        }
        public event PropertyChangedEventHandler? PropertyChanged;
        public string RouteKey { get; set; } = string.Empty;
        private string _routeNumber = string.Empty;
        public string RouteNumber { get => _routeNumber; set { if (_routeNumber == value) return; _routeNumber = value; PropertyChanged?.Invoke(this,new(nameof(RouteDisplayText))); } }
        public string RouteName { get => _routeName; set { if (_routeName == value) return; _routeName = value; Changed(); PropertyChanged?.Invoke(this, new(nameof(RouteDisplayText))); } }
        public string RouteDisplayText => $"Hat {RouteNumber} — {RouteName}";
        public decimal WorkDays { get => _amounts[0]; set { if (_amounts[0] == value) return; _amounts[0] = value; Changed(); } }
        public decimal DailyPrice { get => _amounts[1]; set { if (_amounts[1] == value) return; _amounts[1] = value; Changed(); } }
        public decimal DiscountAmount { get => _amounts[2]; set { if (_amounts[2] == value) return; _amounts[2] = value; Changed(); } }
        public decimal PriceDifference { get => _amounts[3]; set { if (_amounts[3] == value) return; _amounts[3] = value; Changed(); } }
        public decimal GuideWorkDays { get => _amounts[4]; set { if (_amounts[4] == value) return; _amounts[4] = value; Changed(); } }
        public decimal GuideDailyPrice { get => _amounts[5]; set { if (_amounts[5] == value) return; _amounts[5] = value; Changed(); } }
        public decimal GuideDiscountAmount { get => _amounts[6]; set { if (_amounts[6] == value) return; _amounts[6] = value; Changed(); } }
        public decimal GuidePriceDifference { get => _amounts[7]; set { if (_amounts[7] == value) return; _amounts[7] = value; Changed(); } }
        public decimal TaxDebt { get => _amounts[8]; set { if (_amounts[8] == value) return; _amounts[8] = value; Changed(); } }
        public decimal SocialSecurityDebt { get => _amounts[9]; set { if (_amounts[9] == value) return; _amounts[9] = value; Changed(); } }
        public decimal InspectionPenalty { get => _amounts[10]; set { if (_amounts[10] == value) return; _amounts[10] = value; Changed(); } }
        public bool MinimumWageSupportEnabled
        {
            get => _minimumWageSupportEnabled;
            set
            {
                if (_minimumWageSupportEnabled == value) return;
                _minimumWageSupportEnabled = value;
                if (!value) _minimumWageSupport = 0m;
                Changed(); PropertyChanged?.Invoke(this, new(nameof(MinimumWageSupport)));
            }
        }
        public decimal MinimumWageSupport
        {
            get => _minimumWageSupport;
            set
            {
                if (value != 0m && !MinimumWageSupportEnabled) MinimumWageSupportEnabled = true;
                if (_minimumWageSupport == value) return;
                _minimumWageSupport = value;
                Changed();
            }
        }
        public void Configure(TransportationProgramType program, decimal contractAmount, bool vatExempt, ProgressPaymentCalculationConstants constants)
        {
            _program=program; _contractAmount=contractAmount; _vatExempt=vatExempt; _constants=constants;
            Changed(string.Empty);
        }
        public ProgressPaymentInput CreateInput() => new(WorkDays,DailyPrice,DiscountAmount,PriceDifference,
            _contractAmount,_vatExempt,TaxDebt,SocialSecurityDebt,MinimumWageSupportEnabled?MinimumWageSupport:0m,
            InspectionPenalty,_program==TransportationProgramType.SpecialEducation?GuideWorkDays:0m,
            _program==TransportationProgramType.SpecialEducation?GuideDailyPrice:0m,
            _program==TransportationProgramType.SpecialEducation?GuideDiscountAmount:0m,
            _program==TransportationProgramType.SpecialEducation?GuidePriceDifference:0m,_program,
            _transportPeriods, _program==TransportationProgramType.SpecialEducation?_guidePeriods:null, HasPeriodChanges,
            _deductionAdjustments, CentAdjustments: _centAdjustments, AdditionalDeductions: _additionalDeductions);
        public ProgressPaymentCalculation? Preview
        {
            get
            {
                try { return PaymentScreenModel.Calculate(CreateInput(),_constants); }
                catch(Exception ex) when(ex is ArgumentException or OverflowException) { return null; }
            }
        }
        public string NetPayableText => Preview is {} result ? result.NetPayable.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))+" ₺" : "Girdiyi kontrol edin";
        private void Changed([CallerMemberName] string? property=null)
        {
            PropertyChanged?.Invoke(this,new(property));
            PropertyChanged?.Invoke(this,new(nameof(NetPayableText)));
        }
    }

}
