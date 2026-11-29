# Testing Strategy

## Goals

Tests protect the note model, validation rules, note operations, automatic-save rollback, serialization, recovery from invalid files, TXT export, and the safe initial UI state.

## Automated Tests

The xUnit project is `tests/NotepadApp.Tests`. The suite contains 16 tests covering model defaults, validation, service CRUD/search/autosave behavior, JSON round trips and corrupt-file recovery, TXT export, and `MainForm` state/layout.

Run all tests:

```powershell
dotnet test NotepadApp.sln --configuration Release
```

## Covered Test Areas

- `NoteValidator`: required title/content and valid input.
- `NoteService`: create, update, delete, search, automatic save, and rollback on save failure.
- `JsonNoteRepository`: round-trip serialization, missing file, and malformed JSON recovery.
- `TextExportService`: UTF-8 metadata and content output.
- `MainForm`: safe empty state, action availability, New Note transition, and minimum-size layout.

An end-to-end Windows UI Automation check also created three notes through the real controls, searched by title/content, restarted the application, and confirmed all three notes reloaded. Its real screenshots are stored in `docs/screenshots`.

## Manual Checks

- The application starts and closes normally.
- Controls resize and remain readable.
- Selecting a note shows the correct details.
- Confirmation and error messages are understandable.
- Notes remain after closing and reopening the application.
- A TXT export opens in a standard text editor.

Record real screenshot evidence only after the corresponding interface exists.
