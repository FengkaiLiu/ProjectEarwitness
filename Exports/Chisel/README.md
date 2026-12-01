# M1 白模导出（给 Marble Chisel）

由 `Assets/Editor/Earwitness/WhiteboxObjExporter.cs` 生成（菜单 **Earwitness ▸ M1 ▸ Export Whitebox For Chisel (OBJ)**）。白模改了就重新导出一次。

| 文件 | 内容 | 用途 |
| --- | --- | --- |
| `earwitness_m1_shell.obj` / `.mtl` | 控制室和三个隔间的墙、地、天花板、玻璃墙（窗框、窗台带、磨砂玻璃）、隔间背光板；36 个物体，432 三角面 | **导入 Chisel 作为结构，让它上风格** |
| `earwitness_m1_layout_reference.obj` / `.mtl` | 整个场景（加上控制台、对讲面板和按钮、监听音箱、门、门禁和按键、人影、声纹鉴定仪；不含 Chisel 道具）；125 个物体，6,500 三角面（2026-12-01 重新导出） | 只作为布局参考，不要让 Chisel 改这些物体 |

## 坐标约定

- 单位：**米**；**Y 轴向上**；右手坐标系。从 Unity 导出时 X 取反，三角面绕序已同步翻转，并用脚本检查过：0 个面的朝向与法线不一致。
- 玩家站在原点 (0, 0, 0)，**面向 +Z**。面向 +Z 时，+X 在玩家**左手边**。
- 因此**监听音箱在 x = +1.0**（玩家左边），隔间 3 在 x = −1.6（玩家右边）。在 Chisel 里看到的左右，以"站在原点、面向 +Z"为准。
- 总尺寸（含墙厚）：5.2 m（X）× 3.0 m（Y）× 6.3 m（Z）。门在 z = −2.0，玻璃墙在 z = 2.05，隔间背墙在 z = 4.1。
- 删除进度屏在右墙（Unity x = +2.4，OBJ 里 x = −2.4）服务器旁的告警屏位置（2026-12-01 起，WORKFLOW D35），不再在玻璃墙上方。

如果 Chisel 导入后场景是躺倒的（它按 Z 轴向上理解），在 Chisel 里绕 X 轴旋转 −90°，或者告诉我，我导出一份 Z 轴向上的版本。

## 导出时排除了什么

人影（`*Placeholder`、`*Mannequin`）、麦克风架、文字标签，以及所有可交互物体（它们在 `Interactables/` 下，不属于 `Environment/`）。理由见 [ART_BRIEF 第 4 节](../../docs/ART_BRIEF.md)。
