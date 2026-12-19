"""Time the two versions of the availability check, without UI or connection setup."""
from pathlib import Path
import json
import re
import sqlite3
from statistics import median
from time import perf_counter_ns

ROOT = Path(__file__).resolve().parents[1]
FIND = "SELECT 1 FROM Copy WHERE Id = $copy"
BUSY = "SELECT 1 FROM Loan WHERE CopyId = $copy AND ReturnedOn IS NULL"
BATCH = 4000
ROUNDS = 9


def query_from_source():
    source = (ROOT / "Library.DAL/LibraryStore.cs").read_text(encoding="utf-8")
    return re.search(r'"""\s*(SELECT EXISTS.+?)"""', source, re.S)[1].strip()


def measure():
    db = sqlite3.connect(":memory:")
    db.executescript((ROOT / "Library.DAL/Schema.sql").read_text(encoding="utf-8"))
    combined = query_from_source()

    def before(code):
        if db.execute(FIND, {"copy": code}).fetchone() is None:
            return None
        return db.execute(BUSY, {"copy": code}).fetchone() is not None

    def after(code):
        row = db.execute(combined, {"copy": code}).fetchone()
        return None if row is None else bool(row[0])

    for code, expected in [(101, True), (102, False), (999, None)]:
        assert before(code) is expected and after(code) is expected
    ids = (101, 102) * (BATCH // 2)

    def series(fn):
        t = perf_counter_ns()
        busy = sum(fn(code) for code in ids)
        elapsed = (perf_counter_ns() - t) / 1e6
        assert busy == BATCH // 2
        return elapsed

    series(before)
    series(after)
    samples = {"before": [], "after": []}
    for i in range(ROUNDS):
        for fn in ((before, after) if i % 2 == 0 else (after, before)):
            samples[fn.__name__].append(series(fn))
    plan = [r[3] for r in db.execute("EXPLAIN QUERY PLAN " + combined, {"copy": 102})]
    db.close()
    return dict(sqlite=sqlite3.sqlite_version, rounds=ROUNDS, batch=BATCH,
                before_ms=round(median(samples["before"]), 3),
                after_ms=round(median(samples["after"]), 3),
                samples_ms=samples, plan=plan)


if __name__ == "__main__":
    result = measure()
    dest = ROOT / "artifacts"
    dest.mkdir(exist_ok=True)
    (dest / "profile.json").write_text(json.dumps(result, indent=2))
    print("SQL PROFILE", json.dumps(result))
