"""Run with the existing private 3.6.2 source root as the only argument, before building."""
from pathlib import Path
import sys,shutil
port=Path(sys.argv[1])/'port'
edits={}
for name in ['main','ddraw','dinput','win']:
 p=port/(name+'.cpp')
 s=p.read_text()
 assert 'ModernDisplay.h' not in s
 s='#include "ModernDisplay.h"\n'+s
 if name=='main':
  s=s.replace('int sakuraFace=', 'int modernAspect=0, modernAA=0, modernEffect=0, modernMap[14]={0,1,2,3,4,5,6,7,8,9,10,11,12,13};\nint sakuraFace=')
  pos=s.index('        else if (!wcscmp(args[i], L"-scale")')
  s=s[:pos]+'''        else if (!wcscmp(args[i], L"-aspect") && i+1<count) modernAspect=_wtoi(args[++i]);
        else if (!wcscmp(args[i], L"-effect") && i+1<count) modernEffect=_wtoi(args[++i]);
        else if (!wcscmp(args[i], L"-edge-aa")) modernAA=1;
        else if (!wcscmp(args[i], L"-buttons") && i+1<count) {
            const wchar_t* map=args[++i];
            if (wcslen(map)==14) for(int j=0;j<14;j++) modernMap[j]=map[j]-L'A';
        }
'''+s[pos:]
 if name=='dinput':
  i=s.index('    for (int i = 0; i < 10; ++i) if (s_testPad')
  s=s[:i]+'''    unsigned char buttons[14]={};
    memcpy(buttons,state->rgbButtons,10);
    buttons[10]=(up||state->lY<0x4000)?128:0;
    buttons[11]=(down||state->lY>=0xc000)?128:0;
    buttons[12]=(left||state->lX<0x4000)?128:0;
    buttons[13]=(right||state->lX>=0xc000)?128:0;
    Modern::mapButtons(buttons,modernMap);
    memcpy(state->rgbButtons,buttons,10);
    if(modernMap[10]!=10||modernMap[11]!=11||modernMap[12]!=12||modernMap[13]!=13){
        state->lX=state->lY=0x7fff;
        up=buttons[10]!=0;down=buttons[11]!=0;left=buttons[12]!=0;right=buttons[13]!=0;
    }
'''+s[i:]
 if name=='ddraw':
  a=s.index('    int w = cw, h = cw')
  b=s.index('    SetRect(&r, (cw',a)
  s=s[:a]+'''    int w,h;
    Modern::fit(cw,ch,modernAspect,g_port.integer!=0,sakuraFilter==2,w,h);
'''+s[b:]
  a=s.index('    if (w == GAME_WIDTH && h == GAME_HEIGHT)')
  s=s[:a]+'''    if (modernAspect==4 || modernAspect==5) {
        RECT client;
        GetClientRect(s_window,&client);
        RECT bands[4]={{0,0,r.left,client.bottom},{r.right,0,client.right,client.bottom},
                       {r.left,0,r.right,r.top},{r.left,r.bottom,r.right,client.bottom}};
        for(int band=0;band<4;band++){
            RECT area=bands[band];
            if(area.right<=area.left || area.bottom<=area.top)continue;
            unsigned colors[512];
            Modern::ambient((const Modern::Pixel*)s_primary->bits,colors,band);
            BITMAPINFO backdrop={};
            auto& header=backdrop.bmiHeader;
            header.biSize=sizeof(header);header.biPlanes=1;header.biBitCount=32;
            header.biWidth=band<2?16:32;header.biHeight=band<2?-32:-16;
            SetStretchBltMode(dc,HALFTONE);
            SetBrushOrgEx(dc,0,0,0);
            StretchDIBits(dc,area.left,area.top,area.right-area.left,area.bottom-area.top,
                0,0,header.biWidth,-header.biHeight,colors,&backdrop,DIB_RGB_COLORS,SRCCOPY);
        }
    }
    if (modernAA || modernEffect) {
        static Modern::Pixel pixels[4*GAME_WIDTH*GAME_HEIGHT];
        Modern::render((const Modern::Pixel*)s_primary->bits,pixels,GAME_WIDTH,GAME_HEIGHT,modernAA!=0,modernEffect);
        info=BitmapInfo(2*GAME_WIDTH,2*GAME_HEIGHT);
        bool exact=w%(2*GAME_WIDTH)==0 && h%(2*GAME_HEIGHT)==0;
        SetStretchBltMode(dc,exact || sakuraFilter==1 ? COLORONCOLOR : HALFTONE);
        SetBrushOrgEx(dc,0,0,0);
        StretchDIBits(dc,r.left,r.top,w,h,0,0,2*GAME_WIDTH,2*GAME_HEIGHT,pixels,(BITMAPINFO*)&info,DIB_RGB_COLORS,SRCCOPY);
    } else
'''+s[a:]
  k=s.index('        if (message == WM_KEYDOWN && (wparam == VK_F12')
  s=s[:k]+'''        if(wparam==VK_F9){
            if(message==WM_KEYDOWN && !(lparam & (1<<30))){
                static int initial=modernAspect;
                static int index=0;
                int choices[]={initial,4,5,3};
                int last=modernAspect;
                do {index=(index+1)%4;modernAspect=choices[index];} while(modernAspect==last);
                InvalidateRect(window,0,TRUE);
            }
            return 0;
        }
'''+s[k:]
  s=s.replace('if (message == WM_SYSKEYDOWN && wparam == VK_RETURN && (lparam & (1 << 29)))','if ((message == WM_KEYDOWN && wparam == VK_F10) || (message == WM_SYSKEYDOWN && (wparam==VK_F10 || (wparam == VK_RETURN && (lparam & (1 << 29))))))')
  s=s.replace('    InvalidateRect(s_window, 0, TRUE);\n    RECT client;', '    RedrawWindow(s_window, 0, 0, RDW_INVALIDATE | RDW_ERASE | RDW_UPDATENOW);\n    RECT client;')
 if name=='win':
  s=s.replace('if (name && Installed(name)) {','''static int cached[4]={};
        if(name && !cached[sakuraFace]) cached[sakuraFace]=Installed(name)?1:-1;
        if (name && cached[sakuraFace]>0) {''')
 edits[p]=s
shutil.copyfile(Path(__file__).with_name('ModernDisplay.h'),port/'ModernDisplay.h')
for p,s in edits.items():p.write_text(s)
