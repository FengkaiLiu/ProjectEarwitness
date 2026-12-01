# 语音生成工具（M3）：本地 CosyVoice 3

按 Chunk 7「语音生成方案」的第一优先级，在开发机（Windows 11、RTX 5080）上离线运行 **Fun-CosyVoice3-0.5B-2512**。

代码克隆、Python 环境和 9 GB 权重都放在**仓库外**的 `D:\UnityProj\EarwitnessTools`（脚本里的环境变量是 `EARWITNESS_TOOLS_DIR`）。仓库里只保存复现所需的依赖版本文件和脚本。

## 目录

```
D:\UnityProj\EarwitnessTools\
  CosyVoice\                         git clone --recursive（提交 074ca6d，子模块 Matcha-TTS dd9105b）
    pretrained_models\Fun-CosyVoice3-0.5B\   权重 9.08 GB
  .venv\                             Python 3.10.20（uv 创建）
  .uv-cache\  .hf-home\              下载缓存，放在 D 盘（C 盘只剩约 24 GB）
```

## 从零复现

```powershell
$T = "D:\UnityProj\EarwitnessTools"; $R = "D:\UnityProj\ProjectEarwitness\Tools\VoiceGen"
$env:UV_CACHE_DIR = "$T\.uv-cache"; $env:HF_HOME = "$T\.hf-home"
git clone --recursive https://github.com/FunAudioLLM/CosyVoice.git "$T\CosyVoice"
uv venv --python 3.10 "$T\.venv"
# 1. 50 系显卡（sm_120）需要 CUDA 12.8 版本的 PyTorch；官方 requirements 锁定的 torch 2.3.1 + cu121 不支持
uv pip install --python "$T\.venv\Scripts\python.exe" "torch==2.7.1+cu128" "torchaudio==2.7.1+cu128" --index-url https://download.pytorch.org/whl/cu128
# 2. 其余依赖：requirements_win.txt = 官方 requirements.txt 去掉 torch / torchaudio 两行和两条 --extra-index-url
uv pip install --python "$T\.venv\Scripts\python.exe" -r "$R\requirements_win.txt" -c "$R\constraints_win.txt" -b "$R\build_constraints_win.txt" --index-url https://pypi.org/simple --extra-index-url https://download.pytorch.org/whl/cu128 --index-strategy unsafe-best-match
# 3. 权重
& "$T\.venv\Scripts\python.exe" -I "$R\download_weights.py"
# 4. 冒烟测试（用仓库自带的示例录音，只验证流程，不进游戏）
& "$T\.venv\Scripts\python.exe" "$R\smoke_test.py"
```

## 为什么这样装

| 问题 | 处理 |
| --- | --- |
| 官方只给 Linux + conda 的步骤 | 在 Windows 上直接用 uv 建 Python 3.10 环境；只在 Linux 下安装的依赖（deepspeed、tensorrt、onnxruntime-gpu）由 requirements 里的平台条件自动跳过，改用 CPU 版 onnxruntime |
| torch 2.3.1 + cu121 不支持 RTX 5080 | 改用 torch / torchaudio **2.7.1+cu128**：最早支持 sm_120 的稳定版。2.9 起 torchaudio 把音频读写拆到了 torchcodec，而 CosyVoice 依赖原来的 `torchaudio.load/save` |
| `openai-whisper==20231117` 编译时缺 `pkg_resources` | 编译时限定 `setuptools<70`（`build_constraints_win.txt`） |
| 运行时也缺 `pkg_resources` | 环境里同样锁 `setuptools<70`（`constraints_win.txt`） |
| 文本规范化 wetext 需要从 modelscope 下载资源，现在要登录令牌（403） | 不用文本规范化。**台词里的数字写成汉字**（如"三五九零"）；整张台词表只有密码一处数字 |
| ttsfrd（可选的更好的规范化）只有 Linux 的安装包 | 跳过 |

## 实测（2026-12-01）

| 项目 | 结果 |
| --- | --- |
| 显存 | torch 峰值分配 3.34 GB，保留 3.61 GB；nvidia-smi 整机多用约 4.2 GB |
| 速度 | 第一句（预热）23.6 s 生成 4.3 s 音频；第二句 6.4 s 生成 5.1 s 音频（RTF ≈ 1.25） |
| 加载 | 114.6 s（包含 wetext 下载失败前的重试） |
| 输出 | 24 kHz 单声道 |

## M3 用到的脚本

| 脚本 | 作用 |
| --- | --- |
| `gen_neutral_ref.py harry anna` | 从 ElevenLabs 克隆里切出的无情绪片段，生成平静的现代口语参考（A 零样本 / B 加平静指令；Fengkai 选 B） |
| `script_m3.json` | 台词表（Chunk 7 原文 + 气息标记 + 情绪指令） |
| `gen_m3_lines.py [ids…]` / `--repost` | 生成全部台词（固定种子、Whisper 核对、后处理、生成记录）；`--repost` 只重做后处理和测量 |
| `measure_voice.py <wav 或目录>` | Praat 的 jitter / shimmer / HNR / F0（需要 `praat-parselmouth==0.4.7`） |
| `gen_voice_features.py [--check]` | M5 鉴定仪的数据：每句的 Praat 指标、波形包络、两根指示条的值，写进 `Assets/Resources/Earwitness/voice_features.json`（BREATH 来自生成标记，见脚本开头） |

```powershell
uv pip install --python "$T\.venv\Scripts\python.exe" "praat-parselmouth==0.4.7" -c "$R\constraints_win.txt"
& "$T\.venv\Scripts\python.exe" "$R\gen_m3_lines.py"
```

参考录音和原始生成结果都在仓库外（`$T\refs`、`$T\m3_raw`）；只有最终台词进 `Assets/Audio/M3_Voices/`。

## 调用方式（官方 example.py）

```python
from cosyvoice.cli.cosyvoice import AutoModel
model = AutoModel(model_dir="pretrained_models/Fun-CosyVoice3-0.5B")
for out in model.inference_zero_shot(台词, "You are a helpful assistant.<|endofprompt|>" + 参考录音的文字, 参考录音.wav, stream=False):
    torchaudio.save(路径, out["tts_speech"], model.sample_rate)
```

参考录音只能用 Fengkai 本人或已获授权的声音（Chunk 7）。
