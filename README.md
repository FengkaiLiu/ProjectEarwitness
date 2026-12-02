# EARWITNESS《耳证》— VR demo（Quest 3）

单人 VR 密室解谜：控制室里的三个隔间中，有一个"人"其实是团伙留下的 AI 语音代理，用克隆的声音冒充受害者。玩家靠转头辨位、听混响和声纹鉴定仪找出它。

- 设计文档：`docs/design/`（Chunk 0–5、7；实施规格以 Chunk 7 为准）
- 总流程与决策记录：[docs/WORKFLOW.md](docs/WORKFLOW.md)
- 美术方向与概念图 prompt：[docs/ART_BRIEF.md](docs/ART_BRIEF.md)；Chisel 渲染参考图：`docs/art_ref/`
- 每一步的工具记录：`docs/TOOL_LOG.md`
- 实测数据：`docs/MEASUREMENTS.md`
- 语音生成工具（CosyVoice 3，本地）：[Tools/VoiceGen/README.md](Tools/VoiceGen/README.md)

## 环境

| 项目 | 版本 |
| --- | --- |
| Unity | 6000.3.29f1（6.3 LTS），Android Build Support |
| XR | OpenXR 1.16.1 + Meta XR Core / Interaction / Audio SDK 209.0.0 |
| 渲染 | URP（4x MSAA、关闭 HDR）；光照只用 Unity 自带的，不用 Bakery / Magic Light Probes |
| 模型导入 | glTFast 6.14.1（导入 Chisel 的 GLB） |
| 空间音频 | Meta XR Audio 209：HRTF + Acoustic Ray Tracing；混音器 `Assets/Audio/Earwitness_SpatializerMixer.mixer`（挂 Meta XR Audio Reflection） |
| Agent | Claude Code + MCP for Unity v10.3.0（`.mcp.json`，stdio） |

## 用到的工具（按流程）

谁操作：**C** = Claude Code（含 MCP for Unity），**F** = Fengkai。每一步的细节见 [docs/TOOL_LOG.md](docs/TOOL_LOG.md)，版本号见上表和 [Tools/VoiceGen/README.md](Tools/VoiceGen/README.md)。

| 阶段 | 工具 | 用来做什么 | 谁 |
| --- | --- | --- | --- |
| ① 设计与调研 | Claude（网页端） | 写 Chunk 0–7 设计文档和 36 条决策记录（选题、全链路、架构、demo 规格） | F |
| | WebSearch / WebFetch | 核实工具版本、SDK 用法和来源 | C |
| | Gemini Hydrogen 4 | 5 张概念图，定视觉方向 | F |
| ② 引擎与 Agent | Unity Hub CLI | 安装 Unity 6000.3.29f1 和 Android 模块 | C |
| | Unity 6.3 LTS + URP | 引擎与渲染 | C |
| | Claude Code + MCP for Unity | 驱动编辑器：建场景、截图、跑 Play 模式、执行菜单命令 | C |
| | C# 编辑器脚本 + batch 模式 | 场景、灯光、声学、交互全部一键重建（`Assets/Editor/Earwitness/`） | C |
| | git | 每次改动一次提交，写明工具和原因 | C |
| ③ 场景 | Unity 白模 → OBJ | 搭控制室与三个隔间，导出给 Chisel | C |
| | World Labs Marble Chisel | 摆布局、上风格，导出道具 GLB | F |
| | glTFast | 导入 Chisel 的 GLB，按名字分材质 | C |
| | Unity GPU 光照烘焙 + 光照探针 | 全烘焙光照，0 个实时光源 | C |
| ④ 语音 | Windows System.Speech | M2 测试用的占位台词（正式版已替换） | C |
| | ElevenLabs | 参考录音（Fengkai 本人声音的克隆、已授权的声音） | F |
| | CosyVoice 3（Fun-CosyVoice3-0.5B-2512，本地 RTX 5080） | 零样本克隆生成全部台词 | C |
| | uv + PyTorch 2.7.1（CUDA 12.8）+ huggingface_hub | Python 环境、下载模型权重 | C |
| | Whisper small + ffmpeg | 校对台词内容、切参考片段 | C |
| | pyworld（WORLD 声码器） | 把 AI 的声音抹平成“太完美” | C |
| | Praat（praat-parselmouth） | 测 jitter 等声学特征，生成鉴定仪数据 | C |
| ⑤ 声音与交互 | Meta XR Audio SDK | HRTF + 声学光线追踪、声学材质与烘焙 | C |
| | OpenXR + Meta XR Core / Interaction SDK | 头显、手柄射线（OVRInput）、握把 | C |
| | Meta XR Simulator | 没有头显时在 PC 上模拟 | F |
| ⑥ 打包、测试、汇报 | Unity Android 打包（IL2CPP） | 输出 `Builds/Earwitness_Quest.apk` | C |
| | adb + logcat（VrApi） | 安装到 Quest 3、逐秒记录帧率 | C |
| | Quest 3 | 头显内验收、录制演示视频 | F |
| | Claude Slides + headless Chrome | 笔试 deck，以及每页的渲染与溢出检查 | C |

## 常用操作

- 菜单 **Earwitness ▸ M0 ▸ Configure Project For Quest**：写入 Player / URP / OpenXR 设置
- 菜单 **Earwitness ▸ M0 ▸ Build Bootstrap Scene**：生成 `Assets/Scenes/M0_Bootstrap.unity`
- 菜单 **Earwitness ▸ M1 ▸ Build Whitebox Scene**：生成 `Assets/Scenes/M1_SoundFactory.unity`（有 Chisel 的 GLB 时会自动放入道具并上材质）
- 菜单 **Earwitness ▸ M1 ▸ Place Chisel Props**：只重放 Chisel 道具（规则见 `ChiselProps.cs`）
- 菜单 **Earwitness ▸ M1 ▸ Bake Lighting**：重建灯光和光照探针并烘焙（`M1Lighting.cs`；重建场景时会自动执行）
- 菜单 **Earwitness ▸ M1 ▸ Export Whitebox For Chisel (OBJ)**：导出白模给 Chisel（`Exports/Chisel/`）
- 菜单 **Earwitness ▸ M2 ▸ Set Up Spatial Audio** / **Bake Acoustics**：声源、声学材质、声学几何和地图（`M2AudioSetup.cs`；重建场景时会自动执行）
- 菜单 **Earwitness ▸ Build Quest APK**：输出 `Builds/Earwitness_Quest.apk`

**没有头显时玩**：打开 `M1_SoundFactory`，戴耳机按 Play。按住鼠标右键拖动（或 Q / E）转头，鼠标左键按控制台上的按钮：先按 1 / 2 / 3 选隔间，再按 WHO / HOW / CODE 提问，ACCUSE 指认（提示显示在对讲面板后边缘，删除进度在右边服务器旁的红色屏上）；指对后到身后的门禁输入密码。**声纹鉴定仪**在控制台左侧：按住 V 把它举到眼前，转头对准隔间或左边的音箱，看波形和 BREATH / MICRO-JITTER（头显里用右手柄握把拿起）。如果本机开着 Meta XR Simulator，场景会自动进入头显模式，按模拟器的方式操作，V 键仍然可用。（M2/M3 的轮播测试 `M2_AudioTest` 还在场景里，默认停用。）
- 菜单 **Earwitness ▸ M5 ▸ Set Up Voice Analyser**：鉴定仪道具和数据（`M5AnalyzerSetup.cs`；重建场景时会自动执行）；数据由 `Tools/VoiceGen/gen_voice_features.py` 生成
- 菜单 **Earwitness ▸ M4 ▸ Set Up Game Flow**：对讲按钮、门禁、门轴、进度屏文字和 GameFlow（`M4FlowSetup.cs`；重建场景时会自动执行）

## 里程碑

M0 环境 → M1 白模场景 → M2 空间音频 → M3 语音资产 → M4 交互与流程 → M5 声纹鉴定仪 → M6 性能与试玩 →（可选）M7 语音提问。每个里程碑结束后停下，由 Fengkai 验收。M0–M5 已在 Quest 3 里验收通过，帧率平均 72 / 72（[docs/MEASUREMENTS.md](docs/MEASUREMENTS.md)）；M6 还差至少 3 人试玩。
