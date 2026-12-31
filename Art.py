"""Render the original launcher icon."""
import subprocess
from pathlib import Path
FLOWER="""<g id="petal"><path d="M0 1 C-5 -2 -10 -12 -3 -15 L0 -12 L3 -15 C10 -12 5 -2 0 1Z" fill="currentColor"/><path d="M0 0L-1 -9L2 -3Z" fill="#d55976" opacity=".45"/></g>
<g id="flower">"""+''.join(f'<use xlink:href="#petal" transform="rotate({i*72})"/>' for i in range(5))+"""<circle r="3" fill="#f7bc66"/><circle r="1.5" fill="#923659"/></g>"""
def blossom(x,y,r,a,color):
    return f'<use xlink:href="#flower" color="{color}" transform="translate({x} {y}) rotate({a}) scale({r/15})"/>'
def svg(w,h,art):
    return f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{w}" height="{h}" viewBox="0 0 {w} {h}"><defs>{FLOWER}</defs>{art}</svg>'
def render(folder):
    icon=svg(128,128,'<rect x="3" y="3" width="122" height="122" rx="31" fill="#251e39"/>'+blossom(64,65,50,0,'#ffb7c4'))
    source=folder/'badge.svg'
    source.write_text(icon)
    png=source.with_suffix('.png')
    subprocess.run(['inkscape',source,'--export-filename='+str(png),'--export-dpi=192'],check=True)
    subprocess.run(['convert',png,'-define','icon:auto-resize=128,64,48,32,16',folder/'badge.ico'],check=True)

if __name__=='__main__':render(Path.cwd())
