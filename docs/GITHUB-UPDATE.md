# 第一次更新 GitHub 项目

这次准备发布 v0.8.1。代码已在本地改好，云端还需要更新。以下教程用 GitHub Desktop 同时处理新增、修改和删除文件，最后用网页上传成品。

## 先理解三个地方

| 名称 | 作用 |
| --- | --- |
| 本地项目文件夹 | 你在电脑上编辑的源码 |
| GitHub 的 Code 页面 | 保存源码和修改历史 |
| GitHub 的 Releases 页面 | 给普通用户下载可运行程序 |

Commit 是把一次修改记录到本机历史。Push 是把这些记录上传到 GitHub。Release 是选定一个源码版本，附上可下载的成品。只更新源码不会自动更新下载包。

## 一、用 GitHub Desktop 获取现有仓库

1. 从 https://desktop.github.com/ 下载 GitHub Desktop 并安装。打开后登录你自己的 GitHub 账号 ganganbuhh-lab。登录和授权步骤由你本人完成。
2. 在 Desktop 里选择 File → Clone repository。中文可理解为“文件 → 克隆仓库”。
3. 在 GitHub.com 列表中找 ganganbuhh-lab/gangan-ChenPet。找不到时切换 URL 标签，填写 https://github.com/ganganbuhh-lab/gangan-ChenPet.git。
4. Local path 选一个新的空位置，例如 D:\GitHub\gangan-ChenPet。不要选已经有整理文件的那个目录。点 Clone。
5. 顶部确认 Current Repository 是 gangan-ChenPet，Current Branch 是 main。点 Fetch origin 获取云端状态，如果出现 Pull origin 就点击它，先同步别人已提交的修改。
6. 菜单 Repository → Show in Explorer 打开这个“克隆目录”。后面所有上传操作都针对这个目录。

## 二、把准备好的新版放进克隆目录

本次整理好的文件在 D:\GanganFiles\CodexTry\gongzhonghao\gangan-ChenPet。与刚刚克隆的 D:\GitHub\gangan-ChenPet 是两个不同目录。

1. 将整理目录中的 src、assets、tests、docs、README.md、build.ps1、.gitignore 和 .gitattributes 复制到克隆目录。有同名文件时确认替换。复制目录里的文件，避免多套一层 gangan-ChenPet 文件夹。
2. 不要复制 dist 和 obj。它们是构建输出，不属于上传的源码。
3. 在克隆目录中删除下表文件。复制新版文件不会自动删除旧版文件，这一步必须检查。只删除克隆目录中的相应文件，不要删除其他历史存档。

| 需要删除的旧文件 | 原用途 |
| --- | --- |
| src/InputBar.cs | 独立输入框 |
| src/Guardian.cs | 输入框用全身立绘 |
| tools/Figures.cs | 导出皮肤立绘 |
| tools/SogouSkin.py | 搜狗皮肤生成器 |
| docs/images/input.webp | 输入框预览 |
| docs/images/sogou.webp | 搜狗皮肤预览 |

4. tools 文件夹删空后可移除。保留隐藏的 .git 文件夹，它连接本机仓库和 GitHub，不要删除。
5. 返回 GitHub Desktop 左侧 Changes，应该看到修改项、新增的 GITHUB-UPDATE.md 和六个删除项。删除通常显示红色减号。不要取消这些删除项的勾选，否则旧文件还会留在云端。

## 三、提交和上传

1. 左下角 Summary 填写“v0.8.1：移除独立输入框与搜狗皮肤”。Description 可空着。
2. 检查 Changes 中没有个人配置、密码、ZIP、EXE 或临时文件。
3. 点击 Commit to main，把更改记录在本机。
4. 顶部点击 Push origin，上传到 GitHub。只点 Commit 不会上传。
5. 等待完成，点 Repository → View on GitHub。Code 页应该出现新版 README 和 docs/GITHUB-UPDATE.md，src 中应没有 InputBar.cs、Guardian.cs，也应没有 tools 目录。
6. 打开 src/App.cs，确认版本号是 0.8.1。可点击 Commits 查看这次修改，核对删除项已经记录。

如果 Desktop 提示有冲突，先不要选择全部覆盖。保留本地文件和提示信息，确认冲突具体内容后再处理。这里的普通更新不需要 Force push。

## 四、发布 v0.8.1 成品

这次已经准备好 Windows ZIP 和 SHA256SUMS.txt。未来自己改完源码时，在项目目录运行 build.ps1 -Release 重新生成，不能把旧版 EXE 改名当成新版。

1. 浏览器打开 https://github.com/ganganbuhh-lab/gangan-ChenPet/releases。若之前没成功发布过正式版，页面可能显示 Create a new release。
2. 点击 Draft a new release 或 Create a new release。
3. Tag 下拉框输入 v0.8.1，选择创建这个新标签。Target 选 main，确保刚才的 Push 已完成。标签用来固定这次发布对应的源码。
4. Title 填写“谶 · 剑灵键盘宠物 v0.8.1”。说明可写“移除独立输入框、搜狗皮肤及生成工具，保留桌宠本体与键鼠互动。旧版本可从历史 Release 回退。”
5. 附件区域 Attach binaries 点击选择文件，上传 ChenPet-v0.8.1-Windows.zip 和 SHA256SUMS.txt。不要把发布 ZIP 上传到 Code 页。不要上传旧版 SSF。
6. 等两个附件都上传完成，不勾选 Pre-release。若有 Set as latest release，就选中它。点击 Publish release。
7. 打开公开发布页，确认 Assets 包含这两个文件。GitHub 自动生成的 Source code ZIP 和 tar.gz 是源码，普通用户选 Windows ZIP。
8. 下载公开页的两个文件，用 INSTALL.md 中的方法核对 SHA-256。退出旧版，解压下载的程序，打开后确认桌宠和右键菜单。新版菜单应没有“剑灵输入栏”。

## 五、以后怎么更新

以后直接在克隆目录修改，先 Fetch/Pull，同步后编辑与测试，再 Commit、Push。更新 src/App.cs 的版本号并同步 README 链接。重新构建并新建对应 Release。

v0.8.0 和 v0.8.1 分别保留自己的标签与附件，不覆盖旧版。新版本选为 Latest 后，普通用户从最新发布页下载。Git 会记录主分支删除的文件，旧标签中仍可找到历史内容，这是正常的回退机制。

## 如果只想用网页更新

在 Code 页用 Add file → Upload files 上传新版的目录内容，等上传完成后 Commit changes。仍需逐个打开上表六个旧文件，在文件操作菜单中选择 Delete file，再提交删除。上传同名文件会更新内容，未包含的旧文件不会自动消失。此次涉及多项删除，用 GitHub Desktop 更容易一次核对完整。

保持仓库名 gangan-ChenPet，主题标签保留 gangan。按维护者选择，当前公开源码，未额外授予开源许可。
