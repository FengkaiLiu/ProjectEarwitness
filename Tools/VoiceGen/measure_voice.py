# EARWITNESS — Praat voice-quality measures (via praat-parselmouth) for generated lines.
# jitter (local) = mean |period difference| between consecutive glottal cycles / mean period;
# shimmer (local) = same for peak amplitudes. Standard Praat defaults (pitch 75–500 Hz, period 0.0001–0.02 s, factor 1.3/1.6).
# Used in M3 to check that the AI lines really are "太完美" (lower jitter/shimmer than the honest witnesses); M5 reuses it.
# Usage: python measure_voice.py <wav or dir> [...]   → prints a table; with --json writes <dir>/voice_features.json
import glob
import json
import os
import sys

import parselmouth
from parselmouth.praat import call


def measure(path):
    snd = parselmouth.Sound(path)
    pp = call(snd, "To PointProcess (periodic, cc)", 75, 500)
    pitch = snd.to_pitch(pitch_floor=75, pitch_ceiling=500)
    hnr = call(snd.to_harmonicity_cc(), "Get mean", 0, 0)
    return {
        "jitter_local_pct": call(pp, "Get jitter (local)", 0, 0, 0.0001, 0.02, 1.3) * 100,
        "shimmer_local_pct": call([snd, pp], "Get shimmer (local)", 0, 0, 0.0001, 0.02, 1.3, 1.6) * 100,
        "hnr_db": hnr,
        "f0_mean_hz": call(pitch, "Get mean", 0, 0, "Hertz"),
        "f0_sd_hz": call(pitch, "Get standard deviation", 0, 0, "Hertz"),
    }


if __name__ == "__main__":
    args = [a for a in sys.argv[1:] if a != "--json"]
    files = []
    for a in args:
        files += sorted(glob.glob(os.path.join(a, "*.wav"))) if os.path.isdir(a) else [a]
    rows = {os.path.splitext(os.path.basename(f))[0]: measure(f) for f in files}
    print(f"{'line':12} {'jitter%':>8} {'shimmer%':>9} {'HNR dB':>7} {'F0 Hz':>6} {'F0 sd':>6}")
    for k, r in rows.items():
        print(f"{k:12} {r['jitter_local_pct']:8.2f} {r['shimmer_local_pct']:9.2f} {r['hnr_db']:7.1f} {r['f0_mean_hz']:6.0f} {r['f0_sd_hz']:6.1f}")
    if "--json" in sys.argv and len(args) == 1 and os.path.isdir(args[0]):
        out = os.path.join(args[0], "voice_features.json")
        json.dump({k: {m: round(v, 3) for m, v in r.items()} for k, r in rows.items()}, open(out, "w", encoding="utf-8"), indent=2)
        print("wrote", out)
