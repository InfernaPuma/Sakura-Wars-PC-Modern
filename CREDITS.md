# Credits and licenses

**Sakura Wars PC Modern contributors** · Maintained by [InfernaPuma](https://github.com/InfernaPuma). Community contributions are offered under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Retain the authors, links and notices, identify your changes and avoid implying endorsement.

## Upstream work and modifications

- **Sakura Wars (PC) port contributors**, © 2026. [RePort, revision b6e7564](https://github.com/johnnydcat/Sakura-Wars-1-PC-RePort/tree/b6e756410e38cdbbd0311e92b34e75cfcc0fff8a). Covered work uses [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/legalcode.en). RePort supplies the Windows compatibility layer, Japanese text conversion, display and controller handling. The installation fingerprint derives from its DVD inventory.
- **ADVcore decompilation contributors**, © 2026. [Decompilation, revision 208078d](https://gitlab.com/johnny-d-cat-group/sakura-wars-1-pc-decomp/-/tree/208078d6d72632127a0f20ef0739e993cc853665). The upstream authors license their specified contributions under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/legalcode.en). The port builds on this work.
- **PC Modern changes** include the C# launcher, original badge, portable profile and save manager, verification and repair, controller navigation, display filters, input remapping, dialogue styles, aspect handling, ambient margins and fullscreen shortcuts. The source package includes these edits and excludes the complete engine source and compiled engine.
- **SEGA and RED Entertainment** are acknowledged as the original game rights holders as applicable. No license here covers the original program, game data, artwork, audio or trademarks. This is an independent fan project. See [distribution review](REDISTRIBUTION.md).

## Tools and runtime

Windows supplies .NET Framework. The source build uses Mono, Python, Inkscape and ImageMagick. The first-run local build uses [Python](https://docs.python.org/3/license.html) and [Microsoft Build Tools](https://visualstudio.microsoft.com/license-terms/). These tools are separate downloads. The launcher retrieves the [pinned 3.3 baseline](https://github.com/InfernaPuma/Sakura-Wars-PC-Modern/tree/81b377687aad90662a46c2159af06ce22369cfae) and applies the included source edits locally. It adds verified local compilation, a progress display and per-user engine activation.

## PL_MPEG

[Dominic Szablewski’s PL_MPEG](https://github.com/phoboslab/pl_mpeg) is used by the locally built engine for video playback. Its license notice follows.

```text
MIT License
Copyright (c) Dominic Szablewski

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
