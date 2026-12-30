using Library.Client.Web.Services;

namespace Library.Tests;

public class OrphanCoverCleanerTests
{
    private static readonly DateTime NowUtc = new(2026, 12, 30, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void AddReferencedFileName_ExtractsUploadedCoverNames()
    {
        var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        OrphanCoverCleaner.AddReferencedFileName(references, "/uploads/covers/abc.jpg");
        OrphanCoverCleaner.AddReferencedFileName(references, "https://library.example/uploads/covers/def%20ghi.png?width=200");
        OrphanCoverCleaner.AddReferencedFileName(references, "uploads/covers/jkl.webp#preview");
        OrphanCoverCleaner.AddReferencedFileName(references, "/uploads/covers/../mno.jpeg");
        OrphanCoverCleaner.AddReferencedFileName(references, "/images/covers/seed.jpg");
        OrphanCoverCleaner.AddReferencedFileName(references, "https://cdn.example/covers/other.jpg");
        OrphanCoverCleaner.AddReferencedFileName(references, null);
        OrphanCoverCleaner.AddReferencedFileName(references, "   ");

        Assert.Contains("abc.jpg", references);
        Assert.Contains("def ghi.png", references);
        Assert.Contains("jkl.webp", references);
        Assert.Contains("mno.jpeg", references);
        Assert.DoesNotContain("seed.jpg", references);
        Assert.DoesNotContain("other.jpg", references);
        Assert.Equal(4, references.Count);
    }

    [Fact]
    public void Cleanup_DeletesOnlyOldUnreferencedUploadedImages()
    {
        var directory = CreateTempDirectory();
        try
        {
            var oldReferenced = CreateFile(directory, "keep.jpg", NowUtc.AddDays(-5));
            var oldOrphan = CreateFile(directory, "orphan.PNG", NowUtc.AddDays(-5));
            var recentOrphan = CreateFile(directory, "recent.webp", NowUtc.AddHours(-1));
            var oldNonImage = CreateFile(directory, "notes.txt", NowUtc.AddDays(-30));
            var nestedDirectory = Directory.CreateDirectory(Path.Combine(directory, "nested")).FullName;
            var nestedOrphan = CreateFile(nestedDirectory, "nested-orphan.jpg", NowUtc.AddDays(-30));

            var references = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "keep.jpg" };

            var result = OrphanCoverCleaner.Cleanup(directory, references, NowUtc, TimeSpan.FromHours(24));

            Assert.Equal(new OrphanCoverCleanupResult(1, 0), result);
            Assert.True(File.Exists(oldReferenced));
            Assert.False(File.Exists(oldOrphan));
            Assert.True(File.Exists(recentOrphan));
            Assert.True(File.Exists(oldNonImage));
            Assert.True(File.Exists(nestedOrphan));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Cleanup_ReturnsZeroWhenDirectoryDoesNotExist()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"library-missing-{Guid.NewGuid():N}");

        var result = OrphanCoverCleaner.Cleanup(
            directory,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            NowUtc,
            TimeSpan.FromHours(24));

        Assert.Equal(new OrphanCoverCleanupResult(0, 0), result);
    }

    [Fact]
    public void Cleanup_UsesStrictRetentionBoundary()
    {
        var directory = CreateTempDirectory();
        try
        {
            var atBoundary = CreateFile(directory, "boundary.jpg", NowUtc.AddHours(-24));
            var justPastBoundary = CreateFile(directory, "past.jpg", NowUtc.AddHours(-24).AddSeconds(-1));

            var result = OrphanCoverCleaner.Cleanup(
                directory,
                new HashSet<string>(StringComparer.OrdinalIgnoreCase),
                NowUtc,
                TimeSpan.FromHours(24));

            Assert.Equal(new OrphanCoverCleanupResult(1, 0), result);
            Assert.True(File.Exists(atBoundary));
            Assert.False(File.Exists(justPastBoundary));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Cleanup_RejectsNegativeRetention()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => OrphanCoverCleaner.Cleanup(
            Path.GetTempPath(),
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            NowUtc,
            TimeSpan.FromSeconds(-1)));
    }

    private static string CreateTempDirectory()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"library-uploads-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static string CreateFile(string directory, string fileName, DateTime lastWriteUtc)
    {
        var path = Path.Combine(directory, fileName);
        File.WriteAllBytes(path, [1, 2, 3]);
        File.SetLastWriteTimeUtc(path, lastWriteUtc);
        return path;
    }
}
