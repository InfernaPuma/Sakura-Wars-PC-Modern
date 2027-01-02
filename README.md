# Sakura Wars PC Modern

**4.0.0 Beta 1 · Windows 11 x64 · Portable launcher**

Play the Japanese PC DVD edition with modern controllers, adjustable scaling and English dialogue in the game's own text box. Switch languages mid-conversation with **F7**.

[Releases](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/releases) · [Installation and upgrades](docs/INSTALLATION.md) · [Troubleshooting](docs/TROUBLESHOOTING.md) · [Changelog](CHANGELOG.md) · [Test results](VALIDATION.md)

| English dialogue | Original Japanese |
| --- | --- |
| ![Opening letter in English in the native dialogue window](docs/images/english.webp) | ![Same letter in Japanese](docs/images/japanese.webp) |

*Earlier Windows gameplay captures of the same scene. English uses a private translation draft. The launcher screenshots below show Beta 1 with test settings.*

## Start playing

You need the installed Japanese PC DVD game, including MOVIE. The public launcher **does not include the game, a compiled engine or an English script**. Japanese works without a translation file.

1. Download **SakuraModern-4.0.0-beta.1-Launcher-x64.zip** from Releases and extract it to a writable folder. Allow 4 GiB for local compilation and game data, plus space for build tools.
2. Open **SakuraModern.exe**, check the detected game directory and select **Build & play**. The first build needs Microsoft C++ x86 tools and a Windows SDK. The launcher can request installation through WinGet. It retrieves pinned source and a temporary Python runtime.
3. Use **Play** on subsequent launches. To upgrade, close the game, back up your entire `Data` folder and [follow the migration steps](docs/INSTALLATION.md#upgrade).

![Engine page with build controls and an optional offline source archive](docs/images/engine.png)

## Import a translation

1. Open **Dialogue → Story language and translations → Import TSV**. Choose a UTF-8 file with four tab-separated columns in this order — `ID`, `Japanese`, `English`, `Source`. For a blank working file, select **Template** after selecting your game folder.
2. Confirm the import. The launcher backs up an existing English.tsv. A two-column `Key` and `English` contribution requires an existing translation file. [Translation guide](translations/README.md)
3. Select a dialogue mode and choose **Save settings**. Relaunch the game after editing `Data/English.tsv`. There is no need to compile the engine again for text edits.

| Dialogue mode | Starts in | F7 | Translation file |
| --- | --- | --- | --- |
| Japanese | Japanese | Off | None |
| English | English | On | English.tsv |
| Japanese with F7 switching | Japanese | On | English.tsv |

![Story language, text speed and LIPS timer selectors](docs/images/reading.png)

The launcher builds translated tables in `Data/Play/MACRO_EN`. Keep the Japanese `MACRO` folder intact. Blank entries and choices with mismatched option counts fall back to Japanese. The language of menus is set separately under **Dialogue → Menu language**. [How the tables work](docs/TABLES.md)

## Dialogue controls

| Input | Action |
| --- | --- |
| Left click, Enter or controller confirm | Reveal the rest of the line while the voice continues. Confirm again to advance. |
| F7 | Switch the current dialogue in either bilingual mode. Original speed keeps your place. |
| Ctrl | Fast-forward |
| Hold F8 | Skip previously read ordinary dialogue |
| Page Up / Page Down | Browse recent dialogue while waiting for input |
| End | Return to the current line |
| F5 / F6 in the launcher | Back up or restore on-disk saves with the game closed |
| F12 in game | Take a screenshot |

**Text speed** defaults to Original. English follows the Japanese character timing and voice cues. Fast, Medium and Slow use 12, 25 and 50 ms per character. Instant shows the entire line immediately.

**LIPS time** extends timed decisions to 2×, 3× or 4× their usual duration. Select Original for standard timing. Untimed decisions remain untimed. Set this before starting the game.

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

The port reads Shift-JIS text directly. Try a different font, weight, palette or outline and check the sample before starting the game. The preview is approximate. Choose **english** as the menu language for the title, Options, save and load screens. Choose **Game default** and **Regular** for MS Gothic. The title plaque and Options tab change in memory. Decorative text and some control legends remain Japanese. Story language controls dialogue separately.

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
