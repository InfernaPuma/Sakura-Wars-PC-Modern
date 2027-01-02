# Installation and upgrades

[Home](../README.md) · [Troubleshooting](TROUBLESHOOTING.md)

## Portable setup

1. Use the launcher ZIP for Windows 11 x64. Extract everything to a writable local folder such as `C:\Games\SakuraModern`. Allow 4 GiB for compilation and game data plus room for the Microsoft tools, screenshots and backups. Use a short path outside Program Files.
2. Open **SakuraModern.exe**. If necessary use **Browse** to select the parent folder containing MACRO, MOVIE, SAKURA1, SAKURA2, SAKURA3 and SAVE/INDEX.DAT. The installed Japanese PC DVD data must include the movies.
3. Choose **Build & play**. The launcher requests your approval before downloading the pinned source and temporary Python runtime. If it cannot find a compiler, WinGet can open Microsoft Build Tools 2022 setup. Review the installation and any Windows elevation request. Complete setup and restart if requested. If a component is missing, see [build help](TROUBLESHOOTING.md).
4. Watch the build steps and then the 7,082-file verification. The launcher checks the output before saving it under Data/Builds. On subsequent launches choose **Play**.
5. Confirm your saves load. Keep the original installation available for repair.

**Engine → Build locally** builds without starting the game. **Build log** opens Data/Build.log. The folder contains private paths. Redact them before reporting an error. Activation uses Windows account protection. Moving the folder to another account or computer can require another build.

### Offline setup

Prepare Microsoft C++ x86 build tools and a Windows SDK first. Use the exact archive URLs, names and SHA-256 hashes in [README.txt](../README.txt). Put the two unchanged ZIP files beside the launcher. You can also use **Engine → Browse** for the pinned project ZIP. The source baseline is the published 3.3 commit. The launcher embeds the changes needed for 4.0 Beta 1. Do not substitute the latest GitHub branch archive.

## Upgrade

Close the game and both launchers. Back up your existing profile somewhere outside the app folder before starting.

- **3.7 beta 7 or later** — Extract the new package into a fresh folder. Copy the previous **Data** folder beside the new launcher before first launch. Keep your old copy until settings, saves and screenshots look right. Leave the old Engine folder behind. Use Build & play once for the new reader. Choose the locally built engine for bilingual dialogue. Keep any edited English.tsv backed up independently before merging Data folders.
- **3.7 betas 1–6** — If a previous AppData profile is detected, choose **Yes** to copy it. Keep the original game reachable for linked installs. **No** starts a new profile. **Cancel** exits. An existing Data folder takes priority.
- **Earlier Play folders** — Back up Play and its SAVE folder. On a fresh setup, choose the prior Play folder as the game source. If offered, import the adjacent Preferences.json. Check your settings manually afterward. Keep a separate copy of old screenshots.

Each installation has independent progress. Do not merge profiles. The update checker looks for compatible stable releases only. Use **Apply update** only for a release you trust, then reopen the launcher. A prerelease will not appear in that feed.

## Back up, move or remove

| Relative path | Contents |
| --- | --- |
| `Data\Play\SAVE` | Live saves and port settings |
| `Data\Play\shots` | F12 captures |
| `Data\Backups` | Verified snapshots and optional thumbnails |
| `Data\launcher.txt` and `Data\time.txt` | Preferences and time recorded at engine exit |

Use **Save manager → Back up now** for a snapshot. For an independent backup, close the app and copy the whole Data folder outside it. To relocate the portable build, move the whole SakuraModern folder. To uninstall, verify the independent backup first, then remove the portable folder. It contains your local saves.
