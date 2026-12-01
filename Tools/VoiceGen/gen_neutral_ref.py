# EARWITNESS M3 — turn an emotional ElevenLabs clone into a calm, modern-speech reference for CosyVoice 3 (WORKFLOW D28).
# Speakers (both authorised, Fengkai 2026-12-01):
#   harry — Fengkai's own voice (IVC clip); prompt = 21.2–32.9 s, the only stretch with no emotion tag ("衔远山……前人之述备矣")
#   anna  — 证人 1 (Anna Su PVC clip, authorised); prompt = 22.0–34.0 s, same passage
# Output: refs/<speaker>_neutral_A.wav (plain zero-shot) and refs/<speaker>_neutral_B.wav (zero-shot timbre + calm instruction).
# Fengkai picked B for Harry ("更有活力，有活人感"), so B is the default reference from here on.
# Why two steps: the source is classical-Chinese recitation; CosyVoice copies prompt prosody, so dialogue cloned straight
# from it would sound recited. Voice data stays outside the repo (EARWITNESS_TOOLS_DIR/refs).
# Usage: python gen_neutral_ref.py [harry|anna ...]   (default: harry)
import os
import sys
import time

root = os.environ.get("EARWITNESS_TOOLS_DIR", r"D:\UnityProj\EarwitnessTools")
repo = os.path.join(root, "CosyVoice")
refs = os.path.join(root, "refs")
os.chdir(repo)
sys.path.insert(0, repo)
sys.path.append(os.path.join(repo, "third_party", "Matcha-TTS"))

import torch
import torchaudio
from cosyvoice.cli.cosyvoice import AutoModel

PROMPT_TEXT = "衔远山，吞长江，浩浩汤汤，横无际涯；朝晖夕阴，气象万千。此则岳阳楼之大观也，前人之述备矣。"
PROMPTS = {"harry": "harry_prompt_21-33s.wav", "anna": "anna_prompt_22-34s.wav"}
# Calm everyday Mandarin, no digits (no text normalisation available: WORKFLOW D26), ~12–15 s.
TEXT = "我平时说话就是这样，不快也不慢。今天下午正好有点空，我打算先去楼下买杯咖啡，再回来把剩下的工作做完。"
CALM = "You are a helpful assistant. 请用平静、自然、语速适中的语气说一句话。<|endofprompt|>"   # not in the trained instruct_list

model = AutoModel(model_dir="pretrained_models/Fun-CosyVoice3-0.5B")


def save(name, gen):
    t0 = time.time()
    audio = torch.cat([o["tts_speech"] for o in gen], dim=1)
    path = os.path.join(refs, name)
    torchaudio.save(path, audio, model.sample_rate)
    print(f"{name}: {audio.shape[1] / model.sample_rate:.2f} s audio in {time.time() - t0:.1f} s", flush=True)


for spk in (sys.argv[1:] or ["harry"]):
    wav = os.path.join(refs, PROMPTS[spk])
    torch.manual_seed(1234)
    save(f"{spk}_neutral_A.wav", model.inference_zero_shot(TEXT, "You are a helpful assistant.<|endofprompt|>" + PROMPT_TEXT, wav, stream=False))
    torch.manual_seed(1234)
    save(f"{spk}_neutral_B.wav", model.inference_instruct2(TEXT, CALM, wav, stream=False))
