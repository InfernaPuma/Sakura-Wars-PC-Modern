"""Exercise the staged engine's actual menu step function and limits without a Windows display."""
from pathlib import Path
import re
import subprocess
import sys
import tempfile

port = Path(sys.argv[1]) / "port"
settings = (port / "settings.cpp").read_text()
draw = (port / "ddraw.cpp").read_text()
assert "bool toggle=wparam==VK_F7;" in draw and "wparam=='L'" not in draw
table = settings[settings.index("struct Setting {"):settings.index("int s_saved[")]
step = settings[settings.index("void PortSettingStep("):].split("\n}", 1)[0] + "\n}"
names = re.findall(r"/\* (SETTING_\w+)\s+\*/", table)
fields = re.findall(r"&PortOptions::(\w+)", table)
assert len(names) == len(fields) == 10
cpp = """
#include <cassert>
#include <algorithm>
using std::max;
struct PortOptions { int """ + ",".join(fields) + """; };
enum { """ + ",".join(names) + """,SETTING_COUNT };
int value,limit;
int PortMaxScale(){return limit;}
int PortSettingGet(int){return value;}
void PortSettingSet(int,int next){value=next;}
""" + table + step + """
int main(){
    for(limit=1;limit<=8;++limit)for(int i=0;i<SETTING_COUNT;++i){
        const auto& s=s_settings[i];
        int hi=i==SETTING_SCALE?limit:s.high;
        for(int v=s.low;v<=hi;v+=s.step){
            value=v;
            PortSettingStep(i,1);
            assert(value==(v==hi?s.low:v+s.step));
            PortSettingStep(i,-1);
            assert(value==v);
        }
    }
}
"""
with tempfile.TemporaryDirectory() as tmp:
    subprocess.run(["g++","-std=c++14","-x","c++","-","-o","options"],cwd=tmp,input=cpp,text=True,check=True)
    subprocess.run(["./options"],cwd=tmp,check=True)
print("PASS all 10 settings in both directions and F7-only shortcut")
