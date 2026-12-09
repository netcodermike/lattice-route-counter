from pathlib import Path
from tempfile import TemporaryDirectory
import json
import subprocess
import sys

root = Path(__file__).resolve().parent
spec = json.loads((root / "check.json").read_text(encoding="utf-8"))
command = [sys.executable if item == "{python}" else item for item in spec["command"]]
result = subprocess.run([*command, "sample.json"], cwd=root, check=True, capture_output=True, text=True)
report = json.loads(result.stdout)
assert all(report[key] == value for key, value in spec["expected"].items()), report
invalid = subprocess.run([*command, "check.json"], cwd=root, capture_output=True, text=True)
assert invalid.returncode == 2 and invalid.stderr, "Malformed input was accepted"

def run_case(values, *, error=None):
    with TemporaryDirectory() as directory:
        path = Path(directory) / "case.json"
        path.write_text(json.dumps(values), encoding="utf-8")
        result = subprocess.run([*command, str(path)], cwd=root, capture_output=True, text=True, timeout=30)
    if error is not None:
        assert result.returncode == 2 and error in result.stderr, result
        return None
    assert result.returncode == 0, result
    return json.loads(result.stdout)

directory = subprocess.run([*command, "."], cwd=root, capture_output=True, text=True, timeout=30)
assert directory.returncode == 2 and directory.stderr and "Unhandled exception" not in directory.stderr, directory

from math import comb
result = run_case({"width": 2, "height": 2, "blocked": [[1,0]], "includePath": True})
assert result == {"routes": "3", "blocked": 1, "examplePath": "URRU"}, result
result = run_case({"width": 0, "height": 0, "blocked": [], "includePath": True})
assert result == {"routes": "1", "blocked": 0, "examplePath": ""}, result
result = run_case({"width": 2, "height": 2, "blocked": [[0,0]], "includePath": True})
assert result == {"routes": "0", "blocked": 1, "examplePath": None}, result
result = run_case({"width": 300, "height": 300, "blocked": []})
assert result["routes"] == str(comb(600, 300)), result

print("Sample, invalid input, and regression checks passed.")
