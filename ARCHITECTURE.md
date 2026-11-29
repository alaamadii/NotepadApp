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

`NoteService`, `JsonNoteRepository`, `TextExportService`, and `NoteValidator` are planned components and are not implemented in PR 00.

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
