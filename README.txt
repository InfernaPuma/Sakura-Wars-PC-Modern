SAKURA WARS PC MODERN   /   3.9.0 Preview 4   /   Windows x64
Source checkouts omit the engine. See README.md for the developer guide.
The steps below apply to a complete private portable build only.

UPGRADING FROM 3.7 BETA 7 OR A 3.9 PREVIEW
Close the launcher and game. Back up the entire Data folder. Extract the ZIP
to a temporary folder and copy the CONTENTS of SakuraModern over the existing
portable folder, replacing the launcher, engine and documents together.
The ZIP contains no Data folder. Keep Data beside SakuraModern.exe.
You can instead copy Data into a clean extraction before opening it.
Older AppData users can choose Yes at the import prompt. Imported profiles
are independent. Keep the old copy until you have checked your saves.

FIRST PLAY
Extract the entire ZIP to a writable folder on a fixed drive outside Program
Files. Open SakuraModern.exe. The launcher checks nearby folders, standard
SEGA, Games and Program Files paths, and both Windows registry views.
If needed, browse to the Japanese PC DVD installation or prior Play folder
with MACRO, MOVIE, SAKURA1, SAKURA2, SAKURA3 and SAVE/INDEX.DAT.
Allow 2 GiB free plus space for screenshots and backups. Choose Set up & play.
The 7,082 game files must match the supported release, including MOVIE.
No earlier launcher, Python, Visual Studio or Locale Emulator is needed.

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
compatible stable portable package and keeps the old program files in
Update-*.previous. Reopen the launcher. If Windows locks the executable,
close it and use the manual upgrade steps above. Only use trusted packages.
Keep security software on. This preview is unsigned and has not been
verified on a clean Windows 11 system. Do not redistribute this test build.
