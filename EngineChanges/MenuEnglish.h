// Included by port/menu.cpp. Localize only whole labels in their original sprite cells.
namespace ClassicUI {
struct Pair {const wchar_t *jp,*en;};
static const Pair labels[]={
    {L"\u6700\u521d\u304b\u3089", L"New Game"},
    {L"\u30aa\u30d7\u30b7\u30e7\u30f3", L"Options"},
    {L"\u30bb\u30fc\u30d6\u306e\u7d9a\u304d\u304b\u3089", L"Continue"},
    {L"\u4e2d\u65ad\u306e\u7d9a\u304d\u304b\u3089", L"Resume"},
    {L"\u5e1d\u5287\u306e\u9577\u3044\u4e00\u65e5", L"A Long Day"},
    {L"\u30b5\u30af\u30e9\u5927\u6226\u7279\u5225\u7248", L"Special Edition"},
    {L"\u30df\u30cb\u30b2\u30fc\u30e0\u30fb\u82b1\u672d", L"Hanafuda"},
    {L"\u30ed\u30fc\u30c9", L"Load"},
    {L"\uff25\uff38\uff29\uff34", L"Back"},
    {L"\u30b2\u30fc\u30e0\u7d42\u4e86", L"Quit Game"},
    {L"\u30ab\u30fc\u30bd\u30eb\u901f\u5ea6", L"Cursor Speed"},
    {L"\u97f3\u58f0", L"Voices"},
    {L"\uff2f\uff2e", L"On"},
    {L"\uff2f\uff26\uff26", L"Off"},
    {L"\u30ad\u30fc\u8a2d\u5b9a", L"Controls"},
    {L"\u30ad\u30fc\u30dc\u30fc\u30c9", L"Keyboard"},
    {L"\u30b2\u30fc\u30e0\u30d1\u30c3\u30c9", L"Gamepad"},
    {L"\u30a2\u30a4\u30c6\u30e0", L"Items"},
    {L"\u30b2\u30fc\u30e0\u3092\u7d42\u4e86\u3057\u307e\u3059\u304b\uff1f", L"Quit the game?"},
    {L"\u306f\u3044", L"Yes"},
    {L"\u3044\u3044\u3048", L"No"},
    {L"\u306a\u3057", L"None"},
    {L"\u6c7a\u5b9a", L"Confirm"},
    {L"\u53d6\u308a\u6d88\u3057", L"Cancel"},
    {L"\u30e1\u30cb\u30e5\u30fc", L"Menu"},
    {L"\u65e9\u9001\u308a", L"Fast Fwd"},
    {L"\u79fb\u52d5", L"Move"},
    {L"\u901a\u5e38\u653b\u6483", L"Attack"},
    {L"\u9632\u5fa1", L"Defend"},
    {L"\u305f\u3081", L"Charge"},
    {L"\u5168\u56f3", L"Map"},
    {L"\u76f8\u8ac7", L"Talk"},
    {L"\u521d\u671f\u8a2d\u5b9a", L"Defaults"},
    {L"\u623b\u308b", L"Back"},
    {L"\u52d5\u4f5c\u306a\u3057", L"No action"},
    {L"\u30ed\u30fc\u30c9\u3059\u308b\u30c7\u30fc\u30bf", L"Load Game"},
    {L"\u30bb\u30fc\u30d6\u3059\u308b\u30c7\u30fc\u30bf", L"Save Game"},
    {L"\u30b3\u30d4\u30fc\u3059\u308b\u30c7\u30fc\u30bf", L"Copy Save"},
    {L"\u6d88\u53bb\u3059\u308b\u30c7\u30fc\u30bf", L"Delete Save"},
    {L"\u3069\u306e\u30c7\u30fc\u30bf\u3078\u30b3\u30d4\u30fc", L"Copy to which slot?"},
    {L"\u30ed\u30fc\u30c9\u3057\u307e\u3059\u304b\uff1f", L"Load this save?"},
    {L"\u30bb\u30fc\u30d6\u3057\u307e\u3059\u304b\uff1f", L"Save here?"},
    {L"\u30b3\u30d4\u30fc\u3057\u307e\u3059\u304b\uff1f", L"Copy this save?"},
    {L"\u6d88\u53bb\u3057\u307e\u3059\u304b\uff1f", L"Delete save?"},
    {L"\u30bb\u30fc\u30d6\u30d5\u30a1\u30a4\u30eb\u304c\u3042\u308a\u307e\u305b\u3093\u3002", L"No save file found."},
    {L"\u8a18\u9332\u3092\u6b63\u3057\u304f\u8aad\u307f\u8fbc\u3081\u307e\u305b\u3093\u3067\u3057\u305f", L"Unable to read the save file."},
    {L"\u30bb\u30fc\u30d6\u304c\u5b8c\u4e86\u3057\u307e\u3057\u305f\u3002", L"Game saved."},
    {L"\u6d88\u53bb\u304c\u5b8c\u4e86\u3057\u307e\u3057\u305f\u3002", L"Save deleted."},
    {L"\u30b3\u30d4\u30fc\u304c\u5b8c\u4e86\u3057\u307e\u3057\u305f\u3002", L"Save copied."},
    {L"\u8a18\u9332\u7121\u3057", L"Empty"},
    {L"\u5e1d\u90fd\u82b1\u306e\u83ef\u6483\u56e3", L"Flower Division"},
    {L"\u6575\u306e\u540d\u306f\u9ed2\u4e4b\u5de3\u4f1a", L"The Black Sanctum"},
    {L"\u30aa\u30ec\u306f\u968a\u9577\u5931\u683c!?", L"Unfit for Command?!"},
    {L"\u66b4\u8d70\uff01\u66b4\u8d70\uff01\u5927\u66b4\u8d70\uff01", L"Out of Control!"},
    {L"\u82b1\u3068\u54b2\u304b\u305b\u3088\uff01\u4e59\u5973\u306e\u610f\u5730\u3067\uff01", L"Bloom with a Maiden's Pride!"},
    {L"\u5e1d\u90fd\u5927\u5d29\u58ca!?", L"Tokyo Falls?!"},
    {L"\u6c7a\u6226\uff01\u3000\u547d\u306e\u9650\u308a\uff01", L"Fight to the Last!"},
    {L"\u5e73\u548c\u306a\u65e5\u3005\u306f\u30c7\u30fc\u30c8\u3060\u3088\uff01", L"A Date in Peacetime"},
    {L"\u73fe\u308c\u305f\u6700\u7d42\u5175\u5668", L"The Ultimate Weapon"},
    {L"\u6700\u5f8c\u306e\u5be9\u5224", L"Final Judgment"},
    {L"\u6700\u7d42\u8a71", L"Finale"},
    {L"\u30b3\u30d4\u30fc", L"Copy"},
    {L"\u6d88\u53bb", L"Delete"},
    {L"\u30ab\u30ca", L"Kana"},
    {L"\u5909\u63db", L"Convert"},
    {L"\u7121\u5909\u63db", L"No Conv"},
    {L"\u6f22\u5b57", L"Kanji"},
    {L"\u7b2c\uff11\u8a71", L"Ep. 1"},
    {L"\uff23\uff24\uff0d\uff11\u306b\u5165\u308c\u63db\u3048\u3066\u304f\u3060\u3055\u3044\u3002", L"Insert disc 1."},
    {L"\u7b2c\uff12\u8a71", L"Ep. 2"},
    {L"\uff23\uff24\uff0d\uff12\u306b\u5165\u308c\u63db\u3048\u3066\u304f\u3060\u3055\u3044\u3002", L"Insert disc 2."},
    {L"\u7b2c\uff13\u8a71", L"Ep. 3"},
    {L"\uff23\uff24\uff0d\uff13\u306b\u5165\u308c\u63db\u3048\u3066\u304f\u3060\u3055\u3044\u3002", L"Insert disc 3."},
    {L"\u7b2c\uff14\u8a71", L"Ep. 4"},
    {L"\uff23\uff24\uff0d\uff14\u306b\u5165\u308c\u63db\u3048\u3066\u304f\u3060\u3055\u3044\u3002", L"Insert disc 4."},
    {L"\u7b2c\uff15\u8a71", L"Ep. 5"},
    {L"\u7b2c\uff16\u8a71", L"Ep. 6"},
    {L"\u7b2c\uff17\u8a71", L"Ep. 7"},
    {L"\u7b2c\uff18\u8a71", L"Ep. 8"},
    {L"\u7b2c\uff19\u8a71", L"Ep. 9"},
};
// Retain the caller's colors, clip and measured width. No changes to hit testing.
static void cell(HDC dc,RECT r,const wchar_t* label,unsigned ink,unsigned shade,unsigned bg,int size){
    SetBkColor(dc,bg);
    ExtTextOutW(dc,0,0,ETO_OPAQUE,&r,L"",0,NULL);
    SetBkMode(dc,TRANSPARENT);
    for(;size>=8;--size){
        HFONT font=CreateFontW(size,0,0,0,size>=30?700:500,0,0,0,SHIFTJIS_CHARSET,
            0,0,NONANTIALIASED_QUALITY,DEFAULT_PITCH,L"MS PGothic");
        if(!font)return;
        HGDIOBJ old=SelectObject(dc,font);
        SIZE dim={};
        int len=lstrlenW(label);
        bool ok=GetTextExtentPoint32W(dc,label,len,&dim) && dim.cx<r.right-r.left && dim.cy<=r.bottom-r.top;
        if(ok){
            int x=r.left+(r.right-r.left-dim.cx)/2,y=r.top+(r.bottom-r.top-dim.cy)/2;
            SetTextColor(dc,shade&0xffffff);
            ExtTextOutW(dc,x+1,y+1,ETO_CLIPPED,&r,label,len,NULL);
            SetTextColor(dc,ink&0xffffff);
            ExtTextOutW(dc,x,y,ETO_CLIPPED,&r,label,len,NULL);
        }
        SelectObject(dc,old);DeleteObject(font);
        if(ok)return;
    }
}
}
extern "C" int ModernLabel(void* raw,const char* s,int x,int y,int w,int h,unsigned ink,unsigned shade){
    if(!g_port.english || !s || w<24 || h<12)return 0;
    wchar_t buf[128];
    int n=MultiByteToWideChar(932,MB_ERR_INVALID_CHARS,s,-1,buf,128);
    if(!n)return 0;
    --n;
    while(n && (buf[n-1]==' ' || buf[n-1]==0x3000))buf[--n]=0;
    wchar_t* key=buf;
    while(*key==' ' || *key==0x3000)++key;
    bool speed=!wcscmp(key,L"\u9045\u30fb\u30fb\u30fb\u30fb\u30fb\u901f");
    const wchar_t* label=NULL;
    for(const auto& p:ClassicUI::labels)if(!wcscmp(key,p.jp)){label=p.en;break;}
    if(!speed && !label)return 0;
    HDC dc=(HDC)raw;
    int saved=SaveDC(dc);if(!saved)return 0;
    if(speed){
        ClassicUI::cell(dc,{x,y,x+60,y+h},L"Slow",ink,shade,0xffff00,h);
        ClassicUI::cell(dc,{x+180,y,x+228,y+h},L"Fast",ink,shade,0xffff00,h);
        // The game redraws the selected dot at its original 24-pixel interval.
        SetTextColor(dc,ink);TextOutW(dc,x+60,y,L"\u30fb\u30fb\u30fb\u30fb\u30fb",5);
    }else ClassicUI::cell(dc,{x,y,x+w,y+h},label,ink,shade,0xffff00,h);
    RestoreDC(dc,saved);return 1;
}
// Modify the decoded scratch image before blitting. Leave the source SPR untouched.
extern "C" void ModernArt(int surface,int page){
    if(!g_port.english)return;
    IDirectDrawSurface* surf=GetSurface(surface);HDC dc;
    if(!surf || surf->GetDC(&dc))return;
    int saved=SaveDC(dc);
    if(saved){
        if(!page)ClassicUI::cell(dc,{139,12,277,51},L"Main Menu",RGB(255,246,217),RGB(87,74,62),0,23);
        else{
            COLORREF bg=GetPixel(dc,15,365);
            if(bg!=CLR_INVALID)ClassicUI::cell(dc,{20,352,110,379},page==1?L"Options":L"Settings",
                RGB(125,70,82),RGB(255,222,225),bg,23);
        }
        RestoreDC(dc,saved);
    }
    surf->ReleaseDC(dc);
}
