// Linux stub for exercising the Win32 layout loop. No pixels are rendered.
#include <vector>
using HDC=int;
using HGDIOBJ=int;
using HFONT=int;
struct RECT {int left,top,right,bottom;};
struct SIZE {int cx,cy;};
struct TEXTMETRICW {int tmHeight;};
enum {FW_BOLD,FW_NORMAL,FALSE,SHIFTJIS_CHARSET,DEFAULT_CHARSET,OUT_DEFAULT_PRECIS,CLIP_DEFAULT_PRECIS,
    NONANTIALIASED_QUALITY,DEFAULT_PITCH,ETO_OPAQUE,TRANSPARENT};
int sakuraFace=0,sakuraBold=0;
struct Palette { unsigned ink,shadow; } sakuraDialogue={0,0xc0c0c0};
int SaveDC(int){return 1;}
void RestoreDC(int,int){}
void IntersectClipRect(int,int,int,int,int){}
template<class... Args> int CreateFontW(int size,Args...){return size;}
int px=0;
int SelectObject(int,int font){int prev=px;px=font;return prev;}
void DeleteObject(int){}
bool GetTextMetricsW(int,TEXTMETRICW* t){t->tmHeight=px;return true;}
int lstrlenW(const wchar_t* p){int n=0;while(p[n])n++;return n;}
int advance(wchar_t c){return c>0x2fff?px:((c==' '?3:6)*px+5)/10;}
bool GetTextExtentExPointW(int,const wchar_t* t,int n,int width,int* take,void*,SIZE* s){
    s->cx=0;*take=0;
    while(*take<n && s->cx+advance(t[*take])<=width){s->cx+=advance(t[*take]);++*take;}
    return true;
}
bool GetTextExtentPoint32W(int,const wchar_t* t,int n,SIZE* s){
    s->cx=0;while(n--)s->cx+=advance(*t++);return true;
}
void SetBkColor(int,int){}
void SetBkMode(int,int){}
void SetTextColor(int,int){}
RECT clip;
struct ABC {int abcA;unsigned abcB;int abcC;};
bool GetCharABCWidthsW(int,int c,int,ABC* a){
    a->abcA=1;a->abcB=(c=='i' || c=='l')?px/6:px*5/12;return true;
}
std::vector<wchar_t> drawn;
std::vector<int> tops;
void ExtTextOutW(int,int x,int y,int,RECT* r,const wchar_t* t,int n,int* dx){
    if(r){clip=*r;tops.clear();return;}
    assert(y>=clip.top-2 && y+px<=clip.bottom+2);
    tops.push_back(y);
    for(int k=0;k<n;k++){assert(x>=clip.left-2 && x<clip.right+2);x+=dx[k];}
    drawn.insert(drawn.end(),t,t+n);
}
