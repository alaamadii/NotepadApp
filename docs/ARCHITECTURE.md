# Architecture

## Overview

The project uses a small layered design inside one WinForms application. This keeps the assignment easy to run and explain while separating user-interface, business, validation, and file responsibilities.

```text
MainForm
   |
   v
NoteService -----> NoteValidator
   |
   v
INoteRepository <----- JsonNoteRepository -----> notes.json
   |
   +-------------> TextExportService ----------> exported .txt file
```

`MainForm`, `NoteService`, `JsonNoteRepository`, `TextExportService`, and `NoteValidator` are implemented.

## MainForm Regions

`MainForm` uses standard WinForms layout containers so it remains readable at its default and minimum sizes.

- **Notes sidebar:** application heading, New Note button, search input, notes `ListBox`, empty-state message, and note count.
- **Editor workspace:** note title, creation and modification metadata, `RichTextBox` content editor, and Save, Export TXT, and Delete buttons.
- **Status area:** a bottom `StatusStrip` that reports the current application state without claiming that unsaved functionality exists.

The designer file owns control creation and layout. `MainForm.cs` owns presentation state and thin event handlers. Business rules stay in `NoteService`, validation stays in `NoteValidator`, and file operations stay in repository/export classes.

## Component Responsibilities

| Component | Responsibility |
| --- | --- |
| `Note` | Holds the note identity, title, content, creation date, and modification date. |
| `MainForm` | Displays notes and translates user actions into service calls. |
| `NoteService` | Owns the in-memory note collection and add, update, delete, and search operations. |
| `NoteValidator` | Validates note input and returns user-friendly errors. |
| `INoteRepository` | Defines the boundary for loading and saving the note collection. |
| `JsonNoteRepository` | Uses `System.Text.Json` and `System.IO` to store notes locally. |
| `TextExportService` | Writes a selected note to a user-selected `.txt` file. |

## Planned Data Flow

1. At startup, `MainForm` asks `NoteService` to load notes through `INoteRepository`.
2. `NoteService` keeps the working `List<Note>` and delegates validation to `NoteValidator`.
3. Successful create, update, and delete operations automatically save the complete collection as JSON.
4. If saving fails, `NoteService` rolls back the in-memory change before reporting the error.
5. The UI refreshes and optionally filters the service collection by title or content.
6. `TextExportService` writes only the selected note and does not change application storage.

## Error Boundary

Repository and export code translate expected file failures into exceptions that the UI can explain. A missing storage file represents an empty first run. A malformed JSON file is copied to a timestamped recovery path before the application continues with an empty collection. Saves use a temporary file so a partial write does not directly replace the last valid JSON file.
