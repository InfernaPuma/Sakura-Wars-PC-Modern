"""Check the committed source tree without reading untracked player files."""
from pathlib import Path
import re
import subprocess

root = Path(__file__).resolve().parent
names = subprocess.check_output(["git", "ls-files", "-z"], cwd=root).decode().split("\0")
files = {root / n for n in names if n}
allowed = {".cs", ".cpp", ".h", ".py", ".md", ".yml", ".txt"}
images = {"docs/images/" + n + ".png" for n in ("reading", "dialogue", "display", "controller", "engine")}
errors = []
for p in sorted(files):
    name = p.relative_to(root).as_posix()
    if p.is_symlink() or not p.is_file():
        errors.append("Missing file or link " + name)
        continue
    if name in {"docs/images/english.webp","docs/images/japanese.webp"}:
        head=p.read_bytes()[:12]
        if head[:4]!=b"RIFF" or head[8:]!=b"WEBP":
            errors.append("Bad screenshot " + name)
        continue
    if name in images:
        if not p.read_bytes().startswith(b"\x89PNG\r\n\x1a\n"):
            errors.append("Bad image " + name)
        continue
    if p.parent == root / "translations" and p.suffix == ".tsv":
        continue
    if p.suffix not in allowed and name not in {"EngineChanges/edits.json", "LICENSE", "SHA256SUMS", ".gitattributes", ".gitignore"}:
        errors.append("Unexpected file " + name)
    if any(part.lower() in {"data","engine","save","play","shots","backups","build","dist","movie","macro","source","sakura1","sakura2","sakura3"} for part in p.relative_to(root).parts[:-1]):
        errors.append("Private or obsolete directory " + name)
    body = p.read_text(encoding="utf-8")
    if "\0" in body or body.startswith("MZ"):
        errors.append("Unexpected binary " + name)
    if p.suffix == ".md":
        for link in re.findall(r"\]\(([^)]+)\)", body):
            if link.startswith(("https://", "http://", "#")):
                continue
            target = (p.parent / link.split("#")[0]).resolve()
            if target not in files:
                errors.append(name + " links to missing file " + link)
entries = (root / "SHA256SUMS").read_text().splitlines()
expected = {p.relative_to(root).as_posix() for p in files} - {"SHA256SUMS"}
if len(entries) != len(expected) or {line[66:] for line in entries} != expected:
    errors.append("Refresh SHA256SUMS to match the source tree")
if errors:
    raise SystemExit("\n".join(errors))
print("Checked", len(files), "tracked files and local Markdown references")
