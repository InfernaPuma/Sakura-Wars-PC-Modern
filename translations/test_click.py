"""Exercise the staged ordinary message wait states with simulated input and voice playback."""
import sys,subprocess,tempfile
from pathlib import Path
src=(Path(sys.argv[1])/"game/src/text_00424140.cpp").read_text()
start=src.index("case 2:\nif(IsMessageTextDone()!=1)return;")
code=src[start:src.index("case 4:",start)]
cpp="""
#include <cassert>
struct State { int step=2,field_68=0,forceSkip=0; } st;
State *GetGameState(){return &st;}
State *GetSystemData(){return &st;}
bool voice,done,press,menu;
bool IsMessageTextDone(){return done;}
bool IsVoicePlaying(){return voice;}
void VoiceStop(){voice=false;}
bool IsButtonPressed(int b){return b==0 && press;}
bool IsButtonHeld(int b){return b==0;}
bool NativeReview(){return false;}
bool FinishReview(int){return false;}
bool ReaderSkip(){return false;}
bool MacroIsOptionRequested(){return menu;}
void PlaySoundEffect(int){}
void ShowWaitIcon(){}
void StopBustupTalk(int){}
void frame(){
    auto s=&st;
    switch(s->step){
""" + code + """
    }
}
int main(){
    for(int v=0;v<2;v++){
        st.step=2;voice=v;press=true;done=true;frame();
        assert(st.step==3 && voice==v);
        press=false;
        for(int i=0;i<30;++i)frame();
        assert(st.step==3 && voice==v);
        press=true;frame();
        assert(st.step==4 && !voice);
    }
    st.step=3;menu=press=true;frame();assert(st.step==90);
}
"""
with tempfile.TemporaryDirectory() as tmp:
    subprocess.run(["g++","-std=c++14","-x","c++","-","-o","click"],input=cpp,text=True,cwd=tmp,check=True)
    subprocess.run(["./click"],cwd=tmp,check=True)
print("PASS separate confirm presses, voice retention, held confirm and Options")
