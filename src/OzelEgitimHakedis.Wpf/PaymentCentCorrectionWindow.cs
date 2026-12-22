using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class PaymentCentCorrectionWindow : Window
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private const int IncomeTaxIndex = 8;
    private static readonly string[] Labels =
    [
        "Brüt tutar", "KDV tevkifatı", "Damga vergisi", "Vergi borcu", "Denetim cezası", "SGK kesintisi",
        "Asgari ücret desteği", "Fiyat farkı teminatı", TransportIncomeTaxNotice.Label, "İdare makinesi kiraları",
        "Gecikme cezası", "Avans mahsubu", "İcra borcu", "Diğer kesintiler", "Net ödeme"
    ];

    public IReadOnlyList<PaymentCentAdjustments?>? Results { get; private set; }

    public PaymentCentCorrectionWindow(string name, IReadOnlyList<ProgressPaymentInput> inputs, ProgressPaymentCalculationConstants constants)
    {
        PaymentCentTotals? initial = null;
        string? invalidInput = null;
        try
        {
            initial = PaymentCentAllocationService.Totals(inputs, constants);
        }
        catch (Exception error) when (error is ArgumentException or OverflowException)
        {
            invalidInput = error.Message;
        }
        Title = "Kuruş düzeltmesi";
        Width = 620;
        MaxHeight = Math.Max(360, SystemParameters.WorkArea.Height - 36);
        SizeToContent = SizeToContent.Height;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        var panel = new StackPanel { Margin = new Thickness(18) };
        Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        panel.Children.Add(new TextBlock { Text = name, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap });
        panel.Children.Add(new TextBlock
        {
            Text = "Kalemlere eklenecek veya çıkarılacak tutarı girin (ör. +0,01). Net ödeme, kalemlere göre hesaplanır. Net satırına ek bir düzeltme girebilirsiniz.",
            Margin = new Thickness(0, 6, 0, 12), TextWrapping = TextWrapping.Wrap
        });

        var editors = new TextBox?[Labels.Length];
        var preview = new List<TextBlock>();
        for (var i = 0; i < Labels.Length; i++)
        {
            var row = new DockPanel { Margin = new Thickness(0, 0, 0, 3) };
            var amount = new TextBlock { Width = 135, TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center };
            DockPanel.SetDock(amount, Dock.Right);
            row.Children.Add(amount);
            if (i == IncomeTaxIndex)
            {
                var info = TransportIncomeTaxNotice.CreateButton(this, $"{Labels[i]} (GVK m. 42)");
                info.HorizontalAlignment = HorizontalAlignment.Left;
                row.Children.Add(info);
            }
            else
            {
                var editor = new TextBox { Width = 90, ToolTip = "Düzeltme tutarı (TL)" };
                DockPanel.SetDock(editor, Dock.Right);
                row.Children.Add(editor);
                row.Children.Add(new Label { Content = Labels[i], Target = editor });
                editors[i] = editor;
            }
            preview.Add(amount);
            panel.Children.Add(row);
        }

        var status = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
        panel.Children.Add(status);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        panel.Children.Add(buttons);
        var reset = new Button { Content = "Düzeltmeleri kaldır", Margin = new Thickness(0, 8, 8, 0), MinWidth = 120 };
        buttons.Children.Add(reset);
        buttons.Children.Add(new Button { Content = "Vazgeç", IsCancel = true, Margin = new Thickness(0, 8, 8, 0), MinWidth = 90 });
        var apply = new Button { Content = "Uygula", IsDefault = true, Margin = new Thickness(0, 8, 0, 0), MinWidth = 90 };
        buttons.Children.Add(apply);

        var baseline = initial?.Components();
        IReadOnlyList<PaymentCentAdjustments?>? candidate = null;
        void ShowAmounts(PaymentCentTotals totals)
        {
            var values = totals.Components().Append(totals.Net).ToArray();
            for (var i = 0; i < values.Length; i++)
                preview[i].Text = values[i].ToString("N2", Turkish) + " TL";
            status.Text = "Kesintiler ve mahsuplar toplamı " + (totals.Gross - totals.Net).ToString("N2", Turkish) + " TL";
        }

        void Refresh()
        {
            apply.IsEnabled = false;
            if (initial is null || baseline is null)
            {
                status.Text = invalidInput;
                return;
            }
            ShowAmounts(initial);
            var deltas = new decimal[editors.Length];
            for (var i = 0; i < deltas.Length; i++)
            {
                var text = editors[i]?.Text;
                if (string.IsNullOrWhiteSpace(text)) continue;
                if (!TurkishMoneyInput.TryParseCents(text, out deltas[i]))
                {
                    status.Text = $"{Labels[i]} için en fazla iki ondalıklı bir tutar girin.";
                    return;
                }
            }
            if (deltas.All(delta => delta == 0m)) return;
            try
            {
                var c = baseline.Select((value, i) => value + deltas[i]).ToArray();
                var net = initial.Net + deltas[0] - deltas.Skip(1).Take(c.Length - 1).Sum() + deltas[^1];
                var target = new PaymentCentTotals(c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7],
                    net, c[8], c[9], c[10], c[11], c[12], c[13]);
                candidate = PaymentCentAllocationService.Allocate(inputs, target, constants);
                ShowAmounts(target);
                apply.IsEnabled = true;
            }
            catch (Exception error) when (error is ArgumentException or OverflowException)
            {
                status.Text = error.Message;
            }
        }

        foreach (var editor in editors.OfType<TextBox>())
            editor.TextChanged += (_, _) => Refresh();
        var resetResults = inputs.Select(input => PaymentCentAllocationService.Reset(input.CentAdjustments)).ToArray();
        reset.IsEnabled = inputs.Where((input, index) => input.CentAdjustments != resetResults[index]).Any();
        reset.Click += (_, _) =>
        {
            Results = resetResults;
            DialogResult = true;
        };
        apply.Click += (_, _) =>
        {
            Results = candidate;
            DialogResult = true;
        };
        Refresh();
    }
}
