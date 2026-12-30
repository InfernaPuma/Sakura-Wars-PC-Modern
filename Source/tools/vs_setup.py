"""Load a 32-bit MSVC target without sending the user's environment to the log."""
import json, os, subprocess, sys
from pathlib import Path

KEEP=set(('PATH INCLUDE LIB LIBPATH SYSTEMROOT SYSTEMDRIVE WINDIR TMP TEMP COMSPEC PATHEXT VSLANG '
          'VSINSTALLDIR VCINSTALLDIR VCTOOLSINSTALLDIR WINDOWSSDKDIR WINDOWSSDKVERSION '
          'UNIVERSALCRTSDKDIR UCRTVERSION PROGRAMFILES PROGRAMFILES(X86) PROGRAMDATA LOCALAPPDATA '
          'USERPROFILE NUMBER_OF_PROCESSORS PROCESSOR_ARCHITECTURE VSCMD_ARG_TGT_ARCH').split())

def filtered(environ):
    return {k.upper():v for k,v in environ.items() if k.upper() in KEEP}

def find(env,key,item):
    for part in env.get(key,'').split(';'):
        if part.strip('" '):
            test=Path(part.strip('" '))/item
            if test.is_file(): return test

def missing(env):
    checks={'PATH':['cl.exe','link.exe','rc.exe'],'INCLUDE':['windows.h','stdio.h','vector','ddraw.h'],
            'LIB':['kernel32.lib','libcmt.lib','libucrt.lib','dxguid.lib','legacy_stdio_definitions.lib']}
    bad=[item for key,items in checks.items() for item in items if not find(env,key,item)]
    if env.get('VSCMD_ARG_TGT_ARCH','x86').lower()!='x86': bad.append('x86 target')
    return bad

def versions(folder):
    if not folder.is_dir(): return []
    return sorted((d for d in folder.iterdir() if d.is_dir() and all(n.isdigit() for n in d.name.split('.'))),
                  key=lambda d:tuple(map(int,d.name.split('.'))),reverse=True)

def sdk_locations():
    import winreg
    for view in (winreg.KEY_WOW64_32KEY,winreg.KEY_WOW64_64KEY):
        try:
            with winreg.OpenKey(winreg.HKEY_LOCAL_MACHINE,r'SOFTWARE\Microsoft\Windows Kits\Installed Roots',0,winreg.KEY_READ|view) as k:
                yield Path(winreg.QueryValueEx(k,'KitsRoot10')[0])
        except OSError: pass
    yield Path(os.environ.get('ProgramFiles(x86)',r'C:\Program Files (x86)'))/'Windows Kits/10'

def direct(vs,roots):
    # Prefer a complete installed pair. Do not mix SDK headers and libraries across versions.
    for vc in versions(vs/'VC/Tools/MSVC'):
        for host in ('Hostx64','Hostx86'):
            compiler=vc/'bin'/host/'x86'
            if not (compiler/'cl.exe').is_file() or not (compiler/'link.exe').is_file(): continue
            for sdk in roots:
                for inc in versions(sdk/'Include'):
                    lib=sdk/'Lib'/inc.name
                    for arch in ('x64','x86'):
                        rc=sdk/'bin'/inc.name/arch
                        if not (rc/'rc.exe').is_file(): continue
                        env=filtered(os.environ)
                        env.update(PATH=';'.join(map(str,[compiler,rc,Path(env['SYSTEMROOT'])/'System32',env['SYSTEMROOT']])),
                                   INCLUDE=';'.join(map(str,[vc/'include',inc/'ucrt',inc/'shared',inc/'um',inc/'winrt'])),
                                   LIB=';'.join(map(str,[vc/'lib/x86',lib/'ucrt/x86',lib/'um/x86'])),
                                   VSCMD_ARG_TGT_ARCH='x86')
                        bad=missing(env)
                        if not bad:
                            print('Using installed MSVC',vc.name,host,'x86 and SDK',inc.name,flush=True)
                            return env
                        print('Incomplete toolset:',', '.join(bad),flush=True)

def load(vs):
    folder=vs/'VC/Auxiliary/Build'
    for bat,arch in [(folder/'vcvarsall.bat','x86'),(folder/'vcvarsall.bat','amd64_x86'),
                     (vs/'Common7/Tools/VsDevCmd.bat','-arch=x86 -host_arch=amd64')]:
        print('Checking',bat,arch,flush=True)
        if not bat.is_file():
            print('Batch file missing.',flush=True)
            continue
        extra=dict(os.environ,SAKURA_BATCH=str(bat),SAKURA_ARCH=arch,SAKURA_PY=sys.executable)
        cmd=Path(os.environ['SYSTEMROOT'])/'System32/cmd.exe'
        result=subprocess.run([str(cmd),'/d','/v:off','/c','vs_setup.cmd'],cwd=Path(__file__).resolve().parent,
                              env=extra,stdout=subprocess.PIPE)
        if result.returncode:
            print('Visual Studio initialization exited with',result.returncode,flush=True)
            continue
        try: env=filtered(json.loads(result.stdout))
        except (ValueError,AttributeError):
            print('Could not read compiler paths.',flush=True)
            continue
        bad=missing(env)
        if not bad: return env
        print('Missing:',', '.join(bad),flush=True)
    print('Trying direct MSVC and Windows SDK discovery.',flush=True)
    env=direct(vs,list(dict.fromkeys(sdk_locations())))
    if env: return env
    sys.exit('No complete x86 toolchain found. In Visual Studio Installer check MSVC v143 x64/x86 build tools and a Windows 10 or 11 SDK. See messages above.')

if __name__=='__main__':
    print(json.dumps(filtered(os.environ),ensure_ascii=True))
