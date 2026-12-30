SAKURA WARS PC   /   MODERN 3.3
Windows 11 source build and launcher

Requirements
- Python 3.10 or newer with Tk and the Windows Python launcher.
- Visual Studio 2022 Build Tools with Desktop development with C++.
  Include x86/x64 MSVC and a Windows SDK. No Ninja or CMake needed.
- 2 GiB free for the kit after installing tools. Use your complete installed
  game, including MOVIE and SAVE. No precompiled RePort is required.

First launch
1. Extract the whole ZIP to a NEW writable folder outside your installed game.
   Keep paths short, e.g. C:\Games\Modern33. Close the original game.
2. Double-click Start.cmd. Click Set up game. Choose your existing folder,
   usually C:\Program Files (x86)\SEGA\Sakura1. No EXE selection is needed.
3. Wait for Ready. The kit reads the installed ADVcore.exe for its icon only.
   It compiles a separate program locally and verifies the game data against
   the DVD file list before creating Play. No game program is run during setup.
   The kit copies SAVE once. Check saves in Play in case Windows redirected
   old saves to a different location. Do not delete the original installation.
4. Click Play. Use Start.cmd and then Play on subsequent runs. No administrator
   privileges or Locale Emulator should be needed for the separate program.
   Start with Window, auto, Sharp integer, Original, English and 50% dead zone.
   Click Play. Alt+Enter toggles borderless fullscreen. Use the launcher for
   persistent preferences. It reapplies them to Play\SAVE\port.ini each launch.
   To reset the launcher preferences, close it and remove Preferences.json.
   For another data copy, rename Play while closed. Keep that folder for saves.

What to test on your PC
- Launch on English (US) without a locale tool. Check Japanese dialogue and
  choices for missing characters and colored edges. Install the Japanese
  supplemental fonts if MS Gothic is unavailable. English applies to RePort's
  settings, not the game's script. The separate English reader is unchanged.
- Window multiplier selects 1x to 8x or auto. The original 640x480 picture stays
  4:3. Sharp integer favors crisp pixels with margins. On 1080p expect a
  1280x960 integer picture in fullscreen. Fit screen permits fractional scaling,
  which is smoothed. Smooth also filters whole multiples. No new HD artwork.
- Connect or reconnect an XInput controller. D-pad and left stick move, A/X
  confirm, B cancels, Start opens the menu, triggers skip. Other controllers
  can use Windows joystick fallback. Raise the dead zone for drift.
- Compare dialogue styles in the same scene. Original uses the existing dark
  text with gray shadow. High contrast uses black and white. Black without
  shadow draws the shadow in the sprite transparency key. The styles only
  affect typed dialogue and 24px choices. The latter two need visual testing.
- Verify save and reload in Play before retiring any previous setup. To revert,
  start the old installation as before. Its saves do not sync with Play.

Troubleshooting and rebuilding
If setup does not recognize the icon source, place a copy of your original
DVD ADVcore.exe beside Start.cmd, leaving the installed files alone. The kit
checks known file hashes and validates the icon from the two DVD variants.
Rebuild is only for recompiling after setup. It does not copy game data.
Close the game before rebuilding. Select the old executable for its icon.
Build.log in the kit folder records compiler errors. Never share build/env.json.
If setup failed before Play was created, fix the reported issue and run setup
again. The output program lives at Source\build\bin\ADVcore.exe.
For manual builds run these commands from Source in a normal Windows terminal
  py -3 tools\configure.py --orig "C:\path\to\ADVcore.exe"
  py -3 tools/direct.py
After changes, rebuild with the game closed. Keep existing CP932 source encoding.

Code map
  Sakura.py                           launcher, copy checks, settings and build
  Source/port/DialogueStyle.h          edit palette here (Windows COLORREF)
  Source/port/SpriteText.h             foreground, shadow offset, transparency
  Source/port/main.cpp                 -dialogue-style 0, 1 or 2
  Source/game/src/text_00401000.cpp    PutTextChar
  Source/game/src/text_0041B880.cpp    DrawGothicText
  Source/game/src/text_0040C5B0.cpp    WindowDrawSpriteText, clipping and metrics
  Source/port/win.cpp                  CP932 to Unicode and unsmoothed fonts
  Source/port/ddraw.cpp                scaling and window presentation
  Source/port/dinput.cpp               input and controllers
  Source/port/settings.cpp             port.ini fields and ranges

Verification
Run python TestLauncher.py for non-graphical tests. RendererTest.cpp can be
compiled separately with a C++11 compiler. It uses mock GDI calls. Neither test
runs the Windows game. The Windows build, GUI and hardware remain unverified.

Credits and changes
Based on johnnydcat/Sakura-Wars-1-PC-RePort
https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort/tree/b6e756410e38cdbbd0311e92b34e75cfcc0fff8a
Copyright 2026 Sakura Wars (PC) port contributors and ADVcore decompilation
contributors. CC BY 4.0. See Source/LICENSE and Source/game/LICENSE.
Bundled build subset. Upstream supplies encoding, display, input and engine.
Version 3.3 adds Visual Studio diagnostics and direct x86 MSVC and SDK discovery.
Version 3.2 uses a sequential Python build driver. Rebuild compiles all sources.
Version 3.1 extends configure.py with verified icon sources and adds folder setup.
This adaptation adds the launcher, profiles, staging and tests, extracts the
sprite drawing helper, and wires palette selection into the three game files
and port/main.cpp above. Adaptation distributed under CC BY 4.0.
pl_mpeg by Dominic Szablewski is under MIT, included in its header.
Game, artwork and names belong to SEGA. No game data or executables included.
