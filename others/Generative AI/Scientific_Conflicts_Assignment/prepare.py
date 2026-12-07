import argparse
import json
from pathlib import Path
import re

ROOT = Path(__file__).resolve().parent


def load(path):
    return json.loads(path.read_text(encoding="utf-8"))


def save(path, data):
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--lastname", required=True, help="Your surname")
    args = parser.parse_args()
    name = args.lastname.strip().lower()
    if not re.fullmatch(r"[a-z0-9_-]+", name):
        parser.error("Use letters, numbers, hyphens or underscores.")

    manifest_path = ROOT / "papers/manifest.json"
    manifest = load(manifest_path)
    for i, pair in enumerate(manifest, 1):
        for paper in pair["papers"]:
            if not (ROOT / paper["file"]).is_file():
                raise SystemExit("Missing PDF: " + paper["file"])
        data = load(ROOT / f"inputs/pair{i}.json")
        for key in ("paper_a", "paper_b"):
            if not isinstance(data[key]["text"], str) or not data[key]["text"].strip():
                raise SystemExit(f"Missing source text in pair {i}: {key}")

    for i, pair in enumerate(manifest, 1):
        pair_id = f"{name}-pair{i}"
        pair["pair_id"] = pair_id
        for folder in ("inputs", "gold_labels"):
            path = ROOT / folder / f"pair{i}.json"
            data = load(path)
            data["pair_id"] = pair_id
            save(path, data)
    save(manifest_path, manifest)
    print("All six PDFs and source texts are present. Pair IDs updated.")
    print("Review your gold labels before starting the experiment.")


if __name__ == "__main__":
    main()
