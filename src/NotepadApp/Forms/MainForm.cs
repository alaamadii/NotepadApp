using System.Globalization;
using NotepadApp.Models;
using NotepadApp.Repositories;
using NotepadApp.Services;
using NotepadApp.Validation;

namespace NotepadApp.Forms;

public partial class MainForm : Form
{
    private readonly NoteService _noteService;
    private readonly TextExportService _exportService;
    private Note? _selectedNote;
    private bool _isCreating;
    private bool _isRefreshingList;
    private bool _hasLoaded;

    public MainForm()
        : this(CreateDefaultNoteService(), new TextExportService())
    {
    }

    public MainForm(NoteService noteService, TextExportService exportService)
    {
        _noteService = noteService ?? throw new ArgumentNullException(nameof(noteService));
        _exportService = exportService ?? throw new ArgumentNullException(nameof(exportService));

        InitializeComponent();
        ApplyInitialUiState();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.N))
        {
            StartNewNote();
            return true;
        }

        if (keyData == (Keys.Control | Keys.S) && btnSave.Enabled)
        {
            SaveCurrentNote();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private static NoteService CreateDefaultNoteService()
    {
        string dataDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219",
            "NotepadApp");

        return new NoteService(
            new JsonNoteRepository(Path.Combine(dataDirectory, "notes.json")),
            new NoteValidator());
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        if (_hasLoaded)
        {
            return;
        }

        _hasLoaded = true;
        LoadNotes();
    }

    private void BtnNewNote_Click(object? sender, EventArgs e) => StartNewNote();

    private void BtnSave_Click(object? sender, EventArgs e) => SaveCurrentNote();

    private void BtnDelete_Click(object? sender, EventArgs e) => DeleteCurrentNote();

    private void BtnExport_Click(object? sender, EventArgs e) => ExportCurrentNote();

    private void TxtSearch_TextChanged(object? sender, EventArgs e)
    {
        Guid? selectedId = _selectedNote?.Id;
        RefreshNoteList(selectedId);

        if (selectedId.HasValue && lstNotes.SelectedItem is null)
        {
            ClearEditor();
        }
    }

    private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isRefreshingList || lstNotes.SelectedItem is not Note note)
        {
            return;
        }

        ShowNote(note);
    }

    private void LoadNotes()
    {
        try
        {
            _noteService.Load();
            RefreshNoteList();
            statusLabel.Text = _noteService.Notes.Count == 0
                ? "Ready — create your first note"
                : $"Loaded {_noteService.Notes.Count} notes from local storage";
        }
        catch (NoteStorageException exception)
        {
            RefreshNoteList();
            string recoveryMessage = exception.RecoveryPath is null
                ? string.Empty
                : $"\n\nA copy of the invalid file was preserved at:\n{exception.RecoveryPath}";

            MessageBox.Show(
                this,
                exception.Message + recoveryMessage,
                "Could not load notes",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            statusLabel.Text = "Started with an empty note list after a storage error";
        }
    }

    private void StartNewNote()
    {
        _selectedNote = null;
        _isCreating = true;
        _isRefreshingList = true;
        lstNotes.ClearSelected();
        _isRefreshingList = false;

        txtTitle.Clear();
        rtbContent.Clear();
        lblCreatedAt.Text = "Created: not saved yet";
        lblUpdatedAt.Text = "Edited: not saved yet";
        SetEditorState(enabled: true, existingNote: false);
        statusLabel.Text = "Creating a new note";
        txtTitle.Focus();
    }

    private void SaveCurrentNote()
    {
        try
        {
            Note savedNote = _isCreating || _selectedNote is null
                ? _noteService.Create(txtTitle.Text, rtbContent.Text)
                : _noteService.Update(_selectedNote.Id, txtTitle.Text, rtbContent.Text);

            _selectedNote = savedNote;
            _isCreating = false;
            RefreshNoteList(savedNote.Id);
            ShowNote(savedNote);
            statusLabel.Text = "All notes saved locally";
        }
        catch (ArgumentException exception)
        {
            ShowWarning(exception.Message, "Check note details");
            txtTitle.Focus();
        }
        catch (Exception exception) when (exception is NoteStorageException or KeyNotFoundException)
        {
            ShowError(exception.Message, "Could not save note");
        }
    }

    private void DeleteCurrentNote()
    {
        if (_selectedNote is null)
        {
            return;
        }

        DialogResult result = MessageBox.Show(
            this,
            $"Delete \"{_selectedNote.Title}\"? This action cannot be undone.",
            "Delete note",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _noteService.Delete(_selectedNote.Id);
            RefreshNoteList();
            ClearEditor();
            statusLabel.Text = "Note deleted and changes saved locally";
        }
        catch (Exception exception) when (exception is NoteStorageException or KeyNotFoundException)
        {
            ShowError(exception.Message, "Could not delete note");
        }
    }

    private void ExportCurrentNote()
    {
        if (_selectedNote is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            AddExtension = true,
            DefaultExt = "txt",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            FileName = CreateSafeFileName(_selectedNote.Title) + ".txt",
            OverwritePrompt = true,
            Title = "Export note as TXT",
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _exportService.Export(_selectedNote, dialog.FileName);
            statusLabel.Text = $"Exported {_selectedNote.Title} to TXT";
        }
        catch (NoteExportException exception)
        {
            ShowError(exception.Message, "Could not export note");
        }
    }

    private void ShowNote(Note note)
    {
        _selectedNote = note;
        _isCreating = false;
        txtTitle.Text = note.Title;
        rtbContent.Text = note.Content;
        lblCreatedAt.Text = $"Created: {FormatDate(note.CreatedAt)}";
        lblUpdatedAt.Text = $"Edited: {FormatDate(note.UpdatedAt)}";
        SetEditorState(enabled: true, existingNote: true);
        statusLabel.Text = $"Editing {note.Title}";
    }

    private void RefreshNoteList(Guid? selectedId = null)
    {
        IReadOnlyList<Note> visibleNotes = _noteService.Search(txtSearch.Text);
        _isRefreshingList = true;

        lstNotes.DataSource = null;
        lstNotes.DisplayMember = nameof(Note.Title);
        lstNotes.DataSource = visibleNotes.ToList();

        if (selectedId.HasValue)
        {
            lstNotes.SelectedItem = visibleNotes.FirstOrDefault(note => note.Id == selectedId.Value);
        }
        else
        {
            lstNotes.ClearSelected();
        }

        _isRefreshingList = false;
        bool hasVisibleNotes = visibleNotes.Count > 0;
        lblEmptyState.Visible = !hasVisibleNotes;
        if (!hasVisibleNotes)
        {
            lblEmptyState.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
                ? "No notes yet.\r\nCreate your first note."
                : "No notes match your search.";
            lblEmptyState.BringToFront();
        }

        int totalCount = _noteService.Notes.Count;
        lblNoteCount.Text = string.IsNullOrWhiteSpace(txtSearch.Text)
            ? FormatNoteCount(totalCount)
            : $"{visibleNotes.Count} of {totalCount} notes";
    }

    private void ClearEditor()
    {
        _selectedNote = null;
        _isCreating = false;
        txtTitle.Clear();
        rtbContent.Clear();
        lblCreatedAt.Text = "Created: —";
        lblUpdatedAt.Text = "Edited: —";
        SetEditorState(enabled: false, existingNote: false);
    }

    private void ApplyInitialUiState()
    {
        lstNotes.DataSource = null;
        lblEmptyState.Visible = true;
        lblEmptyState.BringToFront();
        lblNoteCount.Text = "0 notes";
        ClearEditor();
        btnNewNote.Enabled = true;
        txtSearch.Enabled = true;
        statusLabel.Text = "Ready";
    }

    private void SetEditorState(bool enabled, bool existingNote)
    {
        txtTitle.Enabled = enabled;
        rtbContent.Enabled = enabled;
        btnSave.Enabled = enabled;
        btnExport.Enabled = enabled && existingNote;
        btnDelete.Enabled = enabled && existingNote;
        ApplyActionButtonStyle();
    }

    private void ApplyActionButtonStyle()
    {
        StyleButton(
            btnSave,
            Color.FromArgb(79, 70, 229),
            Color.White,
            Color.FromArgb(79, 70, 229));
        StyleButton(
            btnExport,
            Color.White,
            Color.FromArgb(55, 65, 81),
            Color.FromArgb(209, 213, 219));
        StyleButton(
            btnDelete,
            Color.White,
            Color.FromArgb(185, 28, 28),
            Color.FromArgb(254, 202, 202));
    }

    private static void StyleButton(Button button, Color enabledBackColor, Color enabledForeColor, Color enabledBorderColor)
    {
        bool enabled = button.Enabled;
        button.BackColor = enabled ? enabledBackColor : Color.FromArgb(243, 244, 246);
        button.ForeColor = enabled ? enabledForeColor : Color.FromArgb(107, 114, 128);
        button.FlatAppearance.BorderColor = enabled ? enabledBorderColor : Color.FromArgb(209, 213, 219);
        button.FlatAppearance.BorderSize = enabled && button.Name == "btnSave" ? 0 : 1;
    }

    private void ShowWarning(string message, string title)
    {
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        statusLabel.Text = message;
    }

    private void ShowError(string message, string title)
    {
        MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        statusLabel.Text = message;
    }

    private static string FormatNoteCount(int count) => count == 1 ? "1 note" : $"{count} notes";

    private static string FormatDate(DateTime value) =>
        value.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    private static string CreateSafeFileName(string title)
    {
        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        string safeName = string.Concat(title.Select(character =>
            invalidCharacters.Contains(character) ? '_' : character)).Trim();
        return string.IsNullOrWhiteSpace(safeName) ? "note" : safeName;
    }
}
