#pragma once
// Final-frame filtering avoids blending keyed sprite transparency into text.
namespace Modern {
using Pixel = unsigned short;
inline Pixel mix(Pixel a,Pixel b){
    return Pixel((a&b)+(((a^b)&0xf7de)>>1));
}
inline Pixel shade(Pixel a,int effect,bool odd,bool right){
    if(!effect)return a;
    if(odd)a=mix(a,Pixel((a&0xf7de)>>1));
    if(effect==2){
        Pixel mask=right?0x07e0:0xf81f;
        a=mix(a,mix(a,Pixel(a&mask)));
    }
    return a;
}
inline void render(const Pixel* src,Pixel* out,int w,int h,bool smooth,int effect){
    for(int y=0;y<h;y++){
        const Pixel *row=src+y*w,*above=y?row-w:row,*below=y+1<h?row+w:row;
        Pixel* dest=out+4*y*w;
        for(int x=0;x<w;x++,dest+=2){
            Pixel p=row[x],l=x?row[x-1]:p,r=x+1<w?row[x+1]:p,t=above[x],b=below[x];
            bool edge=smooth && l!=r && t!=b;
            dest[0]=shade(edge&&l==t?mix(p,l):p,effect,false,false);
            dest[1]=shade(edge&&r==t?mix(p,r):p,effect,false,true);
            dest[2*w]=shade(edge&&l==b?mix(p,l):p,effect,true,false);
            dest[2*w+1]=shade(edge&&r==b?mix(p,r):p,effect,true,true);
        }
    }
}
inline void mapButtons(unsigned char* buttons,const int* mapping){
    unsigned char original[14];
    for(int i=0;i<14;i++)original[i]=buttons[i];
    for(int i=0;i<14;i++){
        int n=mapping[i];
        buttons[i]=(n>=0 && n<14)?original[n]:0;
    }
}
// Sample a narrow strip inside the game frame. Average before stretching so
// lettering and faces are never mirrored into the margins. RGB565 in, BGRX out.
inline void ambient(const Pixel* src,unsigned* out,int side){
    unsigned samples[32][3]={};
    bool vertical=side<2;
    for(int i=0;i<32;i++){
        for(int j=0;j<8;j++)for(int k=0;k<8;k++){
            int along=(i*8+j)*(vertical?480:640)/256;
            int depth=k*4+2;
            int x=vertical?(side?639-depth:depth):along;
            int y=vertical?along:(side==3?479-depth:depth);
            Pixel c=src[y*640+x];
            samples[i][0]+=(c>>11)*8;
            samples[i][1]+=((c>>5)&63)*4;
            samples[i][2]+=(c&31)*8;
        }
    }
    for(int i=0;i<32;i++){
        unsigned rgb[3]={};
        for(int offset=-4;offset<=4;offset++){
            int n=i+offset;
            if(n<0)n=0;
            if(n>31)n=31;
            int weight=5-(offset<0?-offset:offset);
            for(int c=0;c<3;c++)rgb[c]+=samples[n][c]*weight;
        }
        for(int j=0;j<16;j++){
            unsigned gain=64-2*j;
            unsigned r=rgb[0]*gain/160000,g=rgb[1]*gain/160000,b=rgb[2]*gain/160000;
            int across=(side%2)?j:15-j;
            out[vertical?i*16+across:across*32+i]=(r<<16)|(g<<8)|b;
        }
    }
}
inline void fit(int cw,int ch,int aspect,bool integer,bool quarters,int& w,int& h){
    if(aspect==4 || aspect==5){
        // Smart fit tolerates at most 5 percent aspect difference in either direction.
        long long x=3LL*cw,y=4LL*ch;
        if(aspect==4 && x*100<=y*105 && y*100<=x*105){w=cw;h=ch;return;}
        integer=false;quarters=false;
    }
    int base=aspect==1?768:aspect==2?854:640;
    if(aspect==3){w=cw;h=ch;return;}
    int unit=quarters?4:1;
    int n=cw*unit/base;
    if(n>ch*unit/480)n=ch*unit/480;
    if(n>0 && (quarters||integer)){w=n*base/unit;h=n*480/unit;return;}
    w=cw;h=cw*480/base;
    if(h>ch){h=ch;w=h*base/480;}
    if(!w)w=1;
    if(!h)h=1;
}
}
extern int modernAspect,modernEffect,modernAA,modernMap[14];
