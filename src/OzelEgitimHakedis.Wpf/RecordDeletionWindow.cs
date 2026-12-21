using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace OzelEgitimHakedis.Wpf;

internal sealed record RecordDeletionItem(string Key, DateOnly? Period, string Label);

internal sealed class RecordDeletionWindow : Window
{
    private sealed record MonthChoice(DateOnly Month, string Label);

    public string[] SelectedKeys { get; private set; } = Array.Empty<string>();

    internal RecordDeletionWindow(string title, IReadOnlyList<RecordDeletionItem> records,
        bool byPeriod, DateOnly? selectedPeriod)
    {
        Title = title;
        Width = 720;
        Height = 480;
        MinWidth = 450;
        MinHeight = 330;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ShowInTaskbar = false;
        Background = NightTheme.Surface;
        Foreground = NightTheme.Text;
        Loaded += (_, _) => NightTheme.SetTitleBar(this);

        var panel = new DockPanel { Margin = new Thickness(18) };
        var header = new StackPanel();
        DockPanel.SetDock(header, Dock.Top);
        panel.Children.Add(header);
        header.Children.Add(new TextBlock
        {
            Text = byPeriod
                ? "Ayı seçin. Gerekirse silinecek kayıtların seçimini daraltın."
                : "Silinecek kayıtları seçin.",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 8)
        });

        var list = new ListBox
        {
            DisplayMemberPath = nameof(RecordDeletionItem.Label),
            SelectionMode = SelectionMode.Multiple,
            Background = NightTheme.Surface,
            Foreground = NightTheme.Text
        };
        var month = new ComboBox
        {
            DisplayMemberPath = nameof(MonthChoice.Label),
            Style = (Style)FindResource("FieldComboBox"),
            Height = 34
        };
        if (byPeriod)
            header.Children.Add(month);

        var selection = new WrapPanel { Margin = new Thickness(0, 8, 0, 8) };
        header.Children.Add(selection);
        var selectAll = CreateButton("Tümünü seç");
        selectAll.Click += (_, _) => list.SelectAll();
        selection.Children.Add(selectAll);
        var clearSelection = CreateButton("Seçimi temizle");
        clearSelection.Click += (_, _) => list.UnselectAll();
        selection.Children.Add(clearSelection);

        var footer = new WrapPanel
        {
            HorizontalAlignment = HorizontalAlignment.Right,
            Margin = new Thickness(0, 10, 0, 0)
        };
        DockPanel.SetDock(footer, Dock.Bottom);
        panel.Children.Add(footer);
        var cancel = CreateButton("Vazgeç");
        cancel.IsCancel = true;
        footer.Children.Add(cancel);
        var confirm = CreateButton("Silme için devam et");
        confirm.IsEnabled = false;
        confirm.Click += (_, _) =>
        {
            SelectedKeys = list.SelectedItems.Cast<RecordDeletionItem>().Select(item => item.Key).ToArray();
            DialogResult = true;
        };
        footer.Children.Add(confirm);
        list.SelectionChanged += (_, _) => confirm.IsEnabled = list.SelectedItems.Count > 0;
        panel.Children.Add(list);
        Content = panel;

        if (byPeriod)
        {
            var culture = CultureInfo.GetCultureInfo("tr-TR");
            var months = records.Select(item => StartOfMonth(item.Period!.Value)).Distinct().OrderDescending()
                .Select(date => new MonthChoice(date, culture.TextInfo.ToTitleCase(date.ToString("MMMM yyyy", culture))))
                .ToArray();
            month.ItemsSource = months;
            month.SelectionChanged += (_, _) =>
            {
                if (month.SelectedItem is MonthChoice choice)
                {
                    list.ItemsSource = records.Where(item => StartOfMonth(item.Period!.Value) == choice.Month);
                    list.SelectAll();
                }
            };
            month.SelectedItem = selectedPeriod is { } period
                ? months.FirstOrDefault(choice => choice.Month == StartOfMonth(period)) ?? months[0]
                : months[0];
        }
        else
        {
            list.ItemsSource = records;
        }
    }

    private static DateOnly StartOfMonth(DateOnly date) => new(date.Year, date.Month, 1);

    private Button CreateButton(string text) => new()
    {
        Content = text,
        Style = (Style)FindResource("SecondaryButton"),
        Height = 34,
        Margin = new Thickness(0, 0, 8, 0)
    };
}
