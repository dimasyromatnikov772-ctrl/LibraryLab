"""Read the actual Coverlet counters, including any missed branches."""
import json
import sys
import os
from pathlib import Path
from xml.etree import ElementTree as ET

stage = sys.argv[1]
folder = Path("artifacts", stage)
[report] = folder.glob("*/coverage.cobertura.xml")
root = ET.parse(report).getroot()
test = ET.parse(folder / "tests.trx").find(".//{*}Counters")
passed = int(test.get("passed"))
assert passed > 0 and passed == int(test.get("total"))
assemblies = {p.get("name") for p in root.findall("./packages/package")}
assert assemblies == {"Library.UI", "Library.BLL", "Library.DAL"}, assemblies
stats = {k: int(root.get(k)) for k in (
    "lines-covered", "lines-valid", "branches-covered", "branches-valid")}
print("COVERLET", stage, passed, json.dumps(stats))
for cls in root.findall(".//class"):
    lines = cls.findall("./lines/line")
    missed = [ln.get("number") for ln in lines if int(ln.get("hits")) == 0
              or not ln.get("condition-coverage", "100%").startswith("100%")]
    print(cls.get("name"), len(lines), "missed:", ", ".join(missed) or "-")
with open(os.environ.get("GITHUB_STEP_SUMMARY", "summary.md"), "a") as summary:
    print("###", stage, "·", passed, "tests passed", file=summary)
    for label in ("lines", "branches"):
        hit, total = stats[label + "-covered"], stats[label + "-valid"]
        print(f"- {label}: {hit}/{total} ({hit / total:.2%})", file=summary)
        if stage == "after" and hit != total:
            raise SystemExit(f"Coverage below 100%: {label}")
