# 3.9.0 Beta 1 distribution scope

The new launcher package contains SakuraModern.exe, README.txt, LICENSE and CREDITS.md. It embeds the community edits, patch script and display header. It excludes the compiled engine, baseline source archive, game data, Python and Microsoft build tools. The launcher retrieves the pinned public source and separate dependencies on request. Players supply game data. Keep the locally generated engine private. Local compilation does not settle rights to publish that output. The review below applies to the earlier compiled package.

## Redistribution review · 3.9.0 Preview 4

**Release decision — keep the compiled engine and player ZIP out of the public release.** The evidence supports a narrower source update. This is a project risk assessment, not a legal finding that distribution is necessarily prohibited.

## What was inspected

The private ZIP includes the launcher, the x86 engine and three documents. Its engine is 2,038,272 bytes. The following hashes identify the reviewed files. They do not authorize distribution.

| Private artifact | SHA-256 |
| --- | --- |
| Engine/ADVcore.exe | `4cdfbc773408035059a9a544aa1cfde05e82d16729b6999bc4783b95a50c1613` |
| SakuraModern-3.9.0-preview.4-Portable-x64.zip | `c4006a1e37a7abe6a7ec8d7f6443deeac525d6c410e33c5140a4c28598a98883` |

| Component | Evidence and disposition |
| --- | --- |
| Community launcher, docs, tests, graphics and engine edits | Include in source with [LICENSE](LICENSE) and [CREDITS.md](CREDITS.md). Screenshots show launcher controls and sample text only. |
| RePort and decompilation | Both local license files grant CC BY 4.0 for the respective contributors’ covered work and exclude SEGA’s program, data, artwork and names. The decompilation lists specific covered directories. Its resource directory is not expressly listed. Keep the complete engine trees and compiled program out of this snapshot. |
| Icon | The 4,286-byte build icon exactly matched the community badge generator. The image payload after the ICO directory was also present in the executable. The stock icon warning in the resource script does not describe this build. |
| Program and resources | The link includes decompilation objects and advcore.res. The resource script defines Japanese menu 101 and version resource 1. UTF-16 strings in the binary identify SEGA, copyright 1999 and version 1,0,2,9. Metadata alone does not decide copyright. No separate permission for this program and its resources was established. |
| PL_MPEG | Its header identifies MIT and Dominic Szablewski. The implementation was compiled into the private engine. Preserve the MIT notice in credits with any authorized build. |
| Microsoft runtime | The build uses clang-cl compatibility mode with /MT, MSVC 14.44.35207 and SDK 10.0.26100.0. The map contains libcmt, libvcruntime and libucrt contributions. No separate CRT DLL is in the ZIP. Static linking still requires checking rights for the object code. The builder’s applicable Visual Studio license and distribution entitlement were not established. |
| Game assets, original executable, saves and toolchains | Excluded from this source update. A user-provided data requirement does not settle rights in the engine. |

## What would change the decision

1. Document authorization or a reviewed legal basis for distribution of the underlying program and resources. Replace inherited publisher branding and version fields with independently authored metadata. Changing labels alone does not clear the program.
2. Record who built the release and which Microsoft license and SDK terms cover those tools, static objects and the proposed distribution. The general redistribution list alone does not resolve this build. Alternatively, rebuild with components whose terms can be documented and repeat the review.
3. Preserve notices, inspect the exact final binaries, repeat Windows tests and publish fresh hashes. A private build, a prerelease label or the absence of a takedown is not permission.

## Evidence and terms

- [RePort license at the recorded revision](https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort/blob/b6e756410e38cdbbd0311e92b34e75cfcc0fff8a/LICENSE) and [decompilation license](https://gitlab.com/johnny-d-cat-group/sakura-wars-1-pc-decomp/-/blob/208078d6d72632127a0f20ef0739e993cc853665/LICENSE). The actual review used the bundled copies. See also the project’s historical [port](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/blob/v3.3.0/Source/LICENSE) and [decompilation](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/blob/v3.3.0/Source/game/LICENSE) notices.
- [CC BY 4.0 terms](https://creativecommons.org/licenses/by/4.0/) and [US Copyright Office guidance on protected rights](https://copyright.gov/what-is-copyright/).
- Microsoft [CRT libraries](https://learn.microsoft.com/en-us/cpp/c-runtime-library/crt-library-features?view=msvc-170), [Build Tools terms](https://visualstudio.microsoft.com/license-terms/vs2022-ga-diagnosticbuildtools/), [redistribution guidance](https://learn.microsoft.com/en-us/cpp/windows/redistributing-visual-cpp-files?view=msvc-170) and [VS 2022 distributable code list](https://learn.microsoft.com/en-us/visualstudio/releases/2022/redistribution).
