using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Tests;

public sealed class OehsApplicationDataStoreTests
{
    [Fact]
    public void ExistingRateAndExtensionSurviveSavingAlongsideNewRouteChanges()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        const string legacy = """
            {
              "Contract": {
                "TenderNumber": "1", "ContractNumber": "2", "WorkName": "Taşıma", "ContractorName": "Firma",
                "ContractAmount": 1000, "StartDate": "2026-05-01", "EndDate": "2026-06-30", "VatExempt": true,
                "Extension": { "ApprovalDate": "2026-06-27", "ApprovalNumber": "EXT", "WorkDays": 5, "ApprovedEndDate": "2026-07-05" }
              },
              "Routes": [{ "RouteNumber": "01", "Name": "Hat", "DailyPrice": 100, "TenderNumber": "1", "ContractNumber": "2",
                "Increase": { "ApprovalDate": "2026-06-01", "ApprovalNumber": "ART", "DailyPrice": 125, "AnnualIncrease": 150, "EffectiveDate": "2026-06-07" }
              }],
              "Contractors": []
            }
            """;
        File.WriteAllText(file, legacy);
        var store = new OehsApplicationDataStore(file);
        var loaded = store.Load();
        var route = Assert.Single(loaded.Routes);
        Assert.Equal("ART", route.Increase!.ApprovalNumber);
        Assert.Equal("EXT", loaded.Contract!.Extension!.ApprovalNumber);

        var next = new RouteServiceChange(RouteServiceChangeKind.WorkIncrease, new DateOnly(2026, 7, 2), null,
            150, 0, 0, 0, new DateOnly(2026, 7, 1), "ART2", 200, SeparatePriceType: true);
        store.Save(loaded with { Routes = new[] { route with { ServiceChanges = new[] { next } } } });
        var output = store.Load();
        var updatedRoute = Assert.Single(output.Routes);
        Assert.Equal(route.Increase, updatedRoute.Increase);
        Assert.Equal(loaded.Contract.Extension, output.Contract!.Extension);
        Assert.Equal(next, Assert.Single(updatedRoute.ServiceChanges!));
        Assert.Equal(2, RouteServiceChangeService.Snapshot(updatedRoute, new DateOnly(2026, 7, 5)).Count);
        Assert.Equal(legacy, File.ReadAllText(file + ".bak"));
    }
    [Fact]
    public void Save_ShouldCreateBackupOfPreviousVersion()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);

        store.Save(CreateData("FIRST"));
        store.Save(CreateData("SECOND"));

        Assert.True(File.Exists(file + ".bak"));

        var backup = File.ReadAllText(file + ".bak");
        Assert.Contains("FIRST", backup, StringComparison.Ordinal);
        Assert.DoesNotContain("SECOND", backup, StringComparison.Ordinal);
    }

    [Fact]
    public void Load_ShouldRecoverFromBackupWhenPrimaryJsonIsCorrupt()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);

        store.Save(CreateData("FIRST"));
        store.Save(CreateData("SECOND"));

        File.WriteAllText(file, "{broken");

        var loaded = store.Load();

        Assert.Equal("FIRST", loaded.Contracts?[0].TenderNumber);
    }

    [Fact]
    public void Load_ShouldRestoreMissingPrimaryFromBackup()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);

        store.Save(CreateData("FIRST"));
        store.Save(CreateData("SECOND"));

        File.Delete(file);

        var loaded = store.Load();

        Assert.Equal("FIRST", loaded.Contracts?[0].TenderNumber);
        Assert.True(File.Exists(file));
        Assert.Contains("FIRST", File.ReadAllText(file), StringComparison.Ordinal);
    }

    [Fact]
    public void Save_ShouldPreserveKnownGoodBackupWhenPrimaryBecomesCorrupt()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);

        store.Save(CreateData("FIRST"));
        store.Save(CreateData("SECOND"));
        var goodBackup = File.ReadAllText(file + ".bak");

        File.WriteAllText(file, "{broken");

        var exception = Assert.Throws<OehsApplicationDataStoreException>(
            () => store.Save(CreateData("THIRD")));

        Assert.Contains("yedek korunarak", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(goodBackup, File.ReadAllText(file + ".bak"));
        Assert.Equal("{broken", File.ReadAllText(file));

        // Recovery still selects the preserved FIRST backup and restores the primary.
        var recovered = store.Load();
        Assert.Equal("FIRST", recovered.Contracts?[0].TenderNumber);
        Assert.Contains("FIRST", File.ReadAllText(file), StringComparison.Ordinal);
    }

    [Fact]
    public void Load_ShouldThrowControlledExceptionWhenPrimaryAndBackupAreCorrupt()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);

        store.Save(CreateData("FIRST"));
        File.WriteAllText(file, "{broken");
        File.WriteAllText(file + ".bak", "{also-broken");

        Assert.Throws<OehsApplicationDataStoreException>(() => store.Load());
    }


    [Fact]
    public void SaveAndLoad_ShouldPersistCalculationConstantsAndAuditHistory()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "oehs-data.json");
        var store = new OehsApplicationDataStore(file);
        var previous = ProgressPaymentCalculationConstants.Defaults;
        var current = previous with { TransportVatRate = 0.12m, StampTaxRate = 0.008m };
        var change = new ProgressPaymentCalculationConstantsChange(
            new DateTime(2026, 10, 15, 12, 30, 0, DateTimeKind.Utc),
            "Test Kullanıcısı",
            "Oran güncelleme testi",
            previous,
            current);
        var data = CreateData("TEST") with
        {
            CalculationConstants = current,
            CalculationConstantsHistory = new[] { change }
        };

        store.Save(data);
        var loaded = store.Load();

        Assert.Equal(current, loaded.CalculationConstants);
        var loadedChange = Assert.Single(loaded.CalculationConstantsHistory!);
        Assert.Equal(change.ChangedAtUtc, loadedChange.ChangedAtUtc);
        Assert.Equal(change.ChangedBy, loadedChange.ChangedBy);
        Assert.Equal(change.Reason, loadedChange.Reason);
        Assert.Equal(change.Previous, loadedChange.Previous);
        Assert.Equal(change.Current, loadedChange.Current);
    }

    private static OehsApplicationData CreateData(string tender) =>
        new(
            new ContractDraftData(
                tender,
                "SOZ",
                "İş",
                "Firma",
                100m,
                new DateOnly(2026, 1, 1),
                new DateOnly(2026, 12, 31),
                false),
            Array.Empty<RouteData>(),
            Array.Empty<Contractor>(),
            Array.Empty<ProgressPaymentHistoryData>(),
            new[]
            {
                new ContractDraftData(
                    tender,
                    "SOZ",
                    "İş",
                    "Firma",
                    100m,
                    new DateOnly(2026, 1, 1),
                    new DateOnly(2026, 12, 31),
                    false)
            });

    private sealed class TempDirectory : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "OEHS-STORE-" + Guid.NewGuid().ToString("N"));

        public TempDirectory() => Directory.CreateDirectory(Path);

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}
