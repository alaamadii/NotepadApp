using NotepadApp.Models;
using NotepadApp.Repositories;
using NotepadApp.Validation;

namespace NotepadApp.Services;

public sealed class NoteService
{
    private readonly INoteRepository _repository;
    private readonly NoteValidator _validator;
    private readonly Func<DateTime> _clock;
    private List<Note> _notes = [];

    public NoteService(
        INoteRepository repository,
        NoteValidator validator,
        Func<DateTime>? clock = null)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _clock = clock ?? (() => DateTime.Now);
    }

    public IReadOnlyList<Note> Notes => Sort(_notes);

    public void Load()
    {
        _notes = _repository.Load().ToList();
    }

    public Note Create(string title, string content)
    {
        Validate(title, content);
        DateTime now = _clock();

        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Content = content,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _notes.Add(note);
        SaveOrRollback(() => _notes.Remove(note));
        return note;
    }

    public Note Update(Guid id, string title, string content)
    {
        Validate(title, content);
        Note note = Find(id);
        string originalTitle = note.Title;
        string originalContent = note.Content;
        DateTime originalUpdatedAt = note.UpdatedAt;

        note.Title = title.Trim();
        note.Content = content;
        note.UpdatedAt = _clock();

        SaveOrRollback(() =>
        {
            note.Title = originalTitle;
            note.Content = originalContent;
            note.UpdatedAt = originalUpdatedAt;
        });

        return note;
    }

    public void Delete(Guid id)
    {
        Note note = Find(id);
        int index = _notes.IndexOf(note);
        _notes.RemoveAt(index);
        SaveOrRollback(() => _notes.Insert(index, note));
    }

    public IReadOnlyList<Note> Search(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Notes;
        }

        string term = query.Trim();
        return Sort(_notes.Where(note =>
            note.Title.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
            note.Content.Contains(term, StringComparison.CurrentCultureIgnoreCase)));
    }

    private static IReadOnlyList<Note> Sort(IEnumerable<Note> notes) =>
        notes.OrderByDescending(note => note.UpdatedAt)
            .ThenBy(note => note.Title, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    private Note Find(Guid id) =>
        _notes.FirstOrDefault(note => note.Id == id)
        ?? throw new KeyNotFoundException("The selected note no longer exists.");

    private void Validate(string title, string content)
    {
        string? error = _validator.Validate(title, content);
        if (error is not null)
        {
            throw new ArgumentException(error);
        }
    }

    private void SaveOrRollback(Action rollback)
    {
        try
        {
            _repository.Save(_notes);
        }
        catch
        {
            rollback();
            throw;
        }
    }
}
