"""Build the configured x86 MSVC target using Python's standard library."""
from pathlib import Path
import json, os, shutil, subprocess, sys
import configure as cfg

def plan():
    objects=[]
    for folder,pattern,prefix,flags in [
        ('game/src','*.cpp','',cfg.GAME+cfg.OPT['o2']),
        ('port','*.cpp','port_',cfg.PORT+['/O2']),
        ('port','*.c','port_',cfg.PORT+['/O2'])]:
        for src in sorted(Path(folder).glob(pattern)):
            if not prefix and src.name in cfg.REPLACED: continue
            obj='build/obj/'+prefix+src.stem+'.obj'
            objects.append(obj)
            yield 'cl', cfg.COMMON+cfg.CHARSET+flags+['/Fo'+obj,src.as_posix()],obj
    yield 'rc',['/nologo','/c932','/Ibuild/res','/fobuild/res/advcore.res','game/res/advcore.rc'],'build/res/advcore.res'
    yield 'canon',objects,None
    linked=[s.replace('build/obj/','build/canon/') for s in objects]
    linked+=['build/canon/_layout.obj','build/canon/_narrow.obj','build/res/advcore.res']
    yield 'link',linked,'build/bin/ADVcore.exe'

def main():
    os.chdir(cfg.ROOT)
    env=json.loads(Path('build/env.json').read_text(encoding='utf8'))
    paths={k.upper():v for k,v in env.items()}['PATH']
    tools={}
    for name in ['cl','rc','link']:
        tools[name]=shutil.which(name+'.exe',path=paths)
        if not tools[name]:
            sys.exit('Missing '+name+'.exe. Install '+('a Windows SDK' if name=='rc' else 'MSVC x86/x64 tools')+' in Visual Studio Installer.')
    for d in ('obj','canon','bin','res'): (Path('build')/d).mkdir(exist_ok=True)
    jobs=list(plan())
    for i,(name,args,target) in enumerate(jobs,1):
        print(f'[{i}/{len(jobs)}] {name} {target or "object layout"}',flush=True)
        if name=='canon':
            Path('build/objects.rsp').write_text('\n'.join(args),encoding='ascii')
            cmd=[sys.executable,'tools/canon.py','config/symbols.json','build/canon','@build/objects.rsp','--report','build/canon.txt']
        elif name=='link':
            Path('build/link.rsp').write_text('\n'.join(args+cfg.LIBS),encoding='ascii')
            cmd=[tools[name],*cfg.LINK,'/OUT:'+target,'/PDB:build/bin/ADVcore.pdb','/MAP:build/ADVcore.map','@build/link.rsp']
        else:
            cmd=[tools[name],*args]
        result=subprocess.run(cmd,env=None if name=='canon' else env)
        if result.returncode:
            sys.exit(f'Build stopped at {name} ({target or "object layout"}). See the messages above.')
        if target and not Path(target).is_file(): sys.exit('Missing output '+target)
    print('Build completed.',flush=True)

if __name__=='__main__': main()
