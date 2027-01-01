# Sakura Wars PC Modern 3.9.0 Beta 1

**For players** — Download **SakuraModern-3.9.0-beta.1-Launcher-x64.zip**. The source archive is for developers. No previous PC Modern installation is required.

1. Extract the launcher to a short, writable path such as `C:\Games\SakuraModern`. If upgrading, back up your old `Data` folder and copy it beside the new executable before opening it. Keep the previous folder until you confirm your saves load.
2. Run **SakuraModern.exe** on Windows 11 x64. Select your installed Japanese PC DVD game folder, including the movies.
3. Choose **Build & play**. The launcher verifies the pinned GitHub source and temporary Python download, builds the engine locally and checks the game copy. Subsequent launches use **Play**.

Allow 4 GiB plus room for Microsoft C++ x86 Build Tools and a Windows SDK. If the compiler is missing, the launcher offers to start setup through WinGet. This may require administrator approval and several additional gigabytes. The ZIP contains no engine, game assets or toolchains.

Try the scaling and dialogue controls, controller navigation, automatic save backups and screenshot gallery. F10 or Alt+Enter toggles fullscreen. F12 captures a screenshot. The story remains in Japanese.

**Testing** — The project owner reported success with Preview 5 on an existing Windows 11 PC. Beta 1 retains those engine changes. Native Beta 1 and clean Windows 11 testing are pending. The launcher is unsigned. Compare the PowerShell output of `Get-FileHash .\SakuraModern-3.9.0-beta.1-Launcher-x64.zip -Algorithm SHA256` with the attached SHA-256 list. The update checker skips prereleases.

[Installation](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/blob/v3.9.0-beta.1/docs/INSTALLATION.md) · [Troubleshooting](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/blob/v3.9.0-beta.1/docs/TROUBLESHOOTING.md) · [Test record](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/blob/v3.9.0-beta.1/VALIDATION.md)
