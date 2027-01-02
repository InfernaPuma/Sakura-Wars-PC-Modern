"""Test and build the launcher. Package launcher and original changes only."""
from pathlib import Path
from tempfile import TemporaryDirectory
from subprocess import run
import hashlib, os, shutil, zipfile
base=Path(__file__).resolve().parent
name="SakuraModern-4.0.0-beta.1-Launcher-x64.zip"
docs=["README.txt","CREDITS.md","LICENSE"]
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
with TemporaryDirectory() as d:
    w=Path(d)
    def cmd(*args):run(args,cwd=w,check=True)
    for f in docs+["ReaderUI.cs","Catalog.cs","UpdatePanel.cs","Pad.cs","Studio.cs","Repair.cs","Updates.cs","Launcher.cs","Storage.cs","DataFolders.cs","Portable.cs","Migration.cs","LocalBuild.cs","Tests.cs","Art.py"]:
        shutil.copyfile(base/f,w/f)
    csc=["mono-sgen",Path(os.environ["MONO_PATH"])/"mcs.exe"] if "MONO_PATH" in os.environ else ["mcs"]
    mono="mono-sgen" if shutil.which("mono-sgen") else "mono"
    ref=Path(os.environ["NET48_REF"]).resolve(strict=True)
    csc.extend(["-noconfig","-nostdlib","-langversion:7.2"])
    def assembly(name):
        return "-r:"+str((ref/(name+".dll")).resolve(strict=True))
    csc.extend(assembly(name) for name in ("mscorlib","System","System.Core","System.Xml","System.IO.Compression","System.Security","System.Drawing","System.Windows.Forms"))
    csc.extend("-resource:"+str(base/"EngineChanges"/f)+",Modern."+f for f in ("apply.py","ModernDisplay.h","MenuEnglish.h","Reader.h","edits.json"))
    cmd(*csc,"-warnaserror",assembly("System.Runtime.Serialization"),"-out:Tests.exe","Updates.cs","Repair.cs","Storage.cs","DataFolders.cs","Portable.cs","Migration.cs","LocalBuild.cs","Tests.cs")
    cmd(mono,"Tests.exe")
    if os.environ.get("SAKURA_TEST_SOURCE"):
        shutil.copyfile(base/"BuildTests.cs",w/"BuildTests.cs")
        cmd(*csc,"-warnaserror",assembly("System.Runtime.Serialization"),"-out:BuildTests.exe","BuildTests.cs","Updates.cs","Repair.cs","Storage.cs","DataFolders.cs","LocalBuild.cs")
        fixtures=[str(Path(os.environ[k]).resolve(strict=True)) for k in ("SAKURA_TEST_SOURCE","SAKURA_TEST_PYTHON")]
        if os.environ.get("SAKURA_TEST_ENGINE"):
            fixtures.append(str(Path(os.environ["SAKURA_TEST_ENGINE"]).resolve(strict=True)))
        cmd(mono,"BuildTests.exe",w/"fixture",*fixtures)
        cmd("python3","fixture/src/tools/apply.py","fixture/src")
    cmd("python3","Art.py")
    cmd(*csc,"-warnaserror","-platform:x64","-target:winexe","-optimize+","-win32icon:badge.ico",assembly("System.Windows.Forms"),assembly("System.Drawing"),assembly("System.Runtime.Serialization"),"-out:SakuraModern.exe","ReaderUI.cs","Catalog.cs","UpdatePanel.cs","Studio.cs","Pad.cs","Repair.cs","Updates.cs","Launcher.cs","Storage.cs","DataFolders.cs","Portable.cs","Migration.cs","LocalBuild.cs")
    from subprocess import check_output
    for binary in ("Tests.exe","SakuraModern.exe"):
        refs=check_output(["monodis","--memberref",str(w/binary)],text=True)
        splits=[entry.splitlines()[1] for entry in refs.split("System.String.Split")[1:]]
        if not splits or any("string[](char[]" not in sig for sig in splits):
            raise ValueError("Unexpected String.Split reference in "+binary)
        print(binary,"String.Split signatures checked:",splits)
    out=base/"dist"
    out.mkdir(exist_ok=True)
    for f in docs+["SakuraModern.exe"]:
        shutil.copyfile(w/f,out/f)
    print(digest(out/"SakuraModern.exe"),"dist/SakuraModern.exe")
    expected=set(docs+["SakuraModern.exe"])
    portable=out/name
    with zipfile.ZipFile(portable,"w",zipfile.ZIP_DEFLATED) as z:
        for f in sorted(expected):z.write(w/f,"SakuraModern/"+f)
    with zipfile.ZipFile(portable) as z:
        if z.testzip() or any(z.read("SakuraModern/"+f)!=(w/f).read_bytes() for f in expected):
            raise ValueError("Portable contents differ")
    print(digest(portable),portable.name)
