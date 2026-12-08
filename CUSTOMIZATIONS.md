# 定制台账（CUSTOMIZATIONS）

本仓库 fork 自 Tianyu199509/DeskBox（上游分支 main）。main 是上游只读镜像，定制都在 goxf（默认分支）。规则见 GOXF/ai-workflow docs/fork-sync.md。
每个定制 PR 正文写对应编号；新定制先在下表加一行。退役的不删，状态改「退役」并写原因和日期。合上游前对一遍本表，找可能撞车的文件。

| 编号 | 改了什么 | 涉及文件或目录 | 原因 | 能否回馈上游 | 状态 |
|---|---|---|---|---|---|
| GX-001 | 自更新改从 GOXF/DeskBox 发版下载，并提示上游新版本；只信任 fork 发版地址；官方签名照常通过，未签名但 SHA-256 与发版一致放行，他人签名或篡改拒绝 | src/DeskBox/Services/Distribution/Fork/、src/DeskBox.Updater/、tests/DeskBox.Tests/（AppUpdate*、ForkInstallerTrust*） | fork 自己发版、没有上游签名证书 | 否 | 现役 |
| GX-002 | fork 发版工作流：构建 x64 安装包并发 GitHub Release，版本号第 4 段为 ForkRevision | .github/workflows/release-custom.yml、Directory.Build.targets | fork 自己发版 | 否 | 现役 |
| GX-003 | 同步上游工作流：上游 main 镜像到 main，合进 goxf 走 PR，冲突开 Issue | .github/workflows/sync-upstream.yml | 持续拿上游更新 | 否 | 现役（2026-12-08 换成 ai-workflow 模板；旧版直接合进 custom，退役） |
| GX-004 | 映射整理：整理桌面不移动文件，格子只记录显示项；隐藏原生桌面图标视图并用独立 Shell 桌面视图代替、画出壁纸；拖到桌面放回（MSAA 命中测试）；退出与启动时还原隐藏项；全局「整理方式」设置 | src/DeskBox/（MappedDesktop*、DesktopOrganize*、Settings 整理方式）、Strings/*/Resources.resw、tests/DeskBox.Tests/ | 很多用户不希望文件移出「桌面」文件夹 | 能（已提上游 Issue #713） | 现役；Win10 旧桌面结构未实测 |
| GX-005 | 一键整理不弹预览；设置里可开「整理桌面前先显示预览」（默认关）；同类至少两项才单独建格子，同名格子复用只认存储根目录内的格子 | src/DeskBox/App.ForkOneClickOrganize.cs、ForkOrganizePreviewSettings*、整理相关服务 | 用户要一键完成 | 部分：同类复用已有格子上游 1.6.3 已原生支持 | 现役 |
| GX-006 | 更新下载可配代理前缀，30 秒无数据自动换源，失败回退 GitHub 直连，每个源都核对 SHA-256 与签名 | src/DeskBox/Services/（ForkDownloadProxySettings*、下载逻辑） | 国内网络下载卡在 0 B | 能（已提上游 Issue #712） | 现役 |
| GX-007 | 更新内容窗口：在线链接用 Launcher 打开、显示发布日期、发布说明中文并列出自有改动 | 更新内容窗口相关视图 | 用户可读性 | 待定 | 现役 |
| GX-008 | 快捷方式目标路径超过 260 字符不再截断，工作目录序列化加边界 | native/deskbox-native/src/shortcut.rs、tests/DeskBox.Tests/ShortcutNativeDifferentialTests.cs | 长路径快捷方式打不开 | 能（已提上游 Issue #711） | 现役 |
| GX-009 | 本地测试版通道：开发机 Debug 构建检查 GOXF/DeskBox goxf 分支新提交，一键拉取、编译、重启；本地脚本 fork-dev-update.ps1 | src/DeskBox/App.ForkDevUpdate.cs、src/DeskBox/Services/Distribution/Fork/ForkDev*、scripts/fork-dev-update.ps1、Directory.Build.targets | 开发机自测 | 否 | 现役（2026-12-08 由 dev 分支改跟 goxf） |
| GX-010 | CI 提交身份检查同时认 GOXF 身份 | .github/workflows/ci.yml | fork 提交身份不同于上游作者 | 否 | 现役 |
| GX-011 | 交接文档 handoff/state.md、本台账 | handoff/、CUSTOMIZATIONS.md | AI 协作交接 | 否 | 现役 |
