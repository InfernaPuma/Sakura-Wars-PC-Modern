// Used by test_timing.py with the staged game loop. Substitute only the platform and display.
unsigned visibleNow,buttons,pressed;
int GetInputPressed(){return pressed;}
extern "C" int NativeWindow(int id,const wchar_t*,unsigned visible,int){
    assert(id==123);visibleNow=visible;return 1;
}
struct TextData {unsigned pos=0,wait=100,timingPos=0,start=0;int x=0,y=0,surface=123;};
struct HandleTask {char* buffer; TextData* object; int state,kind;};
unsigned short g_pauseChars[]={0x4181,0x4281,0x6381,0x4881,0x4981,0xac81,0xb881,0x7781,0x7881,0};
int g_textPause;
enum {HANDLE_OVER=1};
unsigned GetInputHeld(){return buttons;}
int GetFont24(){return 0;}
int lstrlen(const char* s){return strlen(s);}
unsigned WindowDrawSpriteText(int,int,char* s,int,int,int,unsigned,unsigned){
    return strcmp(s,"$$")?24:24u<<16;
}
// INSERT_NATIVE_LOOP
int main(){
    using namespace Reader;
    FILE* f=fopen("cases","rb");assert(f);
    unsigned ref[3],rows=0,voiced=0,letter=0;
    char jp[2050],en[2050],track[65536],data[70000];
    auto read=[&](char* s,unsigned cap){int c;while((c=fgetc(f))>0){assert(--cap);*s++=c;}assert(c==0);*s=0;};
    load();assert(state.delay==Original);
    while(fread(ref,4,3,f)==3){
        read(jp,sizeof jp);read(en,sizeof en);read(track,sizeof track);
        if(*track)++voiced;
        bool opening=!strcmp(en+2,"To Ensign Ichiro Ogami, Imperial Japanese Navy");
        std::vector<unsigned> baseline;
        for(int pass=0;pass<(opening?4:2);++pass){
            state.mode=pass!=0;state.bilingual=pass!=0;
            StoryFolder(ref[0]);const char* msg=pass?en:jp;
            StoryRecord(msg,ref[1],ref[2]);ReaderClear();ReaderMessage(msg,123);
            const char* src=OriginalSource(msg);
            assert(!strcmp(src,jp));
            strcpy(data,src);data[strlen(src)+1]=0;strcpy(data+strlen(src)+2,track);
            TextData q;HandleTask task={data,&q,0,0};
            visibleNow=buttons=g_textPause=0;
            unsigned last=0,at=0,idx=0;
            for(unsigned ms=0;task.kind!=HANDLE_OVER;ms+=10){
                assert(ms<300000);
                if(pass==2 && ms==400)buttons=4;
                if(pass==3 && (ms==400 || ms==650))key(VK_F7);
                RunText(&task,ms);
                if(pass==0)baseline.insert(baseline.end(),{q.pos,q.timingPos,q.wait,unsigned(g_textPause),unsigned(task.kind)});
                if(pass==1 || pass==3){
                    for(auto v:{q.pos,q.timingPos,q.wait,unsigned(g_textPause),unsigned(task.kind)})
                        assert(idx<baseline.size() && baseline[idx++]==v);
                }
                if(visibleNow!=last){
                    if(pass==1)assert(visibleNow>=last);
                    last=visibleNow;at=ms;
                }
            }
            if(pass==1 || pass==3)assert(idx==baseline.size());
            if(pass)assert(visibleNow==unsigned(lstrlenW(line().en)));
            if(opening && pass==1){
                ++letter;assert(strlen(jp)==24 && last==46);
                printf("Opening letter: 12 Japanese cells, %u English characters, last glyph at %u ms (10 ms ticks)\n",last,at);
            }
            if(pass==2)assert(at>=400 && at<=500);
        }
        if(opening){
            for(unsigned speed:{255u,12u,25u,50u,0u})for(int language:{0,1}){
                state.delay=speed;state.mode=language;state.bilingual=true;
                StoryFolder(ref[0]);const char* msg=language?en:jp;
                StoryRecord(msg,ref[1],ref[2]);ReaderClear();ReaderMessage(msg,123);
                const char* src=OriginalSource(msg);
                strcpy(data,src);memset(data+strlen(src),0,3);
                TextData q;HandleTask task={data,&q,0,0};
                visibleNow=buttons=pressed=0;
                assert(DialogueSpeed(999)==-1);
                RunText(&task,0);
                if(speed){
                    RunText(&task,10);RunText(&task,120);
                    assert(task.kind!=HANDLE_OVER);
                    if(!language && speed!=255)assert(q.wait==speed);
                    pressed=1;RunText(&task,121);pressed=0;
                }
                assert(task.kind==HANDLE_OVER);
                if(language)assert(visibleNow==46);
                else assert(q.pos==24);
                ReaderClear();assert(DialogueSpeed(123)==-1);
            }
            state.delay=Original;
            puts("PASS click-to-finish and Instant in both languages at all five settings");
        }
        ++rows;
    }
    assert(letter && voiced && rows==40647);
    printf("PASS %u native timing comparisons (%u with cue tracks), skip and F7 continuity\n",rows,voiced);
}
