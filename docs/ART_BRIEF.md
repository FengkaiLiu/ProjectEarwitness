# ART_BRIEF：教学关《声音工厂》美术方向说明

**本文用于下一步"概念图 → Marble Chisel 上风格"：说明场景要传达什么、哪些部分能交给 AI 改、哪些必须保持不变，并附可以直接复制的概念图 prompt 和 Chisel 风格描述。** 布局以 M1 白模为准（[WORKFLOW 阶段 9](WORKFLOW.md)），这一步只换"皮"，不改结构。

- 依据：[Chunk 5](<design/Chunk 5：游戏选题 EARWITNESS《耳证》.md>)（故事与教学关）、[Chunk 2](<design/Chunk 2：工具对比.md>) 环节 1–2（概念图 → Marble；人定布局、Chisel 上风格）、[Chunk 3](<design/Chunk 3：独立思考.md>) 观点 1（帧率优先）和人机分工表。
- 状态：草稿。风格方向、prompt 措辞都由 Fengkai 决定，可以直接改。
- 参考截图：`Captures/m1_player_view_front.png`（玩家视角）、`Captures/m1_player_view_back.png`（身后的门）。

## 1. 一句话方向

**一间仓促搭起来的"兼职配音录音棚"，其实是诈骗团伙收集声音样本的工厂：便宜、临时、被匆忙遗弃，只有服务器还在运转，正在删除证据。**

玩家应该在 3 秒内读出三件事：

1. 这里是录音棚：隔音棉、麦克风、对讲面板、玻璃后面的录音隔间。
2. 这里不正规：廉价出租屋改造，隔音做得马虎，到处是批量化的痕迹。
3. 时间紧迫：屏幕上的红色删除进度、闪烁的服务器指示灯。

## 2. 不能变的东西（设计约束）

这些都直接关系到玩法，概念图和 Chisel 都不能改：

| 约束 | 原因 | 出处 |
| --- | --- | --- |
| 布局、尺寸、三个隔间从左到右的顺序 | 尺度要在头显里验收；声音线索依赖位置 | M1 白模、Chunk 7 |
| **监听音箱在控制台左端，而且要显眼** | "声源位置不符"线索：隔间 3 在右边，声音却从左边来。玩家要能注意到这个音箱 | Chunk 7 场景布局 |
| 玻璃必须是**磨砂**的，只能看到人影 | "听"成为唯一手段 | Chunk 5 |
| 隔间 3 的人影要和隔间 1、2 **一样像真人** | 靠看分不出真假，必须靠听 | Chunk 5、WORKFLOW D15 |
| 隔间要看起来是**硬墙小房间**（隔音做得差，墙面大部分是硬的） | 隔间 1、2 的真声带混响，隔间 3 是干声。如果隔间看起来全是吸音棉，"有混响"就不合理 | Chunk 5 线索系统 |
| 对讲按钮、门、门禁、监听音箱、进度屏仍是 Unity 里的 mesh + collider | 这些是可交互物体，要稳定地进入物理和交互系统 | Chunk 2 环节 2 |

## 3. 视觉语言

### 色彩与光

| 区域 | 色调 | 光 |
| --- | --- | --- |
| 控制室 | 冷灰、深蓝灰；整体偏暗 | 主要来自显示器和设备的冷光；天花板一盏日光灯坏了一半 |
| 隔间 | 暖白、米黄 | 背墙的暖色灯箱从后面照亮，形成剪影 |
| 强调色 | 警示红（只用在删除进度和服务器告警上；2026-12-01 起二者是同一块屏：服务器旁的告警屏，WORKFLOW D35）、对讲按钮用琥珀色 | 红色只代表"证据正在消失"，不要拿来做装饰 |

**光照工具**：只用 Unity 自带的光照（实时灯光、Progressive Lightmapper、Light Probe），不用 Bakery 和 Magic Light Probes，这两个暂时用不了（WORKFLOW D21）。现在是全烘焙（D22），光源在 `Assets/Editor/Earwitness/M1Lighting.cs`：控制室只有一根亮着的日光灯、开着的显示器、服务器告警屏和机架状态灯；三个隔间各一个一样的暖色灯箱。

整体对比：**暗的控制室看向亮的隔间**，玩家的视线自然落在三个人影上。

### 材质关键词

廉价复合地板、磨损的地毯拼块、刷白的石膏板墙、局部贴歪的灰色隔音棉（只在控制室和隔间的少数位置）、磨砂亚克力、粘着胶带的线缆、贴满便签的显示器边框。

### 叙事细节（只用于不可交互的装饰）

- 墙上的"兼职配音，日结"招聘海报（文字模糊或用虚构文字，**不要出现真实的平台名、品牌或人名**）。
- 成堆打印出来的台词稿，标着编号，暗示"批量收集"。
- 角落的服务器机架：指示灯闪烁，线缆杂乱。
- 桌上没喝完的外卖杯、匆忙丢下的椅子，表现"团伙刚撤离"。

### 避免

- **恐怖片的血腥和惊吓元素**：基调是悬疑反诈，不是恐怖。
- **高频细纹理**（细条纹、密集网格、小字）：在头显里会闪烁和摩尔纹。
- 大面积镜面、玻璃反射、体积光、雾：在一体机上开销大。真实感靠材质和布光，不靠特效（Chunk 3 观点 1）。
- 把隔间 3 画得跟另外两个不一样（比如更暗、更诡异）：等于直接把答案告诉玩家。
- 模仿具体艺术家或具体游戏的风格。

## 4. 每个元素交给谁做

| 元素 | 现在（白模） | 风格化方式 | 负责 |
| --- | --- | --- | --- |
| 控制室和隔间的墙、地、天花板 | 灰色方块 | **Marble Chisel**：以白模为结构，用文字描述风格 | Fengkai 跑 Chisel，Claude 导入并检查预算 |
| 海报、台词稿、外卖杯、服务器机架等装饰 | 无 | Chisel 一起生成；单件道具也可以用 Tripo | 同上 |
| 控制台、对讲面板、门、门禁、监听音箱、进度屏 | 方块 + collider | Unity 里保留 mesh + collider，只换材质；需要细模时用 Tripo（可直接设定目标面数） | Claude |
| 三个人影 | 胶囊体 + 球 | M1–M6 保持剪影；以后要做角色模型时再用 Tripo / Hunyuan 加自动绑定 | 暂不处理 |
| 磨砂玻璃 | Unity 透明材质 | 保留 Unity 材质（透明度要可调） | Claude |

## 5. 概念图 prompt

**用法**：用任意文生图工具（Chunk 2 环节 1 列了几个候选，版本本轮未核实）。能用图生图的话，把 `Captures/m1_player_view_front.png` 作为构图参考，结构会更贴近白模。这些图之后可以作为 Marble 的图像输入（Chunk 2 环节 1）。

每张图生成 3–4 个变体，挑出来的放进 `Captures/concept/`，文件名写明 prompt 编号，例如 `C1_v2.png`。

**通用负面词**（工具支持时加上）：
`gore, blood, horror monster, jump scare, readable brand logos, real company names, text watermark, glossy reflections, fog, volumetric light, fisheye distortion, cluttered high-frequency patterns`

### C1 玩家视角：看向三个隔间（主视觉）

```
Interior concept art, first-person eye-level view (1.6 m) from inside a cramped, makeshift voice-recording
control room in a near-future city. In front: a dark mixing desk with a simple three-button intercom panel
(amber buttons) and one boxy studio monitor speaker clearly placed on the LEFT end of the desk.
Beyond the desk, a wall with three frosted-glass windows side by side, each revealing a small recording booth
lit warmly from behind; inside each booth a single human silhouette stands still next to a microphone stand —
the three silhouettes look equally human. Above the middle window, a small screen shows a red progress bar
labelled with unreadable glyphs. Cheap rental-office materials: painted drywall, worn carpet tiles,
crooked grey acoustic foam patches, taped cables. Cool blue-grey control room, warm backlit booths,
tense investigative mood, grounded realism, clean readable shapes, 16:9.
```

中文说明：主视觉，用来定整体风格。重点检查左侧音箱是否显眼，三个剪影是否一样像真人。

### C2 反打广角：从隔间一侧看控制室

```
Interior concept art, wide establishing shot looking back from behind the frosted-glass booth wall into a
small, dim voice-recording control room. A mixing desk with a monitor speaker on the far left, a steel door
with a keypad on the back wall, a server rack in the corner with blinking status LEDs and messy cables,
scattered printed scripts and an abandoned office chair, a recruitment poster for "part-time voice acting"
with unreadable text. Cheap converted rental office, painted drywall, worn carpet tiles, a half-broken
ceiling fluorescent light. Cool desaturated palette with a single red alert glow from a screen,
abandoned-in-a-hurry atmosphere, grounded realism, 16:9.
```

中文说明：定控制室的叙事细节，以及门、门禁和服务器机架的风格。

### C3 隔间内部

```
Interior concept art, inside a tiny makeshift vocal recording booth, about 1.6 m wide and 2 m deep.
Hard painted walls with only a few small, poorly placed acoustic foam squares (the room is visibly
under-treated and echo-prone), a warm light box on the back wall, a microphone on a stand with a pop filter,
a music stand holding a numbered script page, a frosted-glass window facing the control room.
Cheap, temporary, slightly claustrophobic, warm white light, grounded realism, 4:3.
```

中文说明：隔间要看起来"会有回声"，这样真证人的混响才合理（见第 2 节约束）。

### C4 控制台细节

```
Prop concept sheet, a worn studio mixing desk viewed from slightly above: a simple intercom panel with three
large amber push buttons numbered 1, 2, 3, a boxy black studio monitor speaker on the left end facing the
operator, a gooseneck talkback microphone, sticky notes on the edge, coffee rings, a taped cable bundle.
Chunky, readable, game-ready forms with large shapes and low detail density, neutral grey background, 4:3.
```

中文说明：给 Unity 里的可交互物体定造型；要做细模时这张图可以作为 Tripo 的输入。形状要大块、易读，面数控制在预算内。

### C5 删除进度屏与服务器告警

```
UI-in-world concept, a small wall-mounted screen in a dark control room showing a single thick red progress bar
at about 40 percent with a pulsing warning icon and minimal unreadable glyphs, next to a server rack with
blinking red and green LEDs. Bold, minimal, high contrast, readable at 2.5 m distance in VR,
no fine text, 16:9.
```

中文说明：进度屏要在 2.5 m 外一眼看清；文字少、对比强，不要用细小字体。

## 6. Marble Chisel 风格描述

在 Chisel 里导入白模作为结构（见下文"白模导入 Chisel"），再用下面这段文字描述风格：

```
A cheap, hastily converted voice-recording studio inside a rental office, used by a scam ring and just
abandoned. Control room: dim, cool blue-grey, painted drywall, worn carpet tiles, a few crooked grey foam
panels, taped cables, a half-broken fluorescent ceiling light, a server rack in the corner, scattered printed
scripts, recruitment posters with unreadable text. Three small booths behind frosted glass: hard painted walls
with only sparse foam squares, warm light boxes on the back walls. Grounded realism, no gore, no brand logos,
no readable text.
```

### 白模导入 Chisel

- **支持的格式**：Chisel 可读取 GLB、GLTF、OBJ、FBX，以及 SVG / DXF 曲线（Fengkai 2026-11-30 确认）。
- **已导出**：`Exports/Chisel/earwitness_m1_shell.obj`（要上风格的外壳，432 三角面）和 `earwitness_m1_layout_reference.obj`（完整布局，只作参考）。坐标约定和导出内容见 [Exports/Chisel/README.md](../Exports/Chisel/README.md)。用 OBJ 是因为不需要给 Unity 加导出包。
- **导出给 Unity 时**：只用 **mesh + collider mesh**，**不用 Gaussian splat**。Meta 建议一体机上 splat 不超过 15 万个、一次只渲染一个，而且碰撞检测不稳定（Chunk 1 Source Log）。

## 7. 导回 Unity 的验收标准

导入后由 Claude 检查，并把结果记进 [TOOL_LOG.md](TOOL_LOG.md) 和 [MEASUREMENTS.md](MEASUREMENTS.md)：

| 项目 | 标准 | 说明 |
| --- | --- | --- |
| 环境外壳面数 | **≤ 20 万三角面**（建议值） | 这是我们自己分配的预算，不是 Meta 的数字：Quest 3 每帧建议 130–180 万，留出角色、道具和余量 |
| 尺度 | 与白模误差 < 5 cm；门高约 2.08 m、窗台 0.9 m | 在头显里复查 |
| 贴图 | 单张 ≤ 2048²，ASTC 压缩 | 工程默认已设为 ASTC |
| 碰撞 | 用导出的 collider mesh 或沿用白模 collider | 可交互物体不受影响 |
| 声学几何 | **Acoustic Ray Tracing 仍使用白模几何**（简单、封闭），风格化 mesh 只负责显示 | 保证 M2 的混响和遮挡线索稳定、可调 |
| 帧率 | 在 Quest 3 上 ≥ 72 fps（OVR Metrics） | 不达标就回到 Chisel 降低细节，或在 Unity 里减面 |
| 玩法约束 | 第 2 节逐条检查 | 特别是左侧音箱是否显眼、三个人影是否一样 |

### 第一次导回（2026-12-01）

| 项目 | 结果 |
| --- | --- |
| 面数 | 道具 41,856 面（隐藏重复物体后可见 34,268），整个场景 39,836：远低于 20 万 |
| 尺度 | 外壳与白模逐点一致，误差 0 |
| 贴图 | Chisel 的 mesh 只能导出灰模（材质名 Graybox）。改为在 Unity 里按名称分组上纯色材质，不用贴图（WORKFLOW D20）；配色参考 Chisel 的控制室渲染图，存在 [art_ref/](art_ref/) |
| 碰撞 / 声学 | 道具不加 collider，碰撞和声学都用白模 |
| 帧率 | 待头显实测 |
| 玩法约束 | 隐藏了 9 个重复或冲突的物体、挪了 1 张海报，清单和理由在 `Assets/Editor/Earwitness/ChiselProps.cs` 和 [TOOL_LOG](TOOL_LOG.md) #35、#37 |

Chisel 渲染的隔间内景几乎全黑：它不把隔间灯箱当光源。隔间配色按第 3 节（暖白、米黄）。

下次在 Chisel 里注意：它的隔间编号是左右镜像的（它的 "Booth 1" 在我们的隔间 3，导入时已自动改名）；不要再生成监听音箱、门禁键盘、对讲按钮、门扇和第二块进度屏，这些由 Unity 负责。

## 8. 建议的执行顺序

1. Fengkai 在头显里验收 M1 白模的布局和尺度。**布局改了就先改白模**，再做风格。
2. 用 C1–C5 生成概念图，挑定风格（可以改 prompt）。
3. 在 Chisel 里导入 `Exports/Chisel/earwitness_m1_shell.obj`，配上挑中的概念图和第 6 节的文字生成风格化外壳，导出 mesh 和 collider mesh（GLB 或 FBX 都可以）。
4. Claude 导入 Unity，按第 7 节验收，记录面数和帧率。
5. 风格化外壳不影响 M2–M4 的玩法开发，可以和音频、交互并行推进。
