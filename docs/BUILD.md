# 开发与打包

## 桌宠

在 64 位 Windows 10 / 11 上，使用 .NET Framework 4.8 和 Windows PowerShell 5.1 或 PowerShell 7。项目调用系统自带的 Framework64 编译器及 WPF、Windows Forms、System.Drawing 程序集。无需 Visual Studio、NuGet 或 Python 就能编译和测试桌宠。

在仓库根目录打开 PowerShell，按需执行以下命令。

```powershell
.\build.ps1
.\build.ps1 -Test
```

第一条生成 `dist\ChenPet.exe`。第二条重新编译并执行交互及运动测试。测试使用独立的离屏场景，模拟按键、轻抚、御剑和输入栏操作，不发送系统按键。测试用的关节误差计算只在定义 `CHEN_TEST` 时编译。

如果本机限制了脚本运行，请先审阅代码，按所在组织的策略使用允许的 PowerShell 环境。对于已审阅、由本机检出的源码，可在允许的情况下使用一次性的进程设置，无需永久修改系统策略。

```powershell
powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\build.ps1 -Test
```

## 可选的搜狗皮肤

构建 SSF 还需要 `python` 命令、Pillow 和 Windows 微软雅黑字体（`msyh.ttc`、`msyhbd.ttc`）。本版验证环境为 Python 3.11 和 Pillow 12.3.0。实际使用预制皮肤只需要 Windows 版搜狗拼音。

```powershell
python -m pip install Pillow==12.3.0
.\build.ps1 -Skin
```

1. `tools/Figures.cs` 调用桌宠使用的 `Guardian`，把正常和眨眼立绘导出到 `obj/`。
2. `tools/SogouSkin.py` 生成四种候选布局、拼音框、状态栏和翻页按钮。脚本检查配置节、图片引用及压缩包内容，生成 `dist/ChenPet-v0.8.0.ssf`。
3. `skin.ini` 和全部 PNG 均在 SSF 根目录。修改布局时注意固定边距、颜色顺序和带 BOM 的 UTF-16LE 编码。`skin_version=0.9` 沿用原皮肤内部字段，发布版本取自 `src/App.cs`。

## 从哪里修改

| 目标 | 文件 |
| --- | --- |
| 版本号、单实例召回、菜单、系统输入 | `src/App.cs`、`src/Desktop.cs` |
| 事件、台词、动画调度与特殊键反馈 | `src/Scene.cs`、`src/Interactions.cs`、`src/Reactions.cs` |
| 人物、衣装、动作与剑 | `src/Portrait.cs`、`src/Costume.cs`、`src/Limb.cs`、`src/Blade.cs`、`src/SwordMotion.cs` |
| 桌面、键鼠、颜色与绘图辅助 | `src/Lap.cs`、`src/Keys.cs`、`src/Ink.cs` |
| 独立输入栏与全身立绘 | `src/InputBar.cs`、`src/Guardian.cs` |
| 程序图标 | `assets/Chen.ico`，包含 8 种尺寸 |
| 搜狗布局、色值、配置与图片 | `tools/SogouSkin.py` 的 `SIZES`、`FIXED`、`skin_ini` 和各绘图函数 |

## 发布

在干净的源码目录执行完整构建。该命令包含桌宠、测试和皮肤生成，需要上述两组依赖。

```powershell
.\build.ps1 -Release
```

发布附件在 `dist/v0.8.0/` 中。Windows ZIP 的根目录只有 `ChenPet.exe` 和 `INSTALL.md`。SSF 单独提供。`SHA256SUMS.txt` 覆盖这两个附件。脚本拒绝覆盖已有的同版本发布目录。临时文件放在 `obj/`，两个输出目录都已被 Git 忽略。

发布新版本前，请更新 `src/App.cs` 中的 `VersionInfo.Number`、文档中的版本与文件名，按需更新预览图。先从空目录解压和运行成品，再验证右键退出、重复启动召回以及搜狗的四种候选布局。将三个附件上传到对应标签的 GitHub Release，源码由 GitHub 从该标签生成。
