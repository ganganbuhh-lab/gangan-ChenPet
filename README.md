# gangan-ChenPet · 谶 · 剑灵键盘宠物

**Windows 10 / 11 · v0.8.0**　[下载与安装指南](docs/INSTALL.md) · [开发与打包](docs/BUILD.md)

打字时，谶会用两只手找键，剑穗跟着节奏摆动。按下 Enter，他会起阵。离开一会儿，他会把剑靠在桌旁，托着脸睡着。

![桌宠的待机、回车护阵和托腮睡眠画面](docs/images/chen.webp)

## 先选要下载的文件

打开 [v0.8.0 发布页](https://github.com/ganganbuhh-lab/gangan-ChenPet/releases/tag/v0.8.0)，或从下表直接下载。只需要桌宠时，下载第一项即可。

| 下载文件 | 用途 | 启动方式 |
| --- | --- | --- |
| [ChenPet-v0.8.0-Windows.zip](https://github.com/ganganbuhh-lab/gangan-ChenPet/releases/download/v0.8.0/ChenPet-v0.8.0-Windows.zip) | 独立键盘桌宠和可选输入栏，支持搭配微软拼音使用 | 解压，双击 `ChenPet.exe` |
| [ChenPet-v0.8.0.ssf](https://github.com/ganganbuhh-lab/gangan-ChenPet/releases/download/v0.8.0/ChenPet-v0.8.0.ssf) | Windows 搜狗拼音的候选窗和状态栏皮肤 | 安装搜狗拼音后双击 SSF |
| [SHA256SUMS.txt](https://github.com/ganganbuhh-lab/gangan-ChenPet/releases/download/v0.8.0/SHA256SUMS.txt) | 核对以上两个下载文件 | 按[指南](docs/INSTALL.md)比对 SHA-256 |

桌宠使用系统的 .NET Framework 4.8。两个下载项可独立使用，启动桌宠不会切换输入法。微软拼音无法加载 SSF。

## 让 Agent 帮你安装

把下面这段话复制给能操作你电脑的 Agent。

```text
请在我的 Windows 桌面安装并启动「谶」v0.8.0。
从 https://github.com/ganganbuhh-lab/gangan-ChenPet/releases/tag/v0.8.0
下载 ChenPet-v0.8.0-Windows.zip 和 SHA256SUMS.txt。
核对 ZIP 的 SHA-256，校验失败或无法校验就停止并告诉我原因。
校验通过后解压到 %LOCALAPPDATA%\gangan-ChenPet\v0.8.0，
在当前交互式桌面直接运行 ChenPet.exe。同版本已运行时直接召回。
请确认主屏右下角实际显示了谶的窗口，并告诉我程序位置和退出方式。
不要创建快捷方式、设置开机自启或更改输入法。
```

## 试试这些动作

| 操作 | 谶的反应 |
| --- | --- |
| 打字、长按再松开 | 左右手分区落键，键帽下沉、回弹，附近的按键轻颤 |
| 空格、退格、Tab、Enter | 星星眼、含泪、眨眼、护阵 |
| 移动鼠标、点击、滚轮 | 视线跟着光标，右手操作鼠标，剑穗随滚动摆动 |
| 点头发、来回轻抚、连续三击 | 回应不同台词，停下轻抚时偷看，三击时护住呆毛 |
| 点重剑、双击身体 | 感应剑身、御剑，有机会触发首战彩蛋 |

按住谶可以拖动。右键角色或托盘头像打开菜单，支持 128、160、200、260 四档大小，默认 160。双击托盘头像可关闭穿透并召回谶。

### 桌宠自带的输入栏

右键选择「剑灵输入栏…」，也可运行 `ChenPet.exe /input`。试试点「挥剑」后按回车。Esc 只关闭输入栏。

![独立输入栏和持剑的谶](docs/images/input.webp)

### 可选的搜狗拼音皮肤

横排、竖排分别支持合窗和分窗。下图展示四种布局，拼音及候选词为示意，实际内容由搜狗拼音提供。

![搜狗皮肤的状态栏、横排合窗、竖排合窗、横排分窗和竖排分窗](docs/images/sogou.webp)

## 隐私

桌宠通过 Windows Raw Input 接收键鼠动作，未聚焦时也能响应。它用按键编号驱动动画，不组合或保存后台输入的文字，不记录键鼠日志，不联网。关闭「键鼠联动」会注销这些通知。独立输入栏只处理在栏内编辑的内容，点「复制」会写入系统剪贴板。搜狗拼音的输入处理遵循该软件自己的设置。

## 项目结构

| 位置 | 内容 |
| --- | --- |
| [src/](src/) | C# 与 WPF 代码，含窗口、交互、人物、剑、键鼠绘制和输入栏 |
| [assets/](assets/) | 编译进 EXE 的多尺寸图标 |
| [tools/](tools/) | 用现有角色绘图代码导出立绘，生成搜狗配置和 PNG，打包 SSF |
| [tests/](tests/) | 离屏动作、键位、手臂接触与输入栏测试 |
| [docs/](docs/) | 安装说明、构建步骤与三张预览图 |
| [build.ps1](build.ps1) | 用系统编译器构建桌宠，可选测试、皮肤和发布打包 |

开发者在 Windows PowerShell 中运行 `.\build.ps1` 即可生成 `dist\ChenPet.exe`。详见[开发与打包](docs/BUILD.md)。

## 关于角色和许可

谶是蒲熠星创作的「星际猎手」故事中的剑灵。本项目为非官方同人作品。角色、原作设定和故事相关权利归各自权利人所有。

本仓库公开源码供查阅，暂未采用开源许可证。除法律或 GitHub 服务条款已允许的范围外，修改、再发布或商业使用前请先取得相应权利人的许可。

[创作说明](https://weibo.com/2882733894/QcU1qyFa6) · [谶的诞生](https://weibo.com/2882733894/5289180584480560) · [谶的首战](https://weibo.com/2882733894/QBOVwC5Zv) · [塔拉撒里昂与度漪](https://weibo.com/2882733894/QDlfuBAFt) · [铃兰](https://weibo.com/2882733894/QDkjmp8ZV) · [赛博恩](https://weibo.com/2882733894/QD2kxmvxH)
