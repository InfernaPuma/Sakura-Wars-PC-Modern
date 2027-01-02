"""Export changed English cells or validate small, keyed contributions."""
import argparse
import hashlib
from pathlib import Path
import re
import unicodedata


def lines(path, header):
    if path.is_symlink() or path.stat().st_size > 16000000:
        raise ValueError("Invalid input size or link")
    data = path.read_text(encoding="utf-8-sig").splitlines()
    if len(data) < 2 or data[0] != header:
        raise ValueError("Expected rows under " + header)
    for i, line in enumerate(data[1:], 2):
        row = line.split("\t")
        if len(row) != len(header.split("\t")) or any(
            unicodedata.category(c) == "Cc" for cell in row for c in cell
        ):
            raise ValueError(f"Malformed row {i}")
        yield row


def catalog(path):
    result = {}
    for _, jp, en, _ in lines(path, "ID\tJapanese\tEnglish\tSource"):
        key = hashlib.sha256(jp.encode("utf-8")).hexdigest()
        if not jp or key in result:
            raise ValueError("Missing or duplicate Japanese key")
        result[key] = en
    return result


def validate(rows):
    keys = set()
    for k, en in rows:
        if not re.fullmatch("[0-9a-f]{64}", k) or k in keys:
            raise ValueError("Bad or duplicate key")
        if not en.strip() or len(en.encode("utf-16-le")) > 1024:
            raise ValueError("Empty or oversized caption")
        keys.add(k)
    if not 1 <= len(keys) <= 100:
        raise ValueError("Submit 1 to 100 edits at a time")
    return keys


def export(before, after, dest):
    a, b = catalog(before), catalog(after)
    if a.keys() != b.keys():
        raise ValueError("The Japanese keys changed")
    edits = [(k, b[k]) for k in b if a[k] != b[k]]
    validate(edits)
    with dest.open("x", encoding="utf-8", newline="\n") as f:
        f.write("Key\tEnglish\n")
        for k, text in edits:
            f.write(k + "\t" + text + "\n")
    print("Exported", len(edits), "edits")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("paths", type=Path, nargs="*")
    args = parser.parse_args()
    if args.paths:
        if len(args.paths) != 3:
            parser.error("Expected before.tsv after.tsv translations/name.tsv")
        export(*args.paths)
    else:
        seen = set()
        for p in sorted(Path(__file__).parent.glob("*.tsv")):
            keys = validate(lines(p, "Key\tEnglish"))
            if seen & keys:
                raise ValueError("Conflicting edits in " + p.name)
            seen |= keys
        print("Validated", len(seen), "unique community changes")
