"""
Build-time voiceover generation for Discover the Human Body.

Primary engine: Cartesia TTS (needs CARTESIA_API_KEY in the environment).
Fallback: Windows SAPI via pyttsx3 when no key is present.

Output: VR/Assets/Resources/Audio/VoiceOvers/<id>.wav

Usage:
    $env:CARTESIA_API_KEY = "sk_car_..."
    python tools/generate_voiceovers.py            # all clips
    python tools/generate_voiceovers.py heart_aorta # one clip
"""

import json
import os
import struct
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
OUT_DIR = ROOT / "VR" / "Assets" / "Resources" / "Audio" / "VoiceOvers"
OUT_DIR.mkdir(parents=True, exist_ok=True)

VOICE_ID = "47c38ca4-5f35-497b-b1a3-415245fb35e1"
MODEL_ID = "sonic-3.6"
API_VERSION = "2026-08-14"

LINES = [
    ("chapter_digestive",
     "The digestive system. Food spends almost a full day inside this chain of organs. "
     "Most absorption happens in one long, coiled tube, while the liver sits on top and the stomach beside it."),
    ("chapter_heart",
     "The human heart. A closed fist of muscle that beats about one hundred thousand times a day, "
     "pushing roughly five litres of blood through your body every minute."),
    ("digestive_esophagus",
     "The oesophagus. A muscular tube about twenty five centimetres long. "
     "It squeezes swallowed food down to the stomach in waves, so you can swallow even lying down."),
    ("digestive_stomach",
     "The stomach. A J shaped muscular bag that churns food with acid and enzymes into a soupy mixture called chyme. "
     "Its lining renews itself every few days."),
    ("digestive_liver",
     "The liver. The largest internal organ, sitting under the right ribs. It filters toxins, stores sugar, and makes bile. "
     "It is the only human organ that can regrow lost tissue."),
    ("digestive_gallbladder",
     "The gallbladder. A small green sac tucked under the liver. It stores bile until a fatty meal arrives, "
     "then releases it to break fat into droplets."),
    ("digestive_small_intestine",
     "The small intestine. About six metres of folded tube where most digestion finishes. "
     "Its inner wall is covered in villi, giving it the surface area of a studio apartment."),
    ("digestive_large_intestine",
     "The large intestine. The wide frame of colon that surrounds the small intestine. "
     "It reclaims water and salts, and hosts most of your gut bacteria."),
    ("heart_aorta",
     "The aorta. The largest artery in the body, arching out of the left ventricle. "
     "It carries oxygen rich blood to every organ, and it is about two and a half centimetres wide."),
    ("heart_pulmonary_trunk",
     "The pulmonary trunk. It leaves the right ventricle and splits into two pulmonary arteries heading for the lungs. "
     "It is the only artery carrying deoxygenated blood."),
    ("heart_right_atrium",
     "The right atrium. The upper right chamber that collects oxygen poor blood returning from the body. "
     "It holds only about fifty millilitres at a time."),
    ("heart_left_ventricle",
     "The left ventricle. The thick walled lower chamber that drives blood into the aorta and around the whole body. "
     "Its wall is about three times thicker than the right ventricle."),
    ("heart_apex",
     "The apex. The pointed tip of the heart, angled down and to the left. "
     "Doctors listen here for the heartbeat, which is why you feel it on the left side of your chest."),
    ("chapter_skeletal",
     "The skeletal system. Two hundred and six bones, joined at the joints and pulled by muscle. "
     "Nothing in the body moves without them."),
    ("skeletal_skull",
     "The skull. Twenty two bones fused into one shell around the brain, with the face built onto the front. "
     "The lower jaw is the only part that moves."),
    ("skeletal_ribcage",
     "The ribcage. Twelve pairs of ribs curve from the spine to the breastbone, forming a cage around the chest. "
     "It shields the heart and lungs while still letting the chest expand."),
    ("skeletal_spine",
     "The spine. Thirty three vertebrae stacked in an S curve from the skull to the pelvis. "
     "It carries the body upright, lets it bend, and protects the spinal cord."),
    ("skeletal_pelvis",
     "The pelvis. A bowl of fused bones joining the spine to the legs. "
     "It transfers the weight of the upper body into the legs and protects the organs below."),
]


def cartesia(text: str, key: str, out_path: Path) -> None:
    payload = {
        "model_id": MODEL_ID,
        "transcript": text,
        "voice": {"id": VOICE_ID},
        "language": "en",
        "output_format": {"container": "wav", "encoding": "pcm_s16le", "sample_rate": 44100},
        "generation_config": {"speed": 1.0, "emotion": "calm"},
    }
    req = urllib.request.Request(
        "https://api.cartesia.ai/tts/bytes",
        data=json.dumps(payload).encode("utf-8"),
        headers={
            "Authorization": "Bearer " + key,
            "Cartesia-Version": API_VERSION,
            "Content-Type": "application/json",
        },
        method="POST",
    )
    with urllib.request.urlopen(req, timeout=120) as resp:
        audio = resp.read()
    if len(audio) < 1024:
        raise RuntimeError("Cartesia returned only %d bytes" % len(audio))
    out_path.write_bytes(audio)
    fix_wav_header(out_path)


def fix_wav_header(path: Path) -> None:
    """Cartesia streams WAVs with 0xFFFFFFFF sizes; rewrite them for importers."""
    data = bytearray(path.read_bytes())
    if len(data) < 12 or data[0:4] != b"RIFF":
        return
    pos = 12
    while pos + 8 <= len(data):
        chunk = bytes(data[pos:pos + 4])
        size = struct.unpack("<I", data[pos + 4:pos + 8])[0]
        if chunk == b"data":
            struct.pack_into("<I", data, 4, len(data) - 8)
            struct.pack_into("<I", data, pos + 4, len(data) - pos - 8)
            path.write_bytes(bytes(data))
            return
        pos += 8 + size + (size & 1)


def sapi(text: str, out_path: Path) -> None:
    import pyttsx3

    engine = pyttsx3.init()
    voices = engine.getProperty("voices")
    chosen = None
    for pref in ("ZIRA", "HAZEL", "DAVID", "MARK"):
        for v in voices:
            if pref in v.name.upper():
                chosen = v
                break
        if chosen:
            break
    if chosen:
        engine.setProperty("voice", chosen.id)
    engine.setProperty("rate", 150)
    engine.save_to_file(text, str(out_path))
    engine.runAndWait()


def main() -> int:
    key = os.environ.get("CARTESIA_API_KEY", "").strip()
    wanted = set(sys.argv[1:])
    jobs = [(cid, text) for cid, text in LINES if not wanted or cid in wanted]
    if not jobs:
        print("No matching clip ids.")
        return 1

    engine = "cartesia" if key else "sapi (no CARTESIA_API_KEY)"
    print("Engine:", engine, "| clips:", len(jobs))

    failures = []
    for i, (cid, text) in enumerate(jobs, 1):
        out = OUT_DIR / (cid + ".wav")
        for attempt in range(3):
            try:
                if key:
                    cartesia(text, key, out)
                else:
                    sapi(text, out)
                print("[%d/%d] %s -> %.1f KB" % (i, len(jobs), cid, out.stat().st_size / 1024))
                break
            except urllib.error.HTTPError as exc:
                body = exc.read().decode("utf-8", "replace")[:300]
                print("[%d/%d] %s HTTP %s %s" % (i, len(jobs), cid, exc.code, body))
                if exc.code in (401, 403, 422):
                    break
                time.sleep(1.5 + attempt * 1.5)
            except Exception as exc:  # noqa: BLE001
                print("[%d/%d] %s FAILED: %s" % (i, len(jobs), cid, exc))
                time.sleep(1.5 + attempt * 1.5)
        else:
            failures.append(cid)

    if failures:
        print("Failed:", ", ".join(failures))
        return 2
    print("Done.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
