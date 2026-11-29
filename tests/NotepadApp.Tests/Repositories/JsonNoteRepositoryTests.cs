using NotepadApp.Models;
using NotepadApp.Repositories;

namespace NotepadApp.Tests.Repositories;

public sealed class JsonNoteRepositoryTests
{
    [Fact]
    public void Load_ReturnsEmptyListWhenFileDoesNotExist()
    {
        using var directory = new TemporaryDirectory();
        var repository = new JsonNoteRepository(Path.Combine(directory.Path, "notes.json"));

        Assert.Empty(repository.Load());
    }

    [Fact]
    public void SaveAndLoad_RoundTripsNotes()
    {
        using var directory = new TemporaryDirectory();
        string path = Path.Combine(directory.Path, "notes.json");
        var repository = new JsonNoteRepository(path);
        var expected = new Note
        {
            Title = "Project",
            Content = "Finish documentation",
            CreatedAt = new DateTime(2026, 11, 29, 10, 0, 0),
            UpdatedAt = new DateTime(2026, 11, 29, 10, 30, 0),
        };

        repository.Save(new[] { expected });
        Note actual = Assert.Single(repository.Load());

        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.Title, actual.Title);
        Assert.Equal(expected.Content, actual.Content);
        Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        Assert.Equal(expected.UpdatedAt, actual.UpdatedAt);
        Assert.Contains("\n  {", File.ReadAllText(path), StringComparison.Ordinal);
    }

    [Fact]
    public void Load_PreservesMalformedJsonAndReportsError()
    {
        using var directory = new TemporaryDirectory();
        string path = Path.Combine(directory.Path, "notes.json");
        File.WriteAllText(path, "{not valid json");
        var repository = new JsonNoteRepository(path);

        NoteStorageException exception = Assert.Throws<NoteStorageException>(() => repository.Load());

        Assert.NotNull(exception.RecoveryPath);
        Assert.True(File.Exists(exception.RecoveryPath));
        Assert.Equal("{not valid json", File.ReadAllText(exception.RecoveryPath));
        Assert.True(File.Exists(path));
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                $"NotepadAppTests-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
