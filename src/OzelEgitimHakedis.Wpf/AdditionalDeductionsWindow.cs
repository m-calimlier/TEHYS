using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class AdditionalDeductionsWindow : Window
{
    public AdditionalDeductions? Result { get; private set; }

    public AdditionalDeductionsWindow(string routeName, ProgressPaymentInput input, ProgressPaymentCalculationConstants constants)
    {
        Title = "Hat kesintileri";
        Width = 560;
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 36);
        var panel = new StackPanel { Margin = new Thickness(18) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = routeName, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.Bold });
        panel.Children.Add(new TextBlock
        {
            Margin = new Thickness(0, 6, 0, 12),
            TextWrapping = TextWrapping.Wrap,
            Text = "Tevkifat alanını boş bırakırsanız kayıtlı oranlar kullanılır. Girilen pay KDV’ye tabi taşıma ve rehber kalemlerine uygulanır."
        });

        var extra = input.AdditionalDeductions ?? new();
        var taxInfo = new DockPanel { Margin = new Thickness(0, 0, 0, 8) };
        var taxStatus = new TextBlock
        {
            Text = extra.IncomeTaxRate == 0m ? "Oran girişi kapalı" : $"Kayıtlı oran %{TurkishMoneyInput.Format(extra.IncomeTaxRate * 100m)}",
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(8, 0, 0, 0)
        };
        DockPanel.SetDock(taxStatus, Dock.Right);
        taxInfo.Children.Add(taxStatus);
        taxInfo.Children.Add(TransportIncomeTaxNotice.CreateButton(this, $"{TransportIncomeTaxNotice.Label} (GVK m. 42)"));
        panel.Children.Add(taxInfo);
        var fields = new (string Label, decimal? Value)[]
        {
            ("İdare makinesi kiraları (TL)", extra.AdministrationRent),
            ("Gecikme cezası (TL)", extra.DelayPenalty),
            ("Avans mahsubu (TL)", extra.AdvanceRecovery),
            ("İcra borcu (TL)", extra.EnforcementDebt),
            ("Diğer kesintiler (TL)", extra.OtherDeductions),
            ("KDV tevkifat payı (10 üzerinden)", extra.VatWithholdingShare * 10m)
        };
        var editors = new List<TextBox>();
        foreach (var (label, value) in fields)
        {
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 5) };
            var editor = new TextBox { Width = 125, Text = value is decimal amount ? TurkishMoneyInput.Format(amount) : "" };
            DockPanel.SetDock(editor, Dock.Right);
            row.Children.Add(editor);
            row.Children.Add(new Label { Content = label, Target = editor });
            panel.Children.Add(row);
            editors.Add(editor);
        }

        var preview = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 6) };
        panel.Children.Add(preview);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        panel.Children.Add(buttons);
        buttons.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Margin = new Thickness(0, 8, 8, 0), MinWidth = 90 });
        var apply = new Button { Content = "Uygula", IsDefault = true, Margin = new Thickness(0, 8, 0, 0), MinWidth = 90 };
        buttons.Children.Add(apply);

        AdditionalDeductions? candidate = null;
        void Refresh()
        {
            apply.IsEnabled = false;
            var values = new decimal[editors.Count];
            for (var i = 0; i < editors.Count; i++)
            {
                var text = editors[i].Text;
                if (string.IsNullOrWhiteSpace(text)) continue;
                var valid = i == editors.Count - 1
                    ? TurkishMoneyInput.TryParseCalculationAmount(text, out values[i])
                    : TurkishMoneyInput.TryParseCents(text, out values[i]);
                if (!valid || values[i] < 0m)
                {
                    preview.Text = $"{fields[i].Label} için geçerli bir değer girin.";
                    return;
                }
            }
            decimal? share = string.IsNullOrWhiteSpace(editors[^1].Text) ? null : values[^1] / 10m;
            candidate = new(extra.IncomeTaxRate, values[0], values[1], values[2], values[3], values[4], share);
            try
            {
                var calculation = ProgressPaymentCalculator.Calculate(input with { AdditionalDeductions = candidate }, constants);
                preview.Text = $"Gelir / kurumlar vergisi {WorkspaceMoney.FormatMoney(calculation.Deductions.IncomeTax)}\n" +
                    $"Damga vergisi {WorkspaceMoney.FormatMoney(calculation.StampTax)} · KDV tevkifatı {WorkspaceMoney.FormatMoney(calculation.Withholding)}\n" +
                    $"Toplam kesinti {WorkspaceMoney.FormatMoney(calculation.TotalDeductions)} · Net ödeme {WorkspaceMoney.FormatMoney(calculation.NetPayable)}";
                apply.IsEnabled = true;
            }
            catch (Exception error) when (error is ArgumentException or OverflowException)
            {
                preview.Text = error.Message;
            }
        }

        foreach (var editor in editors)
            editor.TextChanged += (_, _) => Refresh();
        apply.Click += (_, _) =>
        {
            Result = candidate == extra ? input.AdditionalDeductions : candidate == new AdditionalDeductions() ? null : candidate;
            DialogResult = true;
        };
        Refresh();
    }
}
