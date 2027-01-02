# Changelog

Development builds are grouped by milestone. Some milestones were private tests.

## 4.0.0-beta.1 — Bilingual dialogue

- Read Japanese directly from MACRO. Import a local TSV to generate English message tables with the original IDs, voice metadata and script order. F7 switches the current line in both bilingual modes.
- Draw English inside the native dialogue window with MS Gothic, proportional spacing, wrapping, manual breaks and selectable outlines. Added 80 translated interface labels and updated the title and options artwork in memory.
- Use the native Japanese timing loop by default or select Fast, Medium, Slow or Instant. Click to finish a line, then click again to advance. Ctrl still fast-forwards.
- Added dialogue history, read-line skipping, optional extended LIPS timers, backup shortcuts and translation progress. Volume and controller dead zone now wrap in both directions.
- Added tests for language switching, timing, click handling, saves, attack range and LIPS. See [coverage and limitations](VALIDATION.md).

## 3.9.0-beta.1 — Portable builds and display

- Moved compilation to the player's PC. Added verified downloads, build progress, activation checks and rollback.
- Added Smart fit, soft borders, fullscreen switching, integer scaling, CRT and scanline effects, smoothing, remappable controls and a screenshot gallery.
- Fixed incomplete theme switching and update connection handling. Simplified the sidebar and display page.

## 3.8 — Launcher redesign

Added dark and light themes, controller navigation, live text samples, game detection, file verification and repair, playtime, save backups and update checks.

## 3.7 — Portable setup

Consolidated the launcher, settings and game copy under one directory. Added profile migration, independent engine selection and save recovery.

## 3.6 — Build workflow

Tested simplified engine setup, build progress and UI fixes. Updated the development workflow to reduce manual dependency setup.

## 3.5 — Launcher and dependency experiments

Added font, outline and scaling controls, screenshots and launcher diagnostics. The original installer was withdrawn.

## 3.4 — Setup experiments

Tested graphical setup, game detection, dependency checks and save backup.

## 3.3.0 — Public source kit

Published the source baseline, launcher tools and engine changes for building locally.
