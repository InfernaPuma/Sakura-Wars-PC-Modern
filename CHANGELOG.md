# Changelog

## 3.9.0 Beta 1 — December 31, 2026

- Download the portable launcher or the source archive separately. Both have SHA-256 checksums.
- The launcher identifies Beta 1 in the title bar, overview and executable metadata.
- Updated the installation guide and [test record](VALIDATION.md) after the project owner’s successful Windows 11 Preview 5 test. Engine changes are identical to Preview 5.

The following development history starts from [v3.3.0](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/tree/v3.3.0). Some previews were private tests.

## 3.9.0 Preview 5 — build on the player’s PC

- Distributed layout contains the launcher and notices only. The first run fetches verified source and a temporary Python runtime, applies the 3.9 changes and compiles locally. No private source kit is required.
- Added Build & play, an Engine page, offline archive selection, a visible build log and per-user activation. Failed builds leave a working engine selected.
- Changed the update feed to four-file launcher packages. Preview 4 and earlier need a manual move to the new launcher.

## Earlier source update

- Replaced the v3.3 setup instructions and Python entry point on this branch with the current C# launcher, C++ changes and source checks. The older kit remains available at its tag.
- Removed the obsolete installer extractor, unused engine search, retired setup graphics and their tests. Kept save migration, legacy preference import and the optional 3.6 developer build path.
- Made the normal build independent of the private engine. Packaging now requires an explicit flag and a matching input. Added issue forms, contributor instructions, screenshots, checksum verification and a redistribution review.

## 3.9.0 Preview 4 — scaling

- Added Smart fit, a proportional mode with soft margins and F9 switching. Smart fit tolerates up to 5% aspect difference. Existing aspect preferences survive upgrades.
- Updated both launcher and engine. Replacing just the launcher from an earlier preview will fail the engine check.

## 3.9.0 Preview 3 — themes and connections

- Extended light mode to both panes, navigation, controls and empty picture areas.
- Targeted .NET Framework 4.8 explicitly. Added system TLS negotiation, a TLS 1.2 fallback for handshake failures and clearer connection errors.

## 3.9.0 Preview 2 — layout

- Removed the lower-left theater image and manual 3.6 settings button. Spaced out the Display options and moved the controller hint to the foot of the sidebar.

## 3.9.0 Preview 1 — engine and portable release

- Added adaptive 2× edge smoothing, software CRT mask and scanlines, stretch ratios and fill mode. F10 joins Alt+Enter for fullscreen switching.
- Added fourteen remappable inputs, font availability caching and fewer repeated save-directory scans. No measured loading-time claim.
- Dropped the installer. Combined the following 3.8 work with this engine preview.

## 3.8 — launcher milestone, no separate release

- Replaced the tab layout with six pages, two themes, a live dialogue sample and controller navigation.
- Added a screenshot gallery, timestamped backup images, playtime and expanded game detection.
- Added verified repair, rollback and an opt-in update check for compatible stable portable packages.

## 3.7.0 — beta series

| Build | Changes |
| --- | --- |
| Beta 7 | Moved profiles into the portable Data folder. Added a staged copy from AppData and removed the linked-data setup choice. |
| Beta 6 | Bundled the pinned engine for private testing. Introduced a portable ZIP alongside setup and an optional linked data mode. |
| Beta 5 | Added an optional verified local build, tool discovery, progress and engine fallback. |
| Beta 4 | Added offline engine import, persistent profiles and guided first launch. |
| Beta 3 | Improved discovery of a compatible 3.6 engine and rejected stale selections of the DVD program. |
| Beta 2 | Fixed the incompatible String.Split call on .NET Framework and added a signature check. |
| Initial beta | Moved to a C# launcher with separate game data, save verification, recovery and user-supplied engine selection. |

## 3.6 — simplified setup tests

- **3.6.2** integrated the progress-label fix, tested startup and added migration from 3.6.1. Updated setup and troubleshooting instructions.
- **3.6.1** introduced an illustrated installer, file counts and byte-weighted progress. A standalone hotfix corrected a duplicate Tk label color argument.
- **3.6.0** used a prebuilt x86 engine and verified data copy, removing the need for players to compile locally.

## 3.5 — launcher and dependency tests

- **3.5.5** bundled a private Python/Tk runtime.
- **3.5.4.1** isolated Python discovery failures and exposed detailed checks. **3.5.4** added a desktop launcher, setup shortcuts and dependency prompts.
- **3.5.3** introduced per-user file installation and package inspection.
- **3.5.2** added recovery and settings-write checks. **3.5.1** reviewed the launcher and save protections on the 3.3 baseline without shipping setup.
- **3.5.0 — installer withdrawn.** Added font, dialogue, scaling and screenshot controls. Chrome and Defender blocked the original setup download. See [security notes](SECURITY.md).

## 3.4 — setup milestone

Added dependency checks, setup assistance and verified save snapshots to the local-build workflow.

## 3.3.0 — public source kit

The Python/Tk launcher built the engine locally with MSVC and the Windows SDK. It detected the toolchain, copied game data into Play and offered window, text and controller settings. Players supplied their own installation.
