# Contributing

Use a separate branch. Keep changes focused and describe how you tested them.
Keep the original encoding of C++ and resource files. Some are CP932.
Do not submit proprietary game data, executables, media, save files or build logs.

## Checks

- Run `python TestLauncher.py` with Python 3.10 or later.
- Run `g++ -std=c++11 RendererTest.cpp -o renderer-test.exe` and execute the result.
- For changes to Windows setup, use a fresh kit directory and your own installed game.
  Check that Setup finishes, the original files are unchanged, and Play opens.
- For rendering or input changes, check a dialogue line and choice on English
  Windows, Alt+Enter, mouse positioning, controller reconnect, and save/reload
  in the copied folder. Record what you did and what remains untested.

## Before sharing a release

Use a clean checkout. Run the tests, inspect the tracked file list and export
only tracked sources with git archive. Do not zip a working installation.
Keep the license files and credit upstream changes. Report the tested Windows,
MSVC and SDK versions without personal information.
