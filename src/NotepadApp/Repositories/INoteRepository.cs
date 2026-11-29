using NotepadApp.Models;

namespace NotepadApp.Repositories;

/// <summary>
/// Defines the storage operations required by the note service.
/// </summary>
public interface INoteRepository
{
    IReadOnlyList<Note> Load();

    void Save(IReadOnlyCollection<Note> notes);
}
