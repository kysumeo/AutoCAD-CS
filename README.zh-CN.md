# AutoCAD-CS

[Русский](README.md) | [English](README.en.md) | **[简体中文](README.zh-CN.md)**

在 AutoCAD 中运行 CS 1.6：简化的游戏逻辑与 AutoCAD 矢量渲染。地图为 Dust 2。当前版本为 **1.2.1**，是 1.2.0 的小幅更新。

[下载适用于 AutoCAD 2020–2027 的 1.2.1](https://github.com/mihonder/AutoCAD-CS/releases/download/v1.2.1/CS16-v1.2.1-AutoCAD2020-2027.zip) · [更新说明](https://github.com/mihonder/AutoCAD-CS/releases/latest)

## 1.2.1 更新

- 如果切换窗口前游戏正在运行，Alt+Tab 返回后会恢复控制。启动暂停和手动暂停状态保持不变，旧的按键和鼠标点击不会重放。
- 输入 `CS16` 后，按 **F6** 或输入 **`CS16START`** 开始游戏。三种语言的提示均已更新。

## 1.2.0 更新

- 新增简体中文：按 **L** 或 **H → 5** 选择 RU / EN / 简体中文。默认语言为英语。
- **H → 1** 设置难度；**H → 2** 选择 1–19 个机器人，并自动平衡队伍。
- **H → 3** 切换队伍轮廓：队友为蓝色，敌人为红色。默认关闭。
- **H → 4** 设置界面大小 1–4；**4** 为最大值，也是默认值。
- **H → 6** 设置鼠标灵敏度 1–100，默认 10。**Enter** 应用，**Backspace** 删除一位，**Esc** 取消。
- 移除人物排线，优化帧准备，修复文字重叠和退出时 AutoCAD 状态恢复的问题。

## 快速开始

1. 通过上方链接下载 **`CS16-v1.2.1-AutoCAD2020-2027.zip`**。如果已经加载过其他版本，请在更新前完全关闭 AutoCAD。
2. 完整解压压缩包，路径可以包含空格；能否加载取决于 AutoCAD 的受信任位置策略。
3. 打开一个空白图形，在命令行输入 **`_APPLOAD`**。
4. 选择解压目录中的 **`CS16.lsp`**，点击“加载”，然后关闭对话框。
5. 输入 **`CS16`** 并按 Enter。
6. 游戏以暂停状态启动，按 **F6** 或输入 **`CS16START`** 开始游戏。

默认语言为英语。**L → 1** 为俄语，**L → 2** 为英语，**L → 3** 为简体中文。

在 `SECURELOAD=2` 时请使用附带的 **CS16.bundle**：关闭 AutoCAD，将整个文件夹复制到 `%PROGRAMDATA%\Autodesk\ApplicationPlugins`（可能需要管理员权限），重新启动 AutoCAD 并输入 `CS16`。无需再加载便携 LSP。程序不会修改安全设置；企业环境可能需要由管理员安装。压缩包中的 `README.txt` 提供俄语、英语和中文的完整说明。

## 兼容性

为 Windows x64 上的完整版 AutoCAD 提供四个模块。

| AutoCAD | 模块运行时 | API |
| --- | --- | --- |
| 2020 | .NET Framework 4.7 | 23.1 |
| 2021–2024 | .NET Framework 4.8 | 24.0 |
| 2025–2026 | .NET 8 | 25.0 |
| 2027 | .NET 10 | 26.0 |

四个模块分别使用对应的 Autodesk SDK 编译。游戏逻辑在 AutoCAD 之外，分别使用 .NET Framework、.NET 8 和 .NET 10 进行测试。

AutoCAD 2025.1.4 和 2026.1.2 改用 .NET 10；2025–2026 模块仍以 .NET 8 为目标，也在独立的 .NET 10 测试中检查，但这不能替代各版本 AutoCAD 的实机测试。请使用该 AutoCAD 版本支持的 Windows 系统。中文界面需要已安装 Arial Unicode MS、Microsoft YaHei 或 SimSun 等中文字体；本项目不打包或下载字体。AutoCAD 2020 或 `LISPSYS=0` 无法保证从系统代码页以外的字符路径加载便携版，请使用 bundle 安装。

不支持 AutoCAD LT、macOS 或 Windows x86。

**Windows 11 与 Smart App Control：** 游戏的 `AutoCADCS.dll` 模块没有 Authenticode 数字签名。启用 Smart App Control 后，即使校验和与官方发布版本一致，Windows 也可能阻止加载。目前暂无发布数字签名版本的计划。详情见 [issue #17](https://github.com/mihonder/AutoCAD-CS/issues/17)。

## 操作

| 按键 | 功能 |
| --- | --- |
| F6 | 捕获或释放键盘、鼠标 |
| CS16START | 启动 CS16 后开启游戏控制 |
| Esc | 返回菜单或暂停 |
| 长按 Esc | 释放控制 |
| WASD、Shift | 跑步、慢走 |
| Ctrl、Space | 蹲下、跳跃 |
| 鼠标左键、右键 | 射击、使用瞄准镜（如有） |
| 1 / 2 / 3、滚轮 | 选择武器 |
| B / И，然后数字键 | 购买武器 |
| R | 换弹 |
| G、E | 丢弃、拾取武器 |
| H / Р | 游戏设置：1 难度，2 机器人数量，3 队伍轮廓，4 界面大小，5 语言，6 鼠标灵敏度 |
| M / Ь | 选择 T / CT，机器人自动平衡队伍 |
| L | 语言菜单 |
| Tab | 计分板 |
| F5 | 开始新回合 |
| 阵亡后轻按 Space | 切换观战模式 |
| 阵亡后按住 Space 1.2 秒 | 重开回合 |

队伍轮廓颜色默认关闭。按 **H → 3** 启用后，队友为蓝色轮廓，敌人为红色轮廓，不使用彩色填充。颜色随你选择的 T / CT 队伍变化，计分板和观战地图也同步更新。设置在当前游戏会话的各回合之间保留。

结束游戏并恢复图形视图：先按 **F6** 释放控制，再输入 **`CS16STOP`**。

**1.2.0** 版本感谢 [XT512](https://github.com/XT512) 提供简体中文翻译！翻译来源：[PR #5](https://github.com/mihonder/AutoCAD-CS/pull/5)。

H → 2 可用 1/2 选择 1–19 个机器人，按 3 应用并重开回合。自动平衡包含玩家；总人数为奇数时随机决定多一人的队伍。默认 9 个机器人，含玩家共 5 对 5。

H → 4 选择界面大小 1–4；4 为最大值，也是默认值。默认英语，可按 L → 3 选择简体中文。

H → 5 也可打开语言选择，L 快捷键保留。H → 6 显示当前鼠标灵敏度，输入 1–100 的整数后按 Enter 应用。10 为原始灵敏度，20 为两倍。Backspace 删除一位，Esc 取消；支持多位数字和数字小键盘。设置在当前游戏会话的各回合之间保留。

人物保留轮廓和细节线条，两种配色模式均不绘制人物排线。地图排线保持不变。

## 使用条款

这是非官方、非商业性的 Counter-Strike 同人项目，与 Valve 或 Autodesk 无隶属关系，也未获得其背书。

这是在 AutoCAD 内部运行的第三方插件。用户自行承担使用风险。在法律允许的范围内，插件按“现状”提供，不作保证。请先保存重要图形，并遵守所在组织的软件安装规定。

原创代码采用 [PolyForm Noncommercial 1.0.0](LICENSE.txt)，并非 OSI 开源许可证。游戏素材及尚未确认许可同意的第三方贡献不在此许可范围内。详见 [THIRD-PARTY.txt](THIRD-PARTY.txt)。

## 报告问题

[创建 Issue](https://github.com/mihonder/AutoCAD-CS/issues/new/choose)：请提供 AutoCAD 和 Windows 版本，并描述问题及复现步骤。
