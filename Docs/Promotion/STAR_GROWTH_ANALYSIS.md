# UDT 星标增长诊断与 90 天行动方案（35 → 100）

> 分析日期：**2026-12-06**。数据来自 GitHub API 只读抓取（维护者账号）、仓库内 Promotion 文档、公开发布页与外部站点；外部数据均标注抓取日期。流量数据来自 GitHub Traffic API，仅维护者可读，窗口为 **2026-11-22 至 2026-12-05**（GitHub 固定返回最近 14 天）。
>
> 一句话结论：**35 星不是代码质量问题，而是"几乎没人知道它存在"**。项目运行 11 个月，真正执行并留下的外部渠道只有 1 条 Bilibili 图文动态；其余计划（V2EX、Reddit、HelloGitHub、awesome 列表、winget、Scoop、AUR、AlternativeTo）全部停在草稿或未开始。README、功能、CI 都不是瓶颈。

---

## 0. 结论摘要

| 排名 | 根因 | 最强证据 | 影响量级 |
|---|---|---|---|
| R1 | **触达漏斗极小，推广计划未执行** | 14 天 68 次浏览 / 31 位访客（约 5 次/天）；外部来源只有 Bing 2 次；平均每月 +3 星左右（近 3 个月约 +1.7 星/月） | 占原因一半以上 |
| R2 | **身份与命名：上游已归档，事实续作是 LenovoLegionToolkit-Team，而 UDT 改名成通用词** | 原仓库 2025-07-24 归档；Team 仓库 2726 星、单版本 26025 次下载、3 个 Discord；UDT 站外自然提及≈0 | 次高，决定"信任 + 口碑传播" |
| R3 | **分发渠道为零** | winget 清单 404、Scoop bucket 404、无 AUR/AppImage/DEB、无 Linux 正式发布、AlternativeTo 未提交 | 每次安装都只剩"手动点 Releases + 未签名 EXE" |
| R4 | **信任与"停更/刷星"观感** | 默认分支 35 天无提交、9 个 dependabot PR 挂起且 CI 红、Issues 页唯一 open 是 bot 星标日报、0 关注者、1 fork、安装包未签名 | 访客到达后不转化 |
| R5 | **市场本身小 + Windows-only** | r/LenovoLegion 12.1 万人；Linux 同类 GUI 星标 8~41；但 Linux 方向仍是最强未开发增量 | 天花板因素，不可快速改变 |
| R6 | **反证：README/工程质量不是原因** | 7728 次提交、39 位贡献者、16 个 release、25 种语言、master CI 绿；8 月 23 日 README 大改后 3 个半月只 +7 星 | 不要再把预算花在这里 |

**Top 5 行动（详见 §4）**
1. 补 4 个零成本门面：仓库 description / topics / README"为什么是 UDT"差异段 / Pages 落地页。
2. 清理"僵尸感"：合并或关闭 9 个 dependabot PR、把唯一 open issue 从 bot 日报换成真人 Roadmap。
3. 发**官方 Linux 版**（AppImage + DEB + AUR），这是唯一能同时打"新人群 + 话题"的差异化。
4. 补分发：winget-pkgs PR + Scoop bucket + AlternativeTo（旧 LLT winget 包停在 2.26.1，是现成的空档）。
5. 只做一次的高质量社区首发：r/LenovoLegion（12 万成员）+ V2EX + Bilibili 实机视频，而不是每周重复同一份文案。

**目标设定**：90 天 **70~100 星**（保守 65~75，执行到位 90~120）。100 星是下一里程碑；达到后再讨论 500。当前 README 底部写的 "Target: 1,000 stars" 与推广文档的 100 星目标不一致，建议统一（见 §4.1）。

---

## 1. 数据快照（截至 2026-12-06）

### 1.1 仓库与曝光

| 指标 | 数值 | 备注 |
|---|---|---|
| Stars / Forks / 关注者 | **35 / 1 / 0** | `subscribers_count = 0`，说明没有任何人订阅动态 |
| 创建时间 | 2026-01-10 | 硬分叉：保留原 LLT 自 2021-10-19 起的 7728 次提交历史 |
| 最新 release | v6.1.6（2026-11-01） | 共 16 个 release（2026-05-26 起） |
| 默认分支最后提交 | 2026-11-01 | 距分析日 35 天无提交（`pushed_at` 12-01 来自 dependabot 分支） |
| 贡献者 | 39 | 全部来自上游历史；近 100 次提交均为主维护者 |
| 主语言（GitHub 统计） | TypeScript 6.27MB > C# 5.56MB | GitHub 仓库页显示为 TypeScript，可能误导 C# 受众 |
| Topics | 20 个，**不含 linux** | 含 windows、lenovo-legion-toolkit、vantage-alternative 等 |
| 仓库 description | 未出现 "Lenovo Legion Toolkit" 字样 | 影响 GitHub 站外/站内精确词召回 |
| Homepage | `https://ssc-studio.github.io/UniversalDeviceToolkit/` | 实际是 **659 字节**的裸落地页，无下载入口，README 也未链接它 |
| License | GPL-3.0 | 有 NOTICE 与 README 归属段（第 915 行附近） |

### 1.2 流量来源（2026-11-22 至 2026-12-05）

| 指标 | 数值 |
|---|---|
| Views | **68 次 / 31 位独立访客**（约 4.9 次/天） |
| Clones | 243 次 / 86 位独立克隆（大部分应为爬虫/CI/镜像，不等于用户） |
| Referrers | github.com 12（4 unique）、Bing 2（2 unique）、away.vk.ru 1（垃圾站） |
| 热门路径 | 仓库首页 30/14、中文 README 11/9、v6.1.6 release 7/6、Releases 4/4、Issues 4/3、宣传片 2/2 |

解读：**几乎没有外部站点把访客送进来**。github.com 内部跳转占大头，Bing 是唯一真实搜索引擎来源且只有 2 次。中文 README 占 1/6 浏览，说明小规模中文流量真实存在，但绝对量太小。

### 1.3 星标曲线

- 第 1 星：2026-02-02；第 35 星：2026-11-20。
- 月度分布：2 月 1、3 月 1、4 月 3、5 月 5、6 月 7、7 月 6、8 月 4、9 月 3、10 月 2、11 月 3。
- 2026-06/07 是高峰（两个月 +13 星，恰逢"LLT 续作/改名"话题期）；此后放缓，2026-09-17 到 2026-10-24 出现 **37 天空窗**。
- 2026-09-12 Bilibili 图文动态发布后，下一次星标在 09-17（+1）；最近 90 天合计 +5 星（约 1.7 星/月）。
- 2026-11-23 到 11-30 星标数 36 → 35，出现一次**掉星**。

### 1.4 下载与发行（GitHub Releases，累计）

| Release | 发布日期 | 全部资产下载合计 |
|---|---|---|
| v6.1.6 | 2026-11-01 | 121（35 天内） |
| v6.1.5 | 2026-10-24 | 89 |
| v6.1.4 | 2026-10-10 | 145 |
| v6.1.3 | 2026-10-03 | 48 |
| v6.1.1 | 2026-09-04 | 345 |
| v6.1.0 | 2026-08-31 | 53 |
| v6.0.0 | 2026-08-24 | 38 |
| v5.0.2（旧品牌名） | 2026-08-05 | 269 |
| v4.2.1（旧品牌名） | 2026-06-07 | 278 |
| **全部 release 合计** | - | **1879** |

- 换名前的 v4.x/v5.x 单版本下载（278/269）高于 6.0.0 的 38；改名后需要重建认知。
- 跨平台 CLI 资产每个版本只有 **4~7 次**下载，说明 Linux/CLI 需求信号存在但极小。
- 粗略转化：**35 星 / 1879 次下载 ≈ 1.9%**，符合"工具类用户装完就走"的常态，说明主要缺口在触达，而不是产品不可用。

### 1.5 社区与信任信号

- **Issues**：共 134 个 issue、88 个 PR；外部真人 issue 只有 **6 个**（#18、#19、#27、#157、#165、#201），近 6 个月仅 3 个；**唯一 open issue 是 #158 bot 星标日报**（22 条评论全是 bot）。#157 是外部 bug 报告，**0 条回复即关闭**。
- **版权争议（已解决，但公开可检索）**：2026-05-22 原作者 Bartosz Cichecki 开 #18 指出缺失版权声明，2026-05-24 Team 维护者 XKaguya 开 #19 指出部分文件缺少 LLT-Team 归属；项目当天补 NOTICE 与源码头后关闭，Bartosz 回复 "Thank you"。这解释了"硬分叉是否合规"的部分疑虑，但新访客仍能在 issue 列表中看到。
- **PR**：9 个 open PR 全部来自 dependabot，最早 2026-10-24（43 天未处理），其中多个 CI 检查失败（npm/electron 依赖与分组升级）。**master push 的 CI 是绿的**，红的是 PR 检查，但仓库首页看起来像"红的 PR 堆着没人管"。
- **信任摩擦**：Windows 安装包自 6.1.4 起**未签名**（v6.1.6 release notes 明确写 "Windows packages in this release are unsigned"）；需要 WebView2 Runtime；SHA256 只能证明完整性不能证明发布者。
- **目标不一致**：README 底部写 "Target: 1,000 stars"，Docs/Promotion 的 campaign 目标是 100 星；对外观感像早期增长目标没有更新。
- **站内质量信号**：master CI 连续成功、16 个 release、25 种语言、CLI/Actions、双语 README、完整 Docs。这些恰恰证明质量问题不是主因。

### 1.6 推广渠道现状（对照 Docs/Promotion）

| 渠道 | 状态（2026-12-06） | 证据 |
|---|---|---|
| Bilibili | 仅 1 条图文动态（2026-09-12），视频未发 | [动态](https://t.bilibili.com/1247018276693737474)、PROMOTION_CN.md |
| V2EX 分享创造 | 草稿未发布 | SUBMISSIONS.md 记录 "Draft ready; not published" |
| Reddit r/LenovoLegion | 从未发布 | 无记录；COMMUNITY_OUTREACH.md 只列了计划 |
| Hacker News | 从未发布；HN 全库搜索 "Lenovo Legion Toolkit" **0 条** | HN Algolia 查询 2026-12-06 |
| HelloGitHub | #3383 自 2026-06-27 **open 5 个月**，两次更新均无审核回复 | [issue #3383](https://github.com/521xueweihan/HelloGitHub/issues/3383) |
| awesome-dotnet | PR #1505（2026-08-31）open **3 个月**，0 评论 0 review | [PR #1505](https://github.com/quozd/awesome-dotnet/pull/1505) |
| AlternativeTo / Slant | 未提交 | SUBMISSIONS.md "Not started" |
| winget | **未发布**：`manifests/s/SSC-STUDIO` 返回 404 | winget-pkgs 校验 2026-12-06 |
| Scoop | bucket 仓库不存在（404） | README 与 SUBMISSIONS.md 均已承认 |
| AUR / AppImage / DEB / Flathub | 无任何 UDT 产物 | AUR RPC 搜索无匹配；Linux 无官方 release |
| macOS | 暂停 | README 第 48 行 |

补充：GitHub 站内搜索 "lenovo legion toolkit" 时 UDT 排第 3（前两名是归档原仓库与 Team 续作），但**站外搜索引擎召回近乎为零**；2026-12-06 的 web 搜索只能找到 devtrends、relatedrepos、SkillsMP 这类自动聚合页，没有人类社区讨论帖。

---

## 2. 根因排序（影响 × 可修性）

### R1 触达漏斗极小，且推广计划没有真正执行（最大原因）

**证据**
- 14 天 68 次浏览、31 位访客，约 5 次/天；按当前约 1.5% 浏览→星标转化，一个月天然只能长 2~3 星。
- 全部外部渠道中，真正"已发布并留下 URL"的只有 1 条 Bilibili 图文动态；其余 11 项停在草稿/未开始（§1.6）。Bilibili 动态后的下一次星标出现在 5 天后（+1），时间上吻合但不能完全归因。
- `.github/workflows/star-growth.yml` 的 "Next priority action" 是**硬编码**的同一句话，从 2026-09-12 起连续 12 周重复"发布 Bilibili 和 V2EX 草稿"——Bilibili 早已发布、V2EX 仍未发，说明自动化日报已经和真实行动脱节。**自动化不能替代发布。**

**量级**：如果只补渠道、不补内容，预期 90 天 +25~35 星；如果只改 README，预期 +10~15 星。

### R2 身份与命名：上游已归档，事实续作已有主人，UDT 又改成了通用词

**证据**
- 原仓库 [BartoszCichecki/LenovoLegionToolkit](https://github.com/BartoszCichecki/LenovoLegionToolkit) 于 **2025-07-24 归档**，README 让用户"去社区 fork 里找"；目前 7522 星（HelloGitHub 页面显示最近 7 天 -4 星，开始流失）。
- [LenovoLegionToolkit-Team/LenovoLegionToolkit](https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit) 自 2025-05-18 起沿用原名与原有社区（3 个 Discord、Crowdin 本地化、官方状态公告），已积累 **2726 星**；2026-11-19 的稳定版单版本 **26025 次下载**（约 17 天），2026-09-08 版本 **64721 次下载**。它才是用户搜索 "Lenovo Legion Toolkit" 时看到的"正统续作"。
- UDT 是**保留全历史的硬分叉**（仓库非 GitHub fork，7728 次提交可追溯到 2021），但 2026-01-10 才作为独立仓库出现，比 Team 续作晚约 8 个月；6.x 改名为 "Universal Device Toolkit"，把一个可检索的品牌词换成了通用词。仓库 description 甚至没有出现 "Lenovo Legion Toolkit"。
- 改名代价直接可见：winget/Scoop 旧 ID 无法原地升级（README 已承认），旧品牌名 release 下载更高（278/269 vs 6.0.0 的 38）。
- 缺少"为什么选 UDT、和 LLT-Team 有什么不同"的对照说明：README 只有第 915 行一段 GPL 归属，没有差异表；访客无法判断"我已经有 LLT，为什么还要换"。
- 版权争议 #18/#19 已妥善解决，但主题词 "Missing original copyright notice" 会留在公开 issue 列表里，对谨慎用户是负信号。

**量级**：这不是靠发帖能解决的，需要重写定位（"LLT 的 WebView2/Electron + CLI + Linux 分支"），否则即使来流量也难转成星标和口碑。

### R3 分发渠道为零，安装路径是"未签名 EXE + WebView2"

**证据**
- winget：`SSC-STUDIO.UniversalDeviceToolkit` 未提交（manifests 404）；旧 LLT 的 winget 包停在 **2.26.1（2025-05-10）**，比 Team 的 2.38 落后一年半左右——这是现成的空档：`winget search legion` 或 `LenovoLegionToolkit` 只会命中 2.26.1 旧包。
- Scoop：README 已写"桶未创建"；Scoop 用户没有入口。
- AUR/AppImage/DEB/Flathub：均无 UDT 产物；Linux 只有"实验性文档 + 一个 4~7 次下载/版本的 CLI zip"，无法被 Linux 用户正常安装。
- AlternativeTo/Slant：Vantage 替代品的主要发现渠道，UDT 未提交，而 LLT 有条目（AlternativeTo 存在 `lenovo-legion-toolkit-llt-` 应用条目）。
- 安装摩擦：未签名安装包 → Windows SmartScreen 警告；需要 WebView2 Runtime；6.1.4 起还提供 Electron 兼容包，选择成本上升。对一个"没听过的 35 星项目"，这是明显的放弃点。

**量级**：每个缺失渠道带来的是**持续、被动**的少量流量；单个渠道可能只有每月几十次浏览，但 5~6 个渠道叠加就是当前流量的数倍。

### R4 信任与"停更/刷星"观感

**证据**
- 默认分支 35 天无提交，PR 列表 9 个红叉 dependabot PR 从 10 月挂到 12 月。
- Issues 页唯一 open 是 bot 星标日报 #158；外部 bug 报告 #157 被 0 回复关闭；近 6 个月外部 issue 只有 3 个。
- 0 关注者、1 fork、35 星：没有形成任何核心用户群。
- 未签名安装包 + 极小 star 数形成负循环：越不敢装 → 越没用户 → 越没星 → 越不敢装。
- README 底部 "Target: 1,000 stars" 与 star-growth workflow 的 100 星目标并存，像"刷星项目"的操作痕迹，对开发者的观感不利。

**量级**：Chrome/Reddit 等渠道来的高质量访客，看仓库页 30 秒内就会决定是否点星；这一层决定 R1 流量的转化率，可能占转化决策的 30~50%。

### R5 市场小 + Windows-only，Linux 是唯一未开发增量

**证据**
- r/LenovoLegion 约 **120657 人**（Prowlo 2026-09-24 快照），是英文最大 Legion 社区；但"愿意换掉 Vantage"的比例远小于这个数。
- Windows 赛道有两个巨人把持入口（归档原仓库 7522 星 + Team 续作 2726 星，且 Team 有 Discord/Crowdin 与 2.6 万次/版本的下载量）。
- Linux Legion GUI 项目体量普遍很小：[bolekjar 19 星](https://github.com/bolekjar/lenovo-legion-linux-toolkit)（2026-02 创建，同赛道最接近 UDT）、LegionAura 41 星、LenovoVantageUnofficial 22 星、linux-legion 8 星；唯一千级的是驱动级项目 [LenovoLegionLinux 3606 星](https://github.com/johnfanv2/LenovoLegionLinux)（2023 年创建，AUR 12 票）。
- 但 UDT 的 Linux 文档（[Docs/LINUX.md](../../Docs/LINUX.md)）显示 power profile、电池养护、键盘灯、温度/风扇/GPU 遥测都已跑通，Electron 壳 + portable Host + CLI 可用，只差"打包 + 发布"。**做一个正式 Linux 版，是 UDT 唯一能讲"Windows 之外"故事的地方**，而竞品要么 Windows-only（LLT/Team），要么 Linux-only（LLL/bolekjar）。

**量级**：Linux 首发本身不会带来几千星（同类项目天花板可见），但它能：拿到 AUR/Flathub/Arch 用户的被动流量、制造一次可发布的新闻、让 r/linux_gaming 等社区有理由讨论。预期单次发布 10~40 星 + 长期被动流量。

### R6 反证：README / 工程质量不是瓶颈（不要继续只改 README）

- 8 月 23 日 README hero + 宣传片 + 新截图 + Star CTA 上线；之后 3 个半月 28 → 35 星（约 +7），斜率与之前基本一致。**页面优化没有改变增长斜率。**
- 项目已有 25 种语言、CLI/Actions、双壳、933 行 README、完整 Docs、绿 CI、16 个 release、39 位贡献者 —— 远超同体量项目的完成度。
- 结论：后续对 README 的投入应限于 §4.1 的"定位 + 转化"微调，不再做大规模重写。

---

## 3. 对标：同类项目为什么能涨星

| 项目 | 创建时间 | 星标 | 约合星/月 | 关键事实（2026-12-06） | 启示 |
|---|---|---|---|---|---|
| [BartoszCichecki/LenovoLegionToolkit](https://github.com/BartoszCichecki/LenovoLegionToolkit)（原版，已归档） | 2021-10 | 7522 | 约 3.7 年 | 2025-07-24 归档；HelloGitHub Vol.101 收录；winget 包停在 2.26.1 | 品牌 + 列表收录能长期留量，但停更后开始掉星 |
| [LenovoLegionToolkit-Team](https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit)（事实续作） | 2025-05 | 2726 | ≈147 | 延续原名；3 个 Discord、Crowdin；单版本 2.6 万~6.5 万下载 | **品牌连续性 + 社区渠道**是最大增长引擎 |
| [johnfanv2/LenovoLegionLinux](https://github.com/johnfanv2/LenovoLegionLinux)（仅 Linux） | 2023-01 | 3606 | ≈100 | AUR 12 票；Linux Legion 事实标准驱动 | 唯一性 + 长期维护可到千级，但慢 |
| [bolekjar/lenovo-legion-linux-toolkit](https://github.com/bolekjar/lenovo-legion-linux-toolkit)（Linux GUI，最接近的对标） | 2026-02 | 19 | ≈1.9 | AUR 有包、自带主页、有 Arch Wiki 用户草稿 | 新 Linux GUI 的**自然增长天花板很低**，UDT 的 35 星已高于它 |
| LegionAura / LenovoVantageUnofficial / linux-legion（Linux 小工具） | 2025-11 起 | 41 / 22 / 8 | <5 | 单一功能、无品牌 | 小众工具靠功能词被动获量 |
| [ViRb3/LenovoController](https://github.com/ViRb3/LenovoController) / [havlif/IdeapadToolkit](https://github.com/havlif/IdeapadToolkit) | 较早 | 277 / 91 | - | 覆盖窄但搜索词精准、历史长 | 长期 SEO/关键词占位有效 |
| **UDT** | 2026-01 | **35** | ≈3.2（近 90 天 1.7） | 7728 提交、16 release、25 语言、0 关注者、1 fork | 工程质量不差，缺的是渠道与定位 |

**对标结论**
1. 星标量级由"**品牌词 + 社区渠道 + 包管理器/列表**"决定，不由功能数量决定。Team 续作 18.6 个月 2726 星（≈147/月），UDT 同期约 3/月，差距约 45 倍；下载量差距约 200~500 倍。
2. 改名是负资产：用户搜的是 "Lenovo Legion Toolkit"，不是 "Universal Device Toolkit"；把名字换掉后，所有历史搜索流量、包管理器 ID、社区口口相传都断了。
3. 纯 Linux 方向可以养活千级项目，但只会给"唯一方案"（LLL）；新 GUI 一般只有两位数星标，因此 **Linux 首发应定位为"差异化 + 话题"，而不是增长主力**。
4. 主流增长路径（按 UDT 可行性排序）：**包管理器（winget/AUR/Scoop）> 列表/目录（HelloGitHub/AlternativeTo/awesome）> 社区首发（Reddit/V2EX/Bilibili）> 站外 SEO/视频**。UDT 目前第一条完全为空，第二条基本为空，第三条只做了一次。

---

## 4. 90 天行动方案（按影响 × 投入排序）

**优先级矩阵（从上到下执行）**

| 象限 | 动作编号 |
|---|---|
| 高影响 × 低投入（立即做） | 1~9、11、13 |
| 高影响 × 中投入（30 天内） | 10、12、14、17 |
| 中影响 × 中投入（60 天内） | 15、16、18、19、20、21 |
| 低影响 / 长尾（有余力再做） | 22、23 |

### 4.1 P0：一周内完成（低成本、高确定性）

> 进度更新（**2026-12-21**）：#1（description）、#2（topics 含 `linux`/`llt`）、#3（README 差异段）、#4（统一 100 星目标）、#7（`Site/index.html` 落地页）、#8（`RELEASE_NOTES_TEMPLATE.md`）、#9（实测机型表）均已于 2026-12-06 完成；#5 已下调 `open-pull-requests-limit` 到 3 并合并 `Serilog*` 分组，但 3 个 NuGet PR（`#229`/`#231`/`#232`）仍因 `--locked-mode` 挂红待处理；#6 已创建 `#224` Roadmap 并将 `star-growth.yml` 改为月报（含测试修复），但 `#158` 仍 open 待关闭、`#224` 待 Pin。

| # | 动作 | 精确位置 | 投入 | 预期影响 | 验收标准 |
|---|---|---|---|---|---|
| 1 | 改仓库 description，加入 "Lenovo Legion Toolkit" 与 Linux 关键词 | GitHub 仓库设置（当前 description 见 §1.1） | 5 分钟 | GitHub/Google 精确词召回 + | 描述含 LLT 续作关系与 Windows/Linux 定位 |
| 2 | Topics 补 linux：当前正好 20 个，删 `react`、`open-source` 两个冗余项，换 `linux`、`llt` | GitHub 仓库设置 | 5 分钟 | Linux 主题页/搜索曝光 | `gh api` 复核 20 个 topic 含 linux |
| 3 | README 首屏加"为什么是 UDT / 与 Lenovo Legion Toolkit 的区别"5 条（WebView2+Electron 双壳、`udt` CLI 与 Actions、25 语言、Linux portable Host + CLI、2026 年 16 个 release 的维护节奏） | [README.md](../../README.md) 第 13~15 行 tagline 与第 46~56 行状态段之间 | 1 小时 | 解决"已有 LLT 为什么换"的核心疑问 | 首屏 10 秒内能看懂差异 |
| 4 | 统一星标目标：README 底部 "Target: 1,000 stars" 改为 "Target: 100 stars（下一里程碑）" | [README.md](../../README.md) 末尾 Star History 段 | 5 分钟 | 消除"刷星项目"观感 | 与 Docs/Promotion 口径一致 |
| 5 | 处理 9 个 dependabot PR：能合的合，不能合的关；`dependabot.yml` 的 `open-pull-requests-limit` 10 → 3，失败的 group 拆分 | `.github/dependabot.yml`、仓库 PR 列表 | 1~2 小时 | 首页不再显示"红叉 PR 堆积" | PR 页 ≤3 个且检查为绿 |
| 6 | 把唯一 open issue 换成真人内容：新建并 pin 一个 "UDT Status & Roadmap" issue；星标日报改为每月一次或移到 Discussions | `.github/workflows/star-growth.yml`、issue #158 | 1 小时 | Issues 页从"bot 刷星"变成"活项目" | Issues 首屏是 Roadmap，不是 digest |
| 7 | 把 659 字节的裸页面升级为可用落地页：下载按钮、3 张截图、3 步安装、Linux 说明、SHA256 说明、Star CTA，并在 README 首屏链接 | [Site/index.html](../../Site/index.html)（Pages 由 `.github/workflows/pages.yml` 部署） | 2 小时 | 让 homepage 字段真正可转化 | 页面含下载与安装路径，README 有链接 |
| 8 | release notes 模板：首屏写清"谁适合/下载哪个文件/未签名与 SHA256/Star CTA"，中英双语 | 下一个 release（v6.1.7 或 v7.0.0） | 30 分钟 | 下载页是第二个落地页，目前只讲变更 | 新 release 首屏含安装指引与信任说明 |
| 9 | 补"实测机型"社会证明表：把 #27/#165/#201 等真实反馈的机型与修复版本整理进 README Compatibility 段 | README 第 210~226 行附近 | 1 小时 | 新访客看到"真实用户在用" | 表格含 ≥5 个真实机型与状态 |

### 4.2 P1：2~6 周，分发基建（最高 ROI）

| # | 动作 | 要点 | 投入 | 预期影响 |
|---|---|---|---|---|
| 10 | **winget-pkgs 提交**：`manifests/s/SSC-STUDIO/UniversalDeviceToolkit/<version>/`，`winget install SSC-STUDIO.UniversalDeviceToolkit` | 旧 LLT winget 包停在 2.26.1（2025-05），`winget search legion` 目前只能装到旧版；用 Releases 稳定 URL + SHA256；未签名包可提交，但需在描述中说明 | 半天写 manifest + 1~3 周 review | 长期被动安装流；这是当前最确定的渠道空档 |
| 11 | **Scoop bucket**：创建 `SSC-STUDIO/scoop-bucket` 仓库 + `universaldevicetoolkit.json`，恢复 README 的 Scoop 一行安装 | README 已预留说明，bucket 404 是公开可见的信任缺口 | 2 小时 | Windows 开发者圈入口 |
| 12 | **官方 Linux 发布**：Electron 壳 + portable Host + CLI 打包成 AppImage + DEB/tar.gz，打 tag（v7.0.0 或 6.2.0），AUR 提 `universal-device-toolkit-bin` | 这是最强差异化：LLT/Team 是 Windows-only；LLL 证明 Linux 有千级受众；Docs/LINUX.md 已跑通控制面。预期现实：发布本身 +10~40 星 + 长期 AUR 被动流量，不要期待爆款 | 1~2 周（Linux Host/CLI 已有实机控制面文档与测试基础） | 新人群 + 一个可发布的新闻点 |
| 13 | **AlternativeTo + Slant**：提交 UDT 为 "Lenovo Vantage" 替代品 | Entry copy 已写在 [SUBMISSIONS.md](SUBMISSIONS.md) §4；LLT 已有条目，UDT 缺失 | 1 小时 | 长期发现渠道，转化质量高 |
| 14 | **HelloGitHub**：Linux 发布后在 #3383 补一条"实质更新"评论（新版本 + Linux 发布 + 下载页），不重复催审 | 上游 LLT 已被 HelloGitHub Vol.101 收录（HelloGitHub 主仓库 193329 星），这是中文最大单点渠道；但审核权不在自己手上 | 30 分钟 | 若被收录，量级最大；否则维持礼貌等待 |
| 15 | **awesome-dotnet #1505**：3 个月 0 review，可补一条状态评论；不重开 PR | 等 Linux 发布后再补评论，附 v7 信息 | 10 分钟 | 一个高权重列表入口 |
| 16 | **Linux 发布后补投 awesome-linux / awesome-electron 类列表** | 走 Linux 发布后的资格线；awesome-windows 明确跳过（维护者敌视 AI PR） | 1~2 小时 | 长尾被动流量 |

### 4.3 P2：4~12 周，内容与社区首发（一次性大脉冲）

| # | 动作 | 要点 | 预期 |
|---|---|---|---|
| 17 | **r/LenovoLegion 首发**（约 120657 成员，2026-09-24 快照） | 先读当日版规与 self-promotion 限制；披露维护者身份；主贴=实机截图 + "卸载 Vantage 后我得到什么" + Linux 版新闻 + Releases 链接；用 [PROMOTION_EN.md](PROMOTION_EN.md) 的 Reddit 段改写，不要直接复制 | 如果帖子上首页/热帖：1~3k 曝光，按 2~4% 转化可贡献 20~90 星——这是 100 星目标最现实的一步 |
| 18 | **V2EX 分享创造**：发布现成草稿 [PROMOTION_CN.md](PROMOTION_CN.md) | 登录后发一次；按节点规则回复机型问题 | 几十~几百浏览，+3~10 星 |
| 19 | **Bilibili 实机视频**（不只图文动态） | 用 PROMOTION_CN.md 的 30 秒脚本拍 60~90 秒实机演示，标题带"拯救者/Linux"关键词；同步 NGA/Chiphell 笔记本版（[COMMUNITY_OUTREACH.md](COMMUNITY_OUTREACH.md) 已列） | 图文动态后 5 天出现 +1 星（弱归因）；视频若进推荐流，可贡献 5~30 星 |
| 20 | **Linux 社区首发**：r/linux_gaming、AUR 包页说明、LLL 的 Discussions/related tools（先问版规）、Flathub（若打包可行） | 主打"Windows 同款工具的 Linux 版"，不要与 LLL 抢驱动地位 | 10~40 星 + 长期 AUR 流量 |
| 21 | **Discord 社区**：LLT-Team README 显示 Legion Series / LOQ 官方社区 Discord | 以维护者身份在允许的 self-promo 频道发 release；不私信、不刷屏、不 raid | 高质量反馈与少量星 |
| 22 | **内容资产沉淀**：一次 Linux 实机演示 + 3 张对比截图 + 一篇"Vantage 卸载实测"长文（可放 GitHub Discussion 或知乎） | 让下一轮 posting 有可复用素材，而不是每周重发同一文案 | 提升每轮渠道转化 |
| 23 | X/Twitter：只在维护者已有粉丝基础时做；**HN Show HN 优先级最低** | HN Algolia 全库 0 条 "Lenovo Legion Toolkit" 记录，说明这个品类在 HN 没有受众 | 可忽略 |

### 4.4 不要做（负面清单）

- 买星、组织点赞、群发"求 star"：违反 GitHub/社区规则，且低星项目最缺的是信任，一旦被识别会永久失去社区口碑。
- 继续只改 README/继续增加自动化日报：§R6 已证明页面不是瓶颈；每周重复"发布 Bilibili/V2EX"只会让日报变成噪音。
- 在敌视 AI 提交的 awesome 列表硬投（如 awesome-windows，SUBMISSIONS.md 已记录风险）。
- 在 LLT/Team 社区宣称自己是"官方续作"或暗示上游背书：GPL 允许分叉，但虚假身份会引发反弹；用 NOTICE 与 README 归属段如实说明。
- 同时铺 10 个渠道：一次只打 1~2 个渠道，把每个渠道的帖子和评论区维护好，比广撒网有效。

### 4.5 90 天节奏与 KPI

| 时间 | 重点 | 先导指标（验收） |
|---|---|---|
| 第 1 周 | P0 全部完成（description/topics/README 差异段/目标统一/PR 清理/Roadmap pin/落地页） | 仓库首页观感改善；PR 页 ≤3 且绿；Issues 首屏是 Roadmap |
| 第 2~3 周 | winget PR + Scoop bucket + AlternativeTo + Linux 版本构建 | winget PR 已提交；Scoop 可 `scoop install`；AlternativeTo 条目 pending |
| 第 4~6 周 | **Linux 正式发布** + HelloGitHub 更新 + awesome-dotnet 评论 + AUR 包 | Linux release 上线；AUR 包可装；HelloGitHub 有回复或至少已补评论 |
| 第 7~9 周 | r/LenovoLegion 首发 + V2EX + Bilibili 视频 + NGA/Chiphell + Linux 社区 | 至少 2 个渠道有可追踪 URL；出现外部 referrer（reddit/v2ex/bilibili/archlinux.org） |
| 第 10~12 周 | 复盘、按数据决定第二轮渠道；发布 v7.0.1/v7.1 修复 | 14 天浏览 ≥300；star 达到 65+ |

**先导指标（比星标更早反应，也更能指导行动）**

| 指标 | 现在 | 30 天目标 | 90 天目标 |
|---|---|---|---|
| 14 天 views / uniques | 68 / 31 | 150~250 / 60~90 | 300~800 / 120~300（成功首发时 1500+） |
| 外部 referrer 域名数 | 1（Bing） | ≥2 | ≥4（reddit/v2ex/bilibili/archlinux） |
| 单版本 release 下载（35 天） | 121 | 150 | 250+ |
| 外部真人 issue / 月 | 0~1 | 1 | 2+ |
| Forks / 关注者 | 1 / 0 | 2 / 5 | 5 / 15 |
| 已上线分发渠道数 | 0 | 2（winget、Scoop） | 4+（含 AUR/AlternativeTo） |
| Stars | 35 | 45±5 | 70~100 |

---

## 5. 现实目标与漏斗测算（诚实说明）

### 5.1 星标衡量的是触达、分发与信任，不是代码质量

- UDT 已经有正常项目量级的工程质量：7728 次提交、39 位贡献者、2026-05 以来 16 个 release、双语 README、25 种语言、CLI/Actions、双壳、绿 CI、完整 Docs 与 GPL 归属。
- 35 星说明的是：**约 2000 次下载、每天约 5 次浏览、几乎没有外部入口**。它不是一个"差项目"的指标，而是一个"没人知道"的指标。
- 反向看：Team 续作 18.6 个月 2726 星，原版 3 年多 7522 星——这个品类即使做到最好也只有几千星量级；把它当"正常参照系"更公平。

### 5.2 100 星需要什么（漏斗测算）

- 现状：约 4.9 views/天、约 0.08 star/天（2~3 星/月），粗算 view→star 约 1.5%。
- 90 天到 100 星需要 +65 星：
  - 若只靠自然浏览，需要约 4300 次浏览（65÷1.5%），即约 48 views/天，是现在的 **10 倍**；
  - 若有一次成功的 r/LenovoLegion 首发（2000+ 曝光、2~4% 转化），一次就能贡献 40~80 星，直接覆盖大半个目标；
  - 分发渠道（winget/AUR/AlternativeTo/HelloGitHub）提供的是长期、低强度的被动流量，单月可能只有 5~20 星，但半年后会成为基座。
- 因此结论是：**100 星不是靠"优化"出来的，是靠"一次发布 + 一次社区首发"打出来的**；只做仓内优化会落在 45~55 星。

### 5.3 分场景目标

| 场景 | 90 天结果（估计） | 条件 |
|---|---|---|
| 只做仓内 P0 | 45~55 星 | 转化率提升，但流量不变 |
| 仓内 + 分发基建（winget/Scoop/AlternativeTo/HelloGitHub） | 60~75 星 | 渠道逐步起量，无大脉冲 |
| 上者 + Linux 正式发布 | 70~90 星 | Linux 新闻 + AUR/列表被动流 |
| 上者 + 一次成功的 Reddit/中文社区首发 | **90~120 星** | 帖子进入热榜（不可控，但可提高概率：发布时间、标题、截图、评论区响应） |

### 5.4 目标口径建议

- 把 **100 星**作为下一里程碑（与 star-growth workflow 一致），README 的 "1,000 stars" 改成 100；达到 100 后再设 500。
- 对外承诺以"过程目标"为主：90 天内完成 winget/Scoop/AUR/AlternativeTo 四个渠道、Linux 正式版、6 个渠道首发并留 URL；星标只是结果指标，受社区算法与运气影响。

---

## 6. 证据来源（访问日期 2026-12-06）

**仓库与 GitHub 数据**
- [SSC-STUDIO/UniversalDeviceToolkit](https://github.com/SSC-STUDIO/UniversalDeviceToolkit)（API：repo、stargazers、releases、commits、contributors、actions、traffic；traffic 仅维护者可见）
- [Issue #158 Star Growth Tracker](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/158)、[#157](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/157)、[#165](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/165)、[#201](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/201)、[#18](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/18)、[#19](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/issues/19)
- [Releases](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/releases)、[Actions](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/actions)、[PR 列表](https://github.com/SSC-STUDIO/UniversalDeviceToolkit/pulls)、[Pages 站点](https://ssc-studio.github.io/UniversalDeviceToolkit/)
- 内部文档：[COMMUNITY_OUTREACH.md](COMMUNITY_OUTREACH.md)、[PROMOTION_CN.md](PROMOTION_CN.md)、[PROMOTION_EN.md](PROMOTION_EN.md)、[SUBMISSIONS.md](SUBMISSIONS.md)、[Docs/LINUX.md](../../Docs/LINUX.md)、`.github/workflows/star-growth.yml`、`.github/dependabot.yml`

**对标项目**
- 原版（归档）：https://github.com/BartoszCichecki/LenovoLegionToolkit ；最后 release 2.26.1（2025-05-10）
- 事实续作：https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit （2726 星；v2.38.0.0 发布于 2026-11-19，26025 次下载；README 含 3 个 Discord 与 Crowdin）
- Linux 驱动：https://github.com/johnfanv2/LenovoLegionLinux （3606 星；AUR：https://aur.archlinux.org/packages/lenovolegionlinux-git ）
- 最接近的 Linux GUI 对标：https://github.com/bolekjar/lenovo-legion-linux-toolkit （19 星；AUR：https://aur.archlinux.org/packages/lenovo-legion-linux-toolkit-release ）
- 其他 Linux 小工具：https://github.com/Nivedck/LegionAura （41 星）、https://github.com/nightcodex7/lenovo-vantage-unofficial-linux （22 星）、https://github.com/VitaminDB/linux-legion （8 星）
- 同查询下的 Windows 工具：https://github.com/ViRb3/LenovoController （277 星）、https://github.com/havlif/IdeapadToolkit （91 星）

**渠道与社区**
- HelloGitHub #3383：https://github.com/521xueweihan/HelloGitHub/issues/3383 ；上游收录页：https://hellogithub.com/repository/dd55be3ac0c146208259f17b29d2162f ；HelloGitHub 主仓库（193329 星）：https://github.com/521xueweihan/HelloGitHub
- awesome-dotnet PR #1505：https://github.com/quozd/awesome-dotnet/pull/1505
- winget 旧 LLT 清单：https://github.com/microsoft/winget-pkgs/tree/master/manifests/b/BartoszCichecki/LenovoLegionToolkit
- AlternativeTo LLT 条目：https://alternativeto.net/software/lenovo-legion-toolkit-llt-/ ；列表徽章页：https://alternativeto.net/badges/?app=lenovo-legion-toolkit-llt-
- r/LenovoLegion 数据：https://prowlo.com/tools/subreddit-stats/lenovolegion （120657 成员快照，2026-09-24）
- HN 全库检索（"Lenovo Legion Toolkit" 0 条）：https://hn.algolia.com/api/v1/search?query=Lenovo%20Legion%20Toolkit
- Bilibili 动态（已发布）：https://t.bilibili.com/1247018276693737474

**说明**：GitHub Traffic API 数据（views/clones/referrers/paths）只有维护者账号可读，无法给出公开链接；上表数值为 2026-12-06 用维护者凭据抓取。外部站点只能作为"该渠道是否存在/规模量级"的参考，且评论/浏览量会随时间变化。
