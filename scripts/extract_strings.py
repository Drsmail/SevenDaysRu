"""Extract EN and ZH localization string tables from the game into JSON.

Reusable both locally and in future CI workflows.
Usage:
    python scripts/extract_strings.py --game-dir "Y:\\SteamLibrary\\steamapps\\common\\我与你共度的七日\\game"
"""

import argparse
import json
import os
import re
import sys
from pathlib import Path

import UnityPy


def read_game_dir_from_props(repo_root: Path) -> str | None:
    props = repo_root / "Directory.Build.props"
    if not props.exists():
        return None
    text = props.read_text(encoding="utf-8", errors="ignore")
    m = re.search(r"<GameDir>([^<]+)</GameDir>", text)
    return m.group(1).strip() if m else None


def load_string_table(bundle_path: Path) -> list[tuple[str, str]]:
    env = UnityPy.load(str(bundle_path))
    rows: list[tuple[str, str]] = []
    for obj in env.objects:
        if obj.type.name == "MonoBehaviour":
            tree = obj.read_typetree()
            if "m_TableData" in tree:
                for item in tree["m_TableData"]:
                    rows.append((str(item.get("m_Id", "")), item.get("m_Localized", "")))
    return rows


def main() -> int:
    repo_root = Path(__file__).resolve().parent.parent
    default_game_dir = os.environ.get("GAME_DIR") or read_game_dir_from_props(repo_root)

    parser = argparse.ArgumentParser(description="Extract Unity Localization string tables (EN + ZH).")
    parser.add_argument("--game-dir", default=default_game_dir, help="Path to the game folder (containing ..._Data)")
    parser.add_argument(
        "--out",
        default=str(repo_root / "translations" / "source_en_zh.json"),
        help="Output JSON path",
    )
    args = parser.parse_args()

    if not args.game_dir:
        print("Error: pass --game-dir, set GAME_DIR, or configure Directory.Build.props", file=sys.stderr)
        return 1

    aa_dir = (
        Path(args.game_dir)
        / "The seven days i spent with you_Data"
        / "StreamingAssets"
        / "aa"
        / "StandaloneWindows64"
    )
    en_bundle = aa_dir / "localization-string-tables-english(en)_assets_all.bundle"
    zh_bundle = aa_dir / "localization-string-tables-chinese(simplified)(zh)_assets_all.bundle"

    if not en_bundle.exists():
        print(f"Error: EN bundle not found at {en_bundle}", file=sys.stderr)
        return 1

    en_rows = load_string_table(en_bundle)
    zh_map = dict(load_string_table(zh_bundle)) if zh_bundle.exists() else {}

    result = [
        {"id": row_id, "en": en_text, "zh": zh_map.get(row_id, "")}
        for row_id, en_text in en_rows
    ]

    out_path = Path(args.out)
    out_path.parent.mkdir(parents=True, exist_ok=True)
    out_path.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"Extracted {len(result)} strings -> {out_path}")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
