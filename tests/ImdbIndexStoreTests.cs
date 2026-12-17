using Chronicle.Plugin.IMDb.Index;
using FluentAssertions;
using Xunit;

namespace Chronicle.Plugin.IMDb.Tests;

public class ImdbIndexStoreTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("imdb-store-tests-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    [Fact]
    public void ClearingOldIndexes_KeepsTheOneNamed_EvenWhenThePointerCannotBeRead()
    {
        var store = new ImdbIndexStore(_dir);
        var built = Path.Combine(_dir, "imdb-20261217T000000-aaaaaa.db");
        var old   = Path.Combine(_dir, "imdb-20261101T000000-bbbbbb.db");
        File.WriteAllText(built, "new");
        File.WriteAllText(old, "old");
        // The pointer exists but cannot be read just now (held open without sharing, as a virus scan might).
        File.WriteAllText(Path.Combine(_dir, "current-index.txt"), Path.GetFileName(built));
        using (new FileStream(Path.Combine(_dir, "current-index.txt"), FileMode.Open, FileAccess.Read, FileShare.None))
            store.DeleteSuperseded(keep: Path.GetFileName(built));

        File.Exists(built).Should().BeTrue();
        File.Exists(old).Should().BeFalse();
    }
}
