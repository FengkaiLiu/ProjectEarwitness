# EARWITNESS M3 — generate every line in script_m3.json with CosyVoice 3, check it with Whisper, post-process, and
# write a full parameter record (Chunk 7 M3 deliverable: "音频文件 + 生成参数记录").
#
#  - All speakers use inference_instruct2(text, instruct, reference) — the mode Fengkai preferred for the references (B).
#  - 证人 2 and the AI share the SAME reference and mode, so their timbre matches ("一模一样").
#  - Honest witnesses: paralinguistic tags in the text ([breath], [quick_breath], [sigh]) → audible breaths, raw model output.
#  - AI: no tags, and WORLD (pyworld) resynthesis inside each voiced run: F0 smoothed (21 frames), spectral envelope smoothed
#    in time (5 frames), aperiodicity halved → lower jitter/shimmer, higher HNR, intonation kept. That is the "太完美" cue
#    M5's voice analyser shows. Settings chosen by measuring (Praat, measure_voice.py): see docs/TOOL_LOG.md #70.
#  - Every take: fixed seed; Whisper transcript compared with the script; retry with a new seed if it drifts.
# Output: <repo>/Assets/Audio/M3_Voices/<id>.wav (24 kHz mono PCM16), raw takes in <tools>/m3_raw, log in m3_generation_log.json.
# Usage: python gen_m3_lines.py [ids...]   regenerate (all, or only the given ids)
#        python gen_m3_lines.py --repost    redo only trimming/post-processing/measurements from the chosen raw takes
import difflib
import hashlib
import json
import os
import re
import sys
import time
import zlib

import numpy as np

here = os.path.dirname(os.path.abspath(__file__))
project = os.path.abspath(os.path.join(here, "..", ".."))
root = os.environ.get("EARWITNESS_TOOLS_DIR", r"D:\UnityProj\EarwitnessTools")
repo = os.path.join(root, "CosyVoice")
refs = os.path.join(root, "refs")
raw_dir = os.path.join(root, "m3_raw")
out_dir = os.path.join(project, "Assets", "Audio", "M3_Voices")
os.makedirs(raw_dir, exist_ok=True)
os.makedirs(out_dir, exist_ok=True)

os.chdir(repo)
sys.path.insert(0, repo)
sys.path.append(os.path.join(repo, "third_party", "Matcha-TTS"))

import pyworld as pw
import soundfile as sf
import torch
import whisper
from cosyvoice.cli.cosyvoice import AutoModel

MAX_ATTEMPTS = 3
GOOD_ENOUGH = 0.85          # Whisper/script character similarity to accept a take
TARGET_RMS = 0.1            # −20 dBFS
PEAK_LIMIT = 0.89           # −1 dBFS
F0_SMOOTH_FRAMES = 21       # 105 ms moving average of F0 at 5 ms frames (AI only)
SP_SMOOTH_FRAMES = 5        # 25 ms moving average of the spectral envelope (AI only)
AP_SCALE = 0.5              # aperiodicity multiplier in voiced frames (AI only)

script = json.load(open(os.path.join(here, "script_m3.json"), encoding="utf-8"))
REPOST = "--repost" in sys.argv
only = set(a for a in sys.argv[1:] if not a.startswith("--"))   # optional: regenerate only these ids
sys.path.insert(0, here)
from measure_voice import measure   # Praat jitter / shimmer / HNR

if REPOST:
    model = asr = None
    sr = 24000
else:
    model = AutoModel(model_dir="pretrained_models/Fun-CosyVoice3-0.5B")
    sr = model.sample_rate
    asr = whisper.load_model("small", download_root=os.path.join(root, ".whisper"))
DIGITS = str.maketrans("零一二三四五六七八九", "0123456789")


def plain(text):
    text = re.sub(r"\[[a-z_]+\]", "", text).translate(DIGITS)   # Whisper writes 三五九零 as 3590
    return re.sub(r"[\s，。！？、；：…,.!?;:\"'“”‘’（）()]", "", text)


def similarity(a, b):
    return difflib.SequenceMatcher(None, plain(a), plain(b)).ratio()


def sha12(path):
    return hashlib.sha256(open(path, "rb").read()).hexdigest()[:12]


def trim(x, thresh=0.01, pad=0.12):
    idx = np.where(np.abs(x) > thresh)[0]
    if len(idx) == 0:
        return x
    a = max(0, idx[0] - int(pad * sr))
    b = min(len(x), idx[-1] + int(pad * sr))
    return x[a:b]


def loudness(x):
    x = x * (TARGET_RMS / max(1e-9, np.sqrt(np.mean(x ** 2))))
    peak = np.max(np.abs(x))
    return x * (PEAK_LIMIT / peak) if peak > PEAK_LIMIT else x


def f0_track(x):
    x = np.ascontiguousarray(x, dtype=np.float64)
    f0, t = pw.harvest(x, sr, frame_period=5.0)
    return pw.stonemask(x, f0, t, sr), t


def jitter_proxy(x):
    """Mean relative frame-to-frame F0 change over consecutive voiced 5 ms frames, in % (a proxy, not Praat jitter)."""
    f0, _ = f0_track(x)
    a, b = f0[:-1], f0[1:]
    m = (a > 0) & (b > 0)
    return float(np.mean(np.abs(b[m] - a[m]) / ((a[m] + b[m]) / 2)) * 100) if m.any() else 0.0


def too_perfect(x):
    """WORLD resynthesis with F0 smoothed inside each voiced run (removes micro-jitter, keeps the melody)."""
    x = np.ascontiguousarray(x, dtype=np.float64)
    f0, t = f0_track(x)
    sp = pw.cheaptrick(x, f0, t, sr)
    ap = pw.d4c(x, f0, t, sr)
    f0s, sps, aps = f0.copy(), sp.copy(), ap.copy()
    voiced = np.concatenate([[False], f0 > 0, [False]])
    starts = np.where(~voiced[:-1] & voiced[1:])[0]
    ends = np.where(voiced[:-1] & ~voiced[1:])[0]
    for s, e in zip(starts, ends):
        if e - s < 3:
            continue
        f0s[s:e] = moving_average(f0[s:e], F0_SMOOTH_FRAMES)
        for b in range(sp.shape[1]):
            sps[s:e, b] = moving_average(sp[s:e, b], SP_SMOOTH_FRAMES)
        aps[s:e] = ap[s:e] * AP_SCALE
    return pw.synthesize(f0s, sps, aps, sr, 5.0).astype(np.float64)


def moving_average(a, n):
    if n <= 1:
        return a
    return np.convolve(np.pad(a, n // 2, mode="edge"), np.ones(n) / n, mode="valid")


log_path = os.path.join(here, "m3_generation_log.json")
log = json.load(open(log_path, encoding="utf-8")) if (only and os.path.exists(log_path)) else {"lines": {}}
log["environment"] = {
    "model": "FunAudioLLM/Fun-CosyVoice3-0.5B-2512", "cosyvoice_commit": "074ca6d",
    "torch": torch.__version__, "cuda": torch.version.cuda, "gpu": torch.cuda.get_device_name(0),
    "sample_rate": sr, "asr_check": "openai-whisper small", "generated": time.strftime("%Y-%m-%d %H:%M"),
}
log["settings"] = {"max_attempts": MAX_ATTEMPTS, "accept_similarity": GOOD_ENOUGH, "target_rms_dbfs": -20,
                   "peak_limit_dbfs": -1, "ai_f0_smoothing_frames_5ms": F0_SMOOTH_FRAMES,
                   "ai_sp_smoothing_frames_5ms": SP_SMOOTH_FRAMES, "ai_aperiodicity_scale": AP_SCALE}
if REPOST:
    log = json.load(open(log_path, encoding="utf-8")) | {"environment": log["environment"], "settings": log["settings"]}

for line in script["lines"]:
    lid = line["id"]
    if only and lid not in only:
        continue
    spk = script["speakers"][line["speaker"]]
    ref = os.path.join(refs, spk["reference"])
    instruct = "You are a helpful assistant. " + script["instructs"][line["instruct"]] + "<|endofprompt|>"
    attempts, best = [], None
    if REPOST:
        prev = log["lines"][lid]
        attempts = prev["attempts"]
        for a in attempts:
            a["similarity"] = round(similarity(line["text"], a["whisper"]), 3)
        take = next(a for a in attempts if a["seed"] == prev["chosen_seed"])
        x, _ = sf.read(os.path.join(raw_dir, f"{lid}_seed{take['seed']}.wav"))
        best = (take, x.astype(np.float64))
    for k in range(0 if REPOST else MAX_ATTEMPTS):
        seed = zlib.crc32(lid.encode()) % 100000 + 1000 * k
        torch.manual_seed(seed)
        t0 = time.time()
        audio = torch.cat([o["tts_speech"] for o in model.inference_instruct2(line["text"], instruct, ref, stream=False)], dim=1)
        gen_s = time.time() - t0
        x = audio.squeeze(0).cpu().numpy().astype(np.float64)
        raw_path = os.path.join(raw_dir, f"{lid}_seed{seed}.wav")
        sf.write(raw_path, x, sr, subtype="PCM_16")
        heard = asr.transcribe(raw_path, language="zh", initial_prompt="以下是普通话的句子。")["text"]
        sim = similarity(line["text"], heard)
        take = {"seed": seed, "similarity": round(sim, 3), "whisper": heard, "seconds": round(len(x) / sr, 2), "gen_seconds": round(gen_s, 1)}
        attempts.append(take)
        print(f"{lid} seed {seed}: sim {sim:.2f}, {take['seconds']} s audio in {gen_s:.1f} s | {heard}", flush=True)
        if best is None or sim > best[0]["similarity"]:
            best = (take, x)
        if sim >= GOOD_ENOUGH:
            break

    take, x = best
    post = ["trim", "loudness -20 dBFS RMS, peak <= -1 dBFS"]
    jit_raw = jitter_proxy(x)
    x = trim(x)
    if not spk["humanize"] and spk.get("post") != "none":
        x = too_perfect(x)
        post.insert(1, f"WORLD resynthesis: F0 smoothing {F0_SMOOTH_FRAMES} frames, envelope smoothing {SP_SMOOTH_FRAMES} frames, aperiodicity x{AP_SCALE}")
    x = loudness(x)
    out = os.path.join(out_dir, f"{lid}.wav")
    sf.write(out, x, sr, subtype="PCM_16")
    log["lines"][lid] = {
        "speaker": line["speaker"], "role": spk["role"], "reference": spk["reference"], "reference_sha256_12": sha12(ref),
        "mode": "inference_instruct2", "instruct": instruct, "text": line["text"],
        "chosen_seed": take["seed"], "attempts": attempts, "post": post,
        "duration_s": round(len(x) / sr, 2), "jitter_proxy_pct_raw": round(jit_raw, 3), "jitter_proxy_pct_final": round(jitter_proxy(x), 3),
        "file": os.path.relpath(out, project).replace("\\", "/"),
        "praat_raw": {k: round(v, 3) for k, v in measure(os.path.join(raw_dir, f"{lid}_seed{take['seed']}.wav")).items()},
        "praat_final": {k: round(v, 3) for k, v in measure(out).items()},
    }
    print(f"  -> {log['lines'][lid]['file']} {log['lines'][lid]['duration_s']} s, jitter proxy {jit_raw:.2f}% -> {log['lines'][lid]['jitter_proxy_pct_final']:.2f}%", flush=True)
    json.dump(log, open(log_path, "w", encoding="utf-8"), ensure_ascii=False, indent=2)

print("done", flush=True)
