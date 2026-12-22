using System.IO;
using System.Windows.Documents;

namespace OzelEgitimHakedis.Wpf;

internal sealed record OfficialPdfPublicationResult(string Path, bool MetadataSaved, string? MetadataError);
internal sealed class OfficialPdfPublicationException(string message, Exception inner, string? recoveryDirectory)
    : IOException(message, inner)
{
    public string? RecoveryDirectory { get; } = recoveryDirectory;
}

/// <summary>Stages and verifies a PDF before replacement. Metadata failure never removes a successfully published PDF.</summary>
internal sealed class OfficialPdfPublicationService
{
    private readonly Action<string, string, bool> _move;
    private readonly Action<string, string, bool> _copy;

    internal OfficialPdfPublicationService(Action<string, string, bool>? move = null,
        Action<string, string, bool>? copy = null)
    {
        _move = move ?? File.Move;
        _copy = copy ?? File.Copy;
    }

    public static FixedDocument Prepare(OehsOfficialDocumentContext context)
    {
        var document = OehsOfficialDocumentFactory.BuildCombined(context);
        if (document.Pages.Count < 4)
            throw new InvalidOperationException("Birleşik PDF için dört resmî belge sayfası gerekir.");
        return document;
    }

    public OfficialPdfPublicationResult Publish(FixedDocument document, string target, string workingRoot,
        Action<IReadOnlyList<string>> saveMetadata) => Publish(target, workingRoot,
            staged => PdfVectorWriter.Save(document, staged), saveMetadata);

    public OfficialPdfPublicationResult Publish(string target, string workingRoot,
        Action<string> write, Action<IReadOnlyList<string>> saveMetadata)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(target))!);
        var staging = Path.Combine(workingRoot, "pdf-" + Guid.NewGuid().ToString("N"));
        var staged = Path.Combine(staging, "0.pdf");
        var original = Path.Combine(staging, "originals", "0.pdf");
        var preserve = false;
        var replaced = false;
        var hadOriginal = false;
        try
        {
            Directory.CreateDirectory(staging);
            write(staged);
            if (!File.Exists(staged) || new FileInfo(staged).Length < 500)
                throw new IOException($"PDF dosyası doğrulanamadı: {Path.GetFileName(staged)}");
            Directory.CreateDirectory(Path.GetDirectoryName(original)!);
            hadOriginal = File.Exists(target);
            if (hadOriginal) _copy(target, original, false);
            try
            {
                _move(staged, target, true);
                replaced = true;
            }
            catch
            {
                // A custom filesystem may throw after replacement. Inspect the staged
                // source as well so the original is restored in that case too.
                if (replaced || !File.Exists(staged))
                {
                    try
                    {
                        if (hadOriginal && File.Exists(original)) _copy(original, target, true);
                        else if (File.Exists(target)) File.Delete(target);
                    }
                    catch { preserve = true; }
                }
                throw;
            }
            try
            {
                saveMetadata(new[]{target});
                return new(target, true, null);
            }
            catch (Exception error) { return new(target, false, error.Message); }
        }
        catch (Exception error)
        {
            throw new OfficialPdfPublicationException(error.Message, error, preserve ? staging : null);
        }
        finally
        {
            if (!preserve && Directory.Exists(staging))
                try { Directory.Delete(staging, true); }
                catch { /* Recovery files are preferable to masking the publication result. */ }
        }
    }
}
