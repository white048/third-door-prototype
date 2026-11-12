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
PREVIEW = ROOT / "Builds/Constructivist-v22"
ASSEMBLY = PREVIEW / "TheThirdDoor_Data/Managed/Assembly-CSharp.dll"
SHOTS = {'Waiting-v22': ('v22-office-partial-early-final-en/60-desk-1-after-supplement.png', (1600, 900)), 'ChuanOwn-v22': ('v22-office-partial-early-final-en/60-desk-1-confirmed-2.png', (1600, 900)), 'ChuanAnswer-v22': ('v22-office-partial-early-final-en/90-own-answer-1-confirmed-2.png', (1600, 900)), 'FangOwn-v22': ('v22-office-partial-early-final-en/70-desk-motion-0-confirmed-2.png', (1600, 900)), 'FangAnswer-v22': ('v22-office-partial-early-final-en/90-own-answer-0-confirmed-2.png', (1600, 900)), 'Spoken-v22': ('v22-office-room-quote-cn/60-desk-1-spoken-2.png', (1600, 900)), 'Handoff-v22': ('v22-office-task-handoff-own-en/90-own-answer-1-handoff-own.png', (1600, 900)), 'Reverse-v22': ('v22-office-partial-reverse-early-final-cn/90-own-answer-0-confirmed-2.png', (1280, 960)), 'Continue-v22': ('v22-office-partial-early-final-own-continue-en/93-own-continued.png', (1600, 900)), 'Unsigned-v22': ('v22-office-ending-loop-en/60-desk-0-3.png', (1920, 1080))}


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
        path = PREVIEW / "QA/v22-office-tour-cn" / (name + ".wav")
        current(path)
        with wave.open(str(path), "rb") as source:
            assert source.getnchannels() == 1 and source.getsampwidth() == 2 and source.getframerate() == 22050
            samples = struct.unpack("<" + "h" * source.getnframes(), source.readframes(source.getnframes()))
            rms = math.sqrt(sum((x / 32768) ** 2 for x in samples) / len(samples))
            peak = max(abs(x) / 32768 for x in samples)
            assert rms > .003 and peak < .9 and abs(samples[0]) < 33 and abs(samples[-1]) < 33
            sounds.append(dict(sound=name, frames=len(samples), sampleRate=22050, rms=round(rms, 5), peak=round(peak, 5), sha256=sha256(path)))
    result = dict(version="22.0", dateUTC=datetime.now(timezone.utc).isoformat(), assemblySHA256=sha256(ASSEMBLY), status="Passed", method="Decode current native captures; reject flat or near-black frames. Decode actual runtime clip exports; check signal, peak and endpoints. Selected pictures inspected visually. These checks do not measure perceived mix quality or enjoyment.", captures=pictures, audio=sounds)
    (ROOT / "Documentation/Scene-captures-v22.json").write_text(json.dumps(result, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print(f"SCENE EXPORTS / PASS / {len(pictures)} views / {len(sounds)} runtime sound clips")


if __name__ == "__main__":
    main()
