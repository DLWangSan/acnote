using AcNote.Core;
using Xunit;

namespace AcNote.Core.Tests;

public sealed class LibraryImportTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("acnote-import-").FullName;
    private string PathToLibrary => Path.Combine(_root, "test.acnote");
    private static ReferenceItem Paper(string source, string doi = "10.1234/paper") => new()
    {
        SourceKey = source, Doi = doi, Title = "A Study: of Steel", Year = "2020",
        Authors = [new() { Family = "Smith", Given = "J" }], ContainerTitle = "Materials", Type = "article-journal",
    };

    [Fact]
    public void MovedFileReusesIdAndKeepsManualFieldsWhileEnrichingMissingFields()
    {
        var store = new LibraryStore(PathToLibrary);
        var first = new LibraryImportSession(store).Import(Paper("old-path:key"));
        first.Item.Title = "Manually corrected title"; first.Item.Extra["note"] = "keep"; store.Save(first.Item);
        var incoming = Paper("new-path:key", "https://doi.org/10.1234/PAPER"); incoming.Page = "1–9";
        var result = new LibraryImportSession(store).Import(incoming);
        Assert.False(result.Added); Assert.Equal(first.Item.Id, result.Item.Id);
        Assert.Equal("Manually corrected title", result.Item.Title); Assert.Equal("1–9", result.Item.Page);
        Assert.Equal("keep", result.Item.Extra["note"]);
        var reopened = new LibraryStore(PathToLibrary);
        Assert.Equal(result.Item.Id, reopened.FindBySource(incoming.SourceKey)!.Id);
        Assert.Equal(result.Item.Id, reopened.FindBySource("old-path:key")!.Id); Assert.Equal(1, store.Count());
    }

    [Fact]
    public void DuplicateRowsInOneBatchAreReusedWithoutDoi()
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        var first = session.Import(Paper("a", "")); var next = Paper("b", ""); next.Title = "A STUDY of steel";
        Assert.Equal(first.Item.Id, session.Import(next).Item.Id); Assert.Equal(1, store.Count());
    }

    [Theory]
    [InlineData("doi")]
    [InlineData("year")]
    [InlineData("author")]
    [InlineData("type")]
    [InlineData("container")]
    [InlineData("volume")]
    [InlineData("edition")]
    public void SimilarTitleDoesNotMergeDistinctWorks(string difference)
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        var a = Paper("a", difference == "doi" ? "10.1234/a" : ""); session.Import(a);
        var b = Paper("b", difference == "doi" ? "10.1234/b" : "");
        switch (difference)
        {
            case "year": b.Year = "2021"; break;
            case "author": b.Authors[0].Family = "Jones"; break;
            case "type": b.Type = "preprint"; break;
            case "container": b.ContainerTitle = "Nature"; break;
            case "volume": a.Volume = "1"; b.Volume = "2"; break;
            case "edition": a.Extra["edition"] = "1"; b.Extra["edition"] = "2"; break;
        }
        Assert.True(session.Import(b).Added); Assert.Equal(2, store.Count());
    }

    [Fact]
    public void RecycledSourceKeyDoesNotOverwriteADifferentPaper()
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        var first = session.Import(Paper("same-key")); var other = Paper("same-key", "10.1234/other"); other.Title = "Different paper";
        Assert.True(session.Import(other).Added); Assert.Equal(first.Item.Title, store.Find(first.Item.Id)!.Title);
    }

    [Fact]
    public void IncompleteOrAmbiguousMetadataIsNotAutomaticallyMerged()
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        session.Import(Paper("a", "10.1234/a")); session.Import(Paper("b", "10.1234/b"));
        var third = session.Import(Paper("c", "")); Assert.True(third.Added);
        Assert.Equal(third.Item.Id, session.Import(Paper("moved-c", "")).Item.Id);
        var incomplete = Paper("d", ""); incomplete.Authors.Clear(); Assert.True(session.Import(incomplete).Added);
    }

    [Fact]
    public void MovedExportWithSameOriginalKeyCanReuseIncompleteRecord()
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        var a = Paper("import:11111111111111111111:steel_1", ""); a.Year = ""; a.Authors.Clear();
        var first = session.Import(a);
        var b = Paper("import:22222222222222222222:steel_1", ""); b.Year = ""; b.Authors.Clear();
        Assert.Equal(first.Item.Id, session.Import(b).Item.Id);
        var other = Paper("import:33333333333333333333:steel_1", ""); other.Title = "Different title";
        Assert.True(session.Import(other).Added);
    }

    [Fact]
    public void ExistingDuplicateIdsAreNeverDeletedByReimport()
    {
        var store = new LibraryStore(PathToLibrary); var a = Paper("a"); var b = Paper("b"); store.Save(a); store.Save(b);
        Assert.False(new LibraryImportSession(store).Import(Paper("c")).Added);
        Assert.NotNull(store.Find(a.Id)); Assert.NotNull(store.Find(b.Id)); Assert.Equal(2, store.Count());
    }

    [Fact]
    public void PlaceholderDoiDoesNotMergeUnrelatedPapers()
    {
        var store = new LibraryStore(PathToLibrary); var session = new LibraryImportSession(store);
        session.Import(Paper("a", "N/A")); var other = Paper("b", "N/A"); other.Title = "Another paper";
        Assert.True(session.Import(other).Added); Assert.Equal(2, store.Count());
    }

    [Fact]
    public void DeletedRecordDoesNotLeaveSourceAliasPointingToMissingId()
    {
        var store = new LibraryStore(PathToLibrary); var first = new LibraryImportSession(store).Import(Paper("a"));
        store.Delete(first.Item.Id); Assert.Null(store.FindBySource("a"));
        Assert.True(new LibraryImportSession(store).Import(Paper("a")).Added);
    }

    [Fact]
    public void DeletedReferenceCanBeRestoredWithOriginalIdAndMetadata()
    {
        var store = new LibraryStore(PathToLibrary); var first = new LibraryImportSession(store).Import(Paper("a"));
        first.Item.Extra["note"] = "my note"; store.Save(first.Item);
        store.Delete(first.Item.Id); Assert.Null(store.Find(first.Item.Id));
        var reopened = new LibraryStore(PathToLibrary); var trash = Assert.Single(reopened.ListDeleted());
        Assert.Equal(first.Item.Id, trash.Id); Assert.True(reopened.Restore(trash.Id));
        Assert.Equal("my note", reopened.Find(first.Item.Id)!.Extra["note"]);
        Assert.Equal(first.Item.Id, reopened.FindBySource("a")!.Id); Assert.Empty(reopened.ListDeleted());
        Assert.False(reopened.Restore(trash.Id));
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        Directory.Delete(_root, true);
    }
}
