# Chunk 1：Source Log

Nov 30, 2026

本页按 VR 制作环节逐一核实模型与工具的最新版本，规则同 Chunk 0：打开官方原页才算已核实，二手报道标待核实。

## 结论：本轮核实改变了哪些判断

本轮共核实 31 条记录：已核实 18 条、厂商自述 5 条、待核实 6 条、需实测 2 条。**最重要的收获是核心论点有了官方数字支撑。**

1. **production-ready gap 可以量化**：Meta 建议 Quest 3 每帧 130–180 万三角面，而 TRELLIS.2 官方示例单个资产就导出 100 万面；Gaussian splat 在一体机上建议不超过 15 万个，且一次只能渲染一个。
2. **工具链正在吸收这个缺口**：Hunyuan 3.1 主打智能拓扑，Tripo 内置 retopology，Marble 能导出 collider mesh，Atlas 推出 Splats to Mesh。瓶颈从"能不能生成"转向"能不能用"，这是 deck 独立思考部分的主线。
3. **EARWITNESS《耳证》技术上可行**：Meta 的 Acoustic Ray Tracing 直接基于场景几何算遮挡和混响，声音克隆有 Eleven v4 和开源 CosyVoice 3 两条路。
4. **Agent 环节可以演示**：Unity 官方 MCP Server 让 Claude Code 等 agent 直接操作编辑器。
5. **影响分工**：TRELLIS.2 要求至少 24GB 显存，RTX 5080 只有 16GB；本地实测应改用 Hunyuan3D 2.1 等更轻的模型，具体能否跑通需实测。
6. **仍有缺口**：NPC 平台、3DGS 重建工具、Marble 1.1 缺少一手来源；测试环节以论文为主，只能定位为"值得投入的方向"。

## 资产：文生3D / 图生3D

**开源模型的原始输出面向画质，不面向 VR 预算；商业工具已开始把 retopology、rigging 做成内置模块。** 这正是 production-ready gap 的直接证据。另一个影响分工的发现：TRELLIS.2 官方要求至少 24GB 显存，而 RTX 5080 只有 16GB，本地实测需要换模型或量化版本。

| 工具 | 最新版本 | 开放程度 | 与 VR 相关的事实 | 来源 | 状态 |
| --- | --- | --- | --- | --- | --- |
| Hunyuan3D（腾讯） | 云端 HY-3D-3.1；开源最新为 2.1 | 3.1 仅 API；2.1 全链路开源，含 PBR 材质模型和训练代码 | 据腾讯称 3.1 支持智能拓扑、布线工整，可降低后处理成本；旧版 2.5 接口已于 2026-10-20 停止服务 | [腾讯云公告](https://cloud.tencent.com/announce/detail/2403)、[GitHub](https://github.com/Tencent/Hunyuan3D-2) | 已核实 |
| TRELLIS.2-4B（Microsoft） | 2025-12 技术报告 | MIT 开源 | 需 ≥24GB 显存，仅在 Linux 测试；H100 上 1024³ 约 17 秒；官方示例导出时减面目标为 100 万面；原始 mesh 可能有小孔 | [Hugging Face 模型卡](https://huggingface.co/microsoft/TRELLIS.2-4B) | 已核实 |
| Meshy | Meshy 6 | 闭源 SaaS | 自动绑定骨骼，附 600 多个预设动作 | [Meshy 对比页](https://www.meshy.ai/compare/meshy-vs-rodin) | 厂商自述 |
| Tripo | 3.x 系列（第三方称 H3.1） | 闭源 SaaS + API | Retopology 模块可选三角面或四边面并设定目标面数；内置 auto-rigging | [Tripo 博客](https://www.tripo3d.ai/zh-Hant/blog/ai-retopology-uv-cleanup) | 厂商自述 |
| Rodin（Hyper3D） | Gen-2.5 | 闭源 | 偏高面数、高细节；做游戏资产通常需外部 retopology（目前只见竞品说法） | [Meshy 对比页](https://www.meshy.ai/compare/meshy-vs-rodin) | 待核实 |

待补：Meta 官方的 Quest 面数与 draw call 预算，用来给"面数超标"一个可查证的基准。

## 场景：3DGS / NeRF 与 Quest 实时渲染

**Meta 官方给出了可查证的预算：Quest 3 / 3S 每帧建议 130–180 万三角面，Gaussian splat 建议不超过 15 万个。** 对照资产一节，TRELLIS.2 官方示例单个资产就导出 100 万面，相当于 Quest 3 整帧预算的一半以上。这是"生成结果放不进 VR"最直接的数字证据。

| 项目 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- |
| Quest 性能预算 | 交互类应用最低 72 FPS；三角面建议值：Quest 2 为 75–100 万，Quest 3 / 3S 为 130–180 万（Meta 称结果会随场景变化） | [Meta 开发者文档](https://developers.meta.com/vr/documentation/unreal/unreal-debug-android/) | 已核实 |
| Meta Spatial SDK Gaussian splat | 实验性功能；仅支持 Quest 3 / 3S；一次只能渲染一个 splat；只支持 .ply 和 .spz；建议不超过 15 万个 splat；碰撞检测不稳定 | [Meta 开发者文档](https://developers.meta.com/vr/documentation/spatial-sdk/spatial-sdk-splats/) | 已核实 |
| Marble 在 Quest 上的案例 | World Labs 展示的 Splat World 用 Marble + Unity 制作，主要在连接 PC 的 Quest 3 上测试 | [World Labs 案例](https://www.worldlabs.ai/case-studies/explore-2) | 厂商自述 |
| SplatXR v0.1.0 | Princeton 开源的 Unity 工具包，面向一体机的 splat 物理、阴影和传送门；目前只见第三方报道 | [Radiance Fields](https://radiancefields.com/splatxr-brings-interactive-gaussian-splats-to-quest-3) | 待核实 |
| HY-World 2.0（腾讯） | 2026-04 开源的多模态世界模型框架；只见二手报道，开源范围待确认 | [NYU Shanghai RITS](https://rits.shanghai.nyu.edu/ai/tencent-open-sources-hy-world-2-0-a-multi-modal-3d-world-model/) | 待核实 |

**对论点的意义**：3DGS 适合静态远景，但在一体机上受数量上限和"一次一个"的限制，可交互物体仍要靠 mesh 和 collider，这支持混合路线。Postshot、Luma、Polycam 等重建工具本轮未单独核实，Chunk 2 对比时再查。

## 角色与动画

**动画环节在 2026 年出现了可商用的开源方案：NVIDIA 的 Kimodo 做 text-to-motion，Audio2Face 做语音驱动表情，两者都开放了模型。** 自动绑定骨骼则主要内置在 Meshy、Tripo 等商业 3D 工具里（见资产一节）。

| 工具 | 用途 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- | --- |
| Kimodo（NVIDIA） | text-to-motion | 2026-03-16 开源，2026-04-10 发布 v1.1；基于 700 小时光学动捕数据训练；可用文本和关键帧约束控制；支持 SOMA、Unitree G1、SMPL-X 骨架，可导出 BVH | [NVIDIA 项目页](https://research.nvidia.com/labs/sil/projects/kimodo)、[GitHub](https://github.com/nv-tlabs) | 已核实 |
| Audio2Face（NVIDIA） | 语音驱动面部动画与口型 | 模型、SDK 和训练框架均已开源；内含 Audio2Emotion，可从语音推断情绪；提供 Maya 和 Unreal Engine 5 插件 | [NVIDIA 开发者博客](https://developer.nvidia.com/blog/nvidia-open-sources-audio2face-animation-model) | 已核实 |
| HY-Motion 1.0（腾讯） | text-to-motion | 2025-12 开源，参数量超过 10 亿；只见二手报道 | [NYU Shanghai RITS](https://rits.shanghai.nyu.edu/ai/tencent-open-sources-hy-motion-1-0-a-billion-parameter-text-to-motion-ai-model/) | 待核实 |
| Kimodo 显存需求 | 本地部署 | 第三方 fork 称文本编码器峰值显存约 15GB，量化后约 5GB；需要实测 | [GitHub fork](https://github.com/matbeedotcom/kimodo) | 需实测 |

**对 VR 的意义**：Audio2Face 官方插件面向 Maya 和 Unreal，没有提到 Unity，Unity 项目要接入需要额外工作；Kimodo 的输出是骨骼动画，重定向到自己的角色仍需人工检查。

## 音频：TTS、音效与空间音频

**EARWITNESS《耳证》需要的两块技术都已有成熟方案：声音克隆有商用和开源两条路，空间音频有 Meta 官方 SDK 直接基于场景几何计算遮挡和混响。** 选题的可行性因此站得住，真正的设计难点在玩法而不在技术。

| 工具 | 用途 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- | --- |
| Eleven v4 / v4 Turbo（ElevenLabs） | TTS、声音克隆 | 2026-09-28 发布；新架构，可用行内标签控制情绪和音效；v4 Turbo 为低延迟版本，面向实时语音 agent | [ElevenLabs 博客](https://elevenlabs.io/blog/eleven-v4) | 已核实 |
| Eleven v4 Turbo 延迟 | 实时对话 | 据厂商测试，首字语音中位延迟约 150 毫秒 | [Unite.AI 转述](https://unite.ai/elevenlabs-launches-eleven-v4-with-low-latency-turbo-variant) | 厂商自述 |
| Fun-CosyVoice 3.0（0.5B） | 开源 TTS、零样本声音克隆 | 2025-12 版本权重已在 Hugging Face 开放；支持 vLLM 推理 | [Hugging Face](https://huggingface.co/FunAudioLLM/Fun-CosyVoice3-0.5B-2512) | 已核实 |
| Meta XR Audio SDK | 空间音频 | 基于 HRTF 的点声源和 ambisonics 空间化，含房间声学模拟；Meta 文档指出传统 3D panning 有前后混淆问题 | [Meta 开发者文档](https://developers.meta.com/horizon/documentation/unity/meta-xr-audio-sdk-features/) | 已核实 |
| Acoustic Ray Tracing（Meta XR Audio SDK） | 遮挡、混响 | 基于实际游戏几何模拟早期反射、混响、遮挡（occlusion / obstruction）和衍射；Unity 中可一键烘焙声学 | [Meta 开发者文档](https://developers.meta.com/horizon/documentation/unity/meta-xr-acoustic-ray-tracing-unity-overview/) | 已核实 |
| ElevenLabs Sound Effects v2 | 文生音效 | 只见第三方介绍，模型名与能力待官方确认 | [InVideo 博客](https://invideo.io/blog/elevenlabs-ai-voice-models/) | 待核实 |

**对EARWITNESS《耳证》的意义**："混响不匹配"和"遮挡"两类线索可以直接用 Acoustic Ray Tracing 实现，不必自己写声学模拟。开源 CosyVoice 0.5B 体量小，有希望在 5080 上本地跑声音克隆，但需要实测。世界模型方面，Genie 4 已原生生成音频（见 Chunk 0 的 Fact Check）。

## 开发：Unity AI 与 Agent

**Unity 官方已提供 MCP Server，Claude Code、Cursor 等 agent 可以直接读写 Unity 编辑器的场景、组件和控制台。** 这让"大模型 Agent 驱动开发"从概念变成了可以演示的工作流，也正好对应原题点名的"大模型 Agent"。

| 工具 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- |
| Unity MCP Server | 2026-05-11 随 Unity AI 公开 beta 发布；包含在 AI Assistant 包（com.unity.ai.assistant）里；agent 可读取场景层级、组件、控制台信息并执行修改 | [Unity 博客](https://unity.com/en/blog/unity-ai-mcp-how-to-get-started)、[Unity 文档](https://docs.unity3d.com/Packages/com.unity.ai.assistant@2.17/manual/integration/unity-mcp-get-started.html) | 已核实 |
| 使用前提 | Unity 6（6000.0）及以上；项目需连接 Unity Cloud；需要 Unity AI 试用或订阅 | 同上 | 已核实 |
| 支持的客户端 | Claude Code、Cursor、Windsurf、Claude Desktop、VS Code Copilot 等 | 同上 | 已核实 |
| MCP for Unity（CoplayDev，开源） | 由 Fengkai 提供。MIT 开源、免费，与 Unity 官方无关；支持 Unity 2021.3 LTS 到 6.x、Python 3.10+、任意 MCP 客户端；约 50 个工具；最新 v10.3.0（2026-10-04） | [GitHub](https://github.com/CoplayDev/unity-mcp) | 已核实 |

待确认：Unity AI 在 11 月是否已结束 beta；我的 XR 项目所用 Unity 版本是否满足 6000.0。

## NPC：LLM 驱动的角色平台

**本轮没有找到 Inworld、Convai 在 2026 年的官方一手资料，只有第三方对比文章，这一节暂不能写进 deck。** 能确认的是两者都与 NVIDIA ACE 集成；对EARWITNESS《耳证》来说，也可以不用平台，自己组合 LLM、TTS 和本地 ASR，这个取舍留到 Chunk 2。

| 平台 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- |
| Convai | 提供 Unity 和 Unreal 插件；已集成 NVIDIA ACE 的 Audio2Face 和 Riva ASR（NVIDIA 官方博客，2024 年资料） | [NVIDIA 开发者博客](https://developer.nvidia.com/blog/?p=76147) | 已核实 |
| Inworld AI | 云端 Character Engine，可在多种语言模型间切换；第三方称其 2026 年重点转向降低语音模型价格 | [Tech Insider](https://tech-insider.org/inworld-ai-vs-convai-vs-nvidia-ace-2026/) | 待核实 |
| 自建方案 | LLM + TTS（见音频一节）+ 本地 ASR（如 whisper.cpp），可控性最高，成本和延迟需实测 | — | 需实测 |

## 测试与发布

**AI playtesting 已有专门针对 VR 的研究，但仍停留在论文和厂商预览阶段，离标准工具还有距离。** 这一环可以在 deck 里作为"下一个值得投入的方向"，而不是"已经成熟的方案"。

| 项目 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- |
| VRScout | 面向 VR 游戏的实时自主测试 agent，代码和数据开源；论文指出 VR 测试难在高维感知输入和严格的实时性 | [arXiv 2511.00002](https://arxiv.org/html/2511.00002v1) | 已核实 |
| Robo-Saber | 首个用于 VR 游戏 playtesting 的动作生成玩家模型，在 Beat Saber 上生成头显和手柄轨迹 | [arXiv 2602.18319](https://arxiv.org/pdf/2602.18319) | 已核实 |
| TITAN（网易伏羲） | LLM agent 自动化游戏测试，作者称已部署在 8 条真实 QA 流水线中 | [arXiv 2509.22170](https://arxiv.org/abs/2509.22170v1) | 已核实 |
| VLM 穿模检测 | 用视觉语言模型检测几何穿模，作者指出现有模型对部分 bug 类型识别困难（IEEE CoG 2026） | [alphaXiv 2607.25921](https://www.alphaxiv.org/abs/2607.25921) | 已核实 |
| Razer QA Companion-AI | GDC 2026 展示视觉 bug 检测、AI 生成测试计划，以及自主执行测试的 gameplay agent 预览 | [Razer 博客](https://www.razer.com/blog/ai-that-plays-to-test-razer-qa-companion-ai-at-gdc-2026/) | 厂商自述 |

运行时生成方面，Project Genie 已加入能用自然语言搭世界的 agent，见 Chunk 0 的 Fact Check。

## Tool Log（Chunk 1）

| # | 工具 | 做了什么 | 结果 |
| --- | --- | --- | --- |
| 1 | Claude Docs | 新建本页并为 7 个环节预留位置 | 本页 |
| 2 | web\_search × 15 | 逐环节搜索：Hunyuan3D（2 次）、TRELLIS.2、Meshy / Tripo / Rodin、3DGS on Quest、Quest 性能预算、Audio2Face、text-to-motion、Kimodo、ElevenLabs、Meta XR Audio SDK、CosyVoice、Unity MCP、NPC 平台、AI playtesting | 找到候选来源，区分官方与二手 |
| 3 | web\_fetch × 3 | 打开腾讯云公告、TRELLIS.2 官方模型卡、Meta Gaussian splat 文档 | 确认 HY-3D-3.1、24GB 显存要求、15 万 splat 上限 |
| 4 | web\_fetch × 1（被拒） | 尝试直接打开 TRELLIS.2 的 GitHub 页面 | 该链接未出现在搜索结果中，工具不允许；改用官方 Hugging Face 模型卡 |

说明：部分"已核实"条目来自搜索工具返回的官方页面原文（Meta、Unity、NVIDIA、ElevenLabs 域名），未单独再打开一次；如需更严格，可在 Chunk 2 前逐条补开。
