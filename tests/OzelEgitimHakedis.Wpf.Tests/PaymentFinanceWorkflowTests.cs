using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using OzelEgitimHakedis.Core.Models;
using OzelEgitimHakedis.Core.Services;
using Xunit;

namespace OzelEgitimHakedis.Wpf.Tests;

public sealed partial class HakedisCreateHybridUiContractTests
{
    [Fact]
    public void FinanceAdjustmentsRoundTripThroughTheHybridPaymentAndOfficialReport()
    {
        RunOnSta(() =>
        {
            var directory = Directory.CreateTempSubdirectory("tehys-finance-");
            try
            {
                var root = Path.Combine(directory.FullName, "data");
                var window = CreateHybridUpdateHarness(root);
                var row = Assert.Single(Field<ObservableCollection<WorkspaceModels.MultiRoutePaymentDraftRow>>(
                    window, "_multiRoutePaymentRows"));
                var legacy = new DeductionBreakdown(0m, 0.01m, 0.01m, 0m, 0m, 0m, 0m);
                row.LoadInput(row.CreateInput() with { DeductionAdjustments = legacy }, minimumWageSupportEnabled: true);
                row.AcceptChanges();
                var extra = new AdditionalDeductions(0.03m, 25m, 30m, 80m, 15m, 40m, 0.6m);
                var cents = new PaymentCentAdjustments(Gross: 0.01m, NetRounding: 0.01m);
                row.SetAdditionalDeductions(extra);
                row.SetCentAdjustments(cents);
                Assert.True(row.HasChanges);
                var preview = Assert.IsType<ProgressPaymentCalculation>(row.Preview);

                Invoke(window, "CalculateProgressButton_Click", window, new RoutedEventArgs());
                var payment = Assert.Single(new OehsProgramScopedApplicationDataStore(root).Load().ProgressPayments!);
                Assert.Equal(legacy, payment.Input.DeductionAdjustments);
                Assert.Equal(extra, payment.Input.AdditionalDeductions);
                Assert.Equal(cents, payment.Input.CentAdjustments);
                Assert.Equal(preview.NetPayable, payment.Calculation.NetPayable);
                var context = Assert.IsType<OehsOfficialDocumentContext>(Invoke(window, "BuildOfficialDocumentContextForPayment", payment));
                Assert.Equal(preview.NetPayable, context.ReportNetPayable);

                var path = Path.Combine(directory.FullName, "finance.pdf");
                PdfVectorWriter.Save(OehsOfficialDocumentFactory.BuildCombined(context), path);
                using var pdf = UglyToad.PdfPig.PdfDocument.Open(path);
                var report = pdf.GetPage(1).Text;
                Assert.Contains("İdare Makinesi Kiraları", report, StringComparison.Ordinal);
                Assert.Contains("25,00", report, StringComparison.Ordinal);
                Assert.Contains("Kuruş Düzeltmesi", report, StringComparison.Ordinal);
            }
            finally
            {
                directory.Delete(true);
            }
        });
    }
}
