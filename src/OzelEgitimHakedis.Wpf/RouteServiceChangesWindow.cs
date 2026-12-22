using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;

namespace OzelEgitimHakedis.Wpf;

internal sealed class RouteServiceChangesWindow : Window
{
    private readonly RouteData _route;
    private readonly ContractDraftData _contract;
    private readonly bool _extension;
    private readonly List<RouteServiceChange> _changes;
    private readonly ListBox _list = new() { MinHeight = 88, MaxHeight = 130 };
    private readonly ComboBox _kind = new();
    private readonly DatePicker _start = new(), _end = new(), _approval = new();
    private readonly TextBox _number = new(), _authority = new(), _price = new(), _amount = new(), _days = new();
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly StackPanel _fields = new();
    private bool _entryDirty;

    private sealed record Entry(RouteServiceChange Change)
    {
        public override string ToString()
        {
            var name = Change.Kind switch
            {
                RouteServiceChangeKind.TimeExtension => $"Süre uzatımı · {Change.EndDate:dd.MM.yyyy}",
                RouteServiceChangeKind.GuideWorkIncrease => $"Rehber iş artışı · {Change.StartDate:dd.MM.yyyy}",
                _ => $"Taşıma iş artışı · {Change.StartDate:dd.MM.yyyy}"
            };
            var authority = string.IsNullOrWhiteSpace(Change.ApprovalAuthority) ? "" : $" · {Change.ApprovalAuthority}";
            return $"{name} · Olur {Change.ApprovalNumber}{authority}";
        }
    }

    public IReadOnlyList<RouteServiceChange> Result { get; private set; } = Array.Empty<RouteServiceChange>();
    public IReadOnlyDictionary<RouteData, IReadOnlyList<RouteServiceChange>>? BatchResult { get; private set; }

    public RouteServiceChangesWindow(RouteData route, ContractDraftData contract, bool extension, IReadOnlyList<RouteData> candidates)
    {
        _route = route;
        _contract = contract;
        _extension = extension;
        _changes = new(route.ServiceChanges ?? Array.Empty<RouteServiceChange>());
        Title = $"{(extension ? "Süre Uzatımı" : "Artış")} — Hat {route.RouteNumber}";
        Width = 595;
        Height = 685;
        MaxHeight = Math.Max(420, SystemParameters.WorkArea.Height - 40);
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Background = NightTheme.Surface;
        Foreground = NightTheme.Text;

        _kind.ItemsSource = IncreaseKinds(route.ProgramType);
        _kind.DisplayMemberPath = nameof(KindOption.Label);

        var body = new StackPanel { Margin = new Thickness(18) };
        body.Children.Add(new TextBlock { Text = route.Name, FontWeight = FontWeights.SemiBold, FontSize = 17 });
        RouteServiceChange? legacy = extension
            ? RouteServiceChangeService.Extensions(contract.Extension, null).SingleOrDefault()
            : RouteServiceChangeService.Snapshot(route with { ServiceChanges = null }, DateOnly.MaxValue).SingleOrDefault();
        if (legacy is not null)
        {
            body.Children.Add(new TextBlock
            {
                Text = $"{new Entry(legacy)} · {(extension ? "İhale kaydı" : "Hat kaydı")}",
                Foreground = extension ? Brushes.Turquoise : Brushes.Gold,
                TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 6, 0, 6)
            });
        }
        body.Children.Add(_list);
        var entryActions = new WrapPanel();
        AddButton(entryActions, "Yeni kayıt", () => { _list.SelectedIndex = -1; LoadEntry(null); });
        AddButton(entryActions, "Seçili taslağı kaldır", () =>
        {
            if (_list.SelectedItem is Entry entry)
            {
                _changes.Remove(entry.Change);
                RefreshList();
                LoadEntry(null);
            }
        });
        if (candidates.Count > 1)
            AddButton(entryActions, "Birden çok hatta uygula", () =>
            {
                if (_entryDirty || !_changes.SequenceEqual(route.ServiceChanges ?? Array.Empty<RouteServiceChange>()))
                {
                    Error("Toplu işlemden önce bu penceredeki değişiklikleri kaydedin.");
                    return;
                }
                var batch = new RouteServiceChangeBatchWindow(route, contract, extension, candidates) { Owner = this };
                if (batch.ShowDialog() != true) return;
                BatchResult = batch.Result;
                DialogResult = true;
            });
        body.Children.Add(entryActions);
        var typeFields = new StackPanel();
        if (!extension && _kind.Items.Count > 1) AddField(typeFields, "Kayıt türü", _kind);
        body.Children.Add(typeFields);
        body.Children.Add(_fields);
        AddButton(body, "Kaydı listeye al", SaveEntry);
        _status.Margin = new Thickness(0, 5, 0, 5);
        body.Children.Add(_status);

        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        AddButton(footer, "Vazgeç", Close);
        AddButton(footer, "Listeyi kaydet", () =>
        {
            if (_entryDirty && !SaveEntryCore()) return;
            var error = ValidateChanges(_changes);
            if (error is not null) { Error(error); return; }
            Result = _changes.OrderBy(change => change.StartDate).ToArray();
            DialogResult = true;
        });
        body.Children.Add(footer);
        Content = new ScrollViewer { Content = body, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        _list.SelectionChanged += (_, _) => LoadEntry((_list.SelectedItem as Entry)?.Change);
        _kind.SelectionChanged += (_, _) => { ShowFields(); MarkDirty(); };
        foreach (var picker in new[] { _start, _end, _approval })
            picker.SelectedDateChanged += (_, _) => MarkDirty();
        foreach (var box in new[] { _number, _authority, _price, _amount, _days })
            box.TextChanged += (_, _) => MarkDirty();
        RefreshList();
        LoadEntry(null);
    }

    private void MarkDirty() => _entryDirty = true;

    private void RefreshList()
    {
        _list.ItemsSource = _changes.Where(change => (change.Kind == RouteServiceChangeKind.TimeExtension) == _extension)
            .OrderBy(change => change.StartDate).Select(change => new Entry(change)).ToArray();
    }

    private void ShowFields()
    {
        foreach (var row in _fields.Children.OfType<DockPanel>())
            row.Children.Clear();
        _fields.Children.Clear();
        if (_extension)
        {
            AddField(_fields, "Onaylı bitiş tarihi", _end);
            AddField(_fields, "Onaylı iş günü", _days);
        }
        else
        {
            AddField(_fields, "Yürürlük tarihi", _start);
            AddField(_fields, "Yeni günlük bedel", _price);
            AddField(_fields, "Artış toplam bedeli", _amount);
        }
        AddField(_fields, "Olur tarihi", _approval);
        AddField(_fields, "Olur sayısı", _number);
        AddField(_fields, "Olur makamı (isteğe bağlı)", _authority);
    }

    private void LoadEntry(RouteServiceChange? change)
    {
        _kind.SelectedIndex = change?.Kind == RouteServiceChangeKind.GuideWorkIncrease ? 1 : 0;
        _kind.IsEnabled = change is null;
        _start.SelectedDate = change?.StartDate.ToDateTime(TimeOnly.MinValue);
        _end.SelectedDate = change?.EndDate?.ToDateTime(TimeOnly.MinValue);
        _approval.SelectedDate = change?.ApprovalDate?.ToDateTime(TimeOnly.MinValue);
        _number.Text = change?.ApprovalNumber ?? "";
        _authority.Text = change?.ApprovalAuthority ?? "";
        _price.Text = change is null ? "" : TurkishMoneyInput.Format(change.Kind == RouteServiceChangeKind.GuideWorkIncrease
            ? change.GuideDailyPrice : change.TransportDailyPrice);
        _amount.Text = change is null ? "" : TurkishMoneyInput.Format(change.AdditionalAmount);
        _days.Text = change?.ApprovedWorkDays is decimal days ? TurkishMoneyInput.Format(days) : "";
        _status.Text = "";
        _entryDirty = false;
    }

    private void SaveEntry() => SaveEntryCore();

    private bool SaveEntryCore()
    {
        var edited = (_list.SelectedItem as Entry)?.Change;
        var next = _changes.Where(change => !ReferenceEquals(change, edited)).ToList();
        if (_approval.SelectedDate is not { } approval || string.IsNullOrWhiteSpace(_number.Text))
            return Error("Olur tarihini ve sayısını girin.");
        var kind = _extension ? RouteServiceChangeKind.TimeExtension :
            ((KindOption)_kind.SelectedItem).Kind;
        var approvalDate = DateOnly.FromDateTime(approval);
        var authority = _authority.Text.Trim();
        var change = edited ?? new RouteServiceChange(kind, default, null, 0, 0, 0, 0, approvalDate, "", 0, SeparatePriceType: true);
        if (kind == RouteServiceChangeKind.TimeExtension)
        {
            var previousEnd = RouteServiceChangeService.EffectiveEnd(_contract,
                edited is { Kind: RouteServiceChangeKind.TimeExtension }
                    ? next.Where(item => item.EndDate < edited.EndDate).ToArray() : next);
            if (_end.SelectedDate is not { } end || DateOnly.FromDateTime(end) <= previousEnd ||
                !TurkishMoneyInput.TryParseWorkDays(_days.Text, out var days) || days <= 0 ||
                days > DateOnly.FromDateTime(end).DayNumber - previousEnd.DayNumber)
                return Error("Önceki bitişten sonraki tarihi ve uzatılan aralığa sığan iş gününü girin.");
            change = change with { StartDate = previousEnd.AddDays(1), EndDate = DateOnly.FromDateTime(end), ApprovedWorkDays = days };
        }
        else
        {
            if (_start.SelectedDate is not { } start ||
                !TurkishMoneyInput.TryParseCalculationAmount(_price.Text, out var price) || price <= 0 ||
                !TurkishMoneyInput.TryParseCents(_amount.Text, out var amount) || amount <= 0)
                return Error("Yürürlük tarihini, günlük bedeli ve artış tutarını girin.");
            var effective = DateOnly.FromDateTime(start);
            var guide = kind == RouteServiceChangeKind.GuideWorkIncrease;
            if (price <= PriceBefore(_route, next, effective, guide))
                return Error("Yeni günlük bedel önceki bedelden yüksek olmalıdır.");
            change = change with
            {
                StartDate = effective, EndDate = edited?.Kind == kind ? edited.EndDate : null, ApprovedWorkDays = null,
                TransportDailyPrice = guide ? 0 : price, GuideDailyPrice = guide ? price : change.GuideDailyPrice,
                AdditionalAmount = amount
            };
        }
        change = change with { Kind = kind, ApprovalDate = approvalDate, ApprovalNumber = _number.Text.Trim(),
            ApprovalAuthority = authority.Length == 0 ? null : authority };
        next.Add(change);
        var error = ValidateChanges(next);
        if (error is not null) return Error(error);
        if (edited is not null) _changes.Remove(edited);
        _changes.Add(change);
        RefreshList();
        _list.SelectedItem = new Entry(change);
        _status.Text = "Kayıt listeye alındı.";
        _status.Foreground = NightTheme.Text;
        _entryDirty = false;
        return true;
    }

    private string? ValidateChanges(IReadOnlyCollection<RouteServiceChange> changes) => ValidateChanges(_route, _contract, changes);

    internal static decimal PriceBefore(RouteData route, IReadOnlyList<RouteServiceChange> changes, DateOnly date, bool guide)
    {
        var basePrice = guide ? route.GuideDailyPrice : route.DailyPrice;
        if (date == DateOnly.MinValue) return basePrice;
        var previousDay = date.AddDays(-1);
        var prior = RouteServiceChangeService.Snapshot(route with { ServiceChanges = changes }, previousDay);
        return RouteServiceChangeService.Rates(new(previousDay, previousDay), basePrice, prior, guide)[0].Price;
    }

    internal static string? ValidateChanges(RouteData route, ContractDraftData contract, IReadOnlyCollection<RouteServiceChange> changes)
    {
        var end = RouteServiceChangeService.EffectiveEnd(contract, changes.ToArray());
        if (changes.Any(change => change.StartDate < contract.StartDate || change.StartDate > end ||
            (change.EndDate.HasValue && change.EndDate < change.StartDate)))
            return "Yürürlük ve bitiş tarihleri sözleşme aralığına uygun olmalıdır.";
        if (changes.GroupBy(change => (change.Kind, change.StartDate)).Any(group => group.Count() > 1) ||
            (route.Increase is { } old && changes.Any(change => change.Kind == RouteServiceChangeKind.WorkIncrease &&
                change.StartDate == old.EffectiveDate)))
            return "Aynı tür ve yürürlük tarihi için bir kayıt bulunuyor.";
        return null;
    }

    private bool Error(string message)
    {
        _status.Text = message;
        _status.Foreground = Brushes.Salmon;
        return false;
    }

    internal sealed record KindOption(RouteServiceChangeKind Kind, string Label);

    internal static KindOption[] IncreaseKinds(TransportationProgramType program) =>
        program == TransportationProgramType.SpecialEducation
            ? [new(RouteServiceChangeKind.WorkIncrease, "Taşıma iş artışı"), new(RouteServiceChangeKind.GuideWorkIncrease, "Rehber personel iş artışı")]
            : [new(RouteServiceChangeKind.WorkIncrease, "Taşıma iş artışı")];

    internal static void AddField(Panel parent, string label, Control input)
    {
        var row = new DockPanel { Margin = new Thickness(0, 3, 0, 3) };
        var caption = new Label { Content = label, Target = input, Width = 175, Foreground = NightTheme.Text };
        DockPanel.SetDock(caption, Dock.Left);
        row.Children.Add(caption);
        row.Children.Add(input);
        parent.Children.Add(row);
    }

    internal static void AddButton(Panel parent, string caption, Action action)
    {
        var button = new Button { Content = caption, Padding = new Thickness(10, 5, 10, 5), Margin = new Thickness(0, 4, 6, 4) };
        button.Click += (_, _) => action();
        parent.Children.Add(button);
    }
}
