# Changelog

Notable changes for each release are recorded here. Release headings use the version without the `v` prefix; for example, tag `v1.2.3` uses the heading `## [1.2.3]`.

## [Unreleased]

### Added

- Add unit tests for settings validation and Steam persona-state mapping.

### Changed

- Organize application code into responsibility-based folders.
- Move the application project and source folders under `src/`.

## [2.0.0] - 2026-11-24

### Added

- Add the MIT License.

### Removed

- Drop .NET 8 support and target .NET 10 only.

## [1.0.0] - 2026-11-23

### Added

- Tray application for Discord bot presence and Steam Web API status monitoring.
- Settings UI with DPAPI-protected credentials and per-user Windows sign-in startup.
- Dynamically generated status icon and self-contained Windows x64 single-file executable.
- GitHub Actions build and tag-triggered release workflow with the executable attached.
