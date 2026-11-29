using NotepadApp.Models;
using NotepadApp.Repositories;
using NotepadApp.Services;
using NotepadApp.Tests.Fakes;
using NotepadApp.Validation;

namespace NotepadApp.Tests.Services;

public sealed class NoteServiceTests
{
    private static readonly DateTime InitialTime = new(2026, 11, 29, 9, 0, 0);

    [Fact]
    public void Create_AddsAndAutomaticallySavesNote()
    {
        var repository = new InMemoryNoteRepository();
        var service = CreateService(repository, InitialTime);

        Note note = service.Create("  University  ", "Finish the project.");

        Assert.Equal("University", note.Title);
        Assert.Equal("Finish the project.", note.Content);
        Assert.Equal(InitialTime, note.CreatedAt);
        Assert.Equal(InitialTime, note.UpdatedAt);
        Assert.Single(service.Notes);
        Assert.Equal(1, repository.SaveCount);
    }

    [Fact]
    public void Update_PreservesCreationDateAndSavesChanges()
    {
        var repository = new InMemoryNoteRepository();
        DateTime updatedTime = InitialTime.AddHours(1);
        DateTime currentTime = InitialTime;
        var service = new NoteService(repository, new NoteValidator(), () => currentTime);
        Note note = service.Create("Title", "First version");

        currentTime = updatedTime;
        Note updated = service.Update(note.Id, "Updated title", "Second version");

        Assert.Equal(InitialTime, updated.CreatedAt);
        Assert.Equal(updatedTime, updated.UpdatedAt);
        Assert.Equal("Updated title", updated.Title);
        Assert.Equal(2, repository.SaveCount);
    }

    [Fact]
    public void Delete_RemovesAndAutomaticallySavesNote()
    {
        var repository = new InMemoryNoteRepository();
        var service = CreateService(repository, InitialTime);
        Note note = service.Create("Title", "Content");

        service.Delete(note.Id);

        Assert.Empty(service.Notes);
        Assert.Equal(2, repository.SaveCount);
    }

    [Fact]
    public void Search_MatchesTitleAndContentIgnoringCase()
    {
        var repository = new InMemoryNoteRepository();
        var service = CreateService(repository, InitialTime);
        service.Create("University Tasks", "Submit the project");
        service.Create("Shopping", "Buy notebooks");

        Assert.Single(service.Search("UNIVERSITY"));
        Assert.Single(service.Search("NOTEBOOKS"));
        Assert.Empty(service.Search("missing"));
    }

    [Fact]
    public void Create_RollsBackWhenStorageFails()
    {
        var repository = new InMemoryNoteRepository { FailOnSave = true };
        var service = CreateService(repository, InitialTime);

        Assert.Throws<NoteStorageException>(() => service.Create("Title", "Content"));
        Assert.Empty(service.Notes);
    }

    private static NoteService CreateService(InMemoryNoteRepository repository, DateTime time) =>
        new(repository, new NoteValidator(), () => time);
}
