# 交接状态（goxf 分支）

更新：2026-12-08 15:45 北京 · 负责：Hark/dearest.den9x

## 现状
- 分支：main 是上游只读镜像，定制在 goxf（默认分支），定制清单见 CUSTOMIZATIONS.md。2026-12-08 由 dev 建 goxf；custom、dev 保留不再用，备份在 backup/*-20261208。
- goxf 已同步上游 release/1.6.3（PR #15，普通合并保留上游提交）。
- PR #12：映射整理开启时桌面白底已修（PaintDesktop 画壁纸，`MappedDesktopSurfaceController.Wallpaper.cs`），开发机实测正常。
- PR #14：CI 提交身份检查同时认 GOXF，fork 的 GitHub Actions 已恢复；「Sync upstream」2026-12-08 换成 ai-workflow 模板（上游 main 镜像到 main，合进 goxf 走 PR，冲突开 Issue）。
- PR #15 随同步做的 fork 适配：
  - 自更新：官方签名照常通过；完全没签名但 SHA-256 与 GitHub 发版一致放行；他人签名或篡改拒绝（`ForkInstallerTrust`，主程序与 Updater 共用）。
  - 拖到桌面放回：命中测试改用 MSAA，不再写 Explorer 进程内存（上游 1.6.3 的杀软防护测试禁止）。
  - fork 同名格子复用只认存储根目录内的格子；同类至少两项才单独建格子（fork 规则）。
- PR #16：设置「桌面整理」里新增「整理桌面前先显示预览」开关，默认关（保持一键整理）。
- CI：8503 项测试；偶发失败 `CustomWidgetOfficialTemplateCleanlinessTests.FocusDialAndAudioContract_*`（仅改文档的 PR 也出现过，重跑观察）。
- 上游 1.6.3 起不再跟踪 AGENTS.md（上游提交 c1a7dd41），仓库里已无该文件；原开发约定（改代码后停 exe→编译→从 Debug 输出重启并报路径、测试通过数须等于总数、Release 带平台和 RID、提交不加 AI 署名）仍照做。

## 进行中
- 已向上游提 Issue（上游不收外部 PR）：#711 快捷方式长路径、#712 更新下载卡 0 B、#713 映射整理功能提议，等上游回复。上游 1.6.3 已自带同类复用已有格子，不再提。

## 已知问题
- Win10 旧桌面结构下的白底修复未实测。
- 开发机本地编译很慢（csc 30 分钟以上），以 CI 为准；需桌面的测试要在 session 1 跑。
- `scripts/fork-dev-update.ps1` 还原隐藏项步骤报拒绝访问（原有问题）。
- 待办：「更新内容」窗口（提交 2c16dcf9）是否推上游未定。
