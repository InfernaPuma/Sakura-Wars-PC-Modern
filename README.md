# Sakura Wars PC Modern

Play the Japanese PC DVD edition of *Sakura Wars* on Windows 11 with a resizable window, adjustable dialogue text and controller support. PC Modern keeps a separate copy of your game data, so you can experiment with display settings without changing the original installation.

**3.9 Preview 4 · Windows x64 · Source update**

[Installation](docs/INSTALLATION.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Changelog](CHANGELOG.md) · [Contributing](CONTRIBUTING.md)

> **What can I download?** This branch contains the launcher source, engine changes and tests. It does not include a playable engine or game files. GitHub’s **Download ZIP** gives you source code. If you already have the matching private preview, follow the [portable setup guide](docs/INSTALLATION.md#portable-setup). For the earlier public source kit see [v3.3.0](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/tree/v3.3.0). That version uses a different build process.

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
