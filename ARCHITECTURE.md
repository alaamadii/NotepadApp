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

The `MainForm` interface shell is implemented. `NoteService`, `JsonNoteRepository`, `TextExportService`, and `NoteValidator` remain planned components.

## MainForm Regions

`MainForm` uses standard WinForms layout containers so it remains readable at its default and minimum sizes.

- **Notes sidebar:** application heading, New Note button, search input, notes `ListBox`, empty-state message, and note count.
- **Editor workspace:** note title, creation and modification metadata, `RichTextBox` content editor, and Save, Export TXT, and Delete buttons.
- **Status area:** a bottom `StatusStrip` that reports the current application state without claiming that unsaved functionality exists.

The designer file owns control creation and layout. `MainForm.cs` owns presentation-only state initialization. Business operations will be delegated to services in later PRs rather than placed in UI event handlers.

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
2. User actions are validated and applied to the in-memory collection.
3. Successful changes are saved as JSON.
4. The UI refreshes from the service's current collection.
5. Export writes only the selected note and does not change application storage.

## Error Boundary

Repository and export code will translate expected file failures into results that the UI can explain. A missing storage file represents an empty first run. Corrupt data must not silently overwrite the original file.
