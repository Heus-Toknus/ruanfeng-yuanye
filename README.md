# 软风原野

Q 版（chibi）草地小游戏，版本 0.2.0。玩家可以在一片开阔的草地上自由奔跑。

- **作者：** 黑厄斯-托克纳斯
- **主角：** 小晴（短白发、宽松的蓝色毛衣、奶油色裙子）
- **引擎：** Unity 2022.3.62f3c1（中国版 LTS）
- **渲染：** 内置渲染管线（Built-in Render Pipeline）
- **脚本后端：** Mono
- **主场景：** `Assets/Scenes/Main.unity`

这是可以在 Unity 编辑器里打开并运行的项目源码，不是已经完成打磨的商业发行版本。草地、角色和界面由脚本在运行时生成。

## Windows 可玩版

可以直接游玩的 Windows 构建在 Release 上，不在源码目录里：[v0.8.1-windows](https://github.com/Heus-Toknus/ruanfeng-yuanye/releases/tag/v0.8.1-windows)。下载并解压 [SoftwindWalk_v0.8.1_Windows.zip](https://github.com/Heus-Toknus/ruanfeng-yuanye/releases/download/v0.8.1-windows/SoftwindWalk_v0.8.1_Windows.zip)，然后运行 `SoftwindWalk_v0.8.1_Windows/SoftwindWalk.exe`。这个 Windows 可玩版由黑厄斯-托克纳斯和 GPT 一起制作。

本仓库未附带开源许可证。

## 如何打开

1. 安装 Unity 2022.3。工程保存在 **2022.3.62f3c1**（中国版 LTS），请尽量使用同一版本。
2. 在 Unity Hub 中打开本仓库文件夹。
3. 打开场景 `Assets/Scenes/Main.unity`。
4. 点击 **Play**。

第一次打开时，Unity 会根据 `Packages/manifest.json` 准备包，并在本地生成 `Library/` 等目录。这些生成内容已写入 `.gitignore`，不要提交。

## 操作

进入 Play 后，开始界面会列出按键。与工程脚本一致的操作如下：

| 操作 | 按键 |
| --- | --- |
| 移动 | WASD / 方向键 |
| 奔跑 | Shift |
| 跳跃 | 空格 |
| 转动视角 | 鼠标（先锁定光标） |
| 缩放 | 鼠标滚轮 |
| 开始 | 「开始游玩」、回车、空格，或点击草地 |
| 暂停并放开鼠标 | Esc |

## 仓库里有什么

- `Assets/` — 场景、脚本、着色器，以及对应的 `.meta` 文件
- `Packages/` — Unity 包清单
- `ProjectSettings/` — 工程设置

请不要把 `Library/`、`Temp/`、`Obj/`、`Logs/`、`UserSettings/`、`Build/`、`Builds/`、`MemoryCaptures/`、`Recordings/`，或编辑器生成的 `*.csproj`、`*.sln`、`.vs/` 提交进仓库。

## 开发团队与致谢

- **黑厄斯-托克纳斯** — 项目创始人、游戏策划、设计与测试
- **ChatGPT / Codex（OpenAI）** — 角色建模、骨骼动画、Unity 开发、游戏玩法与技术支持
- **Cursor Agent** — 源码整理与仓库维护

感谢所有参与《软风原野》开发的伙伴。
## English

**Ruanfeng Yuanye** (软风原野) is a small Q-version (chibi) meadow game by 黑厄斯-托克纳斯, version 0.2.0. Play as 小晴 — short white hair, a loose blue sweater, and a cream skirt — and run freely across a large grassland. The project uses Unity 2022.3.62f3c1 (China LTS), the built-in render pipeline, and Mono. Install Unity 2022.3, open this folder in Unity Hub, open `Assets/Scenes/Main.unity`, and press Play. This repository is the project source, not a finished commercial release. A playable Windows build is on the [v0.8.1-windows release](https://github.com/Heus-Toknus/ruanfeng-yuanye/releases/tag/v0.8.1-windows): download [SoftwindWalk_v0.8.1_Windows.zip](https://github.com/Heus-Toknus/ruanfeng-yuanye/releases/download/v0.8.1-windows/SoftwindWalk_v0.8.1_Windows.zip), unzip it, and run `SoftwindWalk_v0.8.1_Windows/SoftwindWalk.exe`. This Windows playable build was made by 黑厄斯-托克纳斯 together with GPT.
