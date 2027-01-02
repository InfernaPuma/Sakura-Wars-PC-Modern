#include <cassert>
#include <cstdio>
#include <cstdlib>
#include <cstring>
#include <iconv.h>
using WPARAM=unsigned;
using DWORD=unsigned;
using HWND=int;
enum { VK_F7,VK_F8,VK_PRIOR,VK_NEXT,VK_END,MB_ERR_INVALID_CHARS };
unsigned clockMs=1;
unsigned GetTickCount(){return clockMs;}
int GetForegroundWindow(){return 1;}
bool skip=false;
int GetAsyncKeyState(int){return skip?0x8000:0;}
int MultiByteToWideChar(int cp,int,const char* str,int,wchar_t* out,int length){
    iconv_t c=iconv_open("UTF-16LE",cp==932?"CP932":"UTF-8");
    char* ptr=(char*)str;char* d=(char*)out;
    size_t bytes=strlen(str)+1,remaining=length*2;
    auto r=iconv(c,&ptr,&bytes,&d,&remaining);iconv_close(c);
    return r!=(size_t)-1;
}
int wcscmp(const wchar_t* a,const wchar_t* b){
    while(*a && *a==*b){++a;++b;}
    return int(*a)-int(*b);
}
#include "metrics.h"
#include "logic40.h"
wchar_t painted[513];
bool rejectPaint=false;
extern "C" int NativeWindow(int id,const wchar_t* text,unsigned visible,int y){
    assert(id==123);
    if(rejectPaint)return 0;
    unsigned k=0;
    while(k<visible && text[k]){painted[k]=text[k];++k;}
    painted[k]=0;
    return PaintNative(1,108,28,y<0?472:456,y<0?72:120,text,visible,y);
}
int main(int argc,char** argv){
 using namespace Reader;
 if(argc==2){
    assert(!strcmp(StoryFolder(0x101),"MACRO\\"));
    if(argv[1][0]=='2'){
        FILE* f=fopen("keys40.bin","rb");assert(f);
        unsigned ref[3],pos=0;char en[2050],jp[2050];int checked=0;
        while(fread(ref,4,3,f)==3){
            auto read=[&](char* p){int c;while((c=fgetc(f))>0)*p++=(char)c;assert(!c);*p=0;};
            read(en);read(jp);
            if(strcmp(en+2,"To Ensign Ichiro Ogami, Imperial Japanese Navy"))continue;
            StoryFolder(ref[0]);StoryRecord(jp,ref[1],ref[2]);ReaderClear();ReaderMessage(jp,123);
            assert(NativeTick(123,jp,100,&pos,0)==-1);
            key(VK_F7);
            assert(NativeTick(123,jp,110,&pos,0)==0);
            assert(!wcscmp(painted,L"To Ensign Ichiro Ogami, Imperial Japanese Navy"));
            key(VK_F7);assert(!NativeReview());assert(*painted && !wcscmp(painted,line().jp));
            key(VK_F7);rejectPaint=true;NativeReview();assert(state.refresh);
            rejectPaint=false;NativeReview();assert(!state.refresh && !wcscmp(painted,line().en));
            ReaderClear();StoryRecord(jp,ref[1],ref[2]);ReaderMessage(jp,123);pos=0;
            assert(!NativeTick(123,jp,130,&pos,1) && pos && !wcscmp(painted,line().en));
            key(VK_F7);NativeReview();assert(!wcscmp(painted,line().jp));
            state.delay=25;pos=6;ReaderClear();ReaderMessage(jp,123);
            key(VK_F7);assert(NativeTick(123,jp,200,&pos,0)==1 && pos==1 && !wcscmp(painted,L"T"));
            assert(NativeTick(123,jp,224,&pos,0)==1 && pos==1);
            assert(NativeTick(123,jp,225,&pos,0)==1 && pos==2 && !wcscmp(painted,L"To"));
            assert(!NativeTick(123,jp,226,&pos,1) && !wcscmp(painted,line().en));
            key(VK_F7);NativeReview();assert(state.refresh && painted[0] && !painted[1]);
            clockMs+=2000;NativeReview();assert(!state.refresh && !wcscmp(painted,line().jp));
            key(VK_F7);NativeReview();assert(!wcscmp(painted,L"T"));
            clockMs+=25;NativeReview();assert(!wcscmp(painted,L"To"));
            clockMs+=2000;NativeReview();assert(!state.refresh && !wcscmp(painted,line().en));
            key(VK_F7);NativeReview();assert(state.refresh);
            assert(!FinishReview(0) && FinishReview(1) && !state.refresh);
            assert(!FinishReview(1) && !wcscmp(painted,line().jp));
            state.delay=0;NativeReview();
            puts("PASS gradual mid-line and waiting F7 redraw, skip and finish");
            ++checked;
        }
        fclose(f);assert(checked);
        puts("PASS Japanese opening, mid-reveal F7, redraw retry, same-scene English, Japanese return");
    }
    key(VK_F7);
    assert(!strcmp(StoryFolder(0x101),argv[1][0]=='2'?"MACRO_EN\\":"MACRO\\"));
    key(VK_F7);
    assert(!strcmp(StoryFolder(0x101),"MACRO\\"));
    return 0;
 }
 Line forced={};decode(forced,"\001EFirst\\nSecond$$Third");
 assert(NativeWindow(123,forced.en,512,-1));
 assert(tops.size()==6 && tops[1]==28 && tops[3]==52 && tops[5]==76);
 sakuraDialogue.shadow=0xa2000000;
 assert(NativeWindow(123,forced.en,512,-1));
 sakuraDialogue.shadow=0xc0c0c0;
 FILE* f=fopen("keys40.bin","rb");assert(f);
 char buf[2050],jp[2050];unsigned ref[3];
 int n=0,letter=0,options=0;
 auto read=[&](char* dest){
    int c;while((c=fgetc(f))>0)*dest++=(char)c;
    assert(c==0);*dest=0;
 };
 while(fread(ref,4,3,f)==3){
    read(buf);read(jp);
    assert(!strcmp(StoryFolder(ref[0]),"MACRO_EN\\"));
    StoryRecord(buf,ref[1],ref[2]);
    ReaderMessage(buf,123);assert(state.active && line().en[0]);
    unsigned pos=0;drawn.clear();
    assert(NativeTick(123,buf,100,&pos,0)==0);
    assert(pos>0 && !drawn.empty());
    if(wcscmp(line().en,L"To Ensign Ichiro Ogami, Imperial Japanese Navy")==0){
        assert(tops.size()==4 && tops[1]==28 && tops[3]==52);
        assert(drawn.size()==90 && drawn[22]==',' && drawn[46]=='I');
        for(unsigned delay:{12u,25u,50u}){
            state.delay=delay;pos=0;
            assert(NativeTick(123,buf,123,&pos,0)==1 && pos==1);
            assert(NativeTick(123,buf,123+delay,&pos,0)==1 && pos==2);
            assert(!NativeTick(123,buf,123+delay*45,&pos,0) && !wcscmp(painted,line().en));
        }
        state.delay=0;
        ++letter;
        key(VK_F7);assert(state.mode==0);assert(!NativeReview());
        assert(*line().jp);
        key(VK_F7);assert(!NativeReview());
    }
    ReaderChoice(buf,10);
    assert(!strcmp(ChoiceStructure(buf),jp));
    if(strstr(buf,"  /  ")){
        int count=strstr(strstr(buf,"  /  ")+5,"  /  ")?3:2;
        for(int k=0;k<count;++k)assert(NativeOption(123,k,count,48*k));
        assert(!NativeOption(123,0,1,0));++options;
    }
    key(VK_F7);assert(!strcmp(StoryFolder(ref[0]),"MACRO\\"));
    StoryRecord(jp,ref[1],ref[2]);ReaderMessage(jp,123);
    assert(NativeTick(123,jp,100,&pos,0)==-1);
    key(VK_F7);assert(!NativeReview());assert(*line().en);
    ++n;
 }
 fclose(f);
 assert(n==40647 && letter && options && state.size==256);
 printf("PASS letter, %d separated choice records and both language directions\n",options);
 assert(ReaderChoice(buf,180)==360 && ReaderChoice(buf,0)==0 && ReaderChoice(buf,62000)==62000);
 state.window=1;skip=true;
 ReaderMessage(buf,123);ReaderIdentify(1,1);assert(!ReaderSkip());ReaderRead();ReaderClear();
 ReaderMessage(buf,123);ReaderIdentify(1,1);assert(ReaderSkip());key(VK_PRIOR);assert(!ReaderSkip());key(VK_END);assert(ReaderSkip());
 ReaderMessage(buf,123);ReaderIdentify(2,1);assert(!ReaderSkip());ReaderClear();assert(!ReaderSkip());
 ReaderMessage("",123);assert(!state.active);
 ReaderMessage(buf,123);for(int i=0;i<300;i++)key(VK_PRIOR);
 assert(state.back==255);key(VK_NEXT);assert(state.back==254);
 assert(state.mode==1);key(VK_F7);assert(state.mode==0);
 puts("PASS 40,647 native messages, backlog, missing text, language switching, read-state isolation, timer bounds");
}
