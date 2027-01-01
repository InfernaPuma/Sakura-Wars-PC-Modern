# 3.9.0 Beta 1 test record

## Windows 11 field test

The project owner reported that Preview 5 worked on their existing Windows 11 PC. The report did not identify which tools were already installed or whether the launcher reused a previous build. Beta 1 carries forward the same engine edits and build logic. The packaged Beta 1 executable has not been tested on Windows.

## Beta 1 automated checks

- Built the x64 launcher against .NET Framework 4.8 reference assemblies. Ran the seven-page interface twice under Mono with simulated input and synthetic saves. The screenshots in the README show this test environment.
- Exercised migration, backup and restore, repair rollback, update validation and replacement, local build staging, engine activation and rejection of tampered files. The C++ display and input tests passed with bounds and undefined behavior checks.
- The launcher extracted from the final ZIP downloaded both pinned archives and verified their hashes.
- ClamAV 1.4.6 reported zero detections on the launcher ZIP and its four extracted files. The launcher is unsigned. Windows Defender results are still pending.

## Preview 5 development checks

- Verified the source and Python downloads through the compiled launcher’s network code with the environment trust store. The 258 extracted baseline files matched the recorded Git revision. Staged edits reproduced the renderer, input and game sources used for the clean build.
- Built a Windows x86 engine from those sources with Clang and LLD on Linux, using Windows SDK and MSVC headers and libraries. A case-sensitive SDK include needed a matching filename alias on Linux. The linker layout check passed for 487 constants, 1,566 initialized globals and 3,031 zero-initialized globals. The Windows direct build plan enumerated 201 steps.
- Ran local build tests with genuine source and Python archives. Modified input was rejected, the engine activation record was checked, invalid builds preserved the prior selection and a tampered output was rejected. The compiled engine was used only as a test fixture.
- Ran the seven launcher pages under Mono with an empty app profile and synthetic saves. Tested Build & play availability without an engine, theme persistence, controller navigation, screenshots, save retention and settings across two launches.
- ClamAV 1.4.6 reported zero detections on the Preview 5 launcher ZIP and its four files. This does not guarantee safety.
- Independent Windows 11 checks still needed include WinGet installation, embedded Python execution, the native MSVC build, first launch with real data, controller hardware, Windows Defender and live update replacement. This is an unsigned test build.

## Private Preview 4 checks

- Compiled changed port files for Windows x86 with Clang 19 and linked against the existing 3.6.2 objects using LLD. The address canonicalization report matched the baseline. The build emitted legacy DirectDraw and DirectInput exception specification warnings. No unresolved symbols remained.
- Tested 2x diagonal blending, CRT shading, scanlines, aspect fitting and remapping with C++ assertions and bounds and undefined behavior sanitizers.
- Built against .NET Framework 4.8 reference assemblies. Checked String.Split compatibility and compared the five portable ZIP entries to build inputs.
- Ran the packaged launcher on Mono with Xvfb, including both themes, six pages, simulated page navigation, gallery and backup image loading, ten old settings and two synthetic save files. Checked that both themes retain six display controls with no import button or sidebar picture. Checked sidebar and page contrast across all six pages. Verified the new default, all three fill options and persistence of Original 4:3. Tested both new fit calculations on a grid of client sizes up to 4096 by 2160, all four color strips on a synthetic frame and 1756 by 1368 as a representative window. F9 and actual compositing require Windows testing.
- Exercised a synthetic 7,082-file inventory, changed content detection, staged folder replacement and rollback, save snapshot restoration, playtime accounting and old profile handling. The real DVD data was unavailable for an end-to-end repair.
- Tested release JSON serialization, update selection, digest rejection, synthetic replacement, Data retention and invalid archive rejection. In Preview 3 the GitHub latest release request returned HTTP 404. The packaged checker under Mono used the environment CA bundle and returned no compatible release. With an empty trust store the request failed closed. Windows TLS behavior remains untested. No live update was installed.
- ClamAV 1.4.6 reported zero detections across the ZIP and five extracted files. This is not a Windows Defender result or a guarantee of safety.

## Still needs Windows 11

Use a spare copy of Data. Check Defender and leave protections enabled. Verify startup on an English system, Japanese font fallback, new and existing profiles, DPI scaling, gameplay, F10, Alt+Enter, F12, XInput navigation and remapping, audio, cutscenes and save round trips. Test original-data repair and upgrade file locking on disposable copies. Benchmark frame pacing and loading before claiming performance gains. This build caches custom font checks and avoids repeated save directory listings. It does not change disk streaming.
