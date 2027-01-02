"""Compare staged RunText in Japanese and Original English using the player's real cue data.
Arguments: staged engine source root, Play folder with MACRO and MACRO_EN.
"""
from pathlib import Path
import struct, subprocess, sys, tempfile

here = Path(__file__).resolve().parent
engine = Path(sys.argv[1])
game = Path(sys.argv[2]).resolve()
code = (engine/'game/src/text_00401000.cpp').read_text()
loop = code[code.index('void CountLipTiming(TextData* p,const unsigned char* s,unsigned int n) {'):code.index("/* The text task's text: a copy")]
loop = loop.replace('((int (__stdcall*)(const char*))lstrlen)','lstrlen').replace('(int)t<(int)(short*)','t<(short*)').replace('register const','const')
base = (here/'reader_test.cpp').read_text().split('extern "C" int NativeWindow')[0]
with tempfile.TemporaryDirectory() as d:
    t=Path(d)
    (t/'logic40.h').write_bytes((engine/'port/Reader.h').read_bytes())
    (t/'Story.cfg').write_bytes(b'SW3\1\xff\1')
    for name in ['MACRO','MACRO_EN']:
        (t/name).symlink_to(game/name,target_is_directory=True)
    (t/'loop.cpp').write_text(base+(here/'timing.cpp').read_text().replace('// INSERT_NATIVE_LOOP',loop))
    subprocess.run(['g++','-std=c++14','-O2','-fshort-wchar','-fno-strict-aliasing','-fsanitize=undefined,bounds','-fno-sanitize-recover=all','-I',str(here),'loop.cpp','-o','compare'],cwd=t,check=True)
    def word(b,i): return struct.unpack_from('>H',b,i)[0]
    def string(b,i):return b[i:b.index(0,i)]
    with (t/'cases').open('wb') as out:
        for f in sorted((game/'MACRO').glob('*TBL.BIN')):
            a=f.read_bytes()
            b=(game/'MACRO_EN'/f.name).read_bytes()
            scene=int(f.name[:2])*256+int(f.name[2:4])
            for i in range(1,word(a,0)//2):
                j=2*(word(a,0)+word(a,i*4+2))
                k=2*(word(b,0)+word(b,i*4+2))
                timing=string(a,2*(word(a,2)+word(a,j+2))) if word(a,j) else b''
                out.write(struct.pack('<III',scene,i,word(a,i*4)))
                for s in (string(a,j+4),string(b,k+4),timing):out.write(s+b'\0')
    subprocess.run(['./compare'],cwd=t,check=True)
