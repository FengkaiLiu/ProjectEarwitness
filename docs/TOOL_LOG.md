# TOOL_LOG — EARWITNESS《耳证》demo

每一步写明：用了什么工具、做了什么、改了哪些文件、结果如何（Chunk 7 工作规则 1）。版本号都来自官方来源当天的查询，查不到的标"待核实"。

## M0 环境（2026-11-30）

### 版本核实

| 组件 | 选定版本 | 依据 | 状态 |
| --- | --- | --- | --- |
| Unity Editor | 6000.3.29f1（Unity 6.3 LTS） | Unity Release API：`stream=LTS`，2026-11-19 发布，changeset `96d2fe17529c`；6.3 是 6.0 之后第一个 LTS（Unity 论坛公告） | 已核实 |
| Meta XR Core / Interaction / Interaction OVR / Audio SDK | 209.0.0 | Meta npm registry `npm.developer.oculus.com` 的 `dist-tags.latest`；Meta 下载页显示 All-in-One 209.0、更新于 2026-11-09、最低 Unity 6000.0.66f2 | 已核实 |
| Unity OpenXR Plugin | 1.16.1 | Unity 6000.3.29f1 编辑器内置清单中的验证版本（registry 最新正式版为 1.19.0，选验证版求稳） | 已核实 |
| XR Plugin Management | 4.6.1 | packages.unity.com `latest` | 已核实 |
| URP | 17.3.0 | Unity 6000.3.29f1 编辑器内置清单 | 已核实 |
| Test Framework / VS IDE / Input System | 1.6.0 / 2.0.26 / 1.20.1 | 同上（编辑器内置清单） | 已核实 |
| MCP for Unity（CoplayDev） | 包 v10.3.0（git tag），服务器 `mcpforunityserver==10.3.0` | GitHub tag 列表最新正式版 v10.3.0；PyPI 最新正式版 10.3.0；安装文档 coplaydev.github.io/unity-mcp | 已核实 |
| uv | 0.11.14（本机已装） | `uv --version` | 已核实 |
| glTFast（`com.unity.cloud.gltfast`，导入 GLB） | 6.14.1 | Unity 6000.3.29f1 编辑器内置清单中的验证版本（packages.unity.com 最新为 6.21.0，2026-11-11；按 D3 选验证版）；2026-12-01 加入 | 已核实 |
| CosyVoice（代码） | GitHub FunAudioLLM/CosyVoice main，提交 `074ca6d`；子模块 Matcha-TTS `dd9105b` | 2026-12-01 克隆；安装步骤以 README 和 HF 模型卡为准 | 已核实 |
| Fun-CosyVoice3-0.5B-2512（权重） | HF `FunAudioLLM/Fun-CosyVoice3-0.5B-2512`，9.08 GB，Apache-2.0 | HF 模型卡 | 已核实 |
| PyTorch / torchaudio（语音生成环境） | 2.7.1+cu128，Python 3.10.20 | download.pytorch.org/whl/cu128 上 Windows cp310 版本列表（2.7.1–2.11.0）；官方 requirements 锁定的 2.3.1+cu121 不支持 RTX 5080 | 已核实；RTX 5080 上实测可用 |

已知风险：Meta 开发者论坛有一条"Meta XR SDK 203 在 Unity 6.3 LTS 下 OpenXR API 版本不匹配警告"的记录，状态为 Closed、未给出修复版本。我们用的是 209，若出现同样警告会在此记录。

### 步骤记录

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 1 | Bash / PowerShell | 检查本机环境：只装了 Unity 2022.3.22f1；RTX 5080 16GB，驱动 621.01；git 2.53、Python 3.14、uv 0.11.14 | — | 需要新装 Unity 6 |
| 2 | WebSearch + WebFetch | 查 Unity 6 LTS、Meta XR SDK 最低版本、MCP for Unity 安装方式 | — | 见上方版本表 |
| 3 | Unity Hub CLI | Fengkai 选择把编辑器装在 D 盘：`install-path -s D:\Unity\Editors` | Unity Hub 设置 | 已生效 |
| 4 | Unity Hub CLI | `install --version 6000.3.29f1 --changeset 96d2fe17529c -m android android-sdk-ndk-tools android-open-jdk` | D:\Unity\Editors | 完成：编辑器 + Android SDK 34/35/36/37、NDK、OpenJDK，占用约 18 GB |
| 5 | git | `git init -b main`；把 Chunk 0–5、7 设计文档复制到 `docs/design/` | `.gitignore`、`docs/design/*` | 完成 |
| 6 | 手写 | Packages/manifest.json：Meta scoped registry + 上表版本 | `Packages/manifest.json` | 完成 |
| 7 | 手写 | `.mcp.json`：Claude Code 以 stdio 方式启动 MCP for Unity 服务器（版本固定 10.3.0） | `.mcp.json` | 完成 |
| 8 | 手写 | 编辑器脚本：Quest 项目设置、M0 场景生成、APK 打包（均可在批处理模式下运行，也可从菜单 Earwitness/ 调用） | `Assets/Editor/Earwitness/*.cs` | 完成 |
| 9 | 对照编辑器内置清单 | 读取 `Editor/Data/Resources/PackageManager/Editor/manifest.json`，把 OpenXR、Test Framework、VS IDE 改成 6.3 的验证版本 | `Packages/manifest.json` | 完成 |
| 10 | Unity batch（`Logs/batch_01_import.log`） | 首次打开工程，解析 74 个包、导入 | `ProjectSettings/*`、`packages-lock.json` | 0 个编译错误；全部包解析为上表版本 |
| 11 | Unity batch：`ProjectSetup.ConfigureForQuestBatch` | Player：IL2CPP、ARM64、API 32+、Vulkan、Linear、ASTC；URP 资产（4x MSAA、HDR 关）分配给 Graphics 和 6 个画质档；XR Management：Android 与 Standalone 均用 OpenXR loader；Android 启用 MetaQuestFeature、OculusTouchControllerProfile、MetaXRFeature，Single Pass Instanced | `Assets/Settings/*`、`Assets/XR/*`、`ProjectSettings/*` | 完成 |
| 12 | Unity batch：`MetaSetupCheck.FixAllBatch`（调用 Meta 公开 API `OVRProjectSetup.FixAllAsync`） | Meta Project Setup Tool 一键修复 | `Assets/Plugins/Android/AndroidManifest.xml`、`Assets/Oculus/*`、`Assets/Resources/*`、`ProjectSettings/*` | 未解决项 16 → 2，剩余两项都是 Recommended：未安装 Meta XR Simulator；未开启手势追踪（M0 只用手柄，留到 M4 再定） |
| 13 | Unity batch：`M0SceneBuilder.BuildBatch` | 生成 `M0_Bootstrap` 场景：OVRCameraRig（地面高度追踪）、6×6 m 地面、1 m 参考方块、1.75 m 人形参考柱、前方标线；加入 Build Settings | `Assets/Scenes/*`、`Assets/Materials/*` | 完成 |
| 14 | git | 5 次提交（见 `git log`），格式 `[工具] 做了什么 —— 为什么` | — | 完成 |
| 15 | adb（Unity 自带 platform-tools） | `adb devices` | — | 当前没有连接 Quest（Fengkai 2026-12-01 拿到 Quest 3） |
| 16 | Unity batch：`QuestBuild.BuildApkBatch`（`Logs/batch_05_build.log`） | 打包 M0 APK | `Builds/Earwitness_Quest.apk`（不进仓库） | 成功：61 MB、323 秒、0 错误；4 条警告均为 IL2CPP 提示（TextMeshPro 大方法单独生成 cpp），无需处理 |
| 17 | WebFetch | 查 Meta XR Simulator：`com.meta.xr.simulator` UPM 包自 v83 起已弃用，现为独立安装程序，Windows 最新 207.1（2026-10-14）；在 Unity 里用 Play 按钮旁的图标或 Window ▸ Meta ▸ Meta XR Simulator ▸ Activate 激活 | — | Fengkai 自行下载安装 |
| 18 | Unity Editor（GUI） | 打开工程；按提示把 Active Input Handling 设为 Both（而非只用新输入系统，因为 Meta SDK 部分组件仍调用旧 `UnityEngine.Input`），重启编辑器 | `ProjectSettings/ProjectSettings.asset` | 完成 |
| 19 | Unity Editor（自动） | 打开编辑器时 Meta XR Audio 自动注册为空间化与 ambisonic 插件，并生成声学材质映射 | `ProjectSettings/AudioManager.asset`、`Assets/Resources/MetaXRAcousticMaterialMapping.asset` | 正是 M2 需要的设置 |
| 20 | MCP for Unity v10.3.0 | 编辑器内包已编译；默认传输方式是 HTTP（EditorPrefs `MCPForUnity.UseHttpTransport` 默认 true），而 `.mcp.json` 用的是 stdio，需要在 Window ▸ MCP for Unity 里切到 stdio，bridge 默认监听 6400 端口 | — | Fengkai 已切到 stdio |
| 21 | Claude Code 重启 + MCP for Unity（stdio，端口 6400） | 读取 `mcpforunity://instances`、`project/info`；`manage_scene get_hierarchy` 读出 M0 场景 6 个根物体（OVRCameraRig 含 OVRManager、Floor、两个尺度参考物、前方标线、灯光）；`read_console` 读出控制台 | — | **M0 验收项"Claude Code 能读场景和控制台"通过**。注意：Unity 编辑器必须开着，bridge 才会监听 |
| 22 | MCP `execute_code` | 同时检查 Android 与 Standalone 的 Meta Project Setup：Standalone 有 1 个 Required（手动选 Direct3D11）。改为 Standalone 只用 D3D11；Android 默认纹理压缩 ETC → ASTC。两项都写回 `ProjectSetup.cs` 以便复现 | `ProjectSettings/ProjectSettings.asset`、`ProjectSetup.cs` | Required 清零。剩余均为 Recommended / Optional：手势追踪未开（M4 再定）、动态分辨率、Android Manifest 与设置不一致（Optional）、ASTC 提示仍在（疑为缓存）；Standalone 的 Meta XR Operator 要求 OpenXR ≥ 1.17（我们用 6.3 验证版 1.16.1，暂不升级） |
| 23 | 会话重启期间（来源未确认，可能是 Fengkai 手动） | manifest 中移除了 `com.unity.purchasing`（IAP 4，已弃用，本项目不需要） | `Packages/manifest.json`、`packages-lock.json` | 保留该改动 |

## M1 白模场景（2026-11-30）

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 24 | 手写 | `M1SceneBuilder.cs`：按 Chunk 7「场景布局」生成教学关白模；全部用真实尺寸（米），玩家站在原点、面向 +Z | `Assets/Editor/Earwitness/M1SceneBuilder.cs` | 完成 |
| 25 | MCP `refresh_unity` | 第一次只刷新了 scripts，新建的 .cs 没有被导入，菜单找不到；改成 `mode=force, scope=all` 后才导入成功 | — | 教训：新建文件要用 force + all 刷新 |
| 26 | MCP `execute_menu_item` | 运行 Earwitness ▸ M1 ▸ Build Whitebox Scene | `Assets/Scenes/M1_SoundFactory.unity`、`Assets/Materials/M1/*`、`EditorBuildSettings`（M1 设为启动场景，M0 保留但不启用） | 0 错误；**8,112 三角面**（Quest 3 每帧建议 130–180 万，约 0.5%），59 个 MeshRenderer、54 个 collider、13 个材质 |
| 27 | MCP `manage_camera screenshot` | 从玩家眼高（1.6 m）截正面和背面 | `Captures/m1_player_view_front.png`、`Captures/m1_player_view_back.png` | 磨砂玻璃后能看到人影，隔间 3 的模特与真人轮廓几乎相同（符合设计）；发现两个问题，见下一行 |
| 28 | 手写 + MCP 重建 | 监听音箱朝向反了（160° → -40°，让喇叭正面朝玩家）；隔间背光板加宽到整个隔间宽度 | `M1SceneBuilder.cs` | 已修复并重新截图 |
| 29 | 手写 | `docs/ART_BRIEF.md`：美术方向、不能变的玩法约束、元素分工、5 条概念图 prompt（C1–C5）、Chisel 风格描述、导回 Unity 的验收标准；WORKFLOW 新增决策 D16–D17 | `docs/ART_BRIEF.md`、`docs/WORKFLOW.md`、`README.md` | 草稿，等 Fengkai 改 |
| 30 | 手写 + MCP `execute_menu_item` | `WhiteboxObjExporter.cs`：把 M1 白模导出成 OBJ + MTL，供 Marble Chisel 使用（Fengkai 确认 Chisel 读 GLB/GLTF/OBJ/FBX/SVG/DXF；选 OBJ 是因为不用给 Unity 加导出包）。导出两份：外壳（36 个物体、432 面）和完整布局参考（59 个物体、8,112 面）；转成右手坐标系（X 取反、翻转绕序） | `Assets/Editor/Earwitness/WhiteboxObjExporter.cs`、`Exports/Chisel/*` | 用 Python 独立校验：纯 ASCII；0 个面的绕序与法线不一致；尺寸 5.2 × 3.0 × 6.3 m 与白模一致。第一版文件头含非 ASCII 的破折号，已改 |
| 31 | git（更正说明） | 第 30 步的提交 `b3a1995` 用 `git add -A` 顺带提交了几个不是本步骤产生的文件：`Assets/Environment.prefab`（22:55 在编辑器里由 Environment 生成；当前打开的 M1 场景里 Environment 已变成这个 prefab 的实例，场景尚未保存）；`Assets/Resources/MetaXRAcousticSettings.asset` 和 `MetaXRAudioSettings.asset`（19:59 由 Meta XR Audio 自动创建）；`M1_FrostedGlass.mat` 的 `_SrcBlend` 5 → 1（URP 材质校验自动改写）。没有改写历史，在此说明 | — | Environment.prefab 是否有意为之，待 Fengkai 确认；以后提交只 add 本步骤的文件 |
| 32 | MCP `execute_code` + git + MCP 重建 | Fengkai 确认 `Environment.prefab` 是之前尝试导出 GLB 时做的，不需要。先把场景里的 Environment 解包成普通物体（`AssetDatabase.DeleteAsset` 被 MCP 安全检查拦截，没有关闭检查），再用 `git rm` 删除 prefab，然后用 `M1SceneBuilder` 重建场景 | `Assets/Environment.prefab`（删除）、`Assets/Scenes/M1_SoundFactory.unity` | 用脚本对比重建前后：89 个物体名称和位置都与 M1 提交 `836ffe9` 相同，场景里没有指向该 prefab 的引用 |
| 33 | 手写 | 磨砂玻璃材质的 `_SrcBlend` 在生成脚本（5 = SrcAlpha）和 URP 材质校验（1 = One）之间来回改。URP 默认开启"preserve specular"，此时应为 One，所以生成脚本改为直接写 One | `M1SceneBuilder.cs` | 重建后材质文件不再变化 |

## Chisel 道具导回（2026-12-01）

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 34 | Python（只读解析，未加载第三方库） | 解析 Fengkai 给的 `Chisel_Untitled-scene_Model_20261201-060151.glb`（1.2 MB，THREE.GLTFExporter r186 导出）。内容：① 我们自己的白模外壳 `earwitness_m1_shell.obj`（36 个物体、432 面，原样带回）；② Chisel 新加的道具 6 组、约 220 个物体、41,856 面；③ 11 组相机书签（空节点）。**没有贴图、没有 splat**，道具全部用一个叫 Graybox 的无贴图材质。外壳坐标和白模完全一致（X 取反后），所以尺度误差为 0 | — | 面数、尺度符合 ART_BRIEF 第 7 节；但这是**未上风格的灰模**，贴图一项无从检查 |
| 35 | Python | 把每个道具的包围盒换算到 Unity 坐标，和可交互物体、玩法约束逐一对照。发现：Chisel 的隔间编号是左右镜像的（它的 "Booth 1" 在我们的隔间 3）；监听音箱、门禁键盘各有一份重复；对讲面板旁多了一组"隔间选择按钮"，调音台和对讲面板穿插；门做成了半开（剧情里门是锁着的）；右墙多了一个带进度条的告警屏；中间窗下的吸音棉挡住隔间 2 窗户底部 7 cm（三个隔间会不一样）；话术流程表盖住门禁键盘一角 | — | 处理方式见 #37 |
| 36 | 手写 manifest | 加入 glTFast 6.14.1；GLB 复制为 `Assets/Art/Chisel/earwitness_chisel_props_v1.glb` | `Packages/manifest.json`、`packages-lock.json`、`Assets/Art/Chisel/*` | 导入器为 `GLTFast.Editor.GltfImporter`：400 个节点、235 个 mesh、9 个材质。控制台有 "Identifier uniqueness violation" 警告（同名节点，如 7 个 Rack Server Unit），因为我们放进场景时完全解包、不引用子资产，所以不影响 |
| 37 | 手写 `ChiselProps.cs` + MCP `execute_menu_item` | 菜单 Earwitness ▸ M1 ▸ Place Chisel Props；`M1SceneBuilder` 重建时也会自动调用。做法：跳过外壳和相机书签；按名单**隐藏**（不删除，层级里还在）9 个重复或冲突的物体；话术流程表向 +X 挪 15 cm；按实际位置把隔间道具重新编号（Booth 1 ↔ Booth 3）；全部换成一个 Simple Lit 灰色材质 `M1_ChiselProp`；不加 collider；关闭投影；标记静态。Chisel 的麦克风架替代白模的 MicStand / Mic（隐藏后者）。白模 OBJ 导出器排除 `Environment_ChiselProps`，以免把 Chisel 的道具再喂回给它 | `Assets/Editor/Earwitness/ChiselProps.cs`、`M1SceneBuilder.cs`、`WhiteboxObjExporter.cs`、`Assets/Materials/M1/M1_ChiselProp.mat`、`Assets/Scenes/M1_SoundFactory.unity` | 0 错误。场景 **39,836 三角面**（道具可见部分 34,268），267 个 MeshRenderer、48 个 collider（全是白模的）、14 个材质 |
| 38 | MCP `manage_camera screenshot` | 从玩家眼高截正面和背面 | `Captures/m1_chisel_player_view_front.png`、`Captures/m1_chisel_player_view_back.png` | 监听音箱仍在左端、显眼；三个隔间的道具相同（只是平移）；门、门禁、进度屏不再被遮挡。头显里待查：操作员椅子在玩家右侧 0.24 m 处，房间尺度走动时可能"穿过"它 |
| 39 | Fengkai 在编辑器里手动 + 手写 `ChiselProps.cs` + MCP 重建 | Fengkai 把操作员椅子从玩家右侧挪到门所在的墙边（整组平移 (0.496, 0, -1.724) m）。写进 `ChiselProps` 的挪动名单，重建场景后椅子仍在原处 | `ChiselProps.cs`、`Assets/Scenes/M1_SoundFactory.unity` | 重建后位置一致，39,836 三角面不变。头显里待查：椅子正好在门禁键盘下方（键盘 x = 0.75、高 1.3 m，椅子 x 0.72–1.39、离墙 0.08–0.78 m），会不会妨碍伸手按键盘 |
| 40 | Fengkai 在编辑器里点了 Meta Project Setup 的 Fix | 手势追踪支持 0 → 1（`handTrackingSupport`，即"手柄和手势"）。这原本是 #12 留下的 Recommended 项，D10 说留到 M4 再定 | `Assets/Oculus/OculusProjectConfig.asset` | 保留：只是声明应用支持手势追踪，手柄仍可用；M4 设计交互时再决定是否真的用手势 |
| 41 | Read（看图） | 看 Fengkai 从 Chisel 下载的渲染图（`D:/UnityProj/projPhoto/chiselOutput`，12 个机位 × result / upscale / depth）。控制室那 9 张可用：蓝灰墙漆、炭灰地毯拼块、深色台面、黑色设备、灰色吸音棉、米白台词稿。隔间 3 张几乎全黑：Chisel 的渲染没有把隔间灯箱当光源（depth 图里能看到麦克风架和谱架，几何是对的）。文件名是 .png，实际是 JPEG。下载里没有 ID map | 9 张控制室渲染图（JPEG，1280×720，共 1.5 MB）和 prompt 复制到 `docs/art_ref/` | 隔间颜色改按 ART_BRIEF 第 3 节（暖白、米黄）来定 |
| 42 | 手写 `ChiselProps.cs` + MCP 重建 | 按物体名称里的关键词把 Chisel 道具分成 11 个纯色材质（`Assets/Materials/M1/Props/M1P_*.mat`：塑料黑、金属、线缆、胶带、纸、海报、吸音棉、椅子、屏幕、纸箱、亮着的那根灯管），按规则顺序匹配，先看物体自己的名字再看父级（跳过 Chisel 的总括组 "Server Rack"）；匹配不上的保持原来的灰色，方便发现 | `ChiselProps.cs`、`Assets/Materials/M1/Props/*` | 可见物体全部匹配（唯一用回退材质的是已隐藏的门扇）；三个隔间的道具材质相同 |
| 43 | 手写 `M1SceneBuilder.cs` + MCP 重建 + 截图 | 白模材质改色：控制室墙蓝灰、地毯炭灰、桌面深棕灰；隔间墙和天花板换成新的暖白材质 `M1_BoothWall`；监听音箱换成黑色 `M1_SpeakerBlack`（参考图里音箱是黑的，放在蓝灰墙前依然显眼）。第一版墙色截图太暗，调亮一次 | `M1SceneBuilder.cs`、`Assets/Materials/M1/*`、`Assets/Scenes/M1_SoundFactory.unity`、`Captures/m1_materials_*.png` | 39,836 三角面不变，场景共 26 个材质。朝向玩家的那面玻璃墙只吃环境光，比参考图暗，但符合"暗的控制室看向亮的隔间" |
| 44 | 手写（文档） | Fengkai 说明：Bakery 和 Magic Light Probes 在另一个账号上，短时间用不了，光照只用 Unity 自带的；在 Fengkai 明确说有头显之前一律按没有头显处理。写入 WORKFLOW D21、ART_BRIEF 第 3 节、README；把文档里"2026-12-01 头显验收"的说法改成"拿到头显后"，并注明现有 APK 还是 M0 | `docs/WORKFLOW.md`、`docs/ART_BRIEF.md`、`README.md` | 设计文档里原本没有用到这两个插件，场景也没用，不需要改代码 |
| 45 | MCP `execute_code`（反射核实 API） | 核实 Unity 6 光照 API：`LightType.Rectangle`（Area 已改名）、`Light.areaSize`、`LightingSettings.Lightmapper.ProgressiveGPU`、`Lightmapping.lightingSettings / BakeAsync / bakeCompleted`、`StaticEditorFlags.ContributeGI`；Unity 自带立方体有第二套 UV（可烘焙）；URP 玻璃材质带有烘焙器读取透明度用的旧属性 `_Color` / `_MainTex` | — | 全部存在 |
| 46 | 手写 `M1Lighting.cs` + 改 `M1SceneBuilder.cs` / `ChiselProps.cs` | Fengkai 反馈"光线不自然、全是单色、顶灯不发光"。去掉原来的平行光，改为**全烘焙**（Unity 自带的 Progressive GPU，D21、D22）：坏了一半的日光灯（亮着的那根灯管下方放矩形面光源）、三个隔间背墙灯箱各一个暖色面光源（三个完全一样）、开着的操作员显示器（蓝）、服务器告警屏（红）、机架状态灯（绿）；环境光调到很暗；129 个光照探针；静态物体参与 GI，有第二套 UV 的用光照贴图，没有的（Chisel 模型、玻璃）用探针；对讲按钮加琥珀色自发光。`M1SceneBuilder.Build` 结束时自动烘焙 | `Assets/Editor/Earwitness/M1Lighting.cs`、`M1SceneBuilder.cs`、`ChiselProps.cs`、`Assets/Settings/Earwitness_M1_Lighting.lighting`、`Assets/Materials/M1/*` | RTX 5080 烘焙约 10–30 秒；3 张 512² 光照贴图（约 5 MB 源文件，Quest 上按 Normal Quality 压缩）；实时光源 0 个 |
| 47 | MCP 截图 + 调参 | 第一次烘焙控制室太暗：面光源的亮度要乘以面积，灯管只有约 0.14 m²，强度 10 → 45。Chisel 有 99 个网格没有任何 UV，烘焙器报 "Missing required channels" 并跳过：改为不参与烘焙、只读探针。显示器和告警屏的颜色调暗 | `M1Lighting.cs`、`ChiselProps.cs` | 控制室有了光斑和衰减，监听音箱在蓝灰墙前看得清 |
| 48 | MCP `execute_code`（读探针数据） | 背面的门、门禁、海报渲染成全黑。读探针数据发现：烘焙结果正常，但这些贴墙物体的中心在探针网格外几厘米，Unity 在网格外只给环境光（实测 0.004，网格内 0.09）。先把网格铺到离墙、地、天花板 0.1 m 处（96 → 129 个），仍然不够；最后给 101 个落在网格外的物体设"探针锚点"，把取光位置拉回网格内 | `M1Lighting.cs` | 门、门禁、海报都正常受光。门这一侧偏暗是有意的：门上方那盏日光灯是坏的 |

## M2 空间音频（2026-12-01，先在 PC 上做）

Fengkai 同意在头显验收 M1 之前先在 PC 上做 M2（戴耳机测）。

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 49 | Read / Grep（设计文档 + SDK 源码） | 读 Chunk 7 的 M2 规格和 Chunk 5 的线索设计；读已安装的 Meta XR Audio SDK 209 源码确认 API：`MetaXRAudioSource`（公开：HRTF、房间声学开关、混响发送）；`MetaXRAcousticGeometry`、`MetaXRAcousticMap`、`MetaXRAcousticMaterialProperties` 是 internal；声学模型 Automatic / ShoeboxRoom / AcousticRayTracing；地图文件固定为 `StreamingAssets/Acoustics/<场景名>.xramap` | — | 见 WORKFLOW 阶段 12 |
| 50 | PowerShell（Windows 自带语音合成 System.Speech） | 用系统自带的中文语音 Microsoft Huihui 生成三句占位台词（48 kHz 单声道）；隔间 2 和 3 用同一音色，隔间 1 音调压低一点 | `Assets/Audio/M2_Test/m2_test_booth{1,2,3}.wav` | 5.5–7 秒；**只用于 M2 测试**，M3 换成正式配音 |
| 51 | 手写 | `M2AudioSetup.cs`（编辑器）：三个声源 + HRTF；隔间 1、2 在人影嘴部、开房间声学；"隔间 3"实际挂在控制室监听音箱上、关房间声学（干声）；声学材质（控制室地毯 + 吸音天花板 + 石膏板墙，隔间石膏板墙 + 水泥地，窗户玻璃，桌子厚木板）；声学几何只用白模 Environment（D16），人影用新标签 `AcousticIgnore` 排除；自动布点的声学地图。`M2AudioTest.cs`（运行时）：三个声源轮流播放，编辑器里按 1/2/3 单独播、空格切换自动。`DesktopHeadLook.cs`（运行时）：没有 XR 设备时把头抬到 1.6 m，用鼠标右键或 Q/E/方向键转头。`M1SceneBuilder.Build` 现在依次做：白模 → Chisel 道具 → 光照 → 音频 → 烘焙光照 → 烘焙声学 | `Assets/Editor/Earwitness/M2AudioSetup.cs`、`M1SceneBuilder.cs`、`M1Lighting.cs`、`Assets/Scripts/Earwitness/*`、`Assets/Audio/AcousticMaterials/*`、`ProjectSettings/TagManager.asset`、`Assets/Resources/MetaXRAcousticSettings.asset`（声学模型改为 AcousticRayTracing） | 编译通过。两个坑：编辑器里 `GetComponent` 找不到时返回"假 null"，`??` 判断不了，改成显式判断；局部变量 `audio` 重名 |
| 52 | MCP 重建 + 烘焙 | 声学烘焙 0.3–0.4 秒：几何文件 37 KB，地图 8 KB，8 个采样点（控制室 1、每个隔间 1，另 4 个在天花板上方，用不到但无害）；地图状态 READY | `Assets/StreamingAssets/Acoustics/*` | 成功 |
| 53 | MCP Play 模式 + 读插件参数 | 三个声源按 1 → 2 → 3 播放，AudioListener 在 CenterEyeAnchor（1.6 m）。但插件只读参数"全局反射"= 0。查 Meta 官方文档（room acoustics 页）：必须建一个混音器通道并加上 MetaXRAudioReflection 效果，声源输出接到这个通道，否则没有房间声学 | — | 发现问题：此时隔间 1、2 也是干声 |
| 54 | 手写混音器 + MCP 重建 | 按 SDK 示例 SpatializerMixer 的结构写了精简版混音器：Master 通道上 Attenuation + Meta XR Audio Reflection，快照里反射开、混响开、混响电平 0 dB；三个声源输出都接到 Master | `Assets/Audio/Earwitness_SpatializerMixer.mixer`、`M2AudioSetup.cs` | 再进 Play：全局反射 = 1；隔间 1、2 房间声学开，监听音箱关；地图 READY，几何已加载，模型 AcousticRayTracing |
| 55 | — | 编辑器窗口不在前台时 Play 模式不走帧（frameCount 停在 2）。检查时临时 `Application.runInBackground = true`，只在那次运行中生效，没有改项目设置 | — | Fengkai 自己测时窗口在前台，不受影响 |
| 56 | Fengkai 戴耳机实听（编辑器 Play 模式） | 自动轮播三句测试语音，用桌面转头 | `docs/MEASUREMENTS.md`、`docs/WORKFLOW.md` | **PC 端通过**："1 声音像在 1，2 像在 2，3 像在 speaker"。按钮还不能按：对讲交互是 M4 的内容。头显内复听和盲听留到拿到头显后 |

## M3 语音资产（2026-12-01 开始）

Fengkai 同意安装本地 CosyVoice 3（Chunk 7 语音生成方案的第一优先级）。全部装在仓库外的 `D:/UnityProj/EarwitnessTools`，复现步骤见 [Tools/VoiceGen/README.md](../Tools/VoiceGen/README.md)。

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 57 | WebFetch（子 agent） | 读 HF 模型卡、GitHub README、requirements.txt、example.py：官方只给 Linux + conda、Python 3.10；锁定 torch 2.3.1 + cu121；调用方式为 `AutoModel` + `inference_zero_shot`，参考录音的文字前要加 `You are a helpful assistant.<|endofprompt|>` | — | 见 Tools/VoiceGen/README.md |
| 58 | git + uv | 克隆代码（含 Matcha-TTS 子模块）；用 uv 建 Python 3.10.20 环境；下载缓存设到 D 盘（C 盘只剩约 24 GB） | 仓库外 | 完成 |
| 59 | uv pip | 先装 torch / torchaudio 2.7.1+cu128（查 PyTorch 官方索引确认 Windows cp310 有该版本）。`torch.cuda.get_arch_list()` 含 sm_120，GPU 矩阵乘法通过 | 仓库外 | RTX 5080 可用，不需要 WSL2 |
| 60 | uv pip | 装其余依赖（151 个包，torch 用约束文件锁住）。第一次失败：`openai-whisper` 编译时缺 `pkg_resources`（新版 setuptools 已移除），编译时限定 setuptools<70 后成功 | `Tools/VoiceGen/*_win.txt` | 完成 |
| 61 | huggingface_hub | 下载权重 9.08 GB，用时 99 s | 仓库外 | 完成 |
| 62 | 冒烟测试 | 运行时也缺 `pkg_resources`，环境里锁 setuptools<70 后通过。用仓库自带的示例录音生成两句台词：24 kHz；显存峰值 3.34 GB（torch）/ 约 4.2 GB（整机）；第二句 RTF 1.25；音频不是静音（RMS 约 0.09） | `Tools/VoiceGen/smoke_test.py` | **CosyVoice 3 能在 5080 上原生运行** |
| 63 | 排查 | 日志显示"no frontend is avaliable"：wetext 文本规范化要从 modelscope 下载资源，现在要登录令牌（403）；HF 上没有官方镜像（有一个来源不明的同名仓库，不用）。ttsfrd 只有 Linux 安装包 | — | 不用文本规范化，台词里的数字写成汉字（D26） |
| 64 | git（更正说明） | 上一次提交 `d20cd31` 只带上了 `Tools/VoiceGen`：写文档的脚本因路径里的反斜杠报错，没有改到 docs。本次补上，没有改写历史 | 本表、MEASUREMENTS、WORKFLOW、README | — |
| 65 | ffmpeg + Whisper small（环境里已有的 openai-whisper） | Fengkai 提供两段 ElevenLabs 输出：Harry = Fengkai 本人声音的 IVC 克隆（42.4 s，带情绪标签），Anna Su = 证人 1 候选（43.9 s，PVC）。复制到仓库外 `EarwitnessTools/refs`（个人声音数据不进 git）。用 Whisper 打时间戳，对照 Fengkai 给的原文和情绪标签，切出唯一没有标签的一段 21.2–32.9 s（"衔远山……前人之述备矣"），24 kHz 单声道 | 仓库外 | 参考片段 11.7 s |
| 66 | CosyVoice 3（`Tools/VoiceGen/gen_neutral_ref.py`） | 原录音是文言文朗诵腔，CosyVoice 会照搬参考录音的韵律，所以先用它生成一段平静的现代口语作为"无情感参考"（D28）：A = 普通零样本；B = 零样本 + 自由文本指令"请用平静、自然、语速适中的语气说"（不在官方训练过的指令列表里） | `Tools/VoiceGen/gen_neutral_ref.py`；音频在仓库外 | A 9.84 s，B 8.48 s；Whisper 转写两段都完整（A 有一处"慢"被识别成"卖"，待听） |
| 67 | — | Anna Su 的文件名带 `pvc`，像是 ElevenLabs 声音库里别人的专业克隆声音。在 ElevenLabs 里用它生成是声音库允许的用法；拿它的输出到 CosyVoice 里再克隆，可能超出声音主人的授权（Chunk 7：只能用本人或已获授权的声音）。暂不处理，等 Fengkai 确认 | — | 待 Fengkai 确认 |
| 68 | — | Fengkai 听了两版参考：都可以，**优先 B**（"更有活力，有活人感"）；确认 **Anna Su 有授权** | — | 证人 1 用 Anna，证人 2 和 AI 用 Harry |
| 69 | Whisper + ffmpeg + CosyVoice 3 | Anna 同样处理：确认念的是同一篇，切 22.0–34.0 s（无情绪标签那段），生成 A / B 两版平静参考（固定种子 1234），默认用 B | `Tools/VoiceGen/gen_neutral_ref.py`（加了说话人参数）；音频在仓库外 | Whisper 转写两版都完整 |
| 70 | 手写 + CosyVoice 3 + Whisper + pyworld | `script_m3.json`：Chunk 7 台词表原文（只把 3590 写成"三五九零"），证人台词插入 CosyVoice 支持的 `[breath]` `[quick_breath]` `[sigh]`，AI 台词不加；每句一条自由文本情绪指令。`gen_m3_lines.py`：全部用 `inference_instruct2`（证人 2 与 AI 同一参考、同一方式），每句固定种子，Whisper 核对内容（相似度 < 0.85 换种子重来，最多 3 次），裁静音、统一响度（-20 dBFS RMS，峰值 ≤ -1 dBFS）。AI 额外做 WORLD 重合成。生成记录写进 `m3_generation_log.json` | `Tools/VoiceGen/*`、`Assets/Audio/M3_Voices/*.wav`（15 句，24 kHz 单声道，共 3.3 MB） | 14 句一次通过（相似度 0.88–1.00）；w2_end 三次都是 0.62，原因是 Whisper 把"三五九零"写成"3590"，比较前统一数字后为 0.92 |
| 71 | praat-parselmouth 0.4.7（PyPI 最新，有 Windows cp310 安装包） | 我自己写的"帧间 F0 抖动"指标测的主要是语调起伏，看不出 AI 处理的效果。改用 Praat 的 jitter / shimmer / HNR（`measure_voice.py`，M5 会复用）。第一版 AI 处理（只平滑 F0，9 帧）只把 jitter 从 2.73% 降到 2.03%，和证人 2（2.48%）差别太小；试了 5 组参数，选 F0 平滑 21 帧 + 频谱包络平滑 5 帧 + 非周期成分 ×0.5 | `Tools/VoiceGen/measure_voice.py`、`gen_m3_lines.py`（新增 `--repost`：只重做后处理） | 最终均值：**AI** jitter 1.45%、shimmer 9.07%、HNR 12.5 dB；**证人 2** 2.48% / 10.79% / 9.8 dB；证人 1 1.98% / 7.18% / 13.3 dB |
| 72 | 手写 + MCP | M2 的听音测试改用 M3 台词：每轮按"开场 → 你是谁 → 怎么来的 → 门禁密码 → 结尾"播三个隔间（AI 没有结尾句，那一轮不出声）；N 键跳到下一轮 | `Assets/Scripts/Earwitness/M2AudioTest.cs`、`M2AudioSetup.cs`、场景 | Play 模式里顺序正确 |
| 73 | 排查 + 手写 | 对讲按钮材质的 `_EMISSION` 关键字被清掉（按钮在设备上不会亮）。URP 只有在材质 GI 标志含"自发光"时才保留这个关键字；改为 RealtimeEmissive（按钮不是静态物体，项目没开实时 GI，不影响烘焙），重建整个场景 | `M1SceneBuilder.cs`、`M1_Accent_Button.mat`、场景、光照和声学烘焙结果 | 关键字保留；重建流程含 M3 台词 |
| 74 | Fengkai 实听 | M3 全部 15 句：文件和场景内轮播 | `docs/WORKFLOW.md`、`docs/MEASUREMENTS.md` | **M3 PC 端通过**（"Sounds right"）。头显内复听留到拿到头显后 |

## M4 交互与流程（2026-12-01，先在 PC 上做）

Fengkai 同意按默认方案开始 M4（对讲面板按钮、开场三句求救、约 4 分钟涨满的删除进度、门禁输入 3590 开门、手柄射线 / 鼠标、按钮只用英文和数字）。

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 75 | Grep（SDK 源码） | 确认 Meta Core SDK 的 `Oculus.VR` 程序集自动引用（运行时脚本可以直接用 OVRInput）；OVRCameraRig 里右手柄锚点叫 `RightControllerAnchor`，CenterEyeAnchor 带 MainCamera 标签 | — | 可用 |
| 76 | 手写（运行时） | `PressableButton`（按下下沉、悬停变亮、只把命令交给 GameFlow）、`DesktopPointer`（没有头显时鼠标左键点按钮）、`ControllerRayPointer`（头显里右手柄射线 + 扳机，带震动）、`ToneUtil`（程序生成的按键声、警报、门禁提示音、AI 关机声）。ToneUtil 一开始用 `??=` 缓存音频：重开场景时 Unity 会卸载这些运行时音频，`??=` 看不出"已销毁"，改成 Unity 的空值判断 | `Assets/Scripts/Earwitness/*` | — |
| 77 | 手写（运行时） | `GameFlow`：开场三句求救 → 调查（选隔间、问 WHO / HOW / CODE、ACCUSE）→ 指错进度 +10 个百分点并响警报 → 指对：监听音箱关机声，证人 1"真的不是人？"，证人 2 报出密码，删除进度停止 → 门禁输入 3590 开门 → 结尾旁白 → THE END；进度满 → 失败；结束或失败后按任意按钮重开。揭晓后再问证人 2 密码会重复说一遍 | `Assets/Scripts/Earwitness/GameFlow.cs` | — |
| 78 | 手写（编辑器）+ MCP 重建 | `M4FlowSetup`：对讲面板加 WHO / HOW / CODE / ACCUSE 四个按钮和标签；门禁加 12 个按键和显示屏；门加转轴（向屋内开 95°）；进度屏加百分比和状态文字；接好 GameFlow 的引用；加鼠标指针和手柄射线；停用 M2 的轮播测试（还在场景里）。`M1SceneBuilder.Build` 在光照烘焙前调用它。进度条原本在 Environment 下被标成静态（静态合批后缩放无效），清掉静态标记 | `Assets/Editor/Earwitness/M4FlowSetup.cs`、`M1SceneBuilder.cs`、`Assets/Materials/M4/*`、场景、烘焙结果 | — |
| 79 | MCP 截图 | 第一版：问题按钮灰底黑字看不清；门禁键盘左右反了（玩家面朝 -Z，右手边是世界 -X）；编辑模式下射线线条一直显示。都已修正；重复运行 M4 设置时找不到已挪到转轴下的门，改为在子孙里查找 | `M4FlowSetup.cs`、`Captures/m4_intercom_panel.png`、`Captures/m4_keypad.png` | 修正后截图正常 |
| 80 | MCP（Play 模式自动操作，4 倍速） | 先确认 19 个按钮从玩家眼睛的位置都能打中（编辑模式下要先 `Physics.SyncTransforms()`，否则射线全部落空）。然后走完整流程：开场三句 → 选隔间 1 问 WHO（播 w1_who）→ 指认隔间 1：进度 24.1% → 34.1% → 指认隔间 3：关机声、w1_end、w2_end，进度停在 47.1% → 输入 1234 显示 DENIED → 输入 3590：门转到 95°、播结尾旁白、THE END → 按任意按钮重开（状态回到开场、门关上）→ 把涨满时间临时改成 2 秒：EVIDENCE WIPED | — | **全部通过**，控制台没有错误。没测：真实手柄射线（要头显）、鼠标实际点击（要人操作） |
| 81 | git 历史排查 + 手写（文档修补） | Fengkai 提醒检查文档。核对发现 WORKFLOW 缺了"## 决策记录"标题和阶段 11–15：在 `09b2f77`（导入 Chisel 道具）插入阶段 10 时，替换文本漏了这个标题；之后每次都是"在这个标题前插入新阶段"，而那几处替换没加检查，找不到标题就静默跳过。TOOL_LOG（#1–#80）、决策表（D1–D31）、MEASUREMENTS、README、ART_BRIEF 都逐项核对过，是完整的。补回标题和阶段 11–15，并更新已过时的当前进度、文档地图、总流程图、人机分工、下一步；D15 挪回 D16 之前 | `docs/WORKFLOW.md`、本表 | 以后每处文档替换都先检查目标存在，找不到就报错 |
| 82 | Fengkai 亲手玩（编辑器 Play 模式，鼠标） | 从开场到结局走一遍 M4 | `docs/WORKFLOW.md`、`docs/MEASUREMENTS.md` | **M4 PC 端通过**（"对于 demo 来说 works"），参数保持默认。手柄射线留到拿到头显后 |

## M5 声纹鉴定仪（2026-12-01，先在 PC 上做）

Fengkai 同意按默认方案开始 M5（控制台上的手持鉴定仪；对准声源显示最近一句的波形、BREATH 和 MICRO-JITTER；特征离线算好存成 JSON）。

| # | 工具 | 做了什么 | 改动文件 | 结果 |
| --- | --- | --- | --- | --- |
| 83 | Python + Praat（parselmouth） | `gen_voice_features.py`：对 15 句算 Praat 指标和 64 点波形包络。逐句看 jitter：AI 1.32–1.58%，证人 1 1.79–2.19%，证人 2 2.29–2.71%，**AI 的最大值低于真人的最小值**。MICRO-JITTER 条 = (jitter − 1.2) / (2.6 − 1.2)，AI 读数 0.08–0.27，证人 1 0.42–0.71，证人 2 0.78–1.00 | `Tools/VoiceGen/gen_voice_features.py` | jitter 能可靠区分 |
| 84 | Python + Praat | 写了基于音频的吸气检测（无声带振动、高于噪声底、≥ 0.15 s 的片段），结果不可靠：AI 停顿里测出 1–2 次"吸气"，`w1_open`、`w2_open` 开头标了急促吸气却测不出。对比原始音频（裁剪前）开头也没有可测的吸气；真人片段比说话音量低 24–36 dB，AI 停顿残留噪声低 28–37 dB，完全重叠。**BREATH 条改为按生成时插入的气息标记显示（生成记录，不是测量）**，检测结果仍存进 JSON 作对照（D33） | `gen_voice_features.py` | 如实标注在脚本头、JSON 和本文档 |
| 85 | 手写 | Unity 的 JsonUtility 不支持字典和嵌套数组：JSON 改为每句一条记录的列表（带 `id`），检测片段改成 `{t, d}` 对象 | `Assets/Resources/Earwitness/voice_features.json` | Unity 能直接读 |
| 86 | 手写（运行时 + 编辑器） | `VoiceAnalyzer`：在正前方 12° 锥形范围内挑目标（隔间 1、2 的人影，隔间 3 的人影，控制台音箱）；显示该声源最近一句的波形（说话时有播放指针）、两根指示条和 jitter 读数；**对准隔间 3 的人影显示 NO SIGNAL**（那里根本没有声音发出）。拿法：头显 / 模拟器里右手柄靠近按握把；任何时候按住 V 举到眼前。`M5AnalyzerSetup`：在控制台左侧做一个白模鉴定仪（屏幕在背面朝持有者、正面有探头、48 根波形条、无 collider 以免挡住按钮射线），接好目标、数据和手柄 / 头部锚点；`M1SceneBuilder.Build` 在 M4 之后调用 | `Assets/Scripts/Earwitness/VoiceAnalyzer.cs`、`Assets/Editor/Earwitness/M5AnalyzerSetup.cs`、`Assets/Materials/M5/*`、`M1SceneBuilder.cs`、场景 | — |
| 87 | MCP（Play 模式，直接驱动扫描） | 四个目标的读数：隔间 1 → w1_open，jitter 1.79%，BREATH 满、MICRO-JITTER 0.42；隔间 2 → w2_open，2.38%，满、0.84；隔间 3 的人影 → NO SIGNAL；控制台音箱 → ai_open，1.37%，0.05、0.12；对准天花板 → NO TARGET。测试中发现：**Meta XR Simulator 正在运行**（OpenXR 运行时日志 "Runtime Name: Meta XR Simulator"），XR 设备变为活动，鼠标指针和桌面转头自动停用、手柄射线出现，这是按设计的切换；因为模拟器里的手柄用鼠标不好操作，V 键改为在两种模式下都能用 | `VoiceAnalyzer.cs`、`Captures/m5_analyzer_speaker.png`、`Captures/m5_analyzer_booth2.png` | 读数全部正确 |
| 88 | 排查 + 手写 | 探针锚点原本在 M4 / M5 的物体生成之前算，门禁按键等新物体没有锚点：拆成单独的 `M1Lighting.AnchorOutsideProbes()`，重建场景时在最后再跑一次（101 → 113 个）。截图里标签看起来比指示条低 / 高，读出本地坐标后确认文字网格中心就在锚点上，是鉴定仪斜着拿时的透视错觉，标签位置保持与指示条同高 | `M1Lighting.cs`、`M1SceneBuilder.cs`、`M5AnalyzerSetup.cs` | 重建后正常 |
| 89 | Fengkai 试用 | 鉴定仪：读数"clear"。关掉 XR Simulator 后按 V 可以用；**开着 XR Simulator 时抓不起来**（握把要求手柄在 20 cm 以内，模拟器里用鼠标很难把手柄移过去）。留到头显里再测 | — | 待头显验证 |
| 90 | 手写 + MCP 重建 | Fengkai 指出：删除进度屏应该在服务器旁的红色告警屏上，而不是正对面玻璃墙上方。`M1SceneBuilder` 把 WipeProgressScreen 搬到右墙那块告警屏的位置（与 Chisel 的 Warning Monitor 对齐，屏幕朝向房间），改用局部坐标布局：标题、百分比、进度条，加一行 "SERVER: DELETING RECORDINGS"。这块屏现在在玩家右后方，所以**状态提示改到对讲面板的后边缘**（字高 20 mm）；指错的警报声随屏幕一起改为从服务器方向发出。告警屏的红色辉光光源原本贴在 Chisel 屏幕表面，被新屏幕挡住，往房间里挪 3 cm。Chisel 隐藏名单里那条进度条的理由改为"由真正的进度屏代替" | `M1SceneBuilder.cs`、`M4FlowSetup.cs`、`M1Lighting.cs`、`ChiselProps.cs`、场景、光照和声学烘焙结果、`Captures/m4_wipe_screen_server.png`、`m4_intercom_status.png`、`m4_intercom_panel.png` | Play 模式里：指错后面板显示 "WRONG! BOOTH 2 IS HUMAN. WIPE +10%"，服务器屏 5% → 15%，警报在 (2.40, 1.46, -0.52) |
| 91 | MCP `execute_menu_item` | 白模布局变了，重新导出给 Chisel 的 OBJ：外壳 36 个物体 / 432 面（进度屏换了位置）；布局参考 125 个物体 / 6,500 面（加了 M4、M5 的按钮、键盘、鉴定仪；白模麦克风架已由 Chisel 的代替，不再导出） | `Exports/Chisel/*` | 完成 |
| 92 | Fengkai 确认 | 新布局（进度屏在服务器告警屏、状态提示在对讲面板）"Looks good" | `docs/WORKFLOW.md` | 已确认。M0–M5 的 PC 端都已验收；剩下的都要头显 |
| 93 | Claude Code + Slides Artifact + headless Chrome | 按 Fengkai 要求写笔试 deck（新建，不改旧版 NiRjrc5HxdPnWC8s3xb2nH）：按题 5 → 1 → 2 → 3 分节，共 53 页（正文 37 页 + 附录 16 页）。每页一句加粗要点 + 详细内容，正文每个环节都加了 demo 实际怎么做的；附录收入网页端决策记录 #1–#36（`D:\决策与讨论记录.md`）、demo 决策 D1–D35、里程碑、版本、实测、踩坑、语音与光照声学细节、来源。截图来自 `Captures/`（新增 `deck_final_player_view.png`、`deck_overview.png`）。用本地 headless Chrome 渲染检查：53 页无溢出（封面是满版图，按设计），修了两处渲染问题（强调色条带里的深色标签看不见、截图边框撑出右边距） | `Captures/deck_*.png`；deck 在 Artifact，不在仓库 | 已发布（私有）：https://claude.ai/artifact/AGVUvs49ipVeSeUYzXzfDy；可下载 PPTX / PDF |
| 94 | MCP `execute_menu_item`（Earwitness/Build Quest APK） | Fengkai 说“我有quest了”，重新打包 APK，内容到 M5 为止（之前的 APK 还是 M0）。打包时 Unity 提示 Active Input Handling = Both 在 Android 上不受支持，暂不改，理由见 D36 | `Builds/Earwitness_Quest.apk`（不进仓库） | 成功：64 MB、688 秒、0 错误；警告里有 URP Terrain shader 被剔除（场景没有地形，不用管）。Quest 已通过 USB 连上，但 adb 显示 unauthorized，要等 Fengkai 在头显里允许 USB 调试 |
| 95 | Claude Code + Slides Artifact + headless Chrome | Fengkai 往 deck 末尾加了两页图（自由摆放、互相重叠）：倒数第二页是 Gemini Hydrogen 4 生成的 5 张概念图，最后一页是 Chisel 的 7 张过程图。重新排版：概念图页一张主视角大图 + 4 张小图；Chisel 页上排四视图 → Chisel 布局 → 隔间 2 的 ID 图，下排两组 ID 图与生成结果对照；两页编为附 H、附 I，附录目录相应加两行，原来的 H（待头显）改为 J | deck 在 Artifact，不在仓库 | 已发布（版本 41）；本地渲染检查两页都在页边距内 |
| 96 | adb install + logcat（VrApi） | 头显授权 USB 调试后安装 M5 APK 并启动：应用在前台，Unity 日志 0 个异常、0 个错误（只有 OpenXR 空间锚点扩展缺函数指针的警告，demo 没用到）。首个帧率采样 5 秒：FPS 72–73 / 72，App 3.3 ms，GPU 32%、CPU 17%，CPU/GPU 档位 2/2，温度 27 °C | 无（实测数据在本行；完整试玩采样记录在会话里） | 成功。这只是启动后几秒的采样，完整试玩的帧率另记 |
| 97 | Fengkai 头显试玩 + adb logcat（VrApi） | Fengkai 在 Quest 3 里玩完 M5 APK：尺度与舒适度、M2/M3 复听、M4 手柄射线、M5 握把拿鉴定仪“12345 都 ok”；唯一问题是门打开后，密码数字盖在门上。帧率：adb logcat 的 VrApi 每秒统计，覆盖 Fengkai 头显内完整试玩（21:39:51–21:45:33，暂停时不计，共 198 秒）：平均 72.3 / 72 fps；低于 70 的只有 3 秒（最低 58：一次在启动时，一次在 21:44:57），其余全部 72–73；应用每帧 3.0 ms（最高 4.8 ms，预算 13.9 ms）；GPU 平均 31%（最高 40%），CPU 16%（最高 21%）；CPU / GPU 档位 2–3 / 2；最高 31 °C | `docs/MEASUREMENTS.md` | 头显内验收通过（门的问题见 #98）；M6 还差至少 3 人试玩 |
| 98 | 手写 shader + MCP 重建场景 | 门上的数字：原因是 TextMesh 用的内置 GUI/Text 材质不做深度测试，门打开后挡在键盘前面，数字仍画在门上（编辑器里按玩家视角复现）。新增 `Earwitness/Text3D` shader（URP HLSL，ZTest LEqual，支持立体渲染）和共享材质 `M_Text3D.mat`；M1 / M4 / M5 的 4 处建字代码都改用它；运行时 `TextMeshTextureSync` 让材质跟随动态字体贴图。重建场景并重新烘焙光照和声学 | `Assets/Shaders/Text3D.shader`、`Assets/Materials/M_Text3D.mat`、`Assets/Editor/Earwitness/TextMaterial.cs`、`Assets/Scripts/Earwitness/TextMeshTextureSync.cs`、`M1SceneBuilder.cs`、`M4FlowSetup.cs`、`M5AnalyzerSetup.cs`、`M1_SoundFactory.unity` | 31 / 31 个 3D 文字已换材质；玩家视角渲染对比：门开时数字被门挡住，门关时键盘照常显示；对讲面板和告警屏的文字正常；光照 3 张贴图、129 个探针，声学 0.3 秒 READY |
| 99 | MCP `execute_menu_item`（Build Quest APK）+ adb install | 带 Text3D 修复重新打包并装进头显，重启应用 | `Builds/Earwitness_Quest.apk`（不进仓库） | 成功：64 MB、364 秒、0 错误；启动后 Unity 日志 0 个异常、0 个错误。门的效果等 Fengkai 在头显里确认 |
| 100 | Fengkai 头显复测 + adb logcat（VrApi） | Fengkai 在修复后的 APK 里开门：“门正常了”。这一局（进程 8027，22:03:22–22:05:13，共 112 秒）帧率最低 71、平均 72.45 / 72，应用每帧 3.1 ms，GPU 31%；22:03:16 那一秒掉到 1 fps 是我强制重启应用造成的，不算 | `docs/WORKFLOW.md`、`docs/MEASUREMENTS.md` | 门的问题关闭；M1–M5 头显内验收全部通过 |
| 101 | Claude Code + Slides Artifact + headless Chrome | 按 Fengkai 要求：deck 封面加 GitHub 链接（版本 42）；在“一页看懂”后新增“工具全景”页，6 个阶段按流程列出全部工具，深色 = Claude Code 操作、浅色 = Fengkai 操作（版本 43）；README 新增“用到的工具（按流程）”表，里程碑一行改为头显验收已通过 | `README.md`；deck 在 Artifact | 本地渲染检查：新页在页边距内 |
| 102 | Claude Code + Slides Artifact + headless Chrome | Fengkai：“头显测试做了，demo 能跑”。deck 里 11 页还写着头显待测，全部改成实测结果：一页看懂、可玩 demo（里程碑状态表）、风险（晕动症改为头显实测通过，“三条”改“四条”）、为什么由我来做、全链路总览与环节 7–8、架构图（“头显内体验验收”标为已跑通）、结尾、附录目录（J 改为待试玩）、里程碑、实测数据（新增 Quest 3 帧率一行）。Tool Log 步数、提交数等计数保持写 deck 时的数字，没有改 | deck 在 Artifact | 已发布（版本 44）；11 页本地渲染检查都在页边距内 |
| 103 | Claude Code + Slides Artifact + headless Chrome | Fengkai 要求最后审一遍 deck：对照原题 5 条逐节核对（题 5 选题 11 页、题 1 全链路 7 页、题 2 前沿技术 6 页覆盖 3DGS / NeRF / 文生 3D / 世界模型 / 大模型 Agent、题 3 独立思考 9 页含架构图和流程图、题 4 即 deck 本身），全部有对应页。改动：全链路总览页去掉每格的 demo 行（同样内容在环节页深色条和 demo 实证页各出现一次，原来出现三次），改成“AI 怎么介入 + 推荐工具”；过时计数统一更新为 103 步 Tool Log、45 次提交、D1–D37（一页看懂、结尾、环节 5–6、demo 实证、闭环图、取舍、方法、附录目录）；附 C 第 3 页补 D36、D37 并收紧行距（deck.css 新增 table.tight）；Roadmap 去掉已完成的“≥ 72 fps”；“谁发现了什么问题”页把头显里发现的门上数字换进“我试玩发现”一栏 | deck 在 Artifact | 已发布（版本 45）；56 页全部本地渲染检查，无溢出 |
