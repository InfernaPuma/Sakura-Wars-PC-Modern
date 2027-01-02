# Troubleshooting

[Home](../README.md) · [Installation and upgrades](INSTALLATION.md)

## Startup and setup

### No launcher or engine in the ZIP

If you see .cs files and build.py, you have developer sources. The launcher ZIP includes SakuraModern.exe and three documents. **Build & play** generates the engine. Never substitute the DVD program.

### Build tools or SDK missing

Use Visual Studio Installer → Modify → Desktop development with C++ and select MSVC v143 x86/x64 tools and a Windows 10 or 11 SDK. A full IDE is optional. If WinGet is missing, use Microsoft’s [C++ Build Tools](https://visualstudio.microsoft.com/visual-cpp-build-tools/). Finish any pending restart and retry **Engine → Build locally**.

### Build or download failed

Read the final lines under Engine → Build log. Check free space, a short writable path and internet access. For checksum failures remove stale archives from the launcher folder, Data and Downloads, then choose Auto download. If repeated checks fail, report the version and failure. Never disable verification. See [offline setup](INSTALLATION.md#offline-setup). If the local engine changes or your Windows profile changes, rebuild from the Engine page. Keep your saves.

### The DVD check appears, or the game asks for administrator rights

Close the program. Start the portable launcher from a writable folder instead of starting the DVD executable. Keep the original installation separate.

### No game detected or the wrong folder appears

Choose Browse and select the directory containing all five asset folders and SAVE. Check the actual directory, especially after uninstalling an older copy. The launcher checks both registry views and common paths. It does not scan every folder.

### Verification fails or the counter stops

The supported Japanese PC DVD layout includes 7,082 recognized data files. Restore missing MOVIE files and check SAVE/INDEX.DAT. Keep translation experiments and modded assets separate. If the count is right but verification fails, content or filenames may differ.

### Access denied or insufficient space

Close other copies. Move the whole portable folder to a short, writable local path. Free at least 2 GiB for setup or repair. Old repair copies, screenshots and backups consume additional space.

## Picture, text and input

- **Large black frame** — Select Smart fit in Aspect ratio. For exact proportions use Original 4:3 + soft edges. F9 changes the current session only. Bars drawn inside the video itself remain.
- **Faces look wide** — Select Original 4:3 and Fit screen. Fill window and forced widescreen ratios change shapes.
- **Uneven scanlines or slow display** — Turn off the CRT mask and smoothing, then try 2× or 4× integer scaling. F12 captures the original image before filters.
- **Missing characters or odd outlines** — Try Game default and Regular, then select a contrasting outline. Check Japanese fonts in Windows if glyphs are missing. Settings language does not translate the story.
- **Controller unresponsive** — Focus the launcher, connect an XInput controller and check Game input. Reset buttons and try a smaller dead zone. Launcher shortcuts are separate from game bindings. Windows dialogs may need a keyboard.

## Recovery and network

### Save missing after upgrade

Stop playing. Check which copy you opened and compare Data folders. Back up both copies separately. Select a timestamp in Save manager and restore only after confirming the correct installation. Thumbnails are recent captures, not proof of a specific save slot.

### Repair or update interrupted

Close both processes and preserve Data and any recovery folders. Repair verifies an independent source before swapping the five asset folders. It keeps prior files in `Data\Repair-*.previous`. The updater retains old program files in `Update-*.previous`. Never mix launcher and engine versions. For locked files use the [fresh-folder upgrade](INSTALLATION.md#upgrade).

### No compatible stable release found

This is expected if only prereleases or source releases are available. A matching launcher ZIP with a GitHub SHA-256 digest is required.

### SSL/TLS or certificate error

Check the Windows clock, pending Windows updates and network proxy. The launcher uses system TLS with a TLS 1.2 retry on a handshake failure. Certificate validation stays enabled. Local play does not require the update check.

### Defender or the browser blocks a download

Stop and leave protections enabled. Do not allowlist or restore a flagged file. Keep the detection name, version, download origin and hash if available. The original 3.5 installer was withdrawn.

## Still stuck?

[Open a bug report](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/issues/new/choose). Include the release version, Windows version, exact error and reproduction steps. Remove usernames, personal paths and private data. Never attach game files or saves.

## Dialogue is still Japanese

Open the reading studio and check the English count. Use Engine → Build locally once for the new reader if you imported an old engine. Close the game and restart after editing Data/English.tsv. A single unmatched line keeps its original text. Check the exact Japanese cell including any double dollar signs. For invalid TSV errors, save the previous file elsewhere and import an intact copy. Use UTF-8, literal tabs and one physical line per entry.

## The floating panel still appears

An older engine is running. Install Beta 1 in a new folder, copy the desired Data files and build the engine again. Keep the old Engine folder separate. Restart after editing English.tsv. Do not replace the original MACRO files.

## F7 does nothing

Build the Beta 1 engine once. In Dialogue → Story language and translations, select Japanese with F7 switching or English and save. Start the game again. Plain Japanese deliberately ignores the language shortcut. Try the first letter with the game focused. Press F7 once. The shortcut affects dialogue, leaving the menu language unchanged. The line needs a translation in English.tsv.

If F7 does not work, check Data/NativeReading.txt. Its first number should be 2 for Japanese with switching. Check that Data/Play/MACRO_EN exists and that the launcher reports Local engine ready. Report whether the shortcut changes the current line, the following line, or neither.
