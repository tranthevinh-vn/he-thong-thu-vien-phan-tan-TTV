namespace Library.Client.Web.Services;

public sealed record OrphanCoverCleanupResult(int Deleted, int Failed);

public static class OrphanCoverCleaner
{
    public const string UploadRequestPrefix = "/uploads/covers/";

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp"
    };

    public static void AddReferencedFileName(ISet<string> referencedFiles, string? coverImageUrl)
    {
        if (string.IsNullOrWhiteSpace(coverImageUrl))
        {
            return;
        }

        var value = coverImageUrl.Trim();
        if (Uri.TryCreate(value, UriKind.Absolute, out var absolute)
            && absolute.Scheme is "http" or "https")
        {
            value = absolute.AbsolutePath;
        }

        value = value.Replace('\\', '/');
        if (!value.StartsWith('/'))
        {
            value = "/" + value;
        }

        var markerIndex = value.IndexOf(UploadRequestPrefix, StringComparison.OrdinalIgnoreCase);
        if (markerIndex < 0)
        {
            return;
        }

        var fileName = value[(markerIndex + UploadRequestPrefix.Length)..];
        var queryOrFragmentIndex = fileName.IndexOfAny(['?', '#']);
        if (queryOrFragmentIndex >= 0)
        {
            fileName = fileName[..queryOrFragmentIndex];
        }

        fileName = Path.GetFileName(Uri.UnescapeDataString(fileName));
        if (!string.IsNullOrWhiteSpace(fileName))
        {
            referencedFiles.Add(fileName);
        }
    }

    public static OrphanCoverCleanupResult Cleanup(
        string directory,
        ISet<string> referencedFiles,
        DateTime nowUtc,
        TimeSpan retention)
    {
        ArgumentNullException.ThrowIfNull(referencedFiles);
        if (retention < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(retention), "Thời gian lưu giữ không được âm.");
        }

        if (!Directory.Exists(directory))
        {
            return new OrphanCoverCleanupResult(0, 0);
        }

        var cutoff = nowUtc - retention;
        var deleted = 0;
        var failed = 0;

        foreach (var path in Directory.EnumerateFiles(directory, "*", SearchOption.TopDirectoryOnly))
        {
            if (!AllowedExtensions.Contains(Path.GetExtension(path)))
            {
                continue;
            }

            if (referencedFiles.Contains(Path.GetFileName(path)))
            {
                continue;
            }

            if (File.GetLastWriteTimeUtc(path) >= cutoff)
            {
                continue;
            }

            try
            {
                File.Delete(path);
                deleted++;
            }
            catch (IOException)
            {
                failed++;
            }
            catch (UnauthorizedAccessException)
            {
                failed++;
            }
        }

        return new OrphanCoverCleanupResult(deleted, failed);
    }
}
