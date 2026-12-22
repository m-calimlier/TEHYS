using System.Windows;
using System.Windows.Documents;

namespace OzelEgitimHakedis.Wpf;

internal static partial class OehsOfficialDocumentFactory
{
    private static string FormatApproval(DateOnly? date, string number, string? authority)
    {
        var approval = $"{FormatDate(date)} / {(string.IsNullOrWhiteSpace(number) ? "-" : number)}";
        return string.IsNullOrWhiteSpace(authority) ? approval : $"{approval} / {authority}";
    }

    private static string FormatExtensionEntry(OfficialExtensionDecision extension) =>
        $"{(extension.Routes.Length == 0 ? "" : $"Hat {extension.Routes} · ")}" +
        $"{FormatApproval(extension.ApprovalDate, extension.ApprovalNumber, extension.ApprovalAuthority)} · " +
        $"{FormatExtensionWorkDays(extension)} · {FormatDate(extension.EndDate)}";

    private static double DecisionTextHeight(string text, double width, double fontSize)
    {
        var block = MakeText(text, fontSize, false, TextAlignment.Left, Black, new Thickness(0));
        block.Measure(new Size(width, double.PositiveInfinity));
        return Math.Max(block.DesiredSize.Height, PdfVectorWriter.RequiredTextHeight(block, width));
    }

    private static IEnumerable<FixedPage> BuildDecisionAppendix(OehsOfficialDocumentContext context, string documentTitle,
        IEnumerable<(string Title, IEnumerable<string> Entries)> sections)
    {
        const double left = 48;
        const double top = 142;
        const double sectionHeight = 32;
        const double fontSize = 13.3;
        var width = PageWidth - 2 * left;
        var bottom = PageHeight - 56;
        var pageNumber = 0;
        FixedPage? page = null;
        var y = bottom;

        foreach (var (title, entries) in sections)
        {
            var showHeading = true;
            foreach (var entry in entries)
            {
                var rowHeight = Math.Max(34, Math.Ceiling(DecisionTextHeight(entry, width - 18, fontSize)) + 10);
                if (rowHeight + sectionHeight > bottom - top)
                    throw new PdfDocumentLayoutException("Onay kaydı bir ek sayfaya sığmıyor.");
                if (y + rowHeight + (showHeading ? sectionHeight : 0) > bottom)
                {
                    if (page is not null)
                        yield return page;
                    page = NewPage();
                    AddText(page, $"{documentTitle} / EK ONAY LİSTESİ", left, 46, width, 28, 15, true, TextAlignment.Center);
                    AddText(page, BuildWorkTitle(context, includeStudentSuffix: true), left, 76, width, 32, 12.8, false, TextAlignment.Center);
                    AddText(page, $"Hakediş No: {context.ProgressPaymentNumber?.ToString(Turkish) ?? "-"} / {FormatDate(context.PeriodDate)}",
                        left, 108, width, 24, 12.8, false, TextAlignment.Center);
                    AddText(page, $"Ek sayfa {++pageNumber}", left, PageHeight - 40, width, 22, 11.4, false, TextAlignment.Right);
                    y = top;
                    showHeading = true;
                }
                if (showHeading)
                {
                    AddCell(page!, title, left, y, width, sectionHeight, fontSize, true, TextAlignment.Left, LightGray);
                    y += sectionHeight;
                    showHeading = false;
                }
                AddCell(page!, entry, left, y, width, rowHeight, fontSize, false, TextAlignment.Left);
                y += rowHeight;
            }
        }
        if (page is not null)
            yield return page;
    }
}
