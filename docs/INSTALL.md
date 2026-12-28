# 安装与使用

1. 打开项目 GitHub 的 Releases，进入 v0.8.1 并展开 Assets。
2. 下载 ChenPet-v0.8.1-Windows.zip 和 SHA256SUMS.txt。
3. 在下载文件夹的 PowerShell 执行 Get-FileHash -Algorithm SHA256 -LiteralPath .\ChenPet-v0.8.1-Windows.zip，将结果与清单中同名文件逐字比对。
4. 校验一致后右键 ZIP 选择“全部解压”。先右键退出正在运行的旧版，再双击 ChenPet.exe。
5. 谶出现在主屏右下角。按住可拖动，右键打开菜单，双击托盘头像召回。

支持 Windows 10 / 11，需 .NET Framework 4.8 或更高的 4.x。无需开发工具，搭配系统现有输入法使用。

退出后删除程序文件夹即可卸载。更新时保留旧文件夹，回退时退出新版再打开旧版。程序尚未签名，请核对下载来源与校验值，无需关闭系统安全功能。独占全屏程序可能遮住桌宠，先在普通桌面检查。托盘图标也可能在隐藏区。
