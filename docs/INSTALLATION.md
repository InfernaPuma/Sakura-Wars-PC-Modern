# Installation and upgrades

[Home](../README.md) · [Troubleshooting](TROUBLESHOOTING.md)

## Choose your starting point

| You have | Next step |
| --- | --- |
| Source ZIP or clone of this branch | Follow the [developer guide](../CONTRIBUTING.md). The compiled launcher alone cannot play the game. |
| A working Preview 1–3 and the complete Preview 4 portable package | Follow [Upgrade](#upgrade). Both executables changed. |
| A complete Preview 4 portable package | Follow [Portable setup](#portable-setup). |
| The public v3.3.0 kit | Use its [original instructions](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/tree/v3.3.0). Keep it separate. |

The Preview 4 player ZIP is a private test artifact. There is no public download for it on this branch. An original DVD executable cannot replace the matching engine.

## Portable setup

1. Use a Windows 11 x64 PC and your own installed Japanese PC DVD edition. Allow at least 2 GiB free for the copy, plus space for saves and captures. Standard play uses .NET Framework 4.8 or later. No separate Python, Visual Studio or Locale Emulator setup is needed for the complete preview.
2. Check the download against its matching checksum if one was provided. Extract the whole ZIP to a writable folder on a local fixed drive, such as `C:\Games\SakuraModern`. Avoid Program Files, network paths and linked directories.
3. Confirm that `SakuraModern.exe` and `Engine\ADVcore.exe` are in the same installation tree. Open **SakuraModern.exe**.
4. Check the detected path. If necessary, select **Browse** and choose the folder containing **MACRO**, **MOVIE**, **SAKURA1**, **SAKURA2**, **SAKURA3** and **SAVE**. Check for `SAVE\INDEX.DAT`. Select their parent, not the inner SAKURA1 folder.
5. Choose **Set up & play**. Wait while the launcher verifies and copies 7,082 files. MOVIE is required. On your next launch choose **Play**.
6. Confirm that you can load an existing save or save and reload a new game. Keep your original installation for repairs.

## Upgrade

Close the game and both launchers. Back up your existing profile somewhere outside the app folder before starting.

- **3.7 beta 7 or later** — Extract the new package into a fresh folder. Copy the previous **Data** folder beside the new launcher before first launch. Use the new **Engine** and launcher together. Keep your old copy until settings, saves and screenshots look right.
- **3.7 betas 1–6** — If a previous AppData profile is detected, choose **Yes** to copy it. Keep the original game reachable for linked installs. **No** starts a new profile. **Cancel** exits. An existing Data folder takes priority.
- **Earlier Play folders** — Back up Play and its SAVE folder. On a fresh setup, choose the prior Play folder as the game source. If offered, import the adjacent Preferences.json. Check your settings manually afterward. Keep a separate copy of old screenshots.

Each installation has independent progress. Do not merge profiles. The update checker looks for compatible stable releases only. Use **Apply update** only for a release you trust, then reopen the launcher. A private preview will not appear in that feed.

## Back up, move or remove

| Relative path | Contents |
| --- | --- |
| `Data\Play\SAVE` | Live saves and port settings |
| `Data\Play\shots` | F12 captures |
| `Data\Backups` | Verified snapshots and optional thumbnails |
| `Data\launcher.txt` and `Data\time.txt` | Preferences and time recorded at engine exit |

Use **Save manager → Back up now** for a snapshot. For an independent backup, close the app and copy the whole Data folder outside it. To relocate the portable build, move the whole SakuraModern folder. To uninstall, verify the independent backup first, then remove the portable folder. It contains your local saves.
