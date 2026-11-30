# VR × AI 笔试作业 · Chunk 0：Brainstorm、结构与核实框架

Nov 30, 2026 · @Fengkai Liu

## 任务与交付要求

笔试主题是 **AI 如何落地于 VR 开发全链路，实现 VR 内容快速生产**，并给出最想做的 AI 游戏选题。提交截止为本周末 Dec 6, 2026，格式为 PDF 或 PPT。下表把原题 5 条要求逐条对应到项目 Chunk 和最终交付形式。

| # | 原题要求 | 对应 Chunk | 交付形式 |
| --- | --- | --- | --- |
| 1 | 梳理完整 VR 制作流程，说明 AI 在每个环节的介入方式 | 1, 2 | pipeline 流程图 + 逐环节说明页 |
| 2 | 标注前沿模型与技术方案（3DGS、NeRF、文生3D、世界模型、大模型 Agent 等） | 1, 2 | 逐环节工具对比表 + Source Log |
| 3 | 输出独立思考，配逻辑流程图 / 架构图 | 3, 4 | 核心观点页 + Agent 架构图 + 路线对比图 |
| 4 | 格式为 PDF 或 PPT | 6 | Claude Slides，导出 PDF 和 PPTX |
| 5 | 给出最想做的 AI 游戏选题方向 | 5 | EARWITNESS《耳证》选题页 |

## Brainstorm：核心论点与思路

**核心论点：AI 已经能快速生成 VR 内容，量产真正卡住的是把生成结果变成 production-ready 内容这一步。** 整份作业围绕这句话展开，而不是罗列工具。

### VR 的特殊约束（AI 生成内容常常过不了这几关）

- **帧率**：Quest 这类移动端头显要稳定 72–90 fps，生成模型的面数和 draw call 往往超标。
- **延迟**：motion-to-photon 延迟必须很低，否则引发晕动症；这一点卡住了实时世界模型。
- **双目一致性（stereo consistency）**：左右眼画面必须几何一致，逐帧生成的画面很难保证。
- **真实尺度**：物体比例错了，用户在 VR 里会立刻察觉。
- **可交互性**：可抓取的物体需要 collider 和物理属性，生成的 mesh 通常没有。

### 两条路线与判断

- **离线资产管线**：AI 生成 mesh、贴图、3DGS 场景，经过优化后导入 Unity。今天就能落地。
- **运行时世界模型**：模型边走边生成画面，不产出资产。目前在 stereo、延迟和交互性上达不到 VR 要求。
- **我的判断：短期走混合路线。** 世界模型用于预可视化和远景，传统 3D 资产承担可交互层。

### 独立思考的六个角度

1. 指出瓶颈：链路里哪一环最卡、为什么卡。
2. 判断成熟度：哪些能落地，哪些还停在 demo。
3. 做取舍：资源有限时先 AI 化哪一环。
4. 结合 VR 特殊性：同一技术放进 VR 为什么效果不同。
5. 人机分工：哪些可以全自动，哪些必须 human-in-the-loop（美术风格统一、晕动症体验判断）。
6. 表明立场或预测：例如上面的混合路线判断。

### 差异化切入点

音频是多数候选人会忽略的环节。**空间音频（HRTF、occlusion、room acoustics）、TTS、语音交互**既是 VR 沉浸感的重要来源，也是我的背景（speech authentication、KWS、whisper-edge）所在，deck 里会重点展开，并和游戏选题呼应。

## 项目结构：8 个 Chunk

项目拆成 8 个 Chunk，Chunk 0 完成后按顺序推进，Chunk 7 是可选加分项。每个 Chunk 结束时更新本表的进度，并在 Tool Log 里记录用了什么工具、做了什么。

| Chunk | 内容 | 产出 | 负责 | 进度 |
| --- | --- | --- | --- | --- |
| 0 | 框架与方法论 | 本文档：结构、评估标准、核实规则 | Claude | 完成 |
| 1 | 技术调研与版本核实 | 完整 Source Log：模型、版本、日期、来源、核实状态 | Claude（web search） | 完成 |
| 2 | 逐环节工具对比 | 8 个环节各自的候选工具、打分和推荐 | Claude 起草，Fengkai 审 | 完成 |
| 3 | 独立思考 | 3–4 个核心观点和路线判断 | Claude 起草，Fengkai 改成自己的话 | 完成 |
| 4 | 可视化 | pipeline 流程图、Agent 架构图、路线对比图 | Claude | 完成 |
| 5 | 游戏选题 EARWITNESS《耳证》 | 核心玩法循环、AI 技术栈、VR 必要性、MVP 范围 | Claude 起草，Fengkai 补个人动机 | 完成 |
| 6 | 组装 Deck | Slides 成品，导出 PDF 和 PPTX | Claude | 完成 |
| 7 | Demo 与实测 | 教学关可玩 demo（按 Chunk 7 实施说明）、实测数据、头显录屏 | Claude Code + 5080 + Fengkai 的 Quest | 进行中 |

&#91;embedded content: Chunk 进度计划 · 11/30–12/6\]

Chunk 1–2 在周一、周二完成，周四出 deck 初版，周五、周六留给可选的实测和打磨，周日提交。

## 方法论：可解释、可追溯、可查证

每个技术结论都要能回答三个问题：**为什么这么选（可解释）、从哪一步来的（可追溯）、别人能否自己验证（可查证）**。具体落实为下面三套规则。

### 核实标签

| 标签 | 含义 | 能否写进 deck |
| --- | --- | --- |
| 已核实 | 有官方一手来源（论文、官方博客、官方文档），已打开原页确认 | 能 |
| 厂商自述 | 只有公司自己的说法或 benchmark，没有第三方验证 | 能，但需注明"据厂商称" |
| 待核实 | 只有二手报道或搜索摘要，尚未找到一手来源 | 不能 |
| 需实测 | 只有亲自运行才能下结论，例如"能否在 Quest 上跑到 72 fps" | 写成假设，并附测试方法 |

### 工具评估维度（Chunk 2 使用）

每个环节列出全部候选工具，按以下 6 个维度打 1–5 分。**VR 适配度权重最高**，因为它直接对应核心论点。

| 维度 | 评估内容 | 权重 |
| --- | --- | --- |
| VR 适配度 | 面数、拓扑、输出格式、能否进 Unity、实时性能 | 30% |
| 输出质量 | 生成结果本身的视觉或听觉质量 | 20% |
| 可控性 | 能否编辑、迭代、保持风格统一 | 15% |
| 开放程度 | 开源可本地部署 / API / 闭源 | 15% |
| 成熟度 | 研究预览、beta 还是商用 | 10% |
| 成本 | 价格与算力需求 | 10% |

权重是初稿，Chunk 2 开始前可以调整。

### 可追溯规则

- 每个模型名、版本号、发布日期都对应 Source Log 里的一行，附原页链接和访问日期。
- 一手来源优先：官方博客、论文、GitHub、官方文档；媒体报道只作佐证。
- 搜索摘要不算来源，必须打开原页确认。
- Deck 每页底部放来源脚注，附录放完整 Source Log。
- 每一轮工作结束时更新 Tool Log：用了什么工具、做了什么、得到什么结果。

## VR 全链路初稿：8 个环节与候选工具

VR 制作流程按 8 个环节拆分，每个环节先列出 AI 介入方式和初步候选工具。**除世界模型外，所有工具名和版本都处于"待核实"状态**，在 Chunk 1 逐一核实，Chunk 2 再打分比较。

| # | 环节 | AI 介入方式 | 初步候选（待核实） |
| --- | --- | --- | --- |
| 1 | 策划 / Pre-production | LLM 生成 GDD、世界观、关卡脚本；多 Agent 分工协作；文生图出概念图和 moodboard | Claude、GPT、Gemini；Flux、Midjourney |
| 2 | 场景 / Environment | 实景用 3DGS / NeRF 重建；世界模型生成可探索场景；全景图 → 深度 → mesh | Postshot、Luma、Polycam；Marble、Genie（已核实，见 Fact Check）；HunyuanWorld |
| 3 | 资产 / Asset | 文生3D / 图生3D；自动 retopology、UV、PBR 材质、LOD、collider | Hunyuan3D、TRELLIS、Tripo、Meshy、Rodin |
| 4 | 角色与动画 | auto-rigging；text-to-motion；视频动捕；语音驱动表情 | Mixamo、AccuRIG、UniRig；MDM、MotionGPT；Move AI；Audio2Face |
| 5 | 音频 | TTS 与声音克隆；文生音效 / 音乐；空间音频与 HRTF；ASR 与 KWS 语音交互 | ElevenLabs、CosyVoice；Stable Audio；Meta XR Audio SDK、Steam Audio；Whisper |
| 6 | 交互逻辑 / 开发 | Code agent 写 Unity C# 与 XR Interaction Toolkit；MCP 让 Agent 操作编辑器；LLM 驱动 NPC | Claude Code、Cursor；Unity MCP；Inworld、Convai |
| 7 | 测试与优化 | AI playtesting agent；自动性能 profiling；晕动症风险检测 | 待调研 |
| 8 | 发布与运营 | 运行时生成；UGC；个性化内容 | 待调研 |

环节 7 和 8 目前候选最少，是 Chunk 1 的调研重点。

## Fact Check：世界模型 Source Log

世界模型共核实 8 条记录，其中 6 条有官方一手来源。**两个关键更新**：Genie 4 已于 11 月 18 日向付费用户开放，World Labs 的 Atlas 已于 11 月 12 日正式发布；两者都晚于最初的印象，deck 必须用最新状态。

| 日期 | 模型 / 事件 | 关键事实 | 来源 | 状态 |
| --- | --- | --- | --- | --- |
| 2026-11-18 | Genie 4 向 Google AI Ultra 用户开放 | 可在会话中用文字实时编辑世界，配原生音频；Genie 3 同步升级为单次 3 分钟、支持 360° 全景 grounding；Google 自述仍在解决 camera latency、复杂物理交互和长期场景一致性 | [Google Blog](https://blog.google/innovation-and-ai/models-and-research/google-deepmind/genie-4-now-available-project-genie/) | 已核实 |
| 2026-11-12 | Atlas 正式发布 | 配套 Viewfinder、Chisel、Splats to Mesh、Relight、Developer API 与 Blender 集成 | [World Labs Atlas](https://worldlabs.ai/atlas) | 已核实 |
| 2026-11-05 | Frameboy: Atlas in Real-time | 仅在 World Labs 博客列表中看到标题，内容未读 | [World Labs 博客列表](https://worldlabs.ai/blog/marble-world-model) | 待核实 |
| 2026-10-27 | Genie 4 研究预览 | 基于 Gemini Omni；文字实时操控场景；原生生成环境音、音乐和对话；先开放给受信任测试者 | [Google Blog](https://blog.google/innovation-and-ai/models-and-research/google-deepmind/introducing-genie-4/) | 已核实 |
| 2026-09-01 | Atlas 早期访问 | omni world model，原生处理文本、图像、视频和 3D；与其他模型的对比数据由 World Labs 自己发布 | [World Labs Blog](https://www.worldlabs.ai/blog/atlas) | 厂商自述 |
| 2026-04-02 | Marble 1.1 / 1.1 Plus | 改进光照、减少伪影、自动扩展场景范围；目前只有二手报道 | [NYU Shanghai RITS](https://rits.shanghai.nyu.edu/ai/world-labs-releases-marble-1-1-auto-expanding-3d-world-generation) | 待核实 |
| 2026 年初 | Project Genie（Genie 3） | 面向美国 Google AI Ultra 用户的实验性原型；11 月 18 日官方文章确认"今年早些时候"推出 | [Google Blog](https://blog.google/innovation-and-ai/models-and-research/google-deepmind/genie-4-now-available-project-genie/) | 已核实 |
| 2025-11-12 | Marble 正式商用 | 输入可以是文本、图像、视频或粗略 3D 布局；导出 Gaussian splats、mesh（含 **collider mesh**）或视频；Chisel 支持先搭结构再生成风格 | [World Labs Blog](https://worldlabs.ai/blog/marble-world-model) | 已核实 |

### 对核心论点的意义

- **厂商已经在补"可用化"缺口**：Marble 能导出 collider mesh，Atlas 推出 Splats to Mesh。这说明 production-ready gap 是行业公认的问题，论点站得住。
- **实时世界模型离 VR 仍有距离**：Google 自己承认 camera latency 和长期场景一致性尚未解决，这正是 VR 最敏感的两项，支持"混合路线"判断。
- **音频进入世界模型**：Genie 4 原生生成音频，可以写进音频环节，也和EARWITNESS《耳证》选题呼应。

待补：Genie 4 上线 Gemini API 的日期（只看到相关文章标题）；Marble 1.1 的官方来源。

## 游戏选题初稿：EARWITNESS《耳证》VR 语音社交推理

**一句话：AI 负责生成以假乱真的声音，空间音频提供识破它的物理线索。** 玩家在 VR 密室里通过对话调查，AI NPC 中混着一个"冒充者"，它会克隆其他角色甚至玩家自己的声音，玩家要找出伪造者。

### 核心机制：声音的空间位置就是线索

玩家要转头、靠近、绕着走去定位声音。VR 用 HRTF 双耳渲染加 6DoF head tracking，转头本身就能分清前后，这是平面屏幕做不到的。

| 线索类型 | 玩家听到什么 | 说明什么 |
| --- | --- | --- |
| 声源与角色位置不符 | NPC 站在正前方，声音却从通风口传来 | 有人在借它的声音说话 |
| 黑暗中的对话 | 灯灭后轮流发言，只能靠方向判断是谁 | 冒充者的位置会暴露它 |
| 混响不匹配（room acoustics） | 声音太"干"，或带着另一个房间的 reverb | 这段声音是合成的，"不在这里" |
| 距离与遮挡（occlusion） | 自称在隔壁，声音却没有穿墙的闷响和衰减 | 他在撒谎 |

### AI 技术栈（待 Chunk 1 核实具体版本）

- **voice cloning / TTS**：生成冒充者的伪造语音
- **LLM NPC**：驱动角色对话、记忆和说谎策略
- **ASR**：识别玩家的口头提问（whisper-edge 项目经验可直接复用）
- **空间音频引擎**：HRTF、occlusion、reverb 实时渲染
- **语音特征分析**：jitter、shimmer、glottal 等声学特征，可作为游戏内"声纹鉴定仪"道具的设计依据

### 为什么由我来做

这个选题连起了三段经历：speech authentication 研究（物理声学特征）、哲学课的 voice deepfake 项目、XR lab 的 Unity 开发经验。面试时"为什么想做这个"有一条完整可信的故事线。

### 备选方向

**"用声音施法"**：咒语效果由音高、节奏和情绪决定，而不是关键词识别。更轻量，可以作为EARWITNESS《耳证》的降级方案。

待补：核心玩法循环图、MVP 范围（Chunk 5），以及我个人的动机陈述。

## 分工与资源需求

调研、写作、画图和做 deck 由 Claude 在聊天里完成；**凡是需要真实运行模型或实机测试的部分，Claude 都做不了**，按下表交给 Claude Code + 5080 或我本人。这些都属于 Chunk 7，是加分项；时间不够时在 deck 里标"需实测"并写清测试方法。

| 任务 | 谁来做 | 原因 / 说明 |
| --- | --- | --- |
| 调研、核实、写内容、画流程图和架构图、做 deck | Claude（聊天） | 有 web search、Docs、Slides 工具 |
| 本地跑开源 3D 生成模型（如 Hunyuan3D、TRELLIS），拿到真实样例 | Claude Code + RTX 5080 | 聊天环境没有 GPU，也不能下载模型权重 |
| 3DGS 场景训练与压缩 | Claude Code + RTX 5080 | 训练需要大显存，笔记本跑不动 |
| 统计生成模型的面数、拓扑，导入 Unity 检查 collider | Claude Code + 5080，我本人在 Unity 里确认 | 需要本地 Unity 工程 |
| Quest 实机帧率测试与截图 | 我本人 | 只有实机能验证 72–90 fps |
| 空间音频小样（HRTF、occlusion 效果录屏） | 我本人 + Claude Code | 需要 Unity 和耳机实听 |
| 编辑 deck、写文档 | 笔记本（Ryzen 5 4600H，16GB RAM） | 只做轻量工作，不跑任何生成模型 |
| 面试时的个人表达、独立思考的最终措辞 | 我本人 | Claude 只能起草，观点必须是我自己的 |

交给 Claude Code 的任务，Chunk 7 开始前由 Claude 写好具体 prompt 和验收标准（跑哪个模型、记录哪些指标、产出什么截图）。

## 交付工具选型与 Tool Log

### 交付工具选型

最终交付选 **Claude Slides**：它能同时导出作业要求的 PDF 和 PPTX，图表可直接画在幻灯片里，我也能在线修改。下表是四个候选的对比。

| 候选 | 优点 | 缺点 | 结论 |
| --- | --- | --- | --- |
| Claude Slides | 在线可编辑；导出 PDF 和 PPTX；原生支持流程图和架构图 | 复杂动画有限 | 选用 |
| PPTX 文件（python-pptx 生成） | 原生 PowerPoint 格式 | 改一处要重新生成；图表难画 | 备选 |
| Canva | 模板美观 | 结构图连线和对齐弱；Claude 无法直接写入 | 不选 |
| 文档导出 PDF | 简单 | 不适合展示流程图和架构图 | 不选 |

画图工具同样有 draw.io、Figma、Excalidraw、ProcessOn 可选；由于图直接画进 Slides，暂不需要外部画图工具。

### Tool Log（Chunk 0）

| # | 工具 | 做了什么 | 结果 |
| --- | --- | --- | --- |
| 1 | memory\_read | 读取硬件信息 | RTX 5080 台式机；笔记本 Ryzen 5 4600H、16GB RAM |
| 2 | Artifact：list types | 查看可用的交付格式 | 有 Slides 类型，可导出 PPTX 和 PDF |
| 3 | Artifact：read Slides | 读取 Slides 制作规范 | 确认支持图表、演讲者备注 |
| 4 | web\_search × 3 | 搜索 World Labs Marble、Atlas、Google Genie 最新动态 | 发现 Atlas 和 Genie 4 两条新进展 |
| 5 | web\_fetch × 4 | 打开 Marble 发布博客、Atlas 产品页、Genie 4 发布页、Genie 4 开放页 | 确认版本与日期；发现 Atlas 已于 11 月 12 日正式发布、Genie 4 已于 11 月 18 日开放 |
| 6 | Claude Docs | 建立本文档并逐节填写 | 本文档 |

## 待办与下一步

下一步是 **Chunk 1：核实其余 7 个环节的模型版本**，与世界模型用同样的标准（打开官方原页、填 Source Log、标核实状态）。

- [ ] 3D 生成：Hunyuan3D、TRELLIS、Tripo、Meshy、Rodin 的最新版本与开源情况
- [ ] 3DGS / NeRF：主流重建工具，以及 3DGS 在 Quest 上实时渲染的现状
- [ ] 角色与动画：auto-rigging、text-to-motion、Audio2Face 的最新状态
- [ ] 音频：TTS / voice cloning、文生音效、空间音频 SDK
- [ ] 开发：Unity 官方 AI 工具、Unity MCP、code agent
- [ ] NPC：LLM NPC 平台现状
- [ ] 测试与发布：AI playtesting、自动性能优化、运行时生成（目前候选最少）
- [ ] 补齐世界模型的两条待核实记录（Genie 4 Gemini API 日期、Marble 1.1 官方来源）

需要我确认的事：工具评估维度的权重是否合适；EARWITNESS《耳证》作为主选题是否确定。

Chunk 1 核实结果见 Chunk 1：Source Log。

Chunk 2 工具对比见 Chunk 2：工具对比。

每次讨论的疑问、选择和 roadmap 变更见 决策与讨论记录。

Chunk 3 独立思考见 Chunk 3：独立思考。

Chunk 4 可视化见 Chunk 4：可视化。

Chunk 5 游戏选题见 Chunk 5：游戏选题 EARWITNESS《耳证》。

Chunk 6 deck 见 Chunk 6：Deck；Chunk 7 demo 实施说明见 Chunk 7：Demo 实施说明。
