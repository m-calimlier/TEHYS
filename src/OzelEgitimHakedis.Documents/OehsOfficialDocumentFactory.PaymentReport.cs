using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal static partial class OehsOfficialDocumentFactory
{
    private static FixedPage BuildHakedisRaporu(OehsOfficialDocumentContext c)
    {
        var rawTransportPriceDifference = FindCurrentRawTransportPriceDifference(c);
        var page = NewPage();
        var layout = OfficialPageLayouts.PaymentReport;
        var x = layout.Left;
        var w = layout.Width;

        // The current scanned official form prints its title above the outer rule; its frame
        // continues below the table to enclose the contractor and all signatories.
        AddOuterFrame(page, x, layout.FrameTop, w, 1002);
        var paymentNo = c.ProgressPaymentNumber?.ToString(Turkish) ?? "-";
        var date = FormatDate(c.PeriodDate);

        AddText(page, "HAK EDİŞ RAPORU", x, layout.TitleTop, w, 23, 16, true, TextAlignment.Center);
        AddCell(page, BuildWorkTitle(c, includeStudentSuffix: false), x, 58, 411, 91, 16, true, TextAlignment.Left, White, new Thickness(3, 5, 3, 3));
        AddCell(page, $"Hakediş No : {paymentNo}", x + 411, 58, w - 411, 91, 13.3, true, TextAlignment.Center);

        AddCell(page, $"{date} TARİHİNE KADAR YAPILAN İŞİN", x, 149, w, 26, 13.3, true, TextAlignment.Center, White);
        // The institution presents all issued price differences in B, leaving only
        // contract-price work in A. This changes the PDF split, never C-I or saved calculations.
        var displayDifference = c.ReportTotals.CumulativePriceDifferenceForDisplay ?? c.ReportTotals.CumulativePriceDifference;
        var amountRows = new (string Key, string Label, decimal Value)[]
        {
            ("A", "Sözleşme Fiyatları İle Yapılan İş", c.ReportTotals.CumulativeTotal - displayDifference),
            ("B", "Fiyat Farkı Tutarı", displayDifference),
            ("C", "Toplam Tutar  ( A + B )", c.ReportTotals.CumulativeTotal)
        };
        var y = 175d;
        foreach (var row in amountRows)
        {
            var bold = row.Key == "C";
            AddCell(page, row.Key, x, y, 53, 28, 13.3, bold, TextAlignment.Center);
            AddCell(page, row.Label, x + 53, y, 358, 28, 13.3, bold, TextAlignment.Left);
            AddCell(page, FormatMoney(row.Value), x + 411, y, w - 411, 28, 13.3, true, TextAlignment.Right, White, new Thickness(3, 2, 8, 2));
            y += 28;
        }

        y += 34;
        var summaryRows = new (string Key, string Label, decimal Value, Brush Fill, double Height)[]
        {
            ("D", "Bir Önceki Hakedişlerin Toplam Tutarı", c.ReportTotals.PreviousTotal, White, 28),
            ("E", "Bu Hakedişin Tutarı ( C - D )", c.ReportTotals.CurrentTotal, White, 28),
            ("F", BuildVatRateLabel(c.Calculation, c.ProgramType), c.Calculation.Vat, White, 28),
            ("G", "Tahakkuk Tutarı", ProgressPaymentReportService.CalculateReportGross(c.Calculation, c.ReportTotals.CurrentTotal), ReportTotalGray, 32)
        };
        foreach (var row in summaryRows)
        {
            var bold = row.Key == "G";
            AddCell(page, row.Key, x, y, 53, row.Height, 13.3, bold, TextAlignment.Center, row.Fill);
            AddCell(page, row.Label, x + 53, y, 358, row.Height, 13.3, bold, TextAlignment.Left, row.Fill);
            var formattedValue = FormatMoney(row.Value);
            AddCell(page, formattedValue, x + 411, y, w - 411, row.Height, 13.3, true, TextAlignment.Right, row.Fill, new Thickness(3, 2, 8, 2));
            y += row.Height;
        }

        var breakdown = c.Calculation.Deductions;
        var deductions = new List<(string Key, string Label, decimal Value, double Height)>
        {
            ("a)", c.Calculation.IncomeTaxRate > 0m
                ? $"Gelir / Kurumlar Vergisi (%{(100m * c.Calculation.IncomeTaxRate).ToString("0.####", Turkish)})"
                : "Gelir / Kurumlar Vergisi ( E x % .. )", breakdown.IncomeTax, 28),
            ("b)", BuildStampTaxLabel(c.Calculation), c.ReportStampTax ?? ProgressPaymentReportService.CalculateReportStampTax(c.Calculation, c.ProgramType, rawTransportPriceDifference), 28),
            ("c)", BuildWithholdingLabel(c.Calculation, c.ProgramType), c.Calculation.Withholding, 28),
            ("d)", "Sosyal Sigortalar Kurumu Kesintisi", c.Calculation.Deductions.SocialSecurityDebt, 28),
            ("e)", "İdare Makinesi Kiraları", breakdown.AdministrationRent, 28),
            ("f)", "Gecikme Cezası", breakdown.DelayPenalty, 28),
            ("g)", "Avans Mahsubu", breakdown.AdvanceRecovery, 28),
            ("h)", "Bu Hakedişle Ödenen Fiyat Farkı\nTeminat Kesintisi", c.Calculation.AdditionalGuarantee, 32),
            ("ı)", "Vergi Borcu", c.Calculation.Deductions.TaxDebt, 28),
            ("j)", "İcra Borcu", breakdown.EnforcementDebt, 28),
            ("k)", "Ceza ve Diğer Kesintiler", breakdown.InspectionPenalty + breakdown.OtherDeductions, 28),
            ("l)", "Asgari Ücret Destek Tutarı Kesintisi", c.Calculation.Deductions.MinimumWageSupport, 28)
        };
        if (breakdown.RoundingAdjustment != 0m)
            deductions.Add(("m)", "Kuruş Düzeltmesi", breakdown.RoundingAdjustment, 22));
        var deductionsHeight = deductions.Sum(d => d.Height);
        // Keep the section title vertically oriented and centered in the merged left cell.
        AddCell(page, "", x, y, 165, deductionsHeight, 9, false, TextAlignment.Center, White, new Thickness(0));
        AddRotatedText(page, "KESİNTİLER VE MAHSUPLAR", x, y, 165, deductionsHeight, 18.7, true, -90);

        foreach (var row in deductions)
        {
            AddCell(page, row.Key + " " + row.Label, x + 165, y, 246, row.Height, 13.3, false, TextAlignment.Left, White, new Thickness(3, 1, 2, 1));
            AddCell(page, FormatMoney(row.Value), x + 411, y, w - 411, row.Height, 13.3, true, TextAlignment.Right, White, new Thickness(3, 1, 8, 1));
            y += row.Height;
        }

        AddCell(page, "H", x, y, 53, 28, 13.3, true, TextAlignment.Center, ReportTotalGray);
        AddCell(page, "Kesintiler ve Mahsuplar Toplamı", x + 53, y, 358, 28, 13.3, true, TextAlignment.Left, ReportTotalGray);
        AddCell(page, FormatMoney(c.ReportDeductions ?? ProgressPaymentReportService.CalculateReportTotalDeductions(c.Calculation, c.ProgramType, rawTransportPriceDifference)), x + 411, y, w - 411, 28, 13.3, true, TextAlignment.Right, ReportTotalGray, new Thickness(3, 2, 8, 2));
        y += 28;
        AddCell(page, "I", x, y, 53, 28, 13.3, true, TextAlignment.Center, ReportTotalGray);
        AddCell(page, "Yükleniciye Ödenecek Tutar  ( G - H )", x + 53, y, 358, 28, 13.3, true, TextAlignment.Left, ReportTotalGray);
        AddCell(page, FormatMoney(c.ReportNetPayable), x + 411, y, w - 411, 28, 13.3, true, TextAlignment.Right, ReportTotalGray, new Thickness(3, 2, 8, 2));

        // The original form includes the contractor and all signatures inside its frame.
        AddText(page, "Yüklenici", x + 12, 830, 140, 23, 13.3, true, TextAlignment.Center);
        AddText(page, c.ContractorName, x + 4, 859, 160, 42, 12, false, TextAlignment.Center);
        AddSignatures(page, 918, c, "M.Y.H.B.Y. Örnek No :4/10",
            leftX: 130, leftWidth: 205, rightX: 455, rightWidth: 200,
            nameOffset: 30, roleOffset: 45, dateOffset: 75, directorOffset: 105, titleOffset: 120,
            footerY: 1062, footerX: x, footerFontSize: 13.3, approverX: 291);
        return page;
    }

}
