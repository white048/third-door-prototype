"""Verify native picture and audio exports without assigning an art-quality score."""
import hashlib
import json
import math
import struct
import wave
from datetime import datetime, timezone
from pathlib import Path

from PIL import Image, ImageStat

ROOT = Path(__file__).resolve().parents[1]
PREVIEW = ROOT / "Builds/Constructivist-v16"
ASSEMBLY = PREVIEW / "TheThirdDoor_Data/Managed/Assembly-CSharp.dll"
SHOTS = {
    "ContactCopy-v16": ("v16-office-task-contact-gap-en/61-desk-read-1-before-supplement.png", (1600, 900)),
    "OrderQuestion-v16": ("v16-office-misorder-room-cn/60-desk-1-pushback-0.png", (1600, 900)),
    "EditionQuestion-v16": ("v16-office-misorder-room-cn/60-desk-1-pushback-1.png", (1600, 900)),
    "QuestionWords-v16": ("v16-office-misorder-room-reverse-en/61-desk-read-0-pushback-0.png", (1600, 900)),
    "PartialReply-v16": ("v16-office-partial-reverse-cn/60-desk-0-before-supplement.png", (1600, 900)),
    "CompletedReply-v16": ("v16-office-partial-reverse-cn/60-desk-0-after-supplement.png", (1600, 900)),
    "RememberedReply-v16": ("v16-office-partial-reverse-cn/60-desk-0-1.png", (1600, 900)),
    "TaskQuestion-v16": ("v16-office-task-en/60-desk-1-assigned-1.png", (1600, 900)),
    "PencilMemory-v16": ("v16-office-pencil-reply-cn/60-desk-1-1.png", (1600, 900)),
    "MemoryWords-v16": ("v16-office-partial-aspect-en/61-desk-read-1-after-supplement.png", (1280, 960)),
}


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def current(path):
    if path.stat().st_mtime < ASSEMBLY.stat().st_mtime:
        raise RuntimeError(f"Stale export: {path}")


def main():
    pictures, sounds = [], []
    for label, (relative, expected_size) in SHOTS.items():
        path = PREVIEW / "QA" / relative
        current(path)
        with Image.open(path) as source:
            source.verify()
        with Image.open(path) as source:
            frame = source.convert("RGB")
            spread = sum(ImageStat.Stat(frame).stddev) / 3
            dark = sum(frame.convert("L").histogram()[:4]) / (frame.width * frame.height)
            if frame.size != expected_size or spread < 15 or dark > .95:
                raise RuntimeError(f"Unexpected or blank frame: {relative}")
            pictures.append(dict(view=label, capture=relative, size=list(frame.size), rgbStdDevMean=round(spread, 3), nearBlackFraction=round(dark, 5), sha256=sha256(path)))
    for name in ("desk-paper", "desk-clip", "desk-pencil"):
        path = PREVIEW / "QA/v16-office-tour-cn" / (name + ".wav")
        current(path)
        with wave.open(str(path), "rb") as source:
            assert source.getnchannels() == 1 and source.getsampwidth() == 2 and source.getframerate() == 22050
            samples = struct.unpack("<" + "h" * source.getnframes(), source.readframes(source.getnframes()))
            rms = math.sqrt(sum((x / 32768) ** 2 for x in samples) / len(samples))
            peak = max(abs(x) / 32768 for x in samples)
            assert rms > .003 and peak < .9 and abs(samples[0]) < 33 and abs(samples[-1]) < 33
            sounds.append(dict(sound=name, frames=len(samples), sampleRate=22050, rms=round(rms, 5), peak=round(peak, 5), sha256=sha256(path)))
    result = dict(version="16.0", dateUTC=datetime.now(timezone.utc).isoformat(), assemblySHA256=sha256(ASSEMBLY), status="Passed", method="Decode current native captures; reject flat or near-black frames. Decode actual runtime clip exports; check signal, peak and endpoints. Selected pictures inspected visually. These checks do not measure perceived mix quality or enjoyment.", captures=pictures, audio=sounds)
    (ROOT / "Documentation/Scene-captures-v16.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"SCENE EXPORTS / PASS / {len(pictures)} views / {len(sounds)} runtime sound clips")


if __name__ == "__main__":
    main()
