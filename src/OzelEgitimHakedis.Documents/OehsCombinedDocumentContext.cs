using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
namespace OzelEgitimHakedis.Wpf;

internal static class OehsCombinedDocumentContext
{
    internal static OehsOfficialDocumentContext Combine(IReadOnlyList<OehsOfficialDocumentContext> contexts)
    {
        var first=contexts[0];
        if(contexts.Count==1)return first;
        decimal Sum(Func<ProgressPaymentCalculation,decimal> field)=>contexts.Sum(c=>field(c.Calculation));
        decimal Ded(Func<DeductionBreakdown,decimal> field)=>contexts.Sum(c=>field(c.Calculation.Deductions));
        var calculation=first.Calculation with
        {
            ServiceAmount=Sum(c=>c.ServiceAmount),PriceDifferenceExcludingVat=Sum(c=>c.PriceDifferenceExcludingVat),
            TotalAmount=Sum(c=>c.TotalAmount),Vat=Sum(c=>c.Vat),Withholding=Sum(c=>c.Withholding),
            InvoiceAmountAfterWithholding=Sum(c=>c.InvoiceAmountAfterWithholding),StampTax=Sum(c=>c.StampTax),
            GrossAmount=Sum(c=>c.GrossAmount),TotalDeductions=Sum(c=>c.TotalDeductions),NetPayable=Sum(c=>c.NetPayable),
            AdditionalGuarantee=Sum(c=>c.AdditionalGuarantee),GuideServiceAmount=Sum(c=>c.GuideServiceAmount),
            GuidePriceDifferenceExcludingVat=Sum(c=>c.GuidePriceDifferenceExcludingVat),TransportNetAmount=Sum(c=>c.TransportNetAmount),
            GuideNetAmount=Sum(c=>c.GuideNetAmount),TransportVat=Sum(c=>c.TransportVat),GuideVat=Sum(c=>c.GuideVat),
            TransportWithholding=Sum(c=>c.TransportWithholding),GuideWithholding=Sum(c=>c.GuideWithholding),
            Deductions=new(Ded(d=>d.Withholding),Ded(d=>d.StampTax),Ded(d=>d.TaxDebt),Ded(d=>d.InspectionPenalty),
                Ded(d=>d.SocialSecurityDebt),Ded(d=>d.MinimumWageSupport),Ded(d=>d.AdditionalGuarantee),
                Ded(d=>d.RoundingAdjustment),Ded(d=>d.IncomeTax),Ded(d=>d.AdministrationRent),Ded(d=>d.DelayPenalty),
                Ded(d=>d.AdvanceRecovery),Ded(d=>d.EnforcementDebt),Ded(d=>d.OtherDeductions)),
            CentAdjustments=contexts.Select(c=>c.Calculation.CentAdjustments).FirstOrDefault(a=>a is not null),
            IncomeTaxRate=contexts.Select(c=>c.Calculation.IncomeTaxRate).Distinct().Count()==1
                ? first.Calculation.IncomeTaxRate : 0m
        };
        var name=string.Join(" - ",contexts.Select(c=>StripSuffix(string.IsNullOrWhiteSpace(c.RouteName)?c.WorkName:c.RouteName)))+" Hattı Taşıma İşi";
        var reportDeductions = contexts.Sum(c => ProgressPaymentReportService.CalculateReportTotalDeductions(
            c.Calculation, c.ProgramType, RawDifference(c)));
        return first with
        {
            WorkName=name,RouteName=name,RouteNumber=string.Join("+",contexts.Select(c=>c.RouteNumber)),IsCombined=true,
            Calculation=calculation,ContractAmount=contexts.Sum(c=>c.ContractAmount),
            CombinedExtensions=contexts.SelectMany(c=>c.GetExtensions().Select(extension=>(Context:c, Extension:extension)))
                .GroupBy(entry=>entry.Extension with {Routes=""})
                .Select(group=>group.Key with
                {
                    Routes=group.Select(entry=>entry.Context.RouteNumber).Distinct().Count()==contexts.Count
                        ? "" : string.Join(", ",group.Select(entry=>entry.Context.RouteNumber).Distinct())
                })
                .OrderBy(extension=>extension.EndDate).ToArray(),
            CombinedIncreases=contexts.SelectMany(c=>c.GetIncreases()).ToArray(),
            ReportStampTax=contexts.Sum(c=>ProgressPaymentReportService.CalculateReportStampTax(c.Calculation,c.ProgramType,RawDifference(c))),
            ReportDeductions=reportDeductions,
            Payments=contexts.SelectMany(c=>c.Payments).DistinctBy(p=>p.Id).ToArray(),
            ReportNetPayable=ProgressPaymentReportService.SubtractDisplayedDeductions(
                contexts.Sum(c => ProgressPaymentReportService.CalculateReportGross(c.Calculation, c.ReportTotals.CurrentTotal)),
                reportDeductions),
            PreviousDeduction=contexts.Sum(c=>c.PreviousDeduction),
            CumulativeAdvanceRecovery=contexts.Sum(c=>c.GetCumulativeAdvanceRecovery()),
            ReportTotals=new(contexts.Sum(c=>c.ReportTotals.CumulativeServiceAmount),contexts.Sum(c=>c.ReportTotals.CumulativePriceDifference),
                contexts.Sum(c=>c.ReportTotals.CumulativeTotal),contexts.Sum(c=>c.ReportTotals.PreviousTotal),contexts.Sum(c=>c.ReportTotals.CurrentTotal))
                {CurrentPriceDifference=contexts.Sum(c=>c.ReportTotals.CurrentPriceDifference),
                 CumulativePriceDifferenceForDisplay=contexts.Sum(c=>c.ReportTotals.CumulativePriceDifferenceForDisplay ?? c.ReportTotals.CumulativePriceDifference)},
            RawTransportPriceDifference=contexts.Sum(RawDifference)
        };
    }

    private static decimal RawDifference(OehsOfficialDocumentContext c)=>c.Payments
        .Where(p=>p.PeriodDate==c.PeriodDate && p.ProgressPaymentNumber==c.ProgressPaymentNumber)
        .OrderByDescending(p=>p.CreatedAt).FirstOrDefault()?.Input.PriceDifference ?? c.Calculation.PriceDifferenceExcludingVat;

    private static string StripSuffix(string name)
    {
        name=name.Trim();
        foreach(var suffix in new[]{" Hattı Öğrenci Taşıma İşi"," Hattı Taşıma İşi"," Hattı"})
            if(name.EndsWith(suffix,StringComparison.OrdinalIgnoreCase))return name[..^suffix.Length].TrimEnd();
        return name;
    }
}
