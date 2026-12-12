# 上游同步失败：诊断与建议（2026-12-12 北京）

## 现象
- 工作流「Sync upstream」（sync-upstream.yml，定制分支 goxf）连续失败 4 次：2026-12-10 10:59、12-11 06:40、12-11 23:04、12-12 17:33（北京）。上次成功：2026-12-09 19:19 北京。
- 失败在第 4 步「镜像上游到 main」，main 因此停在旧版本，后面的「合进 goxf」没机会跑。
- 2026-12-12 傍晚（北京）核对：goxf 比上游 main 落后 121 个提交、领先 53 个。

## 原因
1. 上游在 2026-12-09 23:39 北京（提交 bdda15c）改了 `.github/workflows/distribution-audit.yml`。推送改动工作流文件的提交需要 `workflows` 权限，内置 GITHUB_TOKEN 没有这个权限，所以镜像推送被拒。
2. 工作流写的是 `token: ${{ secrets.SYNC_PAT || github.token }}`（第 4 步 checkout 和第 5 步 GH_TOKEN 都是），但仓库里的密钥叫 `SYNC_TOKEN`，没有 `SYNC_PAT`，于是一直回退到 GITHUB_TOKEN。
3. 第 4 步修好后，第 5 步把上游合进 goxf 还会冲突，试合并冲突 4 个文件：
   - native/deskbox-native/src/shortcut.rs
   - src/DeskBox/Services/AppUpdateService.cs
   - tests/DeskBox.Tests/AppUpdateServiceTests.cs
   - tests/DeskBox.Tests/ShortcutNativeDifferentialTests.cs

## 证据（最近一次失败的日志摘句）
```
! [remote rejected]   upstream/main -> main (refusing to allow a GitHub App to create or update workflow `.github/workflows/distribution-audit.yml` without `workflows` permission)
error: failed to push some refs to 'https://github.com/GOXF/DeskBox'
##[error]Process completed with exit code 1.
```
仓库 Actions 密钥列表只有 `SYNC_TOKEN`。

## 推荐方案
- 新建细粒度令牌，只授权本仓库，权限：Contents 写、Workflows 写、Pull requests 写、Issues 写；在仓库 Actions 密钥里加名为 `SYNC_PAT` 的密钥。新令牌同时录进维护者自己的密码库（按维护规则）。
- 然后手动跑一次「Sync upstream」，第 4 步应通过；第 5 步会因上面 4 个文件冲突开 Issue，按 CUSTOMIZATIONS.md 从 goxf 开分支解冲突、开 PR 回 goxf（合并保留上游提交，不 squash）。

## 备选方案
- 工作流改读现有密钥：把两处 `secrets.SYNC_PAT` 改成 `secrets.SYNC_TOKEN`。前提是确认 SYNC_TOKEN 还有效且带 Workflows 写权限（2026-11-08 建，权限未核实）；否则仍要换新令牌。缺点：和其他 GOXF 仓库的模板（统一读 SYNC_PAT）不一致。

## 预计用时
- 加密钥并重跑：约 15 分钟。
- 解 4 个文件冲突、过 CI：约 1–2 小时（CI 测试多，以 CI 用时为准）。

## 验收条件
- 「Sync upstream」第 4 步通过，main 与上游 main 一致（落后 0）。
- 冲突解完的同步 PR 合进 goxf 后，goxf 落后上游 0；CI 测试通过数等于总数。
- 之后至少一次定时运行成功。

## 进度与交接
- 已完成：诊断（本文件）。没有改代码、没有加密钥、没有触发工作流。
- 下一步：认领本 PR → 加 `SYNC_PAT`（或按备选改工作流）→ 手动重跑同步 → 解 4 个文件冲突 → 合并后更新 handoff/state.md，本诊断文件可在那时删除或并入 state.md。
- 未确认点：现有 SYNC_TOKEN 的权限和有效期；选推荐还是备选由维护者定。
