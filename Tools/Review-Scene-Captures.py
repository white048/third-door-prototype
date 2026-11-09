"""Check native captures for missing/blank frames; this does not judge art quality."""
import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path

from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[1]
PREVIEW = ROOT / "Builds/Constructivist-v13"
ASSEMBLY = PREVIEW / "TheThirdDoor_Data/Managed/Assembly-CSharp.dll"
SHOTS = {
    "room": "v13-office-tour-cn/62-room--1.png",
    "dated_original": "v13-office-paper-cn/60-desk-0-1.png",
    "cleared_work_bay": "v13-office-room-en/60-desk-1-1.png",
    "partial_desk_inventory": "v13-office-partial-en/61-desk-read-1-partial-0.png",
    "direct_call": "v13-office-task-cn/60-desk-0-2.png",
    "desk_ending": "v13-office-room-en/51-reply-ending.png",
}


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def main():
    records = []
    for label, relative in SHOTS.items():
        path = PREVIEW / "QA" / relative
        if path.stat().st_mtime < ASSEMBLY.stat().st_mtime:
            raise RuntimeError(f"Stale capture: {relative}")
        with Image.open(path) as source:
            source.verify()
        with Image.open(path) as source:
            frame = source.convert("RGB")
            spread = sum(ImageStat.Stat(frame).stddev) / 3
            luma = frame.convert("L").histogram()
            black_fraction = sum(luma[:4]) / (frame.width * frame.height)
            if frame.size != (1600, 900) or spread < 15 or black_fraction > 0.95:
                raise RuntimeError(f"Unexpected/blank frame: {relative}")
            records.append({
                "view": label,
                "capture": str(path.relative_to(ROOT)).replace("\\", "/"),
                "size": list(frame.size),
                "rgbStdDevMean": round(spread, 3),
                "nearBlackFraction": round(black_fraction, 5),
                "sha256": sha256(path),
            })
    result = {
        "version": "13.0",
        "dateUTC": datetime.now(timezone.utc).isoformat(),
        "assemblySHA256": sha256(ASSEMBLY),
        "status": "Passed",
        "method": "Decode actual PNG files, require current assembly timestamps and expected dimensions; reject near-black or flat frames. Selected captures also inspected visually. This is not an art-quality or gameplay rating.",
        "captures": records,
    }
    target = ROOT / "Documentation/Scene-captures-v13.json"
    target.write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"SCENE CAPTURES / PASS / {len(records)} current rendered views")


if __name__ == "__main__":
    main()
