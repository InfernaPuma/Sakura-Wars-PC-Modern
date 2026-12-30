"""Sakura PC Modern 3.3. No writes to the selected legacy installation."""
import hashlib, json, shutil, subprocess, sys, tempfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SRC = ROOT / 'Source'
GAME = ROOT / 'Play'
BIN = SRC / 'build/bin/ADVcore.exe'
from Source.tools.icon_source import verify
MODES = ('Window', 'Borderless fullscreen')
FILTERS = ('Sharp integer', 'Fit screen', 'Smooth')
STYLES = ('Original', 'High contrast', 'Black without shadow')
SCALES = ['auto'] + [str(i) for i in range(1,9)]
def identify(p):
    data = p.read_bytes()
    def flag(name):
        return (name+'\0').encode('utf-16le') in data
    if not data.startswith(b'MZ') or not all(flag(x) for x in ('-nopad','-english','-scale','-fullscreen','-dir')):
        raise ValueError('No matching RePort launch options found. The old DVD program cannot use these settings.')
    return flag('-dialogue-style')
def prepare(folder):
    if GAME.exists():
        raise ValueError('Play already exists. To switch installations, close the game and rename Play first.')
    if folder.resolve() in GAME.resolve().parents:
        raise ValueError('Extract this kit outside the game folder first.')
    items = []
    for row in (SRC/'config/files.txt').read_text(encoding='utf8').splitlines():
        if not row or row.startswith('#'): continue
        md5,size,rel = row.split(maxsplit=2)
        rel = Path(*rel.split('\\'))
        if rel.is_absolute() or '..' in rel.parts or rel.parts[0] not in ('SAKURA1','SAKURA2','SAKURA3','MOVIE','SAVE','MACRO'):
            raise ValueError(str(rel))
        source = folder/rel
        if rel.parts[0]=='SAVE': continue
        if not source.is_file() or source.stat().st_size!=int(size):
            raise ValueError(f'Missing or wrong size: {source}. Select a complete game with MOVIE.')
        items.append((source,rel,md5))
    if not (folder/'SAVE'/'INDEX.DAT').is_file(): raise ValueError('Missing SAVE/INDEX.DAT')
    with tempfile.TemporaryDirectory(dir=ROOT) as temp:
        stage = Path(temp)/'Play'
        for source,rel,md5 in items:
            target=stage/rel
            target.parent.mkdir(parents=True,exist_ok=True)
            shutil.copyfile(source,target)
            if hashlib.md5(target.read_bytes()).hexdigest()!=md5:
                raise ValueError(f'Data differs from the DVD release: {rel}.')
        shutil.copytree(folder/'SAVE',stage/'SAVE',copy_function=shutil.copyfile,
                        ignore=shutil.ignore_patterns('*.dll','*.exe','*.cmd','*.bat'))
        stage.rename(GAME)
def settings(old,mode,scale,filt,pad,zone,lang):
    assert mode in MODES and scale in SCALES and filt in FILTERS
    assert 10<=zone<=90 and lang in ('english','japanese')
    values=dict(fullscreen=MODES.index(mode),scale=scale,integer=int(filt==FILTERS[0]),
                smooth=int(filt==FILTERS[2]),remember_window=0,pad=int(pad),
                pad_dead_zone=zone,language=lang)
    lines=[line for line in old.splitlines() if line.partition('=')[0].strip().lower() not in values]
    return '\r\n'.join(lines+[f'{k} = {v}' for k,v in values.items()])+'\r\n'
def play(exe,style,*options):
    custom=identify(exe)
    if style and not custom: raise ValueError('Extra dialogue styles require the included source build. Choose Original.')
    ini=GAME/'SAVE/port.ini'
    if not ini.parent.is_dir(): raise ValueError('Copy game data first.')
    old=ini.read_bytes() if ini.exists() else None
    if old is not None and not (ini.parent/'port.ini.original').exists():
        shutil.copyfile(ini,ini.parent/'port.ini.original')
    data=settings((old or b'').decode('latin1'),*options).encode('latin1')
    tmp=ini.with_suffix('.new')
    tmp.write_bytes(data)
    tmp.replace(ini)
    args=[str(exe),'-dir',str(GAME)]
    if custom: args += ['-dialogue-style',str(style)]
    try: return subprocess.Popen(args,cwd=GAME)
    except OSError:
        if old is None: ini.unlink()
        else: ini.write_bytes(old)
        raise
def find_tools():
    from Source.tools.configure import find_vs
    try:
        vs=find_vs(None)
    except SystemExit as error:
        raise ValueError('Install Visual Studio 2022 Build Tools with Desktop development with C++, x86 MSVC and a Windows SDK.\n'+str(error))
    return vs

def build(p):
    verify(p)
    vs=find_tools()
    with (ROOT/'Build.log').open('wb') as log:
        for cmd in ([sys.executable,'tools/configure.py','--orig',str(p),'--vs',str(vs),'--toolchain','msvc'],
                    [sys.executable,'tools/direct.py']):
            if subprocess.call(cmd,cwd=SRC,stdout=log,stderr=subprocess.STDOUT):
                tail=(ROOT/'Build.log').read_bytes().decode('mbcs',errors='replace').strip().splitlines()
                reason=tail[-1][:300] if tail else 'The tool returned no message.'
                raise ValueError(reason+'\n\nSee Build.log beside Start.cmd for details.')
    if not identify(BIN): raise ValueError('Missing style option in build.')

def setup(folder):
    if folder.resolve() in GAME.resolve().parents or folder.resolve()==GAME.resolve():
        raise ValueError('Use a separate kit folder outside the game installation.')
    if GAME.exists():
        raise ValueError('Play already exists. To keep your saves, use Play or Rebuild. To start over rename the existing Play folder first.')
    for name in ['MACRO','MOVIE','SAKURA1','SAKURA2','SAKURA3','SAVE']:
        if not (folder/name).is_dir(): raise ValueError('Missing '+name+'. Choose the complete installation on your PC.')
    if shutil.disk_usage(ROOT).free < 2*1024**3:
        raise ValueError('Free at least 2 GiB on the kit drive first.')
    source=ROOT/'ADVcore.exe'
    if not source.is_file(): source=folder/'ADVcore.exe'
    build(source)
    prepare(folder)
    return BIN
def gui():
    import tkinter as tk
    from tkinter import ttk, filedialog, messagebox
    from concurrent.futures import ThreadPoolExecutor
    root=tk.Tk()
    root.title('Sakura Wars   /   Modern 3.3')
    box=ttk.Frame(root,padding=20)
    box.pack(fill='both',expand=True)
    box.columnconfigure(1,weight=1)
    pool=ThreadPoolExecutor(1)
    state={'exe':BIN if BIN.is_file() else None,'game':None,'busy':False}
    status=tk.StringVar()
    def refresh():
        status.set('Program   '+str(state['exe'] or 'Click Set up game and select your Sakura1 folder')+
                   '\nGame data   '+('Ready in Play' if (GAME/'SAVE/INDEX.DAT').is_file() else 'Waiting for setup'))
    def quit_app():
        if not state['busy']: root.destroy()
    root.protocol('WM_DELETE_WINDOW',quit_app)
    def run(job,success):
        state['busy']=True
        for b in buttons: b.state(['disabled'])
        status.set('Working... Please leave this window open.')
        f=pool.submit(job)
        def check():
            if not f.done(): root.after(150,check); return
            try: success(f.result())
            except Exception as e: messagebox.showerror('Sakura Wars',str(e))
            state['busy']=False
            for b in buttons: b.state(['!disabled'])
            refresh()
        check()
    def selected(p):
        state['exe']=p
        messagebox.showinfo('Ready','Setup complete. Click Play to start the separate copy.')
    def install():
        initial=Path(r'C:\Program Files (x86)\SEGA\Sakura1')
        folder=filedialog.askdirectory(title='Select your installed Sakura1 folder',initialdir=str(initial if initial.is_dir() else ROOT))
        if folder:
            run(lambda:setup(Path(folder)),selected)
            status.set('Building the program and checking your files. This may take several minutes. See Build.log for compiler output.')
    def rebuild():
        if not (GAME/'SAVE/INDEX.DAT').is_file():
            return messagebox.showinfo('First run','Use Set up game first.')
        p=filedialog.askopenfilename(title='Select the installed ADVcore.exe for its icon',filetypes=[('Program','*.exe')])
        if p: run(lambda:build(Path(p)),lambda _:selected(BIN))
    def guide():
        import os
        os.startfile(str(ROOT/'README.txt'))
    profile=ROOT/'Preferences.json'
    def launch():
        if not state['exe'] or not (GAME/'SAVE/INDEX.DAT').is_file(): return messagebox.showinfo('Program','Click Set up game first.')
        args=(state['exe'],style.current(),mode.get(),scale.get(),filt.get(),pad.get(),int(zone.get()),lang.get())
        profile.write_text(json.dumps(args[1:]),encoding="utf8")
        def session():
            result=play(*args).wait()
            if result: raise ValueError(f'Game exited with code {result}.')
        run(session,lambda _:None)
        status.set('Waiting for the game to close. Alt+Enter switches display mode.')
    ttk.Label(box,text='Sakura Wars   /   PC',font=('Segoe UI',17,'bold')).grid(row=0,column=0,columnspan=2,sticky='w')
    ttk.Label(box,textvariable=status,wraplength=495).grid(row=1,column=0,columnspan=2,sticky='w',pady=12)
    bar=ttk.Frame(box)
    bar.grid(row=2,column=0,columnspan=2,sticky='w',pady=(0,12))
    buttons=[]
    for label,handler in [('Set up game',install),('Rebuild',rebuild),('Instructions',guide)]:
        b=ttk.Button(bar,text=label,command=handler)
        b.pack(side='left',padx=(0,6))
        buttons.append(b)
    def field(row,label,choices,index=0):
        ttk.Label(box,text=label).grid(row=row,column=0,sticky='w',pady=5,padx=(0,24))
        widget=ttk.Combobox(box,values=choices,state='readonly',width=27)
        widget.grid(row=row,column=1,sticky='ew')
        widget.current(index)
        return widget
    mode=field(3,'Display',MODES)
    scale=field(4,'Window multiplier (640 x 480)',SCALES)
    filt=field(5,'Scaling',FILTERS)
    style=field(6,'Dialogue and choices',STYLES)
    lang=field(7,'RePort menu language',['english','japanese'])
    zone=field(8,'Stick dead zone (%)',list(range(10,91,5)),8)
    pad=tk.BooleanVar(value=True)
    if profile.exists():
        try:
            st,mo,sc,fi,pa,zo,la=json.loads(profile.read_text(encoding="utf8"))
            if st in range(3) and mo in MODES and sc in SCALES and fi in FILTERS and zo in range(10,91,5) and la in ('english','japanese'):
                style.current(st)
                mode.set(mo)
                scale.set(sc)
                filt.set(fi)
                pad.set(bool(pa))
                zone.set(str(zo))
                lang.set(la)
        except (ValueError,TypeError,OSError): pass
    ttk.Checkbutton(box,text='Use controller (XInput or Windows joystick)',variable=pad).grid(row=9,columnspan=2,sticky='w',pady=10)
    start=ttk.Button(box,text='Play',command=launch)
    start.grid(row=10,columnspan=2,sticky='ew',ipady=6)
    buttons.append(start)
    refresh()
    root.mainloop()
    pool.shutdown()
if __name__=='__main__': gui()
