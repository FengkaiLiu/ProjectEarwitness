# EARWITNESS M3 — turn Fengkai's emotional ElevenLabs clone into a calm, modern-speech reference for CosyVoice 3.
# Input : refs/harry_prompt_21-33s.wav — 11.7 s cut from Fengkai's own-voice IVC clip (the only stretch with no
#         emotion tag: "衔远山……前人之述备矣"), 24 kHz mono.
# Output: refs/harry_neutral_A.wav (plain zero-shot) and refs/harry_neutral_B.wav (zero-shot timbre + calm instruction).
# Why two steps: the source is classical-Chinese recitation; CosyVoice copies prompt prosody, so dialogue cloned straight
# from it would sound recited. Fengkai picks A or B; that file then becomes the reference for 证人 2 and 隔间 3.
# Voice data stays outside the repo (EARWITNESS_TOOLS_DIR/refs).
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

PROMPT_WAV = os.path.join(refs, "harry_prompt_21-33s.wav")
PROMPT_TEXT = "衔远山，吞长江，浩浩汤汤，横无际涯；朝晖夕阴，气象万千。此则岳阳楼之大观也，前人之述备矣。"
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


save("harry_neutral_A.wav", model.inference_zero_shot(TEXT, "You are a helpful assistant.<|endofprompt|>" + PROMPT_TEXT, PROMPT_WAV, stream=False))
save("harry_neutral_B.wav", model.inference_instruct2(TEXT, CALM, PROMPT_WAV, stream=False))
