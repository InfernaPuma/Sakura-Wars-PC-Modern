"""Upgrade a clean v3.3.0 Source tree in a disposable build directory."""
import hashlib
import json
import sys
from pathlib import Path

def digest(text):
    return hashlib.sha256(text.encode("utf-8")).hexdigest()

def apply(root):
    here = Path(__file__).resolve().parent
    edits = json.loads((here / "edits.json").read_text(encoding="utf-8"))
    ready = {}
    for name, (before, after, replacements) in edits.items():
        path = root / name
        original = path.read_text(encoding="utf-8") if path.exists() else ""
        if digest(original) != before:
            raise ValueError("Unexpected source revision in " + name)
        lines = original.splitlines(keepends=True)
        for first, end, new in reversed(replacements):
            lines[first:end] = new
        text = "".join(lines)
        if digest(text) != after:
            raise ValueError("Could not verify modifications to " + name)
        ready[path] = text
    ready[root / "port/MenuEnglish.h"] = (here / "MenuEnglish.h").read_text(encoding="utf-8")
    ready[root / "port/Reader.h"] = (here / "Reader.h").read_text(encoding="utf-8")
    ready[root / "port/ModernDisplay.h"] = (here / "ModernDisplay.h").read_text(encoding="utf-8")
    for path, text in ready.items():
        path.write_bytes(text.encode("utf-8"))
    print("Verified and applied PC Modern display, input and build changes.")

if __name__ == "__main__":
    apply(Path(sys.argv[1]))
