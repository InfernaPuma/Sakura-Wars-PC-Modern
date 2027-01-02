"""Validate rebuilt tables against a private v2.1 TSV and the original game."""
import os
from pathlib import Path
import shutil
import struct
import subprocess
import sys
import tempfile

here = Path(__file__).resolve().parent
if len(sys.argv) != 3:
    raise SystemExit("Pass the v2.1 TSV and the scratch directory containing MACRO and MACRO_EN")
game = Path(sys.argv[2]).resolve()
rows = Path(sys.argv[1]).read_text(encoding="utf-8-sig").splitlines()[1:]
catalog = {r.split("\t")[1]:r.split("\t")[2].strip() for r in rows}


def parse(data):
    count, tail = struct.unpack_from(">HH",data)
    assert not (count % 2)
    entries = []
    offset = count*2
    for i in range(1,count//2):
        msg, delta = struct.unpack_from(">HH",data,i*4)
        assert msg and 2*(count+delta)==offset
        end = data.index(0,offset+4)
        assert data[end+1]==0
        entries.append((msg,data[offset:offset+4],data[offset+4:end]))
        offset = (end+3)&~1
    assert offset==tail*2 and offset<=len(data)
    return entries,data[offset:]


with tempfile.TemporaryDirectory() as temp:
    work = Path(temp)
    (work/"logic40.h").write_bytes((here.parent/"EngineChanges/Reader.h").read_bytes())
    for name in ("MACRO","MACRO_EN"):
        shutil.copytree(game/name,work/name)
    (work/"Story.cfg").write_bytes(b"SW3\1\0\2")
    jp,en=work/"MACRO",work/"MACRO_EN"
    assert sorted(x.name for x in jp.iterdir())==sorted(x.name for x in en.iterdir())
    seen=set()
    n=0
    with (work/"keys40.bin").open("wb") as out:
        for file in sorted(jp.iterdir()):
            original=file.read_bytes()
            changed=(en/file.name).read_bytes()
            if not file.name.endswith("TBL.BIN"):
                assert original==changed
                continue
            a,t=parse(original)
            b,u=parse(changed)
            assert t==u and len(a)==len(b)
            scene=int(file.name[:2])*256+int(file.name[2:4])
            for i,(x,y) in enumerate(zip(a,b),1):
                assert x[:2]==y[:2]
                key=x[2].decode("cp932")
                assert y[2]==b"\x01E"+catalog[key].encode("utf-8")
                seen.add(key)
                out.write(struct.pack("<III",scene,i,y[0])+y[2]+b"\0"+x[2]+b"\0")
                n+=1
    assert seen==set(catalog) and n==40647
    print("PASS",n,"records, identical IDs, metadata, timing sections and script binaries")
    subprocess.run([os.environ.get("CXX","g++"),"-std=c++14","-O1","-fshort-wchar",
        "-fsanitize=undefined,bounds","-fno-sanitize-recover=all","-I",temp,
        str(here/"reader_test.cpp"),"-o","native40"],cwd=temp,check=True)
    subprocess.run(["./native40"],cwd=temp,check=True)
    for mode in [2,0]:
        if not mode:
            shutil.rmtree(en)
        (work/"Story.cfg").write_bytes(b"SW3"+bytes([mode,0,1]))
        subprocess.run(["./native40",str(mode)],cwd=temp,check=True)
    print("PASS both Japanese starts and F7 with no English folder")
