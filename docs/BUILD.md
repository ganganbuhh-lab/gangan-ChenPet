# 构建与打包

在 64 位 Windows 上安装 .NET Framework 4.8，用 Windows PowerShell 5.1 或 PowerShell 7 在项目根目录运行以下命令。

- 普通构建执行 .\build.ps1，输出 dist/ChenPet.exe。
- 回归测试执行 .\build.ps1 -Test，检查按键、手臂、摸头、轻抚、御剑、休息等动作。
- 发布打包执行 .\build.ps1 -Release，先执行测试，再输出 dist/v0.8.1/ 内的 Windows ZIP 和 SHA256SUMS.txt。

无需 Python、Pillow、Visual Studio 或 NuGet。使用系统 Framework64 编译器和 WPF、Windows Forms、System.Drawing。

若本机限制脚本运行，先审阅代码，按所在组织策略操作。在允许时可用 powershell.exe -NoProfile -ExecutionPolicy RemoteSigned -File .\build.ps1 -Release，对该进程启用已审阅的本地脚本。

发布前更新 src/App.cs 中 VersionInfo.Number 以及 README 和文档里的版本和文件名。脚本拒绝覆盖已有版本。dist/ 与 obj/ 已被 Git 忽略，不提交至源码仓库。

[GitHub 更新教程](GITHUB-UPDATE.md)
