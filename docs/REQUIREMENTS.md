# Requirements

## Purpose

Build a local Windows Forms notes manager that demonstrates object-oriented programming, file I/O, collections, and serialization. Notes must remain available after the application is closed and reopened.

## Interface Shell Status

PR 01 provides the responsive `MainForm` structure: notes navigation, search input, empty-state presentation, title and content editors, metadata, action buttons, and a status area. The controls begin in a safe empty state. Their CRUD, search, persistence, and export behavior remains planned, so the functional requirements below are not marked complete.

## Mandatory Requirements

| ID | Requirement | Acceptance criterion | Status |
| --- | --- | --- | --- |
| M1 | Add note | A user can create a note with a title and content. | Planned |
| M2 | List notes | The application displays every stored note. | Planned |
| M3 | Edit note | A user can change an existing note. | Planned |
| M4 | Delete note | A user can delete an existing note after confirmation. | Planned |
| M5 | Save | Notes are serialized to a local JSON file. | Planned |
| M6 | Load | Saved notes load automatically at application startup. | Planned |
| M7 | TXT export | A selected note can be exported as a `.txt` file. | Planned |
| M8 | Error handling | Missing, invalid, or unwritable files are handled without an unhandled crash. | Planned |
| M9 | Class and collection | A `Note` class and a collection of notes are used. | In progress |
| M10 | Creation date | Each note records when it was created. | Model ready |
| M11 | Modification date | Each note records when it was last edited. | Model ready |

## Optional Enhancements

Optional work starts only after all mandatory requirements pass verification.

- Search by title or content.
- Automatic saving after a successful data change.
- Categories.
- Tags.
- Rich-text formatting such as bold or italic.

## Constraints

- C# and .NET 10.
- Windows Forms desktop UI.
- `System.Text.Json` and `System.IO` for local persistence.
- No database, backend, API, authentication, or required internet connection.
- xUnit tests and a GitHub Actions build.
