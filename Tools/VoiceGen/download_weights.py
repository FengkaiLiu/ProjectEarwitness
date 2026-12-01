# EARWITNESS M3 — download Fun-CosyVoice3-0.5B-2512 weights (official HF repo, per the CosyVoice README / model card).
# The optional CosyVoice-ttsfrd resource is skipped: its wheel is Linux-only (cp310 linux_x86_64); wetext is used instead.
import os
import sys
import time

from huggingface_hub import snapshot_download

root = os.environ.get("EARWITNESS_TOOLS_DIR", r"D:\UnityProj\EarwitnessTools")  # clone + venv + weights live here, outside the repo
local_dir = os.path.join(root, "CosyVoice", "pretrained_models", "Fun-CosyVoice3-0.5B")
t0 = time.time()
path = snapshot_download("FunAudioLLM/Fun-CosyVoice3-0.5B-2512", local_dir=local_dir)
size = 0
for dp, _, files in os.walk(path):
    for f in files:
        size += os.path.getsize(os.path.join(dp, f))
print(f"downloaded to {path}: {size / 1024**3:.2f} GB in {time.time() - t0:.0f} s", flush=True)
for dp, _, files in os.walk(path):
    if ".cache" in dp:
        continue
    for f in sorted(files):
        p = os.path.join(dp, f)
        print(f"  {os.path.relpath(p, path)}  {os.path.getsize(p) / 1024**2:.1f} MB")
sys.exit(0)
