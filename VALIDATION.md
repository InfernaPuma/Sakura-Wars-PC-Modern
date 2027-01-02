# 4.0.0 Beta 1 validation

The Windows launcher was exercised under Mono with a virtual display. The engine was cross-compiled for Windows x86. Gameplay checks use selected staged C++ functions with simulated platform services. No full Windows playthrough was performed.

## Automated results

| Area | Passed | Limit |
| --- | --- | --- |
| Upgrades | Launched 3.9 Beta 1, 4.0 Preview 7 and 4.0 Preview 9 separately. Copied each test profile into a fresh beta folder. Aspect ratio and font selections survived and the save directories were byte-identical. | Synthetic profiles. No real player saves or account migration on Windows. |
| Launcher | Two sessions, seven pages, both themes, simulated controller navigation, profile migration, 7,082-file test copy, backup and restore, corrupt backup rejection, repair rollback and update checks against fixtures. | No physical controller or live update installation. |
| Save and load | Wrote two temporary slots using the staged SaveGame and LoadGame routines, reloaded them in reverse order, checked missing-slot behavior, macro bytes, scene and pre-battle flag. | Synthetic state and file wrappers. No game save UI. |
| Battle | Tested attack range selection on allied, enemy, empty and blocked cells, minimum range, repeated cells and squared distance. | Simulated grid and coordinates. No battle AI, damage, animation or victory sequence. |
| Timed LIPS | Checked 180-frame decisions at 1×, 2×, 3× and 4×, the timeout boundary, selection wrap, confirm and unchanged zero duration. | Simulated input, no rendered clock or live story branching. |
| Dialogue | 40,647 record comparisons, 21,371 with cue data, 16,215 unique entries, 21 separated choice records, 80 menu labels. Tested F7, click-to-finish, voice state, skip and five speeds. | Private draft fixture. Matching records do not establish translation quality. Font and input APIs are simulated. |
| Build | Checked local build activation and rollback with pinned fixtures. Compared the applied engine files to the compiled engine source. | Native Windows MSVC setup remains untested. |

## Reproduce

Follow [contributor setup](CONTRIBUTING.md) on Linux. Set ENGINE to the patched source root and PLAY to a disposable profile with MACRO and MACRO_EN. The first four checks do not need game assets.

```sh
python3 translations/test_gameplay.py "$ENGINE"
python3 translations/test_click.py "$ENGINE"
python3 translations/test_settings.py "$ENGINE"
python3 translations/test_menus.py "$ENGINE"
python3 translations/test_timing.py "$ENGINE" "$PLAY"
python3 translations/test_reader.py "$DRAFT" "$PLAY"
```

The last two tests expect the development translation fixture. It is excluded from public packages.

## Before a stable release

- Install on a clean Windows 11 system and build locally. Verify the launcher without a translation file.
- On copies of real saves, save to a new slot, restart and load. Compare scene, party and progression. Restore a launcher backup and load again.
- Play a battle from deployment through victory. Check movement, attacks, damage, turn changes and the next story scene.
- Play a timed choice twice. Select an answer once and let the timer expire once. Repeat at 2× and verify the branch and voice timing.
- Check F7 during voice playback, click behavior, portrait access and mixed-language wrapping. Verify the original installation is unchanged.
