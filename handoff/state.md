# 交接状态（dev 分支）

更新：2026-12-06 15:30 北京 · 负责：Hark/dearest.den9x

## 现状
- dev = 本地测试版通道，已同步上游 release/1.6.3（PR #15，普通合并保留上游提交）。
- PR #12：映射整理开启时桌面白底已修（PaintDesktop 画壁纸，`MappedDesktopSurfaceController.Wallpaper.cs`），开发机实测正常。
- PR #14：CI 提交身份检查同时认 GOXF，fork 的 GitHub Actions 已恢复；「Sync upstream」自动同步工作流手动停用中。
- PR #15 随同步做的 fork 适配：
  - 自更新：官方签名照常通过；完全没签名但 SHA-256 与 GitHub 发版一致放行；他人签名或篡改拒绝（`ForkInstallerTrust`，主程序与 Updater 共用）。
  - 拖到桌面放回：命中测试改用 MSAA，不再写 Explorer 进程内存（上游 1.6.3 的杀软防护测试禁止）。
  - fork 同名格子复用只认存储根目录内的格子；同类至少两项才单独建格子（fork 规则）。
- CI：8494/8494 通过。

## 进行中
- 草稿 PR #16：设置里「整理桌面前先显示预览」开关，默认关（保持一键整理）。
- 向上游提 Issue（上游不收外部 PR）：快捷方式长路径、更新下载卡 0 B、映射整理功能提议。上游 1.6.3 已自带同类复用已有格子，不再提。

## 已知问题
- Win10 旧桌面结构下的白底修复未实测。
- 开发机本地编译很慢（csc 30 分钟以上），以 CI 为准；需桌面的测试要在 session 1 跑。
- `scripts/fork-dev-update.ps1` 还原隐藏项步骤报拒绝访问（原有问题）。
- 草稿 PR #5–#10（映射整理系列，链式）无负责人，未处理。
