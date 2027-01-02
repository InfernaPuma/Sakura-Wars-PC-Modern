"""Run with the path to a staged engine source tree to audit CP932 label matches."""
import ast
import re
import sys
from pathlib import Path

src = Path(sys.argv[1]) / "game/src"
header = (Path(__file__).resolve().parents[1]/"EngineChanges/MenuEnglish.h").read_text()
pairs = [(ast.literal_eval(jp), ast.literal_eval(en)) for jp, en in
         re.findall(r'\{L("[^"]+"), L("[^"]+")\}', header)]
assert len(dict(pairs)) == len(pairs) and len(pairs) >= 70
original = set()
for suffix in ("434C30", "437650", "4172F0"):
    code = (src / ("text_00" + suffix + ".cpp")).read_text()
    for quoted in re.findall(r'"(?:[^"\\]|\\.)*"', code):
        if not re.search(r'\\[0-7]', quoted):
            continue
        original.add(ast.literal_eval("b"+quoted.replace(r"\?", "?")).decode("cp932").strip(" 　"))
missing = set(dict(pairs)) - original
assert not missing, missing
assert "遅・・・・・速" in original
print("PASS", len(pairs), "distinct CP932 menu translations and cursor speed control")
