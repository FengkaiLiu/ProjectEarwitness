# EARWITNESS M3 — smoke test for Fun-CosyVoice3-0.5B on the RTX 5080 (Windows, torch 2.7.1+cu128).
# Uses the repo's own sample prompt (asset/zero_shot_prompt.wav) only to prove the pipeline runs; nothing here goes into the game.
# Records: load time, peak VRAM, per-sentence generation time, real-time factor, output sample rate (→ docs/MEASUREMENTS.md).
import os
import sys
import time

root = os.environ.get("EARWITNESS_TOOLS_DIR", r"D:\UnityProj\EarwitnessTools")  # clone + venv + weights live here, outside the repo
repo = os.path.join(root, "CosyVoice")
os.chdir(repo)
sys.path.insert(0, repo)
sys.path.append(os.path.join(repo, "third_party", "Matcha-TTS"))

import torch
import torchaudio

print(f"torch {torch.__version__}, cuda {torch.version.cuda}, device {torch.cuda.get_device_name(0)}, "
      f"capability {torch.cuda.get_device_capability(0)}, arch list {torch.cuda.get_arch_list()}", flush=True)

from cosyvoice.cli.cosyvoice import AutoModel

t0 = time.time()
model = AutoModel(model_dir="pretrained_models/Fun-CosyVoice3-0.5B")
print(f"model loaded in {time.time() - t0:.1f} s, sample_rate={model.sample_rate}", flush=True)

out_dir = os.path.join(root, "smoke")
os.makedirs(out_dir, exist_ok=True)
prompt_text = "You are a helpful assistant.<|endofprompt|>希望你以后能够做的比我还好呦。"   # transcript of the repo prompt wav (example.py)
lines = [
    "有人吗？我是来录兼职配音的，他们把门锁上了！",
    "外面是警察吗？我是配音演员，录完他们就不让我走了。",
]
torch.cuda.reset_peak_memory_stats()
for n, text in enumerate(lines):
    t1 = time.time()
    chunks = [j["tts_speech"] for j in model.inference_zero_shot(text, prompt_text, "./asset/zero_shot_prompt.wav", stream=False)]
    torch.cuda.synchronize()
    gen = time.time() - t1
    audio = torch.cat(chunks, dim=1)
    dur = audio.shape[1] / model.sample_rate
    path = os.path.join(out_dir, f"smoke_{n}.wav")
    torchaudio.save(path, audio, model.sample_rate)
    print(f"line {n}: {gen:.2f} s for {dur:.2f} s audio (RTF {gen / dur:.2f}) -> {path}", flush=True)
print(f"peak VRAM allocated by torch: {torch.cuda.max_memory_allocated() / 1024**3:.2f} GB, "
      f"reserved: {torch.cuda.max_memory_reserved() / 1024**3:.2f} GB", flush=True)
