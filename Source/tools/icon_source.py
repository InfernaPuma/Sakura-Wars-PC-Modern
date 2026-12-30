"""Known executable resources for PC Modern 3.1. Never execute the input."""
from pathlib import Path
import hashlib

REFERENCE = '2a5c088ed987b0fbddaeef54de2c0cca1beb8cbd5922dbe9d5fe5ba07dddd1d9'
DVD = '517da5f8c9bcce26fd1c51369c8d34a9cf1b1fbf99b64b218243a4071e3b5a8c'
INSTALLED = 'af67b519774618a3470b09e1cff76436f741d59f5ab0c310a63135fdcafb6932'
ICON = '2deb499efb913f2387f6e659c1d714341d99228278edfa40b5b503e1a8532ed0'

def verify(path):
    path = Path(path)
    if not path.is_file():
        raise ValueError(f'Missing {path}. Choose the folder containing ADVcore.exe.')
    digest = hashlib.sha256(path.read_bytes()).hexdigest()
    if digest not in (DVD, INSTALLED, REFERENCE):
        raise ValueError(f'Unrecognized icon source: {path}\nSHA-256 {digest}\n'
                         'Keep your game unchanged. You can put your original DVD ADVcore.exe in the kit folder next to Start.cmd.')
    return digest

def check_icon(source_digest, icon):
    if source_digest in (DVD, INSTALLED) and hashlib.sha256(Path(icon).read_bytes()).hexdigest()!=ICON:
        raise ValueError('The extracted icon does not match the verified DVD icon. Stopping.')
