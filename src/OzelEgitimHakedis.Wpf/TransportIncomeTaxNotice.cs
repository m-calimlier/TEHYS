using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

internal static class TransportIncomeTaxNotice
{
    internal const string Label = "Gelir / kurumlar vergisi";

    internal static Button CreateButton(Window owner, string? caption = null)
    {
        var button = new Button
        {
            Content = caption ?? Label,
            ToolTip = "193 sayılı Gelir Vergisi Kanunu’nun 42. maddesi hakkında bilgi",
            Padding = new Thickness(5, 2, 5, 2)
        };
        button.Click += (_, _) => MessageBox.Show(owner,
            "193 sayılı Gelir Vergisi Kanunu’nun 42. maddesi, birden fazla takvim yılına yayılan inşaat ve onarma işlerini düzenler. " +
            "Taşıma hizmeti bu kapsamda olmadığından taşıma hakedişine bu kesinti eklenemez. " +
            "Eski hakedişlerde kayıtlı vergi oranı ve kuruş düzeltmesi korunur.",
            $"{Label} (GVK m. 42)", MessageBoxButton.OK, MessageBoxImage.Information);
        return button;
    }
}
