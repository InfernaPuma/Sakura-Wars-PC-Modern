// English scene files retain the original id directory and timing section.
// The ordinary game loader resolves each line. F7 loads the same record
// number from the other scene file only when a second language is needed.
#pragma once
namespace Reader {
struct Ref {unsigned scene,index,id; bool english;};
struct Line {wchar_t jp[513],en[513]; Ref ref; bool choice;};
enum { Original=255 };
struct State {
    bool native,mapped;
    char source[2050];
    unsigned units,steps[513];
    unsigned mode,delay,lips,head,size,back,start,reviewStart,reviewCount;
    Ref scene;
    const char* bound;
    Line log[256];
    bool switched,bilingual,active,prior,refresh,english;
    unsigned long long current;
    int surface;
    HWND window;
};
static State state;
static void load(){
    static bool attempted=false;
    if(attempted)return;
    attempted=true;state.delay=Original;
    FILE* f=fopen("Story.cfg","rb");
    if(!f)return;
    unsigned char b[6]={};
    if(fread(b,1,6,f)==6 && !memcmp(b,"SW3",3) && b[3]<3 && (b[4]<=100 || b[4]==Original) && b[5]>=1 && b[5]<=4){
        state.bilingual=b[3]!=0;state.mode=b[3]==1;state.delay=b[4];state.lips=b[5];
    }
    fclose(f);
}
static unsigned word(const unsigned char* p){return 256u*p[0]+p[1];}
static bool tagged(const char* p){return p && p[0]==1 && p[1]=='E';}
static bool other(Ref r,char* out){
    if(!r.index || r.index>32767)return false;
    char path[96];
    snprintf(path,sizeof(path),"%s/%02u%02uTBL.BIN",r.english?"MACRO":"MACRO_EN",r.scene>>8,r.scene&255);
    FILE* f=fopen(path,"rb");
    if(!f)return false;
    unsigned char b[4];bool ok=false;
    if(fread(b,1,4,f)==4){
        unsigned count=word(b),tail=word(b+2)*2;
        if(r.index*2<count && !fseek(f,r.index*4,SEEK_SET) && fread(b,1,4,f)==4 && word(b)==r.id){
            unsigned at=2*(count+word(b+2))+4;
            if(at<tail && !fseek(f,at,SEEK_SET)){
                unsigned n=tail-at;if(n>2050)n=2050;
                size_t got=fread(out,1,n,f);
                ok=got && *out && memchr(out,0,got) && (r.english?!tagged(out):tagged(out));
            }
        }
    }
    fclose(f);return ok;
}
static void decode(Line& row,const char* p){
    bool en=tagged(p);
    wchar_t* dest=en?row.en:row.jp;
    if(!MultiByteToWideChar(en?65001:932,MB_ERR_INVALID_CHARS,p+(en?2:0),-1,dest,513))dest[0]=0;
    // A literal backslash-n in the English TSV marks a deliberate line break.
    if(en)for(unsigned i=0;dest[i];++i){
        if((dest[i]=='\\' && dest[i+1]=='n') || (dest[i]=='$' && dest[i+1]=='$')){
            dest[i]='\n';dest[++i]=' ';
        }
    }
    // Only the temporary Unicode rendering copy needs the soft breaks removed.
    if(!en)for(unsigned i=0;dest[i];++i)if(dest[i]=='$' && dest[i+1]=='$'){
        dest[i]=' ';dest[i+1]=' ';++i;
    }
}
static void alternate(Line& row){
    if((state.mode && !*row.en)||(!state.mode && !*row.jp)){
        char b[2050];
        if(other(row.ref,b))decode(row,b);
    }
}
static Line& line(){return state.log[(state.head+255-state.back)%256];}
static void show(const char* text,bool choice){
    load();
    state.switched=false;state.refresh=false;state.active=false;state.prior=false;state.current=0;state.back=0;
    if(!text || !*text)return;
    Line& row=state.log[state.head];memset(&row,0,sizeof(row));
    row.choice=choice;
    if(text==state.bound)row.ref=state.scene;
    decode(row,text);
    if(row.ref.index && row.ref.english!=(state.mode!=0))alternate(row);
    if(!*row.jp && !*row.en)return;
    state.head=(state.head+1)%256;
    if(state.size<256)++state.size;
    state.active=true;
}
static void key(WPARAM k){
    load();
    if(k==VK_F7){
        if(!state.bilingual)return;
        state.mode^=1;
        state.switched=true;
    }
    if(!state.active || !state.surface || (line().choice && !state.back))return;
    if(k==VK_PRIOR && state.back+1<state.size)++state.back;
    if(k==VK_NEXT && state.back)--state.back;
    if(k==VK_END)state.back=0;
    state.reviewCount=0;state.refresh=true;
}
}
extern "C" const char* StoryFolder(unsigned scene){
    using namespace Reader;
    load();state.bound=nullptr;state.scene={scene,0,0,state.mode!=0};
    return state.mode?"MACRO_EN\\":"MACRO\\";
}
extern "C" void StoryRecord(const char* text,unsigned index,unsigned id){
    Reader::state.bound=text;Reader::state.scene.index=index;Reader::state.scene.id=id;
}
extern "C" void StoryReset(){Reader::state.bound=nullptr;Reader::state.scene={};}
extern "C" void ReaderMessage(const char* t,int id){
    using namespace Reader;
    state.native=false;show(t,false);state.surface=id;
    state.english=state.active && !!*line().en && (state.mode || tagged(t));
}
extern "C" char* ChoiceStructure(char* text){
    // The original choice parser requires double-byte option labels.
    // Retain its positions and hit targets even for unseparated English drafts.
    if(!Reader::tagged(text))return text;
    static char jp[2050];
    if(Reader::other(Reader::state.scene,jp))return jp;
    static char missing[]="\x81\x48";
    return missing;
}
extern "C" void ReaderClear(){Reader::state.active=false;Reader::state.current=0;Reader::state.prior=false;}
extern "C" int ReaderChoice(const char* t,int frames){
    Reader::show(t,true);Reader::state.surface=0;
    int m=Reader::state.lips;
    return frames>0 && m>1 && frames<=60000/m ? frames*m : frames;
}
extern "C" void ReaderIdentify(unsigned scene,unsigned id){
    using namespace Reader;
    if(!state.active)return;
    unsigned long long h=14695981039346656037ULL;
    h=(h^state.scene.scene)*1099511628211ULL;
    h=(h^state.scene.index)*1099511628211ULL;
    state.current=h^((unsigned long long)scene<<32)^id;
    FILE *f=fopen("ReaderSeen.dat","rb");
    if(!f)return;
    unsigned long long x;
    for(unsigned i=0;i<100000 && fread(&x,sizeof(x),1,f)==1;++i)if(x==state.current){state.prior=true;break;}
    fclose(f);
}
extern "C" void ReaderRead(){
    using namespace Reader;
    if(!state.current || state.prior)return;
    FILE *f=fopen("ReaderSeen.dat","ab");
    if(f){fwrite(&state.current,sizeof(state.current),1,f);fclose(f);}
}
extern "C" int ReaderSkip(){
    using namespace Reader;
    return state.active && state.prior && !state.back && state.window &&
        GetForegroundWindow()==state.window && (GetAsyncKeyState(VK_F8)&0x8000);
}

extern "C" int NativeWindow(int,const wchar_t*,unsigned,int);
// The native text task owns a copy of the Japanese bytes and the unchanged
// lip track. Its position, waits, punctuation and skip logic stay in game units.
extern "C" const char* OriginalSource(const char* text){
    using namespace Reader;
    state.native=false;state.mapped=false;
    if(!state.active || state.delay!=Original || !state.bilingual)return text;
    Line& row=line();
    if(!row.ref.index || row.choice)return text;
    if(tagged(text)){
        if(!other(row.ref,state.source))return text;
        text=state.source;
        decode(row,text);
    }
    unsigned bytes=0;
    while(text[bytes] && bytes<=1024)++bytes;
    if(!bytes || bytes>1024 || bytes%2)return text;
    state.units=bytes/2;
    state.steps[0]=0;
    for(unsigned i=0;i<state.units;++i){
        bool br=text[i*2]=='$' && text[i*2+1]=='$';
        state.steps[i+1]=state.steps[i]+(br?0:1);
    }
    state.native=state.steps[state.units]!=0;
    state.mapped=state.native && state.mode && *row.en;
    return text;
}
// Return -1 for normal Japanese drawing, 0 for a line break, 1 for a native beat.
extern "C" int OriginalGlyph(int id,unsigned pos){
    using namespace Reader;
    if(!state.native || !state.active || id!=state.surface || !state.mapped || !pos || pos/2>state.units)return -1;
    unsigned i=pos/2;
    if(state.steps[i]==state.steps[i-1])return 0;
    Line& row=state.log[(state.head+255)%256];
    const wchar_t* shown=state.mode && *row.en?row.en:row.jp;
    unsigned len=lstrlenW(shown),total=state.steps[state.units];
    unsigned n=state.steps[i]*len/total;
    if(!n && len)n=1;
    if(n<len && shown[n-1]>=0xd800 && shown[n-1]<=0xdbff)++n;
    if(!NativeWindow(id,shown,n,-1)){
        state.refresh=true;state.reviewCount=0;
    }
    return 1;
}
static unsigned RevealCount(const wchar_t* text,unsigned len,unsigned elapsed,unsigned delay){
    unsigned n=!delay || elapsed/delay>=len?len:1+elapsed/delay;
    if(n<len && text[n-1]>=0xd800 && text[n-1]<=0xdbff)++n;
    return n;
}
// Limit confirm-to-finish to the active message, never a choice or another text task.
extern "C" int DialogueSpeed(int id){
    using namespace Reader;
    return state.active && id && id==state.surface && !state.back && !line().choice ? (int)state.delay : -1;
}
extern "C" int NativeTick(int id,const char* text,unsigned now,unsigned* pos,int fast){
    using namespace Reader;
    if(!state.active || !id || id!=state.surface)return -1;
    if(state.native){
        if(state.switched && !state.back){
            Line& current=line();
            alternate(current);
            state.switched=state.refresh=false;
            if(*current.en && *current.jp){
                state.mapped=true;
                OriginalGlyph(id,*pos);
            }
        }
        return -1;
    }
    // Start a fresh reveal on language changes. Japanese byte offsets are not UTF-16 offsets.
    if(state.switched && !state.back){
        Line& current=line();
        alternate(current);
        const wchar_t* target=state.mode?current.en:current.jp;
        if(*target){
            state.english=true;
            *pos=0;
        }
        state.switched=state.refresh=false;
    }
    if(!state.english)return -1;
    Line& row=state.log[(state.head+255)%256];
    const wchar_t* shown=(!state.mode && *row.jp)?row.jp:row.en;
    if(!*shown)return -1;
    if(!*pos)state.start=now;
    unsigned len=0;while(shown[len])++len;
    unsigned n=RevealCount(shown,len,now-state.start,fast?0:(state.delay==Original?25:state.delay));
    if(n!=*pos && !NativeWindow(id,shown,n,-1)){
        state.english=false;*pos=0;return tagged(text)?0:-1;
    }
    *pos=n;
    return n<len;
}
extern "C" int NativeReview(){
    using namespace Reader;
    if(!state.active || !state.surface)return 0;
    if(state.refresh){
        Line& row=line();alternate(row);
        const wchar_t* s=(state.mode || !*row.jp) && *row.en?row.en:row.jp;
        wchar_t buf[513]={};int k=0;
        for(int i=0;s[i] && k<512;++i){
            if(s[i]=='$' && s[i+1]=='$'){++i;buf[k++]=' ';}
            else buf[k++]=s[i];
        }
        unsigned n=k;
        if(state.switched && !state.back && state.delay && state.delay!=Original){
            unsigned now=GetTickCount();
            if(!state.reviewCount)state.reviewStart=now;
            n=RevealCount(buf,k,now-state.reviewStart,state.delay);
        }
        if(n!=state.reviewCount && NativeWindow(state.surface,buf,n,-1)){
            state.reviewCount=n;
            if(n==(unsigned)k)state.refresh=state.switched=false;
        }
    }
    return state.back!=0;
}
// A fixed-speed F7 redraw can still be revealing after the native task has ended.
extern "C" int FinishReview(int pressed){
    using namespace Reader;
    if(!pressed || !state.switched || !state.refresh || state.back ||
       !state.delay || state.delay==Original || DialogueSpeed(state.surface)<0)return 0;
    state.switched=false;
    NativeReview();
    return 1;
}
extern "C" int NativeOption(int id,int item,int count,int y){
    using namespace Reader;
    if(!state.active || !state.mode || !line().choice || count<1 || count>3)return 0;
    const wchar_t* p=line().en;
    wchar_t parts[3][513]={};int row=0,n=0;
    for(;*p;++p){
        if(p[0]==' ' && p[1]==' ' && p[2]=='/' && p[3]==' ' && p[4]==' '){
            if(!n || ++row>=count)return 0;
            p+=4;n=0;
        }else parts[row][n++]=*p;
    }
    if(!n || row+1!=count || item<0 || item>=count)return 0;
    return NativeWindow(id,parts[item],512,y);
}
#ifndef READER_TEST
// Draw only into CDdrawWindow's original sprite and clip to its text rectangle.
extern "C" int PaintNative(HDC dc,int x,int y,int width,int height,const wchar_t* text,unsigned visible,int option){
    bool choice=option>=0;
    if(choice){if(option+24>height)return 0;y+=option;height=24;}
    if(width<40 || height<16)return 0;
    RECT area={x,y,x+width,y+height};
    int saved=SaveDC(dc);
    if(!saved)return 0;
    IntersectClipRect(dc,area.left,area.top,area.right,area.bottom);
    const wchar_t* faces[]={L"MS Gothic",L"MS Mincho",L"Yu Gothic",L"Meiryo"};
    const wchar_t* face=faces[sakuraFace>=0 && sakuraFace<4?sakuraFace:0];
    unsigned edge=(sakuraDialogue.shadow>>24)^0xa0;
    int radius=edge==2?2:1;
    int usable=width-radius;
    int success=0,total=lstrlenW(text);
    if(total>512){RestoreDC(dc,saved);return 0;}
    // MS Gothic has fixed cells. Keep the glyphs but remove surplus side bearings.
    for(int size=24;size>=7;--size){
        HFONT font=CreateFontW(size,sakuraFace?0:size/2,0,0,sakuraBold?FW_BOLD:500,FALSE,FALSE,FALSE,
            sakuraFace?DEFAULT_CHARSET:SHIFTJIS_CHARSET,OUT_DEFAULT_PRECIS,CLIP_DEFAULT_PRECIS,
            NONANTIALIASED_QUALITY,sakuraFace?DEFAULT_PITCH:49,face);
        if(!font)continue;
        HGDIOBJ old=SelectObject(dc,font);
        TEXTMETRICW tm={};
        bool fits=GetTextMetricsW(dc,&tm)!=0 && tm.tmHeight<=height;
        int stride=tm.tmHeight,lines=0;
        int start[12],length[12],extent[12],advance[513]={},offset[513]={},dx[513]={};
        for(int k=0;fits && k<total;++k){
            wchar_t c=text[k];
            ABC abc={};SIZE dim={};
            if(c=='\n')continue;
            if(c==' ')advance[k]=(size+2)/4;
            else if(!sakuraFace && c>32 && c<127 && GetCharABCWidthsW(dc,c,c,&abc)){
                offset[k]=1-abc.abcA;advance[k]=abc.abcB+2;
            }else{
                int units=(c>=0xd800 && c<=0xdbff && k+1<total)?2:1;
                fits=GetTextExtentPoint32W(dc,text+k,units,&dim)!=0;
                advance[k]=dim.cx;
                k+=units-1;
            }
        }
        for(int k=0;k<total;++k)dx[k]=advance[k]+offset[k+1]-offset[k];
        int i=0;
        while(fits && i<total){
            if(lines>=12 || (lines+1)*stride>height){fits=false;break;}
            int end=i,br=-1,comma=-1,pixels=0;
            while(end<total && text[end]!='\n' && pixels+advance[end]<=usable){
                if(text[end]==' '){
                    br=end;
                    if(end>i && text[end-1]==',' && pixels>usable/3)comma=end;
                }
                pixels+=advance[end++];
            }
            // Prefer a natural clause break if the remainder fits on the next line.
            if(!choice && comma>i && (lines+2)*stride<=height && pixels>usable*4/5){
                int rest=0;
                for(int k=comma+1;k<total && text[k]!='\n';++k)rest+=advance[k];
                if(rest<=usable && rest>usable/3)end=comma;
            }
            if(end<total && text[end]!='\n' && text[end]!=' ' && br>i)end=br;
            if(end==i && text[i]!='\n'){fits=false;break;}
            start[lines]=i;length[lines]=end-i;extent[lines]=0;
            while(i<end)extent[lines]+=advance[i++];
            ++lines;
            while(text[i]==' ')++i;
            if(text[i]=='\n'){++i;while(text[i]==' ')++i;}
        }
        if(fits && lines){
            SetBkColor(dc,0x00ffff00);
            ExtTextOutW(dc,x,y,ETO_OPAQUE,&area,L"",0,NULL);
            SetBkMode(dc,TRANSPARENT);
            for(int j=0;j<lines;++j){
                if((unsigned)start[j]>=visible)break;
                int len=length[j];if(start[j]+len>(int)visible)len=(int)visible-start[j];
                int left=x+(choice?(width-extent[j])/2:0)+offset[start[j]];
                int top=y+(choice?(height-tm.tmHeight)/2:j*stride);
                const wchar_t* ptr=text+start[j];
                SetTextColor(dc,sakuraDialogue.shadow&0xffffff);
                if(edge==1 || edge==2){
                    for(int a=-radius;a<=radius;++a)for(int b=-radius;b<=radius;++b)
                        if((a||b) && a*a+b*b<=radius*radius+1)ExtTextOutW(dc,left+a,top+b,0,NULL,ptr,len,dx+start[j]);
                }else if((sakuraDialogue.shadow&0xffffff)!=0xffff00)
                    ExtTextOutW(dc,left+1,top+1,0,NULL,ptr,len,dx+start[j]);
                SetTextColor(dc,sakuraDialogue.ink);
                ExtTextOutW(dc,left,top,0,NULL,ptr,len,dx+start[j]);
            }
            success=1;
        }
        SelectObject(dc,old);DeleteObject(font);
        if(success)break;
    }
    RestoreDC(dc,saved);return success;
}
#endif
