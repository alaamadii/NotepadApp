using NotepadApp.Models;
using NotepadApp.Repositories;

namespace NotepadApp.Tests.Fakes;

internal sealed class InMemoryNoteRepository : INoteRepository
{
    public List<Note> StoredNotes { get; set; } = [];

    public int SaveCount { get; private set; }

    public bool FailOnSave { get; set; }

    public IReadOnlyList<Note> Load() => StoredNotes.ToList();

    public void Save(IReadOnlyCollection<Note> notes)
    {
        if (FailOnSave)
        {
            throw new NoteStorageException("Save failed for testing.", new IOException());
        }

        SaveCount++;
        StoredNotes = notes.ToList();
    }
}
