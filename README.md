# Sakura Wars PC Modern

Play the Japanese PC DVD edition of *Sakura Wars* on Windows 11 with a resizable window, adjustable dialogue text and controller support. PC Modern keeps a separate copy of your game data, so you can experiment with display settings without changing the original installation.

**3.9.0 Beta 1 · Windows x64 · Local build**

[Installation](docs/INSTALLATION.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Changelog](CHANGELOG.md) · [Contributing](CONTRIBUTING.md)

## First launch

1. Extract [**SakuraModern-3.9.0-beta.1-Launcher-x64.zip**](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/releases/download/v3.9.0-beta.1/SakuraModern-3.9.0-beta.1-Launcher-x64.zip) into a writable folder. GitHub’s **Code → Download ZIP** contains developer sources. If you have a source checkout, see [building the launcher](CONTRIBUTING.md).
2. Open **SakuraModern.exe**. Select your installed Japanese PC DVD folder if it was not detected.
3. Choose **Build & play**. The launcher downloads verified source and an isolated Python runtime, applies the current changes, then compiles and checks the engine. A working configuration offers **Play** on subsequent launches.

The first build requires Microsoft C++ Build Tools with x86 support and a Windows SDK. If no compiler is detected, you can approve a WinGet installation. These tools remain installed on the PC. The launcher package contains no compiled game engine, original assets or Python runtime.

![Local engine setup with optional source selection and build log](docs/images/engine.png)

**Upgrading?** Back up your `Data` folder and follow the [upgrade guide](docs/INSTALLATION.md). The update checker skips prereleases.

**Windows testing** — The project owner reported success with Preview 5 on an existing Windows 11 PC. Beta 1 keeps the same engine changes. Testing on a clean Windows installation is still pending. See the [test record](VALIDATION.md).

## Make the picture fit

![Display page in light mode with scaling and aspect ratio controls](docs/images/display.png)

If the picture has black borders on all four sides, start with **Display → Aspect ratio → Smart fit**. It fills windows close to 4:3 with a small stretch. On wider displays it keeps the original proportions and fills the sides with colors sampled from the scene.

| What you want | What to select |
| --- | --- |
| The entire picture with no stretching | Original 4:3 + soft edges |
| The largest undistorted picture with plain margins | Original 4:3 and Fit screen |
| Crisp pixels at whole-number sizes | Original 4:3 and Sharp integer |
| An image that reaches every edge, even on widescreen | Fill window |

The game draws at 640 × 480. Scaling enlarges that image. Adaptive 2× smoothing, scanlines and a CRT mask are optional. **F9** compares fit modes for the current session. **F10** or **Alt+Enter** switches between windowed and borderless fullscreen.

## Read Japanese dialogue on an English desktop

![Dialogue page showing Meiryo, bold text and a black outline in the live preview](docs/images/dialogue.png)

The port reads Shift-JIS text directly. Try a different font, weight, palette or outline and check the sample before starting the game. The preview is approximate. English applies to the port’s settings menus. The story remains in Japanese.

## Play with a controller

![Controller page with fourteen input assignments and a stick dead zone setting](docs/images/controller.png)

Use **LB/RB** to switch launcher pages, **A** to select, **B** to return home and **Start** to play. Map ten game buttons and four directions independently. The D-pad and stick share direction assignments. Use a mouse or keyboard for Windows file dialogs.

## Keep your progress together

- **Overview** detects common installations, tracks playtime and verifies the game copy. Repair checks an independent source before replacing the five asset folders.
- **Save manager** makes a backup before play and before replacing existing saves. A thumbnail shows the latest available capture at backup time. It may show a different scene.
- **Gallery** browses F12 screenshots. Double-click an image to enlarge it.
- **Portable storage** keeps progress under `Data` beside the launcher. Back up that folder before upgrading or removing the app.

## Development and credits

[Build and test the launcher](CONTRIBUTING.md) · [Validation record](VALIDATION.md) · [Report a problem or propose a feature](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/issues/new/choose)

Based on [Sakura Wars 1 PC RePort](https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort) and the [ADVcore decompilation](https://gitlab.com/johnny-d-cat-group/sakura-wars-1-pc-decomp). See [credits and changes](CREDITS.md), [license](LICENSE) and the [compiled engine review](REDISTRIBUTION.md).

Unofficial fan project. SEGA and RED Entertainment do not sponsor or endorse PC Modern. Rights to the original game and its assets remain with their respective owners.
