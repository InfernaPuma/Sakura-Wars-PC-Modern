SAKURA WARS PC MODERN   /   3.9.0 Beta 1   /   Windows 11 x64
Portable launcher with local compilation. The engine is built on your PC.

UPGRADING
Close the game and launcher. Back up your Data folder separately. Extract the
new ZIP to a fresh writable folder. Copy your existing Data folder beside
SakuraModern.exe before opening it. Keep the old folder until you check saves.
To test local compilation do not copy the old Engine folder. A verified
Preview 4 engine is still recognized if present. No earlier version is needed.

FIRST PLAY
1. Extract the whole ZIP outside Program Files, for example C:\Games\SakuraModern.
   Allow 4 GiB free for the build and game copy plus space for Microsoft tools,
   screenshots and backups. Use a local fixed drive and a short path.
2. Open SakuraModern.exe. Check the detected game folder. If needed use Browse
   and select the installed Japanese PC DVD directory containing MACRO, MOVIE,
   SAKURA1, SAKURA2, SAKURA3 and SAVE/INDEX.DAT.
3. Select Build & play. Review the prompts. The launcher requests a pinned
   source ZIP from GitHub and temporary Python from python.org. It applies
   the 3.9 changes locally. No installed Python or Ninja is required.
4. The build requires MSVC x86 C++ tools and a Windows SDK. If the compiler
   is missing, the launcher can start Microsoft Build Tools 2022 installation
   through WinGet with your approval. The IDE is optional. The tools install
   system-wide, may need administrator approval and remain after app removal.
   If prompted to restart, finish setup and open the launcher again.
5. Wait for compilation, engine validation and game setup. The game data check
   expects 7,082 files including MOVIE. Next time use Play. The engine stays
   in Data/Builds under a verified build ID. Its activation is tied to your
   Windows account. Rebuild if you change PCs, accounts or engine revisions.

BUILD HELP
Engine > Build locally builds without starting the game. Engine > Build log
opens Data/Build.log. If WinGet fails or the SDK is missing, use Visual Studio
Installer > Modify > Desktop development with C++ and include MSVC v143 x86/x64
plus a Windows 10 or 11 SDK. Reopen the launcher and retry.
For offline builds install the tools first. Place both unmodified downloads
beside the launcher using the names below, or use Engine > Browse to choose
the pinned source ZIP. A file with the wrong hash is rejected.
SakuraModern-3.3.0-Source.zip
https://codeload.github.com/InfernaPuma/Sakura-Wars-PC-Modern/zip/81b377687aad90662a46c2159af06ce22369cfae
SHA256 8f416d018c1a600b51c4a9efcdf89c51b8357ecdb16c4c6ae02180e335949dd7
python-3.13.17-embed-amd64.zip
https://www.python.org/ftp/python/3.13.17/python-3.13.17-embed-amd64.zip
SHA256 9e35319bffedab8b36ad44d8f377cb4f1733bcec257a0b6d04d94f01486ddb38
Do not share compiled engines, game files, saves or unredacted build logs.

CONTROLS
LB/RB changes pages. D-pad or left stick up/down moves focus, left/right
changes values, A activates, B returns home and Start plays. Use the keyboard
or mouse for Windows dialogs. The launcher uses XInput. In Controller, each
box chooses the physical input for a game action. Stick directions and the
D-pad share directional bindings. Reset buttons restores the defaults.
F10 or Alt+Enter switches fullscreen. F12 captures the original 640x480
image before display effects. Double-click a gallery image to enlarge it.

DISPLAY AND DIALOGUE
Choose Display > Aspect ratio. Saved choices carry over from earlier builds.
Smart fit fills the window when the aspect ratio differs from 4:3 by up to
5 percent. Otherwise it keeps 4:3 and fills the margins with muted colors
from the frame. Original 4:3 + soft edges always preserves proportions.
Fill window stretches to any shape. These three modes override integer
and quarter steps. For pixel-perfect scaling choose Original 4:3 with
Sharp integer. F9 cycles through the saved choice, Smart fit, soft edges
and Fill window for this session. Only the launcher saves a permanent choice.
F9 cannot remove black areas drawn inside game artwork or video.
Adaptive 2x softens diagonals
including text. Scanlines and the CRT mask are software effects best at
2x or 4x. Disable effects and smoothing if performance drops. The font
preview approximates the game. Missing fonts may fall back. The language
setting changes engine menus only. The story remains Japanese.

DATA AND RECOVERY
Data/Play/SAVE holds saves and engine settings. Data/Play/shots holds
captures. New backups in Data/Backups include the most recent available
capture up to 8 MiB. It may depict a different moment. Restore verifies
the save files and backs up current progress first. Time played counts
engine process time at exit, including menus, starting with this preview.
Use Verify files to inspect assets. Repair requires a separate original
installation and 2 GiB free. It replaces the five asset folders after
verification. Saves and shots remain in place. The old folders stay in
Data/Repair-*.previous until you remove them after checking the game.
Back up Data independently before deleting this portable folder.

UPDATES
Check for updates contacts GitHub on request. Apply update installs a
compatible stable launcher package and keeps the old program files in
Update-*.previous. Reopen the launcher. If Windows locks the executable,
close it and use the manual upgrade steps above. Only use trusted packages.
Keep security software on. This beta is unsigned. The project owner reported
success with Preview 5 on an existing Windows 11 PC. A clean Windows 11
installation still needs testing. See CREDITS.md for attribution.
