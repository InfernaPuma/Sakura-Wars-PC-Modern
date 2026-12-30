# Sakura Wars PC Modern

An unofficial Windows launcher and source build for the Japanese **Sakura Wars 1 PC DVD** release. Play in a resizable window or borderless fullscreen, read Japanese text on an English Windows desktop, and use a controller.

**v3.3 · Windows 11 · x86 game · Local build required**

The launcher builds [RePort](https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort) on your PC using your own installation. It keeps the original folder intact and puts the playable copy in `Play`. No game files, compiled game executable or translations are distributed here.

## Get started

1. Install Python 3.10 or newer with Tk and the Python launcher. In Visual Studio 2022 Build Tools select **Desktop development with C++**, including MSVC v143 x86/x64 and a Windows 10 or 11 SDK. No Ninja or CMake is required.
2. Download the project using **Code → Download ZIP**. Extract it to a new writable folder such as `C:\Games\SakuraModern`. Allow at least 2 GiB free after installing the tools.
3. Close the game. Double-click **Start.cmd**, choose **Set up game**, then select the installed folder containing `ADVcore.exe`, `MACRO`, `MOVIE`, `SAKURA1`, `SAKURA2`, `SAKURA3` and `SAVE`.
4. When setup finishes, click **Play**. Use **Start.cmd → Play** next time. Rebuild is for source changes.

The installer checks the executable for a known icon source, compiles locally, verifies the DVD data, and copies saves once. Check your saves in the new copy. Progress does **not** sync between installations. Before updating or removing the kit, back up `Play\SAVE` separately.

## Playing

| Control | Action |
| --- | --- |
| Alt + Enter | Toggle borderless fullscreen |
| D-pad or left stick | Move |
| A or X / B | Confirm / cancel |
| Start / triggers | Menu / skip |

Start with **Auto**, **Sharp integer**, and **Original**. Use **Fit screen** for a larger 4:3 picture. The game renders at 640 × 480. Scaling enlarges the picture. It does not replace the original artwork.

Japanese text uses CP932 conversion. The English setting changes the RePort settings menu only. The dialogue and 24-pixel choices have three palette options. [See the editable palette](Source/port/DialogueStyle.h) and [drawing code](Source/port/SpriteText.h).

## If setup fails

- A Visual Studio batch error can be recoverable. Check the **last lines** of `Build.log`. The verified Windows 11 build used automatic discovery with MSVC 14.44.35207 and SDK 10.0.26100.0, then completed all 201 steps.
- If the build stops, check the x86 C++ components and Windows SDK. See the [setup guide](README.txt) for icon, movie and save issues.
- When filing an issue, share only the relevant error lines after removing usernames and local paths. Never upload game files, saves, or `env.json`.

## Development

Run `python TestLauncher.py` and compile `RendererTest.cpp` with a C++11 compiler. These tests exercise launcher logic and mocked drawing calls. They cannot verify the installed game. See [Contributing](CONTRIBUTING.md) for the manual checks.

## Credits

Based on [Sakura Wars 1 PC RePort at b6e7564](https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort/tree/b6e756410e38cdbbd0311e92b34e75cfcc0fff8a) and the [ADVcore decompilation revision](Source/game/DECOMP_REVISION). RePort supplies the engine, locale conversion, graphics and controller support. This adaptation adds the launcher, separate data copy, dialogue styles, compiler discovery and Python build driver.

See [licensing and attribution](LICENSE). This is a fan project unaffiliated with SEGA.
