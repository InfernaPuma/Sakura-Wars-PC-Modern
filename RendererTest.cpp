// Portable mock of GDI calls. This tests call order, not Windows pixels.
#include <cassert>
#include <cstring>
#include "Source/port/DialogueStyle.h"
typedef int HDC;
const int TRANSPARENT = 1;
int step=0;
unsigned color,background;
int lstrlen(char* p){return int(strlen(p));}
void SetTextColor(HDC,unsigned c){color=c;}
void SetBkColor(HDC,unsigned c){background=c;}
void SetBkMode(HDC,int mode){assert(step==1 && mode==TRANSPARENT);step++;}
void TabbedTextOut(HDC,int x,int y,char*,int n,int,int,int){
    assert(background==0xffff00 && n==2);
    if(step==0) assert(x==6 && y==8 && color==0xc0c0c0);
    else assert(step==2 && x==5 && y==7 && color==0x0f0f0f);
    ++step;
}
#include "Source/port/SpriteText.h"
int main(){
    auto s=ChooseDialogueStyle(0);
    char jp[]="\x82\xa0";
    DrawSakuraSpriteGlyph(0,jp,5,7,s.ink,s.shadow);
    assert(step==3);
    assert(ChooseDialogueStyle(1).shadow==0xffffff);
    assert(ChooseDialogueStyle(2).shadow==0xffff00);
    assert(ChooseDialogueStyle(15).ink==s.ink);
}
