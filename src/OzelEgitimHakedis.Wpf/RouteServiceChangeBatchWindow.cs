using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class RouteServiceChangeBatchWindow : Window
{
    private sealed record Row(RouteData Route, CheckBox Selected, TextBox PriceOrDays, TextBox Amount);
    internal sealed record RouteValues(RouteData Route, decimal PriceOrDays, decimal Amount);

    public IReadOnlyDictionary<RouteData, IReadOnlyList<RouteServiceChange>> Result { get; private set; } =
        new Dictionary<RouteData, IReadOnlyList<RouteServiceChange>>();

    public RouteServiceChangeBatchWindow(RouteData source, ContractDraftData contract, bool extension,
        IReadOnlyList<RouteData> candidates)
    {
        Title = extension ? "Birden çok hatta süre uzatımı" : "Birden çok hatta artış";
        Width = 700;
        Height = 660;
        MaxHeight = Math.Max(420, SystemParameters.WorkArea.Height - 40);
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = NightTheme.Surface;
        Foreground = NightTheme.Text;
        var body = new StackPanel { Margin = new Thickness(18) };
        var kind = new ComboBox
        {
            ItemsSource = RouteServiceChangesWindow.IncreaseKinds(source.ProgramType),
            DisplayMemberPath = nameof(RouteServiceChangesWindow.KindOption.Label),
            SelectedIndex = 0
        };
        var effective = new DatePicker();
        var end = new DatePicker();
        var approval = new DatePicker();
        var number = new TextBox();
        var authority = new TextBox();
        var status = new TextBlock { Foreground = Brushes.Salmon, TextWrapping = TextWrapping.Wrap };

        if (extension)
        {
            var previousEnd = RouteServiceChangeService.EffectiveEnd(contract, source.ServiceChanges);
            effective.SelectedDate = previousEnd < DateOnly.MaxValue ? previousEnd.AddDays(1).ToDateTime(TimeOnly.MinValue) : null;
            effective.IsEnabled = false;
            RouteServiceChangesWindow.AddField(body, "Uzatım başlangıcı", effective);
            RouteServiceChangesWindow.AddField(body, "Onaylı yeni bitiş", end);
        }
        else
        {
            if (kind.Items.Count > 1) RouteServiceChangesWindow.AddField(body, "Kayıt türü", kind);
            RouteServiceChangesWindow.AddField(body, "Yürürlük tarihi", effective);
        }
        RouteServiceChangesWindow.AddField(body, "Olur tarihi", approval);
        RouteServiceChangesWindow.AddField(body, "Olur sayısı", number);
        RouteServiceChangesWindow.AddField(body, "Olur makamı (isteğe bağlı)", authority);
        body.Children.Add(new TextBlock
        {
            Text = "Uygulanacak hatları seçin.",
            Margin = new Thickness(0, 14, 0, 6),
            FontWeight = FontWeights.Bold
        });

        var rows = new List<Row>();
        foreach (var route in candidates)
        {
            var label = $"Hat {route.RouteNumber} — {route.Name}";
            if (extension)
                label += $" · Mevcut bitiş {RouteServiceChangeService.EffectiveEnd(contract, route.ServiceChanges):dd.MM.yyyy}";
            var selected = new CheckBox { Content = label, IsChecked = route == source };
            var box = new StackPanel { Margin = new Thickness(16, 2, 0, 8), IsEnabled = selected.IsChecked == true };
            selected.Checked += (_, _) => box.IsEnabled = true;
            selected.Unchecked += (_, _) => box.IsEnabled = false;
            var priceOrDays = new TextBox();
            var amount = new TextBox();
            RouteServiceChangesWindow.AddField(box, extension ? "Onaylı iş günü" : "Yeni günlük bedel", priceOrDays);
            if (!extension) RouteServiceChangesWindow.AddField(box, "Artış toplam bedeli", amount);
            body.Children.Add(selected);
            body.Children.Add(box);
            rows.Add(new(route, selected, priceOrDays, amount));
        }
        body.Children.Add(status);
        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        RouteServiceChangesWindow.AddButton(footer, "Vazgeç", Close);
        RouteServiceChangesWindow.AddButton(footer, "Seçili hatları kaydet", SaveBatch);
        body.Children.Add(footer);
        Content = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };

        void SaveBatch()
        {
            if (effective.SelectedDate is not { } start || approval.SelectedDate is not { } approved ||
                string.IsNullOrWhiteSpace(number.Text) || (extension && end.SelectedDate is null))
            {
                status.Text = "Tarihleri ve olur sayısını girin.";
                return;
            }

            var values = new List<RouteValues>();
            foreach (var row in rows.Where(row => row.Selected.IsChecked == true))
            {
                decimal amount = 0;
                var valid = extension
                    ? TurkishMoneyInput.TryParseWorkDays(row.PriceOrDays.Text, out var priceOrDays)
                    : TurkishMoneyInput.TryParseCalculationAmount(row.PriceOrDays.Text, out priceOrDays) &&
                      TurkishMoneyInput.TryParseCents(row.Amount.Text, out amount);
                if (!valid)
                {
                    status.Text = $"Hat {row.Route.RouteNumber}: {(extension ? "iş gününü" : "günlük bedeli ve artış tutarını")} kontrol edin.";
                    return;
                }
                values.Add(new(row.Route, priceOrDays, amount));
            }
            var changeKind = extension ? RouteServiceChangeKind.TimeExtension :
                ((RouteServiceChangesWindow.KindOption)kind.SelectedItem).Kind;
            var error = Prepare(contract, changeKind, DateOnly.FromDateTime(start),
                end.SelectedDate is { } ending ? DateOnly.FromDateTime(ending) : null,
                DateOnly.FromDateTime(approved), number.Text.Trim(), authority.Text.Trim(), values, out var result);
            if (error is not null)
            {
                status.Text = error;
                return;
            }
            Result = result;
            DialogResult = true;
        }
    }

    internal static string? Prepare(ContractDraftData contract, RouteServiceChangeKind kind, DateOnly start, DateOnly? end,
        DateOnly approval, string number, string authority, IReadOnlyList<RouteValues> values,
        out IReadOnlyDictionary<RouteData, IReadOnlyList<RouteServiceChange>> result)
    {
        var prepared = new Dictionary<RouteData, IReadOnlyList<RouteServiceChange>>();
        result = new Dictionary<RouteData, IReadOnlyList<RouteServiceChange>>();
        if (values.Count < 2) return "Toplu işlem için en az iki hat seçin.";
        foreach (var value in values)
        {
            var route = value.Route;
            var changes = (route.ServiceChanges ?? Array.Empty<RouteServiceChange>()).ToList();
            var change = new RouteServiceChange(kind, start, end, 0, 0, 0, 0, approval, number, value.Amount,
                SeparatePriceType: true, ApprovalAuthority: authority.Length == 0 ? null : authority);
            if (kind == RouteServiceChangeKind.TimeExtension)
            {
                var previousEnd = RouteServiceChangeService.EffectiveEnd(contract, changes);
                if (start.DayNumber != previousEnd.DayNumber + 1)
                    return $"Hat {route.RouteNumber}: mevcut bitiş tarihi ortak uzatım başlangıcına uygun değil.";
                if (end is not { } approvedEnd || approvedEnd < start ||
                    value.PriceOrDays <= 0 || value.PriceOrDays > approvedEnd.DayNumber - start.DayNumber + 1)
                    return $"Hat {route.RouteNumber}: onaylı bitiş tarihini ve iş gününü kontrol edin.";
                change = change with { ApprovedWorkDays = value.PriceOrDays };
            }
            else
            {
                var guide = kind == RouteServiceChangeKind.GuideWorkIncrease;
                if (value.Amount <= 0 ||
                    value.PriceOrDays <= RouteServiceChangesWindow.PriceBefore(route, changes, start, guide))
                    return $"Hat {route.RouteNumber}: yeni günlük bedel önceki bedelden yüksek ve artış tutarı pozitif olmalıdır.";
                change = change with { GuideDailyPrice = guide ? value.PriceOrDays : 0, TransportDailyPrice = guide ? 0 : value.PriceOrDays };
            }
            changes.Add(change);
            var error = RouteServiceChangesWindow.ValidateChanges(route, contract, changes);
            if (error is not null) return $"Hat {route.RouteNumber}: {error}";
            prepared.Add(route, changes.OrderBy(item => item.StartDate).ToArray());
        }
        result = prepared;
        return null;
    }
}
