using OzelEgitimHakedis.Core.Models;

namespace OzelEgitimHakedis.Core.Services;

public sealed class ProgressPaymentCalculator
{
    public const decimal TransportVatRate = 0.10m;
    public const decimal GuideVatRate = 0.20m;
    public const decimal TransportWithholdingShare = 0.50m;
    public const decimal GuideWithholdingShare = 0.90m;
    public const decimal TransportWithholdingRate = 0.05m;
    public const decimal GuideWithholdingRate = 0.18m;
    public const decimal StampTaxRate = 0.00948m;
    public const decimal AdditionalGuaranteeRate = 0.06m;

    // Geriye dönük kod uyumluluğu için eski sabit isimleri koruyoruz.
    public const decimal VatRate = TransportVatRate;
    public const decimal WithholdingRate = TransportWithholdingRate;

    public static ProgressPaymentCalculation Calculate(ProgressPaymentInput input) =>
        Calculate(input, ProgressPaymentCalculationConstants.Defaults);

    public static ProgressPaymentCalculation Calculate(
        ProgressPaymentInput input,
        ProgressPaymentCalculationConstants constants)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!Enum.IsDefined(input.ProgramType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(input),
                input.ProgramType,
                "Taşımalı eğitim program türü tanımlı bir değer olmalıdır.");
        }

        ArgumentNullException.ThrowIfNull(constants);
        if (!constants.TryValidate(out var constantsError))
            throw new ArgumentOutOfRangeException(nameof(constants), constantsError);

        // Temel/ortaöğretim kaynak Excel'inde rehber personel kalemi yoktur,
        // ancak Asgari Ücret Destek Tutarı kesinti toplamına dahildir.
        // Bu nedenle yalnızca rehber alanları program kapsamında sıfırlanır.
        if (input.ProgramType == TransportationProgramType.BasicOrSecondary)
        {
            input = input with
            {
                GuideWorkDays = 0,
                GuideDailyPrice = 0m,
                GuideDiscountAmount = 0m,
                GuidePriceDifference = 0m,
                GuidePeriods = null
            };
            constants = constants with
            {
                GuideVatRate = 0m,
                GuideWithholdingShare = 0m
            };
        }

        PaymentRatePeriodService.Validate(input);
        if (input.WorkDays < 0 || input.GuideWorkDays < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "İş günü negatif olamaz.");

        if (input.DailyPrice < 0 || input.GuideDailyPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "Günlük fiyat negatif olamaz.");

        if (input.ContractAmount < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "Sözleşme bedeli negatif olamaz.");

        if (input.TaxDebt < 0 ||
            input.SocialSecurityDebt < 0 ||
            input.MinimumWageSupport < 0 ||
            input.InspectionPenalty < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input),
                "Kesinti ve denetim cezası tutarları negatif olamaz.");
        }

        var extra = input.AdditionalDeductions ?? new();
        if (extra.IncomeTaxRate is < 0m or > 1m || extra.VatWithholdingShare is < 0m or > 1m ||
            extra.AdministrationRent < 0m || extra.DelayPenalty < 0m || extra.AdvanceRecovery < 0m ||
            extra.EnforcementDebt < 0m || extra.OtherDeductions < 0m)
            throw new ArgumentOutOfRangeException(nameof(input), "Ek kesintiler negatif olamaz. Oranlar %0–100 arasında olmalıdır.");
        if (extra.VatWithholdingShare is decimal share)
            constants = constants with
            {
                TransportWithholdingShare = share,
                GuideWithholdingShare = input.ProgramType == TransportationProgramType.BasicOrSecondary ? 0m : share
            };

        // Nihai XLSM'nin Hesaplama sayfasındaki zincir, ara hücrelerde
        // gösterilen bir ROUND işlemi bulunmadığı sürece tam decimal hassasiyetinde
        // korunur. UI ve resmi çıktılar görüntüleme aşamasında iki ondalık gösterir.
        //
        // Taşıma:
        // K = (G*H) + I - J
        // L = IF(E="Hayır", K*10%, 0)
        // M = L/2
        // N = K+M
        // O = K+L
        var transportServiceAmount = PaymentRatePeriodService.ServiceAmount(input.TransportPeriods, input.WorkDays, input.DailyPrice);
        var transportPriceDifference = input.PriceDifference - input.DiscountAmount;
        var transportNetAmount = transportServiceAmount + transportPriceDifference;

        // Rehber:
        // T = (P*Q) + R - S
        // U = IF(E="Hayır", T*20%, 0)
        // V = IF(E="Hayır", U*9/10, 0)
        // W = T+V
        // X = T+U
        var guideServiceAmount = PaymentRatePeriodService.ServiceAmount(input.GuidePeriods, input.GuideWorkDays, input.GuideDailyPrice);
        var guidePriceDifference = input.GuidePriceDifference - input.GuideDiscountAmount;
        var guideNetAmount = guideServiceAmount + guidePriceDifference;

        var totalAmount = transportNetAmount + guideNetAmount;

        var transportVat = input.IncludeVat
            ? transportNetAmount * constants.TransportVatRate
            : 0m;
        var guideVat = input.IncludeVat
            ? guideNetAmount * constants.GuideVatRate
            : 0m;

        var transportWithholding = input.IncludeVat
            ? transportVat * constants.TransportWithholdingShare
            : 0m;
        var guideWithholding = input.IncludeVat
            ? guideVat * constants.GuideWithholdingShare
            : 0m;

        var vat = transportVat + guideVat;
        var withholding = transportWithholding + guideWithholding;

        // Excel'deki N + W:
        // Taşıma N=K+M, Rehber W=T+V.
        var transportInvoiceAmount = transportNetAmount + transportWithholding;
        var guideInvoiceAmount = guideNetAmount + guideWithholding;
        var invoiceAmountAfterWithholding =
            transportInvoiceAmount + guideInvoiceAmount;

        // Nihai kaynak XLSM formülleri:
        // Temel Eğitim: U = K*9.48/1000.
        // Özel Eğitim: AD = (K*9.48/1000) + (T*9.48/1000).
        // Hakediş Raporu'nun ayrı D15 formülü rapor servisi içinde uygulanır.
        var transportStampTax = transportNetAmount * constants.StampTaxRate;
        var guideStampTax = input.ProgramType == TransportationProgramType.BasicOrSecondary
            ? 0m
            : guideNetAmount * constants.StampTaxRate;
        // Hesaplama sayfası kaynak formülü negatif değerleri aynen korur.
        // Temel Eğitim raporundaki D15 için negatif matrahın sıfırlanması ayrı rapor formülüdür.
        var stampTax = transportStampTax + guideStampTax;
        if (extra.AdvanceRecovery > 0m)
            stampTax = Math.Max(0m, totalAmount - extra.AdvanceRecovery) * constants.StampTaxRate;

        // Onaylanan kaynak davranışı: yeni yüklenen XLSM formülleri esas alınır.
        // Temel Eğitim: Hesaplama Bilgileri!T4 = I4*6/100; I4, input.PriceDifference alanıdır.
        // Özel Eğitim: Hesaplama!AC4 = (I4*6/100) + (R4*6/100).
        // Her iki formülde de iskonto J/S kullanılmaz.
        var additionalGuarantee = input.ProgramType == TransportationProgramType.BasicOrSecondary
            ? input.PriceDifference * constants.AdditionalGuaranteeRate
            : (input.PriceDifference * constants.AdditionalGuaranteeRate)
              + (input.GuidePriceDifference * constants.AdditionalGuaranteeRate);

        var adjustments = input.DeductionAdjustments;
        var withholdingAdjustment = adjustments?.Withholding ?? 0m;
        var stampTaxAdjustment = adjustments?.StampTax ?? 0m;
        withholding += withholdingAdjustment;
        stampTax += stampTaxAdjustment;
        if (extra.AdvanceRecovery > 0m)
            stampTax = Math.Max(0m, stampTax);
        additionalGuarantee += adjustments?.AdditionalGuarantee ?? 0m;
        var taxDebt = input.TaxDebt + (adjustments?.TaxDebt ?? 0m);
        var inspectionPenalty = input.InspectionPenalty + (adjustments?.InspectionPenalty ?? 0m);
        var socialSecurityDebt = input.SocialSecurityDebt + (adjustments?.SocialSecurityDebt ?? 0m);
        var support = input.MinimumWageSupport + (adjustments?.MinimumWageSupport ?? 0m);

        // Excel AF = O+X; AG = AF-AE.
        var transportGrossAmount = transportNetAmount + transportVat;
        var guideGrossAmount = guideNetAmount + guideVat;
        var grossAmount = transportGrossAmount + guideGrossAmount;

        var deductions = new DeductionBreakdown(
            withholding,
            stampTax,
            taxDebt,
            inspectionPenalty,
            socialSecurityDebt,
            support,
            additionalGuarantee,
            IncomeTax: Math.Max(0m, totalAmount) * extra.IncomeTaxRate,
            AdministrationRent: extra.AdministrationRent,
            DelayPenalty: extra.DelayPenalty,
            AdvanceRecovery: extra.AdvanceRecovery,
            EnforcementDebt: extra.EnforcementDebt,
            OtherDeductions: extra.OtherDeductions);

        if (input.CentAdjustments is { } cents)
        {
            var roundedNet = Round(grossAmount - deductions.Total);
            var roundedGross = Round(grossAmount);
            var roundedDeductions = AdjustDeductions(deductions, new());
            var adjusted = AdjustDeductions(deductions, cents) with
            {
                RoundingAdjustment = roundedGross - roundedDeductions.Total - roundedNet - cents.NetRounding
            };
            grossAmount = ApplyCent(grossAmount, cents.Gross);
            if (roundedNet >= 0m && grossAmount - adjusted.Total < 0m)
                throw new ArgumentException("Kuruş düzeltmesi hattın net tutarını negatife düşüremez.", nameof(input));
            deductions = adjusted;
        }

        return new ProgressPaymentCalculation(
            transportServiceAmount,
            transportPriceDifference,
            totalAmount,
            vat,
            deductions.Withholding,
            invoiceAmountAfterWithholding + deductions.Withholding - transportWithholding - guideWithholding,
            deductions.StampTax,
            grossAmount,
            deductions.Total,
            grossAmount - deductions.Total,
            deductions.AdditionalGuarantee,
            deductions,
            guideServiceAmount,
            guidePriceDifference,
            transportNetAmount,
            guideNetAmount,
            transportVat,
            guideVat,
            transportWithholding,
            guideWithholding,
            AppliedConstants: constants, StampTaxAdjustment: stampTaxAdjustment)
        {
            CentAdjustments = input.CentAdjustments,
            IncomeTaxRate = extra.IncomeTaxRate
        };
    }

    private static DeductionBreakdown AdjustDeductions(DeductionBreakdown deductions, PaymentCentAdjustments cents)
    {
        ValidateCent(cents.NetRounding);
        return new(
            ApplyCent(deductions.Withholding, cents.Withholding),
            ApplyCent(deductions.StampTax, cents.StampTax),
            ApplyCent(deductions.TaxDebt, cents.TaxDebt),
            ApplyCent(deductions.InspectionPenalty, cents.InspectionPenalty),
            ApplyCent(deductions.SocialSecurityDebt, cents.SocialSecurityDebt),
            ApplyCent(deductions.MinimumWageSupport, cents.MinimumWageSupport),
            ApplyCent(deductions.AdditionalGuarantee, cents.AdditionalGuarantee),
            IncomeTax: ApplyCent(deductions.IncomeTax, cents.IncomeTax),
            AdministrationRent: ApplyCent(deductions.AdministrationRent, cents.AdministrationRent),
            DelayPenalty: ApplyCent(deductions.DelayPenalty, cents.DelayPenalty),
            AdvanceRecovery: ApplyCent(deductions.AdvanceRecovery, cents.AdvanceRecovery),
            EnforcementDebt: ApplyCent(deductions.EnforcementDebt, cents.EnforcementDebt),
            OtherDeductions: ApplyCent(deductions.OtherDeductions, cents.OtherDeductions));
    }

    private static decimal ApplyCent(decimal amount, decimal cent)
    {
        ValidateCent(cent);
        var baseline = Round(amount);
        var corrected = baseline + cent;
        if (corrected < Math.Min(0m, baseline))
            throw new ArgumentException("Kuruş düzeltmesi bir tutarı negatife düşüremez veya negatif tutarı azaltamaz.");
        return corrected;
    }

    private static void ValidateCent(decimal cent)
    {
        if (cent is <= -1m or >= 1m || Round(cent) != cent)
            throw new ArgumentException("Kuruş düzeltmeleri bir liradan küçük ve en fazla iki ondalıklı olmalıdır.");
    }

    private static decimal Round(decimal amount) => decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
}
