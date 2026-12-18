using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class DeductionAdjustmentsWindow : Window
{
    public DeductionBreakdown? Adjustments { get; private set; }

    public DeductionAdjustmentsWindow(ProgressPaymentInput input, ProgressPaymentCalculationConstants constants, string routeName)
    {
        Title = "Kuruş düzeltmesi";
        Width = 620;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(18) };
        Content = panel;
        panel.Children.Add(new TextBlock { Text = routeName, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock
        {
            Text = "Kesintiye eklenecek (+) veya çıkarılacak (−) tutarı girin.",
            Margin = new Thickness(0, 6, 0, 12)
        });

        var calculation = ProgressPaymentCalculator.Calculate(input with { DeductionAdjustments = null }, constants);
        var current = calculation.Deductions;
        var saved = input.DeductionAdjustments;
        var fields = new (string Label, decimal Amount, decimal? Adjustment)[]
        {
            ("KDV tevkifatı", current.Withholding, saved?.Withholding),
            ("Damga vergisi", ProgressPaymentReportService.CalculateReportStampTax(calculation, input.ProgramType), saved?.StampTax),
            ("Vergi borcu", current.TaxDebt, saved?.TaxDebt),
            ("Ceza ve diğer kesintiler", current.InspectionPenalty, saved?.InspectionPenalty),
            ("SGK kesintisi", current.SocialSecurityDebt, saved?.SocialSecurityDebt),
            ("Asgari ücret desteği", current.MinimumWageSupport, saved?.MinimumWageSupport),
            ("Ek kesin teminat", current.AdditionalGuarantee, saved?.AdditionalGuarantee)
        };
        var editors = new List<TextBox>();
        foreach (var field in fields)
        {
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
            var editor = new TextBox { Width = 125, Text = TurkishMoneyInput.Format(field.Adjustment ?? 0m) };
            DockPanel.SetDock(editor, Dock.Right);
            row.Children.Add(editor);
            row.Children.Add(new Label { Content = $"{field.Label} · {TurkishMoneyInput.Format(field.Amount)} TL", Target = editor });
            panel.Children.Add(row);
            editors.Add(editor);
        }

        var error = new TextBlock { TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(error);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        panel.Children.Add(buttons);
        buttons.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Margin = new Thickness(0, 8, 8, 0), MinWidth = 90 });
        var apply = new Button { Content = "Uygula", IsDefault = true, Margin = new Thickness(0, 8, 0, 0), MinWidth = 90 };
        buttons.Children.Add(apply);
        apply.Click += (_, _) =>
        {
            var values = new decimal[editors.Count];
            for (var i = 0; i < editors.Count; i++)
            {
                if (TurkishMoneyInput.TryParseCents(editors[i].Text, out values[i])) continue;
                error.Text = $"{fields[i].Label} için geçerli bir tutar girin.";
                editors[i].Focus();
                return;
            }

            Adjustments = values.All(value => value == 0m) ? null
                : new DeductionBreakdown(values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
            DialogResult = true;
        };
    }
}
