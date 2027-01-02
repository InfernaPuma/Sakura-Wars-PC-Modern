# Contributing

Start with the [project overview](README.md). For a bug, provide a minimal reproduction and sanitized error text. For a feature, describe the use case and a testable result. Keep gameplay files and personal profiles out of pull requests.

## Build the launcher

The build script targets a Linux development host. Install Mono with WinForms, System.Drawing, compression, security and runtime serialization assemblies, mcs, monodis, Python 3, Inkscape, ImageMagick with the convert command, and a C++11 compiler. Set NET48_REF to the extracted Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3 reference directory containing mscorlib.dll.

```sh
export NET48_REF="/path/to/build/.NETFramework/v4.8"
python3 build.py
g++ -std=c++11 -Wall -Werror EngineChanges/test.cpp -o /tmp/modern-test
/tmp/modern-test
```

The default build runs synthetic tests, compiles the x64 launcher, checks emitted String.Split signatures and creates a four-file launcher ZIP in dist. No private input is required. For additional tests set SAKURA_TEST_SOURCE and SAKURA_TEST_PYTHON to the exact archive paths from README.txt. Optionally set SAKURA_TEST_ENGINE to a locally compiled fixture to exercise activation and tampering checks. The fixture is never executed or included in the output.

## Source layout

| Files | Responsibility |
| --- | --- |
| Launcher.cs, Studio.cs, Pad.cs | Launch lifecycle, pages, themes and controller navigation |
| Storage.cs, DataFolders.cs, Migration.cs, Portable.cs, Repair.cs | Asset inventory, profiles, saves and recovery |
| Updates.cs, UpdatePanel.cs | Stable release selection, verification and replacement |
| EngineChanges | C++ display and input changes, integration script and standalone tests |
| LocalBuild.cs, BuildTests.cs | First-run engine build and fixture tests |

The launcher retrieves the immutable commit named in LocalBuild.cs. It verifies the archive before extracting the Source subtree. EngineChanges/apply.py applies the indexed edits in edits.json to a disposable copy, checking each input and output hash. ModernDisplay.h and both patch files are embedded as resources. The local activation record is bound to these resources and the Windows account. Changes to the recipe can trigger a rebuild.

Keep the compiler output, tool downloads, game assets and Data out of Git. Do not publish a compiled engine. See [review](REDISTRIBUTION.md).

## Test and submit

Use an empty disposable launcher extraction for UpgradeTest.cs. Compile it against System.Drawing and System.Windows.Forms beside the launcher, pass the full launcher path and use a graphical desktop. It creates synthetic settings, saves, images and screenshots. Never run it inside a player profile. Test gameplay separately on Windows with a copy of Data.

Run `python3 verify_source.py` on a committed, clean source checkout. Check the [validation record](VALIDATION.md) and identify anything you could not test. Update docs and notices for changed behavior or upstream code. Keep the changes focused and retain attribution under [LICENSE](LICENSE).

## Verify checksums

From the repository root run `sha256sum -c SHA256SUMS` on Linux or in Git Bash. The manifest covers every tracked file except itself. To refresh it after reviewing and staging changes, run the following from a clean checkout with LF line endings.

```sh
git ls-files -z -- . ':!SHA256SUMS' | LC_ALL=C sort -z | xargs -0 sha256sum > SHA256SUMS
git add SHA256SUMS
```

For an archive on Windows use `Get-FileHash -Algorithm SHA256 .\archive.zip` with the actual filename. Compare it to the separately supplied archive digest. GitHub-generated source archives can have different bytes.

## Translation tests on Linux

See [community edits](translations/README.md). For the optional local integration test use Mono with I18N.CJK, an installed game folder, your own full v2.1 TSV and a fresh scratch directory. The native harness uses Linux iconv and g++.

```sh
out=$(mktemp -d)
mcs -out:"$out/check.exe" CatalogTests.cs Catalog.cs Storage.cs DataFolders.cs Repair.cs
mono "$out/check.exe" "$GAME" "$TSV" "$out"
python3 translations/test_reader.py "$TSV" "$out/tables-test"
```
