using NotepadApp.Models;

namespace NotepadApp.Tests.Models;

public sealed class NoteTests
{
    [Fact]
    public void NewNote_UsesSafeDefaults()
    {
        DateTime beforeCreation = DateTime.Now;

        var note = new Note();

        DateTime afterCreation = DateTime.Now;

        Assert.NotEqual(Guid.Empty, note.Id);
        Assert.Equal(string.Empty, note.Title);
        Assert.Equal(string.Empty, note.Content);
        Assert.InRange(note.CreatedAt, beforeCreation, afterCreation);
        Assert.InRange(note.UpdatedAt, beforeCreation, afterCreation);
    }
}
