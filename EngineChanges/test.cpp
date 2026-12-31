#include "ModernDisplay.h"
#include <cassert>
int main(){
 using namespace Modern;
 int w,h;
 fit(1920,1080,0,true,false,w,h);assert(w==1280&&h==960);
 fit(1920,1080,0,false,true,w,h);assert(w==1440&&h==1080);
 fit(1920,1080,1,false,false,w,h);assert(w==1728&&h==1080);
 fit(1366,768,3,true,false,w,h);assert(w==1366&&h==768);
 fit(1756,1368,0,true,false,w,h);assert(w==1280&&h==960);
 fit(1756,1368,4,true,false,w,h);assert(w==1756&&h==1368);
 fit(1756,1368,5,true,false,w,h);assert(w==1756&&h==1317);
 fit(1920,1080,4,true,false,w,h);assert(w==1440&&h==1080);
 fit(1920,1200,5,false,true,w,h);assert(w==1600&&h==1200);
 for(int cw=1;cw<=4096;cw+=13)for(int ch=1;ch<=2160;ch+=7)for(int a=4;a<=5;a++){
     fit(cw,ch,a,true,true,w,h);
     assert(w>0&&h>0&&w<=cw&&h<=ch&&(w==cw||h==ch));
 }
 static Pixel frame[640*480];
 unsigned panel[512];
 for(auto& f:frame)f=65535;
 for(int i=0;i<4;i++){
     ambient(frame,panel,i);
     for(auto v:panel)assert(v!=0 && v<0xffffff);
     assert((panel[0]<panel[511])==(i%2==0));
 }
 unsigned char keys[14]={128,0,0,128};
 int map[]={1,0,3,14,4,5,6,7,8,9,0,11,12,13};
 mapButtons(keys,map);assert(keys[10]&&!keys[0]&&keys[1]&&keys[2]&&!keys[3]);
 Pixel src[9]={0,0,0,0,65535,65535,0,65535,65535}, dest[36];
 render(src,dest,3,3,true,0);assert(dest[14]==0x7bef&&dest[21]==65535);
 render(src,dest,3,3,false,1);assert(dest[14]==65535&&dest[20]<65535);
 render(src,dest,3,3,false,2);assert(dest[14]!=dest[15]);
}
