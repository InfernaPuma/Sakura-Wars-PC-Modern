"""Run selected staged game functions with synthetic state, disk slots and input."""
from pathlib import Path
import subprocess, sys, tempfile
src=Path(sys.argv[1])/'game/src'
save=(src/'text_0042CFB0.cpp').read_text()
battle=next(p.read_text() for p in src.glob('*.cpp') if 'void SlgSearchAttackStep(int depth, int minRange, int x, int y) {' in p.read_text())
lips=(src/'text_00422800.cpp').read_text()
def func(code, start):
    a=code.index(start)
    return code[a:code.index('\n}',a)+2]+'\n'
body=func(save,'int LoadGame(int slot) {')+func(save,'int SaveGame(int slot) {')
body+=func(battle,'int SlgIsEnemySide(short side) {')+func(battle,'void SlgSearchAttackStep(int depth, int minRange, int x, int y) {')
body+=func(battle,'int SlgDistanceSquared(MapPos* a, MapPos* b) {')
select=lips[lips.index('int LipsSelect(LipsChoice* c){'):lips.index('void DrawLipsTimerPart(Rect_00423FB0);',lips.index('int LipsSelect(LipsChoice* c){'))]
body+=select[0:select.index('\n')]+select[select.index('int a;unsigned short orig;'):]
body+=lips[lips.index('int DrawLipsTimer(LipsChoice* c){'):lips.index('if(c->elapsed>c->timeLimit)result=1;return result;}')]+ 'if(c->elapsed>c->timeLimit)result=1;return result;}'
reader=(src.parents[1]/'port/Reader.h').read_text()
body+='int duration(int frames,int m){'+reader[reader.index('    return frames>0'):reader.index('\n}',reader.index('    return frames>0'))]+'}\n'
harness=r'''
#include <cstdio>
#include <cstring>
#include <cassert>
#include <algorithm>
#define wsprintfA sprintf
#define __stdcall
struct Game {unsigned short scene; unsigned char unused[6],orderPlane5,orderPlane6,rest[38];} game;
static_assert(sizeof(Game)==48,"state");
struct Sys {int savedBeforeSlg;} sys;
Game* GetGameState(){return &game;}
Sys* GetSystemData(){return &sys;}
unsigned char data[0x2210];
FILE* file;
int FileOpenMode(char* name,int mode,int){file=fopen(name,mode?"wb":"rb");return file?1:-1;}
void FileRead(int,void* p,int n){assert(fread(p,1,n,file)==(size_t)n);}
void FileWrite(int,void* p,int n){assert(fwrite(p,1,n,file)==(size_t)n);}
void FileClose(int){fclose(file);}
void MacroLoadState(int* p){memcpy(data,p,sizeof data);}
void MacroSaveState(int* p){memcpy(p,data,sizeof data);}
int GetPlaneOrder(...){return 5;}
void DebugTrace1(...){}
struct MapPos {short x,y;};
struct Actor {int side;};
struct Army {Actor actors[3];} g_slgState;
int D_00AF4C38,D_00AF5850,D_00AF3D00[484],cells[484],unit=-1;
MapPos REACH_CELLS[484];
#define MAP_CELL(i) cells[i]
void SlgSnapToCell(MapPos* p,int x,int y){p->x=x;p->y=y;}
void SlgPixelToCell(MapPos*,int,int){}
int SlgGetCellActor(MapPos*){return unit;}
void SlgSearchPush(MapPos*){}
struct LipsChoice {unsigned short choice,elapsed,untimed,timeLimit;};
struct RECT {int l,t,r,b;};
using Rect_00423FB0=RECT;
int SetRect(RECT* p,int a,int b,int c,int d){*p={a,b,c,d};return 1;}
void DrawLipsTimerPart(RECT){}
int SetRedraw(int,int){return 1;}
int g_lipsY[3]={0,48,96},g_lipsCount=3,key=-1,result=-1;
int GetCursorX(){return 0;} int GetCursorY(){return 0;}
int GetLastCursorX(){return 0;} int GetLastCursorY(){return 0;}
bool IsButtonPressed(int b){return key==b;}
void SetLipsResult(int c){result=c;}
void PlaySoundEffect(int){} void ShowLipsCursor(int,int){}
bool IsInRect(int,int,RECT){return false;}
''' + body + r'''
int main(){
    assert(!LoadGame(9));
    for(int i=1;i<=2;i++){
        game.scene=256+i;sys.savedBeforeSlg=i-1;
        memset(data,i,sizeof data);assert(SaveGame(i));assert(game.scene==256+i);
    }
    for(int i=2;i;i--){
        game={};memset(data,0,sizeof data);sys.savedBeforeSlg=2;
        assert(LoadGame(i));assert(game.scene==256+i && sys.savedBeforeSlg==i-1);
        for(auto b:data)assert(b==i);
    }
    puts("PASS save/load two slots, missing slot, macro bytes and pre-battle flag");
    std::fill_n(D_00AF3D00,484,999);
    cells[23]=0x400; SlgSearchAttackStep(2,1,1,1);assert(!D_00AF5850);
    cells[23]=0;unit=0;SlgSearchAttackStep(2,1,1,1);assert(!D_00AF5850);
    g_slgState.actors[0].side=1;SlgSearchAttackStep(2,1,1,1);assert(D_00AF5850==1);
    SlgSearchAttackStep(2,1,1,1);assert(D_00AF5850==1);
    unit=-1;SlgSearchAttackStep(1,2,3,5);assert(D_00AF5850==1);
    SlgSearchAttackStep(2,2,4,5);assert(D_00AF5850==2);
    assert(SlgDistanceSquared(REACH_CELLS,REACH_CELLS+1)==25);
    puts("PASS battle attack cells, sides, blocked terrain, minimum range and distance");
    for(int m=1;m<=4;m++){
        LipsChoice c={1,0,0,(unsigned short)duration(180,m)};
        assert(c.timeLimit==180*m && !duration(0,m));
        for(int j=0;j<=c.timeLimit+1;j++){c.elapsed=j;assert(DrawLipsTimer(&c)==(j>c.timeLimit));}
        c.elapsed=60;key=5;assert(!LipsSelect(&c)&&c.choice==3);
        key=0;result=-1;assert(LipsSelect(&c)==3&&result==3);
    }
    puts("PASS timed LIPS 1x-4x, timeout boundary and confirmed selection");
}
'''
with tempfile.TemporaryDirectory() as d:
    subprocess.run(['g++','-std=c++17','-fsanitize=undefined,bounds','-fno-sanitize-recover=all','-x','c++','-','-o','check'],input=harness,cwd=d,text=True,check=True)
    subprocess.run(['./check'],cwd=d,check=True)
