# Repository Working Guide

## Scope

This repository contains the YMH219 Notepad Application, a .NET 10 Windows Forms university assignment. Keep the implementation local and understandable: do not add a database, web service, authentication, telemetry, or network-dependent runtime behavior.

## Priorities

1. Complete and verify mandatory assignment requirements before optional enhancements.
2. Keep the object-oriented design small enough to explain during an oral evaluation.
3. Preserve user notes and handle file errors without crashing.
4. Keep documentation honest about implemented and planned behavior.

## Structure

- `src/NotepadApp/Forms`: Windows Forms presentation code.
- `src/NotepadApp/Models`: domain data such as `Note`.
- `src/NotepadApp/Services`: application operations and TXT export.
- `src/NotepadApp/Repositories`: persistence contracts and JSON implementation.
- `src/NotepadApp/Validation`: input validation.
- `tests/NotepadApp.Tests`: xUnit tests mirroring production areas.

## Development Rules

- Target .NET 10 and keep nullable reference types enabled.
- Use `System.Text.Json` and `System.IO` for persistence and export.
- Keep UI event handlers thin; business rules belong in services.
- Do not commit `bin`, `obj`, `.vs`, test output, or generated note data.
- Add or update tests and documentation with behavior changes.
- Run Release build and tests before each commit.
