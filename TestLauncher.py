import itertools, tempfile, hashlib
from pathlib import Path
from unittest.mock import patch
import Sakura as s
def reject(fn,*args):
    try: fn(*args)
    except ValueError: return
    raise AssertionError('expected refusal')
def test():
    old='volume = 65\r\n; comment\r\nPAD = 1\r\n'
    for opt in itertools.product(s.MODES,s.SCALES,s.FILTERS,[True,False],[10,50,90],['english','japanese']):
        data=s.settings(old,*opt)
        assert s.settings(data,*opt)==data
        assert 'volume = 65' in data and '; comment' in data
        assert 'pad = '+str(int(opt[3])) in data and 'PAD =' not in data
        assert 'fullscreen = '+str(s.MODES.index(opt[0])) in data
    with tempfile.TemporaryDirectory() as tmp:
        root=Path(tmp)
        src=root/'Source'
        dst=root/'Play'
        folder=root/'Original'
        (src/'config').mkdir(parents=True)
        (folder/'SAVE').mkdir(parents=True)
        (folder/'MOVIE').mkdir()
        (folder/'SAVE/INDEX.DAT').write_bytes(b'save')
        (folder/'SAVE/port.ini').write_bytes(old.encode())
        (src/'config/files.txt').write_text(hashlib.md5(b'good').hexdigest()+' 4 MOVIE\\a.mpg\n')
        exe=root/'Mock.bin'
        exe.write_bytes(b'MZ')
        reject(s.verify,exe)
        reject(s.identify,exe)
        with patch.multiple(s,ROOT=root,SRC=src,GAME=dst):
            reject(s.prepare,folder)
            (folder/'MOVIE/a.mpg').write_bytes(b'fail')
            reject(s.prepare,folder)
            assert not dst.exists()
            (folder/'MOVIE/a.mpg').write_bytes(b'good')
            s.prepare(folder)
            reject(s.prepare,folder)
            assert (dst/'SAVE/INDEX.DAT').read_bytes()==b'save'
            exe.write_bytes(b'MZ'+'-dir\0-scale\0-fullscreen\0-nopad\0-english\0'.encode('utf-16le'))
            reject(s.play,exe,1,*opt)
            exe.write_bytes(exe.read_bytes()+'-dialogue-style\0'.encode('utf-16le'))
            with patch('Sakura.subprocess.Popen') as start:
                s.play(exe,2,*opt)
                start.assert_called_once_with([str(exe),'-dir',str(dst),'-dialogue-style','2'],cwd=dst)
            assert (dst/'SAVE/port.ini.original').read_bytes()==old.encode()
            assert (folder/'SAVE/port.ini').read_bytes()==old.encode()
    print('648 profiles and file and launch tests passed')
if __name__=='__main__': test()
