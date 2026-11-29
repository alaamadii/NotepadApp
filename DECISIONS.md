# Design Decisions

## D001: One Application Project and One Test Project

**Status:** Accepted

The production code stays in one WinForms project with responsibility-based folders. This provides separation without introducing extra projects that would make a small university assignment harder to understand.

## D002: Repository Abstraction

**Status:** Accepted

`INoteRepository` separates note operations from JSON file details. The application can test service behavior without coupling every class to `System.IO`.

## D003: JSON for Persistent Storage

**Status:** Planned

The application will use `System.Text.Json`, satisfying the serialization requirement with readable local data and no external dependency.

## D004: Synchronous File Operations

**Status:** Accepted

The expected note collection is small. Straightforward synchronous operations keep the code appropriate for the course and oral explanation. Slow work must still avoid leaving the interface in an inconsistent state.

## D005: Windows-based CI

**Status:** Accepted

Both the application and test project target `net10.0-windows`, so GitHub Actions uses `windows-latest` to build and test the same target used by the desktop application.

## D006: Local Display Timestamps

**Status:** Accepted

New notes use local `DateTime` values because creation and modification dates are shown to the local desktop user. JSON serialization will preserve the complete timestamp value.
