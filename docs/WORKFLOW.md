# WORKFLOW：开发流程与决策记录

**本文按时间顺序记录 demo 开发的每个阶段做了什么、为什么这样决定、谁做的决定，并链接到细节所在的文档。** 逐条命令和结果见 [TOOL_LOG.md](TOOL_LOG.md)，下文的"TOOL_LOG #n"指那里的第 n 步。实测数据见 [MEASUREMENTS.md](MEASUREMENTS.md)。

- 当前进度（2026-12-01）：**M0–M5 的 PC 端部分都已完成并由 Fengkai 验收**（M5 读数清楚；删除进度屏已按 Fengkai 意见搬到服务器告警屏）。下一个是 M6 性能与试玩，基本都要头显。M1 白模加入了 Chisel 道具、纯色材质和烘焙光照；M2 空间音频和 M3 语音已由 Fengkai 戴耳机验收通过；M4 交互与流程 Fengkai 用鼠标亲手玩过（"对于 demo 来说 works"）。2026-12-01 Fengkai 拿到了 Quest 3，在头显里玩完 M5：尺度、复听、手柄射线、握把全部通过，帧率平均 72.3 / 72（TOOL_LOG #97）；门开后密码数字盖在门上的问题已修，Fengkai 复测“门正常了”（#98–#100）。M6 还差至少 3 人试玩。笔试 deck 已按 Fengkai 要求写完（阶段 18，[链接](https://claude.ai/artifact/AGVUvs49ipVeSeUYzXzfDy)）。
- 记录人：Claude Code（开发 agent）。Fengkai 负责决策和头显验收。

## 文档地图

| 文档 | 作用 | 什么时候看 |
| --- | --- | --- |
| [Chunk 7：Demo 实施说明](<design/Chunk 7：Demo 实施说明.md>) | **实施规格**：范围、验收标准、工作规则、里程碑 M0–M7、场景与台词 | 开工前；每个里程碑开始时 |
| [Chunk 5：游戏选题](<design/Chunk 5：游戏选题 EARWITNESS《耳证》.md>) | 故事、教学关流程、线索系统、设计原则 | 做玩法和关卡时 |
| [Chunk 2：工具对比](<design/Chunk 2：工具对比.md>) | 每个环节的工具初选和理由 | 选工具时 |
| [Chunk 3：独立思考](<design/Chunk 3：独立思考.md>) | "帧率优先"、"Agent + MCP + 人工检查点"等原则 | 做取舍时 |
| [Chunk 1：Source Log](<design/Chunk 1：Source Log.md>) | 外部事实的来源（Quest 面数预算、SDK 能力等） | 引用数字时 |
| [Chunk 0：框架与方法论](<design/Chunk 0：框架与方法论.md>) | 核实标签（已核实 / 厂商自述 / 待核实 / 需实测）、分工 | 写结论时 |
| [TOOL_LOG.md](TOOL_LOG.md) | 每一步的工具、改动文件、结果，以及版本核实表 | 查细节、复盘 |
| [MEASUREMENTS.md](MEASUREMENTS.md) | 需实测项目的结果 | 头显测试后 |
| [ART_BRIEF.md](ART_BRIEF.md) | 美术方向、不能变的约束、概念图 prompt、Chisel 风格描述、导回 Unity 的验收标准 | 做概念图和 Chisel 之前 |
| [README.md](../README.md) | 环境概览、常用菜单、没有头显时怎么玩 | 快速上手 |
| [Tools/VoiceGen/README.md](../Tools/VoiceGen/README.md) | 本地 CosyVoice 3 的安装复现、踩过的坑、M3 生成脚本 | 重新生成台词时 |
| [Exports/Chisel/README.md](../Exports/Chisel/README.md) | 白模 OBJ 的坐标约定和导出内容 | 再跑 Chisel 之前 |
| [art_ref/](art_ref/) | Chisel 渲染的控制室参考图（配色依据） | 调材质时 |

## 总流程

```mermaid
flowchart TD
    M0[M0 环境<br/>Unity 6.3 + Meta XR 209 + MCP] --> M1[M1 白模场景<br/>M1SceneBuilder]
    M1 --> ART[美术支线<br/>白模 OBJ → Chisel → GLB 道具<br/>按名称上纯色材质]
    ART --> LIGHT[烘焙光照<br/>Unity 自带，D21–D22]
    M1 --> M2[M2 空间音频<br/>HRTF + Acoustic Ray Tracing<br/>隔间 3 从监听音箱出、干声]
    LIGHT --> M2
    M2 --> M3[M3 语音<br/>CosyVoice 3 本地生成<br/>证人加气息，AI 抹平]
    M3 --> M4[M4 交互与流程<br/>对讲 / 指认 / 进度 / 门禁 / 结局]
    M4 --> M5[M5 声纹鉴定仪<br/>对准声源看波形、气息、微抖动]
    M5 --> STOP([M0–M5 PC 端已验收<br/>下一个：M6 性能与试玩<br/>等拿到 Quest 3])
```

每次重建场景（菜单 Earwitness ▸ M1 ▸ Build Whitebox Scene）都按这条线从头生成：白模 → Chisel 道具与材质 → 灯光和探针 → 音频 → M4 流程 → M5 鉴定仪 → 探针锚点 → 烘焙光照 → 烘焙声学。

每个阶段结束都做一次 Git 提交，提交说明格式为 `[工具] 做了什么 —— 为什么`（Chunk 7 工作规则 2）。

## 分阶段记录

### 阶段 1：读文档、定范围

- **做了什么**：读 Chunk 0–5、7，把它们复制到 `docs/design/`（Chunk 6 是 deck，与 demo 无关，没有复制）。
- **决策**：严格按 [Chunk 7](<design/Chunk 7：Demo 实施说明.md>) 的启动 prompt 执行：**只做 M0，做完就停**，不自动进入 M1。
- **依据**：Chunk 7 工作规则 3"里程碑结束必须停下"。

### 阶段 2：检查环境（TOOL_LOG #1）

- **发现**：本机只装了 Unity 2022.3.22f1，而 Chunk 7 要求 Unity 6 LTS。RTX 5080 16GB，git、Python 3.14、uv 都已就绪。C 盘只剩 32 GB。
- **影响**：必须先装新编辑器，这是 M0 里耗时最长的一步。

### 阶段 3：核实版本（TOOL_LOG #2、#9，版本表）

Chunk 7 工作规则 5 要求每个包都去官方来源查版本，不能凭记忆。

| 组件 | 查的来源 | 结论 |
| --- | --- | --- |
| Unity | Unity Release API、Unity 论坛公告 | 6.3 是 6.0 之后第一个 LTS；最新补丁 6000.3.29f1（2026-11-19） |
| Meta XR SDK | Meta npm registry、Meta 下载页 | 209.0.0；最低 Unity 6000.0.66f2，已不支持 2022.3 |
| OpenXR 等 Unity 包 | packages.unity.com，**加上编辑器自带的包清单** | 选编辑器验证过的版本（见决策 D3） |
| MCP for Unity | GitHub tag、PyPI、官方安装文档 | 包 v10.3.0，服务器 `mcpforunityserver==10.3.0` |

还查到一条风险：Meta 论坛有"SDK 203 在 Unity 6.3 下出现 OpenXR 版本警告"的记录，状态是 Closed，没有给出修复版本。我们用 209，至今没出现这个警告。

### 阶段 4：安装编辑器（TOOL_LOG #3、#4）

- 用 Unity Hub 的命令行，把安装路径设成 `D:\Unity\Editors`，再装 6000.3.29f1 和 Android 模块（SDK、NDK、OpenJDK），共约 18 GB。
- 下载期间并行准备 Git 仓库和文件，不空等。

### 阶段 5：手写工程骨架（TOOL_LOG #5–#8）

没有用 Unity 模板，而是直接写出能决定工程形态的文件，让 Unity 首次打开时补齐其余部分：

| 文件 | 内容 |
| --- | --- |
| `Packages/manifest.json` | Meta 的 scoped registry + 固定版本的依赖 |
| `.mcp.json` | Claude Code 用 stdio 启动 MCP for Unity 服务器 |
| `Assets/Editor/Earwitness/ProjectSetup.cs` | Player、URP、OpenXR 设置 |
| `Assets/Editor/Earwitness/MetaSetupCheck.cs` | 调用 Meta 的 Fix All 并列出剩余问题 |
| `Assets/Editor/Earwitness/M0SceneBuilder.cs` | 生成 M0 场景 |
| `Assets/Editor/Earwitness/QuestBuild.cs` | 打包 APK |
| `.gitignore`、`README.md`、`docs/*` | 仓库规范与文档 |

**决策**：所有配置都写成可以在批处理模式运行的脚本，见决策 D5。

### 阶段 6：批处理配置与打包（TOOL_LOG #10–#16）

| 顺序 | 批处理调用 | 结果 | 日志 |
| --- | --- | --- | --- |
| 1 | 首次打开工程 | 解析 74 个包，0 个编译错误 | `Logs/batch_01_import.log` |
| 2 | `ProjectSetup.ConfigureForQuestBatch` | IL2CPP、ARM64、Vulkan、URP、OpenXR 和 Quest 相关功能 | `Logs/batch_02_config.log` |
| 3 | `MetaSetupCheck.FixAllBatch` | Meta 待修复项 16 → 2 | `Logs/batch_03_metafix.log` |
| 4 | `M0SceneBuilder.BuildBatch` | `Assets/Scenes/M0_Bootstrap.unity` | `Logs/batch_04_scene.log` |
| 5 | `QuestBuild.BuildApkBatch` | `Builds/Earwitness_Quest.apk`，61 MB，0 错误 | `Logs/batch_05_build.log` |

第 3 步第一次编译失败：Meta 的 `OVRConfigurationTask` 是 internal 类型，不能直接引用。改成反射读取后通过，这部分只用于诊断（`FixAllAsync` 本身是公开 API）。

### 阶段 7：没有头显时的 PC 预览（TOOL_LOG #15、#17–#19）

- `adb devices` 显示没有设备。Fengkai 说明 Quest 3 明天才拿到，今天先在 Unity 里预览。
- 查到 Meta XR Simulator 的 UPM 包已经弃用，现在要用独立安装程序，见决策 D7。
- 编辑器打开后弹出 Input System 提示，Fengkai 按建议把输入设置选为 **Both**，见决策 D8。
- 编辑器打开时，Meta XR Audio 自动注册为空间化插件，正好是 M2 需要的设置。

### 阶段 8：接通 MCP 并用它修复问题（TOOL_LOG #20–#23）

1. 读 MCP for Unity 的源码，发现它默认用 HTTP，而 `.mcp.json` 配的是 stdio。Fengkai 在 Window ▸ MCP for Unity 里切到了 stdio。
2. 重启 Claude Code 后第一次连接失败，原因是 Unity 编辑器在重启过程中关掉了。重新打开编辑器后，bridge 在 6400 端口监听，连接成功。
3. 通过 MCP 读到 M0 场景层级和控制台，**M0 的"agent 能读场景和控制台"验收通过**。
4. 用 MCP 的 `execute_code` 同时检查 Android 和 Standalone 两个平台的 Meta 设置，发现 Standalone 有 1 个 Required 项（要求手动选 D3D11），修复后把改动写回 `ProjectSetup.cs`，保证以后能复现。

### 阶段 9：M1 白模场景（TOOL_LOG #24–#28）

Fengkai 确认后开始 M1。做法和 M0 一样：先写可复现的生成脚本 `M1SceneBuilder.cs`，再通过 MCP 在开着的编辑器里运行，最后用 MCP 截图检查。

**布局**（单位：米；玩家站在原点，面向 +Z；规格来自 [Chunk 7「场景布局」](<design/Chunk 7：Demo 实施说明.md>)）：

| 物体 | 位置与尺寸 | 为什么 |
| --- | --- | --- |
| 控制室 | 5 × 4 m，层高 2.8 m | 小型录音棚控制室的常见尺寸，站着就能看全三个隔间 |
| 控制台 | 2.4 m 宽、0.75 m 高，前缘距玩家 0.55 m | 站立时伸手能碰到对讲面板 |
| 对讲面板 | 控制台中间，向玩家倾斜 15°，三个按钮对应三个隔间 | M4 交互 |
| **监听音箱** | **控制台左端**，喇叭朝向玩家 | 隔间 3 在右边，声音却从左边来：这就是"声源位置不符"线索 |
| 磨砂玻璃墙 | 距玩家 2.05 m；三扇 1.3 × 1.3 m 的窗，窗台高 0.9 m | 只能看到人影，"听"成为唯一手段（Chunk 5） |
| 三个隔间 | 每个约 1.6 m 宽、2 m 深；1、2 放人形占位，3 放带支架的人形模特 | Chunk 7 M1 |
| 删除进度屏 | 中间那扇窗的上方，进度条从左边缘缩放（**2026-12-01 已搬到右墙服务器旁的告警屏，见 D35**） | 抬头就能看到；M4 用缩放驱动进度 |
| 门与门禁 | 玩家身后；门 0.95 × 2.08 m，门禁在门右侧 1.3 m 高 | Chunk 7 场景布局 |
| 音频锚点 | `AudioAnchors/` 下 4 个空物体：隔间 1、2 的嘴部高度；隔间 3 的"表面声源"；监听音箱的"真实声源" | M2 直接把声源挂上去 |

Fengkai 问到 Chunk 2 里的"LLM / 文生图出概念图 → Marble"，于是补写了 [ART_BRIEF.md](ART_BRIEF.md)，把这一步排在白模的头显验收之后（决策 D12）。

**检查结果**：8,112 三角面，约为 Quest 3 每帧建议上限的 0.5%。截图里磨砂玻璃后能看到人影，隔间 3 的模特与真人轮廓几乎相同。修了两处：监听音箱的朝向，以及隔间背光板的宽度。

### 阶段 10：Chisel 道具导回（TOOL_LOG #34–#38）

Fengkai 用白模外壳在 Marble Chisel 里生成了场景，导出 GLB。先用 Python 解析 GLB、逐个对照道具和可交互物体的位置（不依赖 Unity），再装 glTFast 导入，用 `ChiselProps.cs` 放进场景。

**上色**（TOOL_LOG #41–#43）：Chisel 只能导出灰模，另外能导出渲染图和 Splat。用控制室的渲染图当配色参考，在 Unity 里按物体名称分组上 11 个纯色材质（D20）。

Fengkai 把操作员椅子挪到了门所在的墙边，已写进导入脚本，重建场景不会丢（TOOL_LOG #39）；Fengkai 点了 Meta Project Setup 的 Fix，打开了手势追踪支持（#40，D10 已更新）。

**结论**：尺度和面数都没问题，但这次拿到的是**无贴图的灰模**：Chisel 补了大量叙事道具（服务器机架、海报、台词稿、坏日光灯、麦克风架、线缆），风格还没上。重复或违反第 2 节约束的物体全部用脚本隐藏，可交互物体仍然只有 Unity 里的那一份。


### 阶段 11：烘焙光照（TOOL_LOG #44–#48）

Fengkai 说明 Bakery 和 Magic Light Probes 暂时用不了，光照只用 Unity 自带的（D21）。看了上色后的截图，Fengkai 觉得光线不自然：全是单色，顶灯也不像在发光。原因是场景里只有一盏平行光加平坦环境光，灯具只是"亮色的面片"。改为在真实灯具的位置放面光源和点光源，用 Progressive GPU 全烘焙（D22）：

| 光源 | 类型 | 说明 |
| --- | --- | --- |
| 控制室日光灯 | 矩形面光源 | 坏了一半：只有一根灯管亮；门上方那盏是坏的，所以门这一侧偏暗 |
| 三个隔间的灯箱 | 矩形面光源，暖色 | 三个完全一样（隔间 3 不能看起来不同） |
| 操作员显示器 / 服务器告警屏 / 机架状态灯 | 面光源 / 面光源 / 点光源 | 蓝 / 红（红色只用在告警和删除进度上）/ 绿 |

调了三轮：日光灯太暗（面光源亮度要乘以面积，细灯管要给很高的强度）；Chisel 有 99 个网格没有 UV，被烘焙器跳过，改为只读探针；门、门禁、海报贴着墙，中心落在探针网格外，Unity 在网格外只给环境光，变成全黑，最后给它们设探针锚点。运行时没有实时光源，3 张 512² 光照贴图加 129 个探针。

### 阶段 12：M2 空间音频（TOOL_LOG #49–#56）

Fengkai 同意在拿到头显之前先在 PC 上做 M2，用耳机听。规格来自 [Chunk 7](<design/Chunk 7：Demo 实施说明.md>) 的 M2 一行和 [Chunk 5](<design/Chunk 5：游戏选题 EARWITNESS《耳证》.md>) 的线索表：

| 声源 | 位置 | 房间声学 | 玩家应该听到 |
| --- | --- | --- | --- |
| 隔间 1 | 左边隔间人影的嘴部 | 开 | 声音来自左前方，隔着玻璃，带隔间的混响 |
| 隔间 2 | 中间隔间人影的嘴部 | 开 | 声音来自正前方，带混响 |
| "隔间 3" | **控制台左端的监听音箱**（隔间 3 在右边） | **关（干声）** | 看着右边的人影，声音却从左边近处来，而且没有隔间的回声 |

做法：声源用 Meta XR Audio 的 HRTF；声学用 Acoustic Ray Tracing，几何只用白模（D16），人影用标签排除；隔间是硬墙（D17），控制室铺地毯、吸音天花板，让隔间的混响更明显。测试语音是 Windows 自带的语音合成（D23）。最大的坑是：**没有挂 MetaXRAudioReflection 效果的混音器，就没有任何房间声学**，第一次进 Play 时所有声音都是干声，是读插件参数才发现的（D24）。没有头显时用桌面鼠标转头（D25）。

**结果**：Fengkai 戴耳机实听，"1 声音像在 1，2 像在 2，3 像在 speaker"（PC 端通过）。

### 阶段 13：M3 语音生成环境（TOOL_LOG #57–#64）

Fengkai 同意安装本地 CosyVoice 3（Chunk 7 语音生成方案的第一优先级）。官方只支持 Linux，锁定的 PyTorch 2.3.1 也跑不了 RTX 5080；实际在 Windows 上原生装通了（torch 2.7.1+cu128，D27），没有用 WSL2。文本规范化的资源要登录 modelscope 才能下载，所以台词里的数字写成汉字（D26）。环境、权重都在仓库外，复现步骤和踩过的坑见 [Tools/VoiceGen/README.md](../Tools/VoiceGen/README.md)。实测显存约 4 GB、速度约 1.25 倍实时。

### 阶段 14：M3 参考录音与台词（TOOL_LOG #65–#74）

**参考录音**：Fengkai 提供 ElevenLabs 克隆的本人声音（Harry）和证人 1 的声音（Anna Su，Fengkai 确认有授权）。两段都是带情绪标签的文言文朗诵；用 Whisper 对齐时间戳，切出没有情绪标签的约 12 秒，再生成平静的现代口语参考（D28）。A / B 两版里 Fengkai 选了 B（"更有活力，有活人感"）。

**台词**：15 句全部用 CosyVoice 3 生成（D29），差别按 Chunk 7 设计：

| 角色 | 参考 | 处理 | Praat 均值（jitter / shimmer / HNR） |
| --- | --- | --- | --- |
| 证人 1（大学生） | Anna B | 插入吸气、叹气标记 | 1.98% / 7.18% / 13.3 dB |
| 证人 2（配音演员） | Harry B | 插入吸气标记 | 2.48% / 10.79% / 9.8 dB |
| 隔间 3（AI） | Harry B（同上） | 不插标记；WORLD 重合成：F0 和频谱包络平滑、非周期成分减半 | **1.45% / 9.07% / 12.5 dB** |

每句固定种子，用 Whisper 核对内容，生成参数（参考文件哈希、指令、种子、转写、Praat 指标）记在 `Tools/VoiceGen/m3_generation_log.json`。第一版"太完美"处理太弱，是换成 Praat 测量后才发现的。**给 M5 的提醒**：证人 1 是另一个人的声音，本身 shimmer 低、HNR 高；鉴定仪应以 jitter 为主，或者拿 AI 和证人 2 这一对来比。

**结果**：Fengkai 听后确认"Sounds right"：证人 2 与隔间 3 像同一个人，真假差别听得出来。

### 阶段 15：M4 交互与流程（TOOL_LOG #75–#80）

按 Fengkai 同意的默认方案做（D30、D31）：

| 环节 | 玩家做什么 | 游戏怎么反应 |
| --- | --- | --- |
| 开场 | 听 | 三个隔间依次求救；按任何隔间按钮可以跳过（状态提示在对讲面板后边缘，进度在右边服务器屏上，见阶段 17） |
| 调查 | 按 1 / 2 / 3 选隔间，再按 WHO / HOW / CODE 提问 | 那个隔间回答（隔间 3 的回答从左边的监听音箱出来） |
| 指认 | 选中一个隔间后按 ACCUSE | 指错：进度 +10 个百分点、警报；指对：音箱关机声 → 证人 1 惊讶 → 证人 2 报密码 → 进度停止 |
| 开门 | 在门边的门禁输入 3590 | 门向屋内打开，播结尾旁白，THE END |
| 失败 | — | 进度满 100%：EVIDENCE WIPED；按任意按钮重来 |

删除进度从 5% 开始，约 4 分钟涨满。头显里用右手柄射线 + 扳机，没有头显时用鼠标左键（右键转头）。用 MCP 在 Play 模式里自动操作，4 倍速走完了全部分支（TOOL_LOG #80）。

### 阶段 16：M5 声纹鉴定仪（TOOL_LOG #83–#88）

按 Fengkai 同意的默认方案做（D32）。鉴定仪放在控制台左侧；拿起来对准一个声源，屏幕显示那个声源**最近一句**的波形和两根指示条：

| 对准 | 屏幕显示 | MICRO-JITTER | BREATH |
| --- | --- | --- | --- |
| 隔间 1 的人影 | 证人 1 的最近一句 | 中（0.42–0.71） | 有 |
| 隔间 2 的人影 | 证人 2 的最近一句 | 高（0.78–1.00） | 有 |
| 隔间 3 的人影 | **NO SIGNAL**：那里根本没有声音发出 | — | — |
| 控制台左端的音箱 | "隔间 3"的最近一句 | **低（0.08–0.27）** | **无** |

MICRO-JITTER 是 Praat 实测的 jitter，三个角色之间没有重叠。BREATH 原计划也从音频测，但吸气声和停顿里的噪声分不开（TOOL_LOG #84），改为按生成时插入的气息标记显示，并如实标注（D33）。特征都离线算好，存在 `Assets/Resources/Earwitness/voice_features.json`，运行时不跑 Praat。

拿法：头显或 XR Simulator 里，右手柄靠近按握把；任何时候都可以按住 V 把它举到眼前。测试中发现本机的 **Meta XR Simulator 在运行**，它会让场景自动进入"头显模式"（鼠标指针和桌面转头停用、手柄射线出现），这是按设计的切换（D34）。

### 阶段 17：删除进度屏搬到服务器告警屏（TOOL_LOG #89–#91）

Fengkai 试用了鉴定仪（读数清楚；XR Simulator 里抓不起来，留到头显再测），并指出进度屏应该在服务器旁的红色告警屏上（D35）。搬过去之后它在玩家右后方，所以状态提示改到对讲面板上，警报声改为从服务器方向发出，正好提醒玩家回头看进度。Fengkai 确认新布局（"Looks good"，TOOL_LOG #92）。

### 阶段 18：笔试 deck（TOOL_LOG #93）

Fengkai 要求：回答笔试的五个问题，按题 5 → 1 → 2 → 3 各成一节，题 4 是格式（输出 PPT）；每页内容丰富但不乱，一眼能抓到重点，也能慢慢读细节；其他所有信息放进附录，但要有条理。新建了一个 Slides Artifact（旧版保留不动），53 页：

| 节 | 页数 | 内容 |
| --- | --- | --- |
| 开场 | 3 | 封面、五个问题怎么回答、一页总结 |
| 01 选题（题 5） | 11 | EARWITNESS 玩法、故事、教学关、线索，demo 截图与实测（M2 听得到、M3 测得出、M5 看得见），roadmap、风险、为什么由我来做 |
| 02 全链路（题 1） | 7 | 8 个环节的 AI 介入方式与推荐工具，每个环节加 demo 实际做法；demo 实证表；场景流水线（白模 → Chisel → 烘焙） |
| 03 前沿技术（题 2） | 6 | 技术地图、3DGS / NeRF / Mesh、文生 3D、世界模型时间线、大模型 Agent、语音生成链 |
| 04 独立思考（题 3） | 10 | 总论点、4 个观点、谁发现了什么问题、架构图、demo 的实际闭环图、优先级、声音切入点、结尾 |
| 附录 | 16 | 方法与打分、网页端决策记录 #1–#36（3 页）、demo 决策 D1–D35（3 页）、里程碑、版本、实测、踩坑、语音细节、光照与声学、来源 |

每页结构：小标题 → 结论式标题 → 一句加粗要点 → 卡片、表格或图 → 演讲者备注。数字全部取自本仓库的 TOOL_LOG、MEASUREMENTS、WORKFLOW 和 Chunk 0–7；NeRF 在 Quest 上没有核实到官方数据，只做定性判断。渲染检查用本地 headless Chrome：先用脚本测每页内容是否超出边界（53 页只有满版封面“超出”，按设计），再看缩略图，修了两处问题。PPTX 里中文字体可能被替换，提交建议导出 PDF（网页端决策记录 #34）。

### 阶段 19：头显验收（TOOL_LOG #94–#98）

Fengkai 拿到 Quest 3 后：重新打包到 M5 的 APK（64 MB），USB 调试授权（第一次授权没生效，重启 adb 后重新允许），安装后应用 0 异常。Fengkai 在头显里依次测了尺度与舒适度、M2/M3 复听、M4 手柄射线、M5 握把拿鉴定仪，全部通过。帧率用 adb logcat 的 VrApi 每秒统计代替 OVR Metrics 截图：198 秒平均 72.3 / 72，应用每帧约 3 ms，GPU 约 31%，余量很大，所以 Input Handling 的警告（D36）不用处理。

唯一问题：门打开后，密码数字盖在门上。原因是内置 GUI/Text 材质不做深度测试，换成自写的 Text3D shader（D37）。重建场景后，31 个 3D 文字全部换材质，玩家视角渲染确认门开时数字被挡住、门关时正常显示。重新装进头显后 Fengkai 复测：“门正常了”（TOOL_LOG #100）。

## 决策记录

| # | 决策 | 考虑过的选项 | 选择与理由 | 谁定 | 可逆性 |
| --- | --- | --- | --- | --- | --- |
| D1 | 只做 M0 | 一口气做到 M1、M2 | 只做 M0。Chunk 7 规定每个里程碑都要停下来验收 | Chunk 7 规则 | — |
| D2 | Unity 版本 | 6000.0 LTS（6000.0.85f2）；6000.3 LTS（6000.3.29f1）；6000.6 / 6000.7（非 LTS） | **6000.3.29f1**：最新的 LTS；Meta SDK 209 支持 6000.0 及以上；209 的更新说明里还修了 6.4 的兼容问题，说明 Meta 在跟进新版本 | Claude（Chunk 7 已定"Unity 6 LTS"） | 可升级小版本 |
| D3 | Unity 包用哪个版本 | registry 上的最新版（OpenXR 1.19.0）；编辑器自带清单里的验证版（OpenXR 1.16.1） | **验证版**：Unity 为 6.3 测过；Meta XR Operator 建议 OpenXR 1.17 以上，但这只是 Recommended 项，暂时不升级 | Claude | 改 manifest 即可 |
| D4 | 编辑器装在哪 | C 盘默认路径（会只剩约 17 GB）；D 盘；用户自己装 | **D:\Unity\Editors** | Fengkai | Hub 设置可改回 |
| D5 | 怎么配置工程 | 在编辑器里手动点；写批处理脚本 | **批处理脚本 + 菜单入口**：可复现、可审阅，每一步都留日志；Chunk 3 观点 4 要求"对开发者透明" | Claude | — |
| D6 | XR 后端 | Oculus XR Plugin；OpenXR + Meta 的 OpenXR 功能 | **OpenXR**：Meta Core SDK 209 自带 OpenXR 功能（MetaXRFeature），Unity 的 OpenXR 包也有 Meta Quest 支持，两者可以直接启用；"Meta 推荐 OpenXR"这一点本轮没有查官方原文，待核实 | Claude | 可切换 loader |
| D7 | 没有头显时怎么预览 | 已弃用的 `com.meta.xr.simulator` 包；独立安装的 XR Simulator；不用模拟器，只开 Play | **独立 XR Simulator，由 Fengkai 自己下载安装**：安装程序需要接受 Meta 的许可协议，下载应由本人操作 | Fengkai | — |
| D8 | Active Input Handling | 只用新 Input System（弹窗的建议）；Both | **Both**：Meta SDK 部分组件仍调用旧的 `UnityEngine.Input`，只开新系统可能报错 | Claude 建议，Fengkai 操作 | 改设置后重启 |
| D9 | MCP 传输方式 | HTTP（包的默认值，需要在 Unity 里手动启动服务器）；stdio | **stdio**：由 Claude Code 自己启动服务器，Unity 只需开着 bridge；服务器版本在 `.mcp.json` 里固定为 10.3.0 | Claude 建议，Fengkai 切换 | 改 `.mcp.json` 和 Unity 窗口设置 |
| D10 | Meta 剩下的建议项 | 全部 Fix All；只修 Required | **只修 Required**：手势追踪等 M4 交互设计时再决定；不为一个建议项升级 OpenXR。2026-12-01 更新：Fengkai 在编辑器里点了 Fix，手势追踪支持已打开（TOOL_LOG #40），手柄照常可用 | Claude；手势追踪一项由 Fengkai 改 | 随时可以再跑 Fix All |
| D11 | 渲染设置 | URP 默认值；面向一体机调低 | **4x MSAA、关闭 HDR、不用深度和不透明纹理、阴影距离 15 m**：Chunk 3 观点 1"帧率优先于画质" | Claude | 改 URP 资产即可 |
| D12 | 现在做白模还是先出概念图 / Marble | 先用 LLM 或文生图出概念图、用 Marble 生成场景；先做白模 | **先做白模**：Chunk 7 工作规则 7"先能玩，再好看"；而且白模本身就是 Marble Chisel 的结构输入（Chunk 2 环节 2：人定布局、Chisel 上风格），所以它是概念和风格那一步的前置，不是跳过 | Claude 按 Chunk 7 规则，Fengkai 已提问 | 白模可随时作为 Chisel 输入 |
| D13 | 怎么做出"磨砂玻璃后的人影" | 隔间里放实时灯光；背墙用自发光板 | **自发光背光板 + 一盏无阴影的平行光**：没有实时灯光的开销，人影靠背光形成剪影（Chunk 3 观点 1：帧率优先） | Claude | 改材质即可 |
| D14 | 场景里的文字 | TextMeshPro（中文需要单独导入字体资产）；旧版 TextMesh 只放数字和英文 | **M1 只放数字和英文**：Quest 上的中文字体回退无法保证；中文 UI 到 M4 再用 TMP 字体资产解决 | Claude | M4 替换 |
| D15 | 隔间 3 模特的外观 | 明显像假人；和真人几乎一样 | **几乎一样**（同样的轮廓，只多一个支架，而支架在窗台以下看不到）：看是看不出来的，必须靠听 | Claude，按 Chunk 5 的设计意图 | 改材质或形状即可 |
| D16 | 风格化后声学几何用什么 | 用 Chisel 导出的风格化 mesh；继续用白模几何 | **继续用白模几何**：简单、封闭，M2 的混响和遮挡线索稳定、可调；风格化 mesh 只负责显示（ART_BRIEF 第 7 节） | Claude 建议，待 Fengkai 确认 | 换 Acoustic Geometry 的来源即可 |
| D17 | 隔间的美术方向 | 专业录音棚（满墙吸音棉）；廉价临时隔间（硬墙为主） | **廉价临时、硬墙为主**：真证人的声音带混响才说得通；同时符合"诈骗团伙临时搭建"的故事 | Claude 建议，待 Fengkai 确认 | 改 prompt 即可 |
| D18 | 怎么把 GLB 导进 Unity | glTFast 最新版 6.21.0；编辑器验证版 6.14.1；用 Python 转成 OBJ（不加包） | **glTFast 6.14.1**：Unity 官方的 glTF 导入包；以后 Chisel 导出带贴图的版本时 OBJ 会丢材质；版本按 D3 用验证版 | Claude | 改 manifest 即可 |
| D19 | Chisel 道具和可交互物体冲突时怎么办 | 手动在场景里删；改 GLB；导入脚本里按名单隐藏 / 挪动 | **导入脚本里按名单处理**：GLB 保持原样，重新导出后再跑一次就行，每条处理都有理由写在代码里；隐藏而不删除，Fengkai 想恢复只要勾选 | Claude | 改名单即可 |
| D20 | 灰模怎么上风格 | 在 Unity 里按名称分组上纯色材质；用 Chisel 的 Splat；把渲染图投影烘焙到 mesh 上 | **Unity 按名称分组、纯色材质**：Chisel 的 mesh 只能导出灰模；Splat 在一体机上有 15 万个点、只能渲染一个的限制，碰撞也不稳（Chunk 1）；投影烘焙在没拍到的面上会穿帮。纯色材质最便宜，也最容易保证三个隔间一样。Chisel 渲染图只当配色参考 | Fengkai 提问、Claude 建议，Fengkai 同意 | 改 `ChiselProps` 里的规则和配色表 |
| D21 | 光照用什么工具 | Bakery + Magic Light Probes（Fengkai 有授权）；Unity 自带的光照 | **只用 Unity 自带的光照**：Bakery 和 Magic Light Probes 在 Fengkai 的另一个账号上，短时间内用不了（2026-12-01）。现在是一盏不投影的实时平行光 + 平坦环境光 + 自发光灯箱；以后要烘焙就用 Unity 的 Progressive Lightmapper 和 Unity 的 Light Probe，在 Quest 上的具体设置到时候再核实 | Fengkai | 账号恢复后可以再评估 |
| D22 | 实时光还是烘焙光 | 实时光源（每帧都要算，一体机上贵）；全烘焙（光照贴图 + 探针） | **全烘焙**：Chunk 3 观点 1"帧率优先"；场景是静止的室内，没有移动光源；烘焙能得到反弹光和软阴影，运行时几乎不花钱。可交互物体和以后的手、手柄从探针取光 | Claude | 改光源的 bake type 即可 |
| D23 | M2 测试语音用什么 | 等 M3 的正式配音；Fengkai 录；Windows 自带的语音合成 | **Windows 自带语音合成（Microsoft Huihui）**：本机自带、离线、不涉及任何人的声音；M2 只需要能分辨方向和混响的人声。隔间 2 和 3 用同一音色，提前对上设计（证人 2 与伪造者音色一致）。M3 全部替换 | Claude | 换 `Assets/Audio/M2_Test/` 里的文件即可 |
| D24 | 隔间 3 的"干声"怎么做 | 混响发送调到 -60 dB；关掉这个声源的房间声学 | **关掉房间声学**（`EnableAcoustics = false`，只剩直达声 + HRTF）：最接近"录音从音箱里直接放出来"。三个声源都接到同一个带 Reflection 效果的混音器，差别只在这一个开关上 | Claude，按 Chunk 7 M2 | 改一个勾选项 |
| D25 | 没有头显时怎么测转头 | 等头显；XR Simulator；桌面鼠标转头 | **桌面鼠标转头**（`DesktopHeadLook`）：没有 XR 设备时才启用，戴上头显或开 XR Simulator 会自动关闭 | Claude | 删掉组件即可 |
| D26 | 文本规范化（数字、符号读法） | modelscope 登录后下载 wetext 资源；ttsfrd（只有 Linux 安装包）；不用规范化，台词里直接写汉字 | **不用规范化，台词写成汉字**：整张台词表只有密码"3590"一处数字，写成"三五九零"即可；不为此注册账号 | Claude | 以后有令牌可以再补 |
| D27 | CosyVoice 装在哪 | WSL2（Chunk 7 的建议）；Windows 原生 | **Windows 原生 + uv + torch 2.7.1+cu128**：实测能跑，不用装系统组件；比 WSL2 少一层文件和显卡驱动转换 | Claude，Fengkai 同意安装 | 跑不通时再换 WSL2 |
| D28 | 参考录音带情绪、而且是文言文朗诵 | 直接用整段；只切最平的一段直接克隆台词；先用最平的一段生成一段平静的现代口语，再用它克隆台词 | **两步**：先切出唯一没有情绪标签的 11.7 s，再用 CosyVoice 生成平静的现代口语参考（A / B 两版由 Fengkai 挑），之后证人 2 和隔间 3 都从这段生成。原因：CosyVoice 会照搬参考录音的韵律，直接用朗诵腔克隆台词会像在念课文 | Fengkai 提议、Claude 细化 | 换参考文件即可 |
| D29 | 台词怎么生成、真假差别放在哪 | 只靠文本里的气息标记；只靠后处理；两者都用 | **两者都用**：证人台词插入 CosyVoice 支持的气息标记（有活人感），AI 台词不插、再用 WORLD 重合成把 F0 和振幅抹平。参数按 Praat 实测选定（TOOL_LOG #71），台词文字不改。全部用 `inference_instruct2` 加自由文本情绪指令 | Claude，按 Chunk 7 M3 | 改 `script_m3.json` 和 `gen_m3_lines.py` 的常量 |
| D30 | 手柄交互用什么 | Meta Interaction SDK（射线 / 戳按钮组件，配置较重）；Core SDK 的 OVRInput 自己做射线 | **OVRInput 自己做射线 + 扳机**：Chunk 7 规则 7"先能玩"；按钮都是普通 collider，鼠标和手柄共用同一个按钮组件；以后要手势交互再换 Interaction SDK | Claude | 换指针组件即可，按钮和流程不变 |
| D32 | 声纹鉴定仪怎么用 | 固定在控制台上的仪表；手持对准；自动显示正在说话的声源 | **手持对准**：玩家必须把它对着"声音来的地方"，对准隔间 3 的人影会得到 NO SIGNAL，对准音箱才有读数，把 M2 的"声源位置不符"线索又强化了一次 | Fengkai 同意（"Start M5"） | 改 `VoiceAnalyzer` 的目标列表 |
| D33 | BREATH 指示条的依据 | 音频检测吸气；生成时插入的气息标记；去掉这根条 | **生成时的气息标记，并如实标注**：音频检测分不开吸气和停顿噪声（真人 −24 至 −36 dB，AI −28 至 −37 dB），用它会让 AI 也显示"有气息"。jitter 是实测，仍是主要依据。以后如果要"可测量的气息"，需要在后期给证人台词混入可听见的吸气，再请 Fengkai 重新听 | Claude | 改 `gen_voice_features.py` 的 breath_bar |
| D34 | 本机开着 XR Simulator 时怎么办 | 强制桌面模式；按 XR 设备是否活动自动切换 | **自动切换**：模拟器活动时走头显逻辑（手柄射线、握把），同时保留 V 键举起鉴定仪，因为模拟器里的手柄用鼠标不好操作 | Claude | 改 `XRSettings.isDeviceActive` 的判断 |
| D35 | 删除进度屏放在哪 | 玻璃墙上方、正对玩家（M1 的做法）；服务器旁的红色告警屏 | **服务器告警屏**：删证据的就是这台服务器，红色也只用在这里（ART_BRIEF 第 3 节）。代价是它在玩家右后方，所以状态提示搬到对讲面板，警报声从服务器发出 | Fengkai 提出，Claude 补了状态提示的去处 | 改 `M1SceneBuilder.WipeScreenPos` |
| D36 | Active Input Handling 设成 Both，Unity 打包时警告 Android 不支持 | 保持 Both；只用旧版 Input Manager；只用新版 Input System | **暂时保持 Both**：我们的代码只用旧版 `Input`（桌面调试）和 `OVRInput`（手柄），两者在 Both 下都能用；只用新版会让鉴定仪每帧读 `Input.GetKey` 时报异常；只用旧版要重启编辑器，OpenXR 和 Meta 的部分包依赖新版 Input System。等头显实测帧率后再定：不到 72 fps 时再单独改、单独测 | Claude 判断，Fengkai 看到警告后提出 | 不改设置 |
| D37 | 3D 文字透过门显示 | 设全局 `unity_GUIZTestMode`；换 TextMeshPro；自写深度测试的文字 shader | **自写 `Earwitness/Text3D`**：外观和原来一样，只把深度测试改成 LEqual；不依赖引擎内部全局变量，也不用把 31 个标签换成 TextMeshPro 重新排版 | Fengkai 在头显里发现，Claude 定方案 | 新 shader + 共享材质，4 处建字代码改用它 |
| D31 | M4 的流程参数 | 见 2026-12-01 的默认方案表 | 按默认：对讲面板上选隔间再提问 / 指认；开场三句；5% 起、约 4 分钟涨满；门禁输入 3590；按钮只用英文和数字 | Fengkai 同意（"Start M4"） | 改 `GameFlow` 上的参数 |

## 意外情况与处理

| 情况 | 处理 | 教训 |
| --- | --- | --- |
| 本机没有 Unity 6 | 先核实版本，再问用户装在哪个盘 | 动大体积安装之前，先确认磁盘空间和安装位置 |
| `OVRConfigurationTask` 是 internal 类型，编译失败 | 改用反射，只用于诊断 | 调用第三方 SDK 时优先找公开 API |
| `com.meta.xr.simulator` 已弃用 | 改用独立安装程序 | 工具链变化快，每次都要查当下的官方文档 |
| 首次打开工程后 manifest 多出 2D、Timeline、IAP 4 等包 | 推测是 Unity 在没有 ProjectSettings 的工程里加了默认包（未查证）；IAP 4 后来被移除，来源未确认（TOOL_LOG #23） | 首次导入后要看一遍 manifest 的 diff |
| 重启 Claude Code 时 Unity 编辑器被关掉，MCP 找不到实例 | 重新打开编辑器，等 bridge 端口监听后再连接 | 用 MCP 前先确认 Unity 进程和 6400 端口 |
| Meta 检查只看当前平台，漏掉了 Standalone 的 Required 项 | 用 MCP 同时检查两个平台 | Link 和模拟器走的是 Standalone 平台，也要检查 |
| ASTC 已经设置，Meta 检查仍提示 | 记录下来，判断是缓存，不再处理 | 这是 Recommended 项，不影响验收 |
| MCP 刷新后找不到新建脚本里的菜单 | `refresh_unity` 改用 `mode=force, scope=all` | 新建文件要强制刷新；只刷新 scripts 不会导入新文件 |
| 截图发现监听音箱背对玩家 | 修改朝向角度后重建 | 白模阶段就截图检查，比到头显里才发现便宜 |
| Chisel 的 GLB 里带回了我们的白模外壳、11 组相机书签，而且隔间编号左右镜像 | 导入时跳过外壳和相机，按位置重新编号 | 外部工具的输出先解析一遍再导入，不要假设它只包含"新东西" |
| Chisel 导出的是无贴图灰模，不是风格化 mesh | 先作为道具布局用上，贴图等下一版 | ART_BRIEF 第 7 节的"贴图"一项要等风格化版本 |
| 面光源强度一样，灯管比灯箱暗得多 | 灯管强度 10 → 45 | 面光源的亮度要乘以面积，小灯管要给很高的强度 |
| 门、门禁、海报烘焙后全黑 | 给落在探针网格外的物体设探针锚点 | 贴墙物体的中心常在探针网格外；Unity 在网格外只给环境光，不会外推 |
| M2 第一次进 Play 时所有声音都是干声 | 读插件的只读参数（全局反射 = 0），查 Meta 文档，补上带 MetaXRAudioReflection 的混音器 | "能播放"不等于"效果开着"；用插件参数核对，不要只看有没有声音 |
| 编辑器窗口不在前台时 Play 模式不走帧 | 检查时临时打开 runInBackground | 用 MCP 在后台检查 Play 模式时要注意 |
| 门禁键盘左右反了 | 按玩家朝向重算 X 方向 | 面朝 -Z 时右手边是世界 -X；面向玩家的东西要按玩家视角排 |
| 进度条在 Environment 下被标成静态 | M4 设置里清掉静态标记 | 运行时要动的东西不能静态合批 |
| 编辑模式下射线全部落空 | 先 `Physics.SyncTransforms()` | 用 MCP 在编辑模式下做物理查询前要同步 |
| 吸气声从音频里测不出来 | BREATH 条改用生成标记，如实标注（D33） | 设计依赖的特征要先测一遍能不能区分，再定指示条 |
| XR Simulator 在运行时场景进入头显模式 | 按设计切换；V 键两种模式都能用（D34） | 测试前先看 XR 设备是否活动，别把模拟器状态当成 bug |
| 截图里标签和指示条看起来没对齐 | 读本地坐标确认是透视错觉，不改 | 斜着看的截图不能用来量对齐 |
| WORKFLOW 的阶段 11–15 没写进去（TOOL_LOG #81） | 从 git 历史定位到丢标题的提交，补回全部内容 | 文档替换必须先检查目标存在；写完要回读核对，不能只看脚本输出"ok" |
| 头显里门打开后，密码数字盖在门上（编辑器 Game 视图里不明显） | 内置 GUI/Text 材质不做深度测试；换成自写的 Text3D shader（D37），编辑器里按玩家视角渲染前后对比确认 | 文字、UI 这类“总在最上层”的材质，要专门测被前方物体挡住的情况 |

## 人机分工（截至 M4）

对照 [Chunk 3](<design/Chunk 3：独立思考.md>) 的人机分工表：

| 谁 | 做了什么 |
| --- | --- |
| Claude Code | 核实版本、安装编辑器和语音环境、写全部生成脚本（场景、道具、材质、光照、音频、语音、流程）、批处理与打包、通过 MCP 检查和自动走流程、写 Git 提交和文档 |
| Fengkai | 选安装盘；装 XR Simulator；改输入设置；切换 MCP 传输方式；跑 Chisel、下载渲染图；挪椅子；提供并授权参考录音；选参考版本；戴耳机验收 M2、M3；提出光照、文档等反馈 |
| 必须由人做、尚未做 | 头显内的尺度和舒适度、OVR Metrics 帧率、M2/M3 头显复听、M4 亲手玩和手柄射线、3 位试玩者盲听与指认（M6） |

## 从零复现 M0

```powershell
# 1. 安装编辑器（Unity Hub 命令行）
& "D:\Unity\Unity Hub\Unity Hub.exe" -- --headless install-path -s "D:\Unity\Editors"
& "D:\Unity\Unity Hub\Unity Hub.exe" -- --headless install --version 6000.3.29f1 --changeset 96d2fe17529c -m android android-sdk-ndk-tools android-open-jdk
```

```powershell
# 2. 依次运行批处理（工程根目录下执行；FixAllBatch 会自己退出，不要加 -quit）
$U = "D:\Unity\Editors\6000.3.29f1\Editor\Unity.exe"
& $U -batchmode -nographics -projectPath . -buildTarget Android -quit -logFile Logs/batch_01_import.log
& $U -batchmode -nographics -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.ProjectSetup.ConfigureForQuestBatch -quit -logFile Logs/batch_02_config.log
& $U -batchmode -nographics -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.MetaSetupCheck.FixAllBatch -logFile Logs/batch_03_metafix.log
& $U -batchmode -nographics -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.M0SceneBuilder.BuildBatch -quit -logFile Logs/batch_04_scene.log
& $U -batchmode -nographics -projectPath . -buildTarget Android -executeMethod Earwitness.EditorTools.QuestBuild.BuildApkBatch -quit -logFile Logs/batch_05_build.log
```

3. 打开编辑器：Active Input Handling 选 Both，Window ▸ MCP for Unity 里传输方式选 stdio，然后在工程目录启动 Claude Code。

## M0 验收清单

对应 [Chunk 7 里程碑表](<design/Chunk 7：Demo 实施说明.md>)中 M0 一行：

- [x] Unity 工程与 Git 仓库
- [x] 安装 Meta XR SDK 和 MCP for Unity
- [x] Claude Code 能读场景和控制台（TOOL_LOG #21）
- [x] 空场景能打包成 Quest APK（TOOL_LOG #16）
- [x] `docs/TOOL_LOG.md`
- [x] 在 Quest 3 里能进入场景，尺度自然（Fengkai 2026-12-01，TOOL_LOG #97）
- [x] 帧率基线写进 [MEASUREMENTS.md](MEASUREMENTS.md)：改用 adb logcat 的 VrApi 每秒统计，教学关全程平均 72.3 / 72（TOOL_LOG #97）

## 下一步

1. ~~Fengkai 在 PC 上亲手玩 M4~~：已完成（"对于 demo 来说 works"）。
2. ~~M5 声纹鉴定仪~~：已做完（阶段 16），Fengkai 试用读数清楚；进度屏已按 Fengkai 意见搬到服务器告警屏（阶段 17）。
3. Fengkai 确认后进入 **M6 性能与试玩**：OVR Metrics 帧率、三角面数、至少 3 位真人试玩（需要头显）。
4. ~~头显验收~~：已完成（TOOL_LOG #94–#98）。Fengkai 在 Quest 3 里全部通过，帧率平均 72.3 / 72；门上的数字已修，Fengkai 在头显里复测通过（TOOL_LOG #100）。下一步是 M6：至少 3 人试玩、指认成功率、隔间 3 干声盲听。
5. 笔试 deck 已发布（https://claude.ai/artifact/AGVUvs49ipVeSeUYzXzfDy，目前只有 Fengkai 能打开，分享在页面的 Share 菜单里）；拿到头显、测完帧率和试玩后，可以把 M6 结果补进 demo 页和附录的实测页。

## M2 验收清单（Chunk 7：转头能否分辨方向；隔间 3 是否听起来"不在隔间里"）

- [x] 每个隔间一个声源，开启 HRTF（隔间 3 的声源在监听音箱上）
- [x] 为控制室和隔间烘焙 Acoustic Ray Tracing（地图 READY）
- [x] 三个可播放的测试声源
- [x] Fengkai 戴耳机在 PC 上听：1 像在 1，2 像在 2，3 像在音箱（2026-12-01，只听了自动轮播；按钮交互属于 M4）
- [x] 头显里复听（Fengkai 2026-12-01 通过，TOOL_LOG #97）
- [ ] "隔间 3 干声的可辨识度"盲听（M6，至少 3 位试玩者），记进 MEASUREMENTS

## M3 验收清单（Chunk 7：证人 2 与隔间 3 是否"一模一样"，真假差别能否听出来）

- [x] 按台词表离线生成全部语音（15 句，`Assets/Audio/M3_Voices/`）
- [x] 证人 2 与隔间 3 用同一个音色（同一参考、同一生成方式）
- [x] 证人 1、2 加入气息；隔间 3 保持"太完美"（Praat 实测 jitter、shimmer 更低，HNR 更高）
- [x] 生成参数记录（`Tools/VoiceGen/m3_generation_log.json`：参考文件哈希、指令、种子、Whisper 转写、Praat 指标）
- [x] Fengkai 听：证人 2 和隔间 3 像同一个人，真假差别听得出来，没有发现读错（2026-12-01，"Sounds right"）

## M4 验收清单（Chunk 7：能否走通；紧张感是否足够）

- [x] 对讲面板按隔间通话；三个预设问题
- [x] 删除进度随时间增长；指错跳升 10 个百分点
- [x] 指对：关闭 AI 代理、真证人说出密码、开门、播放结尾
- [x] 从开场到结局的完整流程（MCP 自动操作走通，TOOL_LOG #80）
- [x] Fengkai 在 PC 上用鼠标亲手玩一遍："对于 demo 来说 works"（2026-12-01）；4 分钟和指错 +10% 保持默认
- [x] 头显里用手柄射线玩一遍（Fengkai 2026-12-01 通过；门开后密码数字盖在门上，已修，TOOL_LOG #98）

## M5 验收清单（Chunk 7：玩家能否看懂指示）

- [x] 手持道具对准声源时显示该段语音的波形和"气息 / 微抖动"指示条
- [x] 特征值离线计算（Praat，parselmouth），存成 JSON 供 Unity 读取
- [x] 读数正确：AI 的 MICRO-JITTER 低、无 BREATH；两位证人都高于 AI；隔间 3 的人影 NO SIGNAL（MCP 核对，TOOL_LOG #87）
- [x] Fengkai 试用（PC，按 V）：读数清楚（2026-12-01）
- [x] 头显里用手柄握把拿起来试（Fengkai 2026-12-01 通过，TOOL_LOG #97）

后续每个里程碑都会在本文追加一节"阶段记录"，并在决策表中继续编号。
