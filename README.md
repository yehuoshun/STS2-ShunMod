# STS2-ShunMod

> 杀戮尖塔 2 原生模组
> Shun's Slay the Spire 2 Mod — Native

[![Version](https://img.shields.io/github/v/release/yehuoshun/STS2-ShunMod)](https://github.com/yehuoshun/STS2-ShunMod/releases)
[![CI](https://github.com/yehuoshun/STS2-ShunMod/actions/workflows/ci.yml/badge.svg)](https://github.com/yehuoshun/STS2-ShunMod/actions/workflows/ci.yml)
[![License](https://img.shields.io/badge/license-MIT-green)](#许可)
[![Framework](https://img.shields.io/badge/framework-.NET%209.0-purple)](STS2_ShunMod.sln)

纯原生（C# + Harmony）实现的《杀戮尖塔 2》模组，不改游戏本体文件。核心是**舜角色内容**（卡牌、遗物、休息处选项）加一组**机制修改**（格挡保留、能量保留、能力持久化、超限记账等），另附**第三方模组兼容补丁**。

---

## 模块说明

| 模块 | 文件夹 | 版本 | DLL / PCK | 说明 |
|---|---|---|---|---|
| `ShunMod_Core` | `Mods/ShunMod_Core/` | v0.0.32 | dll | 共享基础框架（**必需**） |
| `ShunMod_Shun` | `Mods/ShunMod_Shun/` | v0.0.132 | dll + pck | 舜角色内容（卡牌 / 遗物 / 休息处选项） |
| `ShunMod_Tweaks` | `Mods/ShunMod_Tweaks/` | v0.0.111 | dll + pck | 数值 / 机制修改 |
| `ShunMod_Compat` | `Mods/ShunMod_Compat/` | v0.0.71 | dll | 第三方模组兼容补丁 |

- 三个上层模块都单向依赖 `Core`，彼此之间无依赖：只装 `Core + Shun` 或 `Core + Tweaks` 都能正常工作。
- `Shun` 与 `Tweaks` 带 `.pck`（Godot 资源包，装载本地化与图片），必需与同名 `.dll` 同目录。
- 构建参考：StS2 deps `v0.107.1`（`sts2.dll` / `0Harmony.dll` 取自本仓库 Release `0.107.1`），游戏最低版本同为 `0.107.1`。

---

## 卡牌

| 名称 | 费用 | 稀有度 | 类型 | 效果 |
|---|---|---|---|---|
| 超级神化 | 2→1 | 稀有·无色 | 技能 | 升级战斗中所有卡牌，同时升级牌组中所有可升级卡牌。 |
| 添柴·改 | 1 | 稀有·无色 | 技能 | 消耗任意张手牌，每消耗 1 张获得 1 点能量并生成 1 张随机牌加入手牌；生成的牌首次打出免费。升级后生成的牌自动升级。 |

> 卡牌池为无色（`ColorlessCardPool`），通过 `[CardPool]` 特性自动注册。

---

## 遗物

| 名称 | 稀有度 | 效果 |
|---|---|---|
| 🏆 首领奖杯 | 稀有 | 击杀 Boss 后最大生命值 +25%。 |
| 🌿 丰饶叶 | 稀有 | 每个回合开始时，用随机药水填满所有空药水栏位。 |
| 💪 无限壶铃 | 稀有 | 在休息处可无限次锻炼，每次锻炼后战斗开始时多获得 1 点力量。 |
| ♾️ 生生不息 | 稀有 | 右键点击触发，消耗任意张手牌，每张生成随机升级卡（全职业）加入手牌且首次免费，回等量能量。 |

> 遗物池为共享池（`SharedRelicPool`）；右键交互由 `RelicRightClickPatch` 挂 `GuiInput` 信号实现。

---

## 休息处选项

| 名称 | 说明 |
|---|---|
| ✨ 附魔 | 休息处新增「附魔」选项：随机预选一种附魔，选牌后施加 5 层（已附魔则替换/叠加）。 |
| 🏋️ 锻炼（改造原版） | 拿到「无限壶铃」后，`ShunModInfiniteGirya.TryModifyRestSiteOptions` 会额外塞进一个不检查次数上限的 LIFT 选项（`ShunModLiftRestSiteOption`，复用原版 `OptionId = "LIFT"`），效果是可无限次锻炼。 |

> 注入休息处选项有两条路，别只记一条：
> ① **全局新增**走 Harmony Patch `RestSiteOption.Generate` 的 Postfix（见 `ShunMod.Shun/RestSite/EnchantRestSitePatch.cs`）；
> ② **跟着遗物走**覆写遗物的 `TryModifyRestSiteOptions(player, options)`（见 `ShunModInfiniteGirya.cs:64-70`），没有该遗物时不会出现在休息处。
> 两条路的本地化注册都必须挂在 `NMainMenu._Ready`（此时 `LocManager` 才就绪），不能放在 `ModEntry.Initialize`。
> 另有 `ShunMod.Shun/RestSite/RestSiteOptionsPatch.cs` 补丁 `NRestSiteRoom.UpdateRestSiteOptions`，只负责把排好的选项写回界面（布局），不负责新增选项。

---

## 机制修改（Tweaks）

| 名称 | 说明 |
|---|---|
| ♾️ 无限升级 | 卡牌可无限次升级。 |
| 🛠️ 硬化外壳修复 | 修正硬化外壳能力的减伤数值。 |
| 🩸 难以杀灭解除限伤 | 外骨骼虫的「难以杀灭」不再把单次伤害/扣血封顶在 9 点，伤害全额结算（能力描述同步改写）。 |
| 🛡️ 格挡保留 | 格挡永不归零。 |
| 🎯 护盾超限记账 | 护盾达到 9,999,999 后超出部分转存为「超限」层数（1 层 = 9,999,999），受伤自动拆层抵扣，与格挡同生共灭；防数值爆炸与 mod 乘法 int 溢出；不可被移除类效果清除。 |
| ❤️ 超限生命（命银行） | 满血时的溢出治疗、生命上限顶格后继续增加的部分，按每管血折成一条「命」；濒死时自动消耗一条命回满复活（与原版复活机制兼容：Buffer/仙灵类优先，命兜底）。跨战斗保留。 |
| 💥 显示总伤害 | 多段卡/X卡在卡牌描述末尾显示总伤害（单段伤害 × 段数）。 |
| ⚔️ 锻造拉回 | 所有锻造行为自动将非手牌的君王之剑拉回手牌。 |
| ⚡ 能量保留 | 回合开始时能量不清零，剩余能量累积（冰激凌逻辑）。 |
| ♾️ 能力持久化 | 战斗结束快照玩家能力，下一场战斗重新施加；快照同时落盘，重进存档或重启游戏后仍能恢复。支持开关：打出 Power 牌后移出牌组、跳过减益/战斗外来源能力（含黑名单）。 |
| 👑 永恒卡牌限制解除 | 永恒卡牌可被移除/可被变化（原版有 Eternal 关键字则不可移除、牌组中不可变化）。 |
| 🔧 动态伤害变量修复 | 修复 `DynamicVarSet.Damage` 缺失 key 时抛 `KeyNotFoundException` 的崩溃（兜底 `CalculatedDamage`，规避第三方附魔在部分卡上的崩溃）。 |

### 能力持久化存档

快照落盘在 `<用户数据目录>/ShunMod/powers_persist.json`（按 profile 分目录、按 run 种子校验），schema 版本 `1`。

`PowersPersistConfig` 提供静态开关，运行时可直接改：

| 开关 | 默认 | 作用 |
|---|---|---|
| `RemovePowerCardsOnPlay` | `false` | 打出 Power 卡后将其移出牌组 |
| `SkipNegativePowers` | `false` | 减益型 Power（含数值为负的增益）不带到下一场 |
| `SkipNonCombatOriginPowers` | `false` | 战斗外获得的 Power 不带到下一场 |
| `UsePersistWhitelist` | `true` | 启用「白名单豁免」：命中 `DefaultExcludedStatPowers` 的 Power 若同时进了 `PersistWhitelist` 就保留。白名单默认为空，所以默认行为是**排除那 4 个属性修正型、其余全部持久化**，不是「只持久化白名单内的」 |
| `PersistWhitelist` | 空 | 强制保留（优先级高于默认排除） |
| `DefaultExcludedStatPowers` | 力量/敏捷/临时力量/临时敏捷 | 默认排除，避免属性滚雪球 |
| `PowerBlacklist` | `NightmarePower`、`OverflowPower` | 持有战斗内临时状态，跨战斗会导致空引用，永不持久化 |

### 超限记账参数

| 类 | 属性 | 默认值 |
|---|---|---|
| `OverflowConfig` | `Enabled` | `true` |
| `OverflowConfig` | `Threshold` | `9_999_999`（刻意低于游戏数值上限 999,999,999，保证转换真实发生且护盾位数不超 9 位） |
| `OverflowLifeConfig` | `Enabled` | `true` |

> `Threshold` 属于「面额」定义，同一局内不要动态修改，否则已存层数的价值会随新面额变化。

---

## 兼容性补丁（Compat）

所有兼容补丁**纯反射实现**，不硬依赖目标模组 DLL：目标类型不存在时静默跳过，不会报错。

| 名称 | 目标模组 | 说明 |
|---|---|---|
| 🔮 影之诗进化不消耗+回合解除 | Shadowverse | 进化不消耗进化点（`TryUseEvolutionPoint` 跳过原方法），初始 1 点启动。回合限制一并解除，每回合可多次进化。 |
| 🎨 影之诗皮肤限制解除 | Shadowverse | 皮肤启用数从 14 → 无限，Patch `SkinPackManager.SetEnabled`。 |
| 🖼️ 影之诗背景包限制解除 | Shadowverse | 背景包启用数从 7 → 无限，Patch `BgPackManager`。 |
| 📚 附魔叠加上限解除 | MoreEnchantments | 解除单卡附魔叠加上限（`CanApply` 跳过上限检查）。 |
| 📚 附魔已满拦截解除 | MoreEnchantments | 解除附魔界面 UI 层上限检查，上限后仍可继续附魔。 |
| ⏳ 凝固时间符文修改 | Hextech | `SolidTimeRune`：打出能力卡时移除牌组中对应卡（取消 `pile.Type == 6` 限制），战斗开始时触发所有被移除牌的效果。 |
| 👻 噬魂回响之坠 100% | ABStS2Mod | `EchoOfTheFallen` 遗物：卡牌奖励概率 40% → 100%（Transpiler 常量替换，纯 IL）。 |

> 新增兼容补丁：在 `CompatibilityPatches.ApplyAll()` 中注册，按厂商建子目录。

---

## 安装

下载 Release 中的 `STS2_ShunMod.zip`，解压到 Slay the Spire 2 的 `Mods/` 目录，得到 4 个模块文件夹：

```
Mods/
├── ShunMod_Core/          # 必需
├── ShunMod_Shun/          # 舜角色内容
├── ShunMod_Tweaks/        # 数值修改（可选）
└── ShunMod_Compat/        # 兼容补丁（可选，无对应模组时不生效）
```

也可以单独下载各模块的独立 zip 按需部署。`Shun` / `Tweaks` 的文件夹内必须有同名 `.pck`，否则图片与本地化会缺失。

---

## 项目结构

```
STS2-ShunMod/
├── STS2_ShunMod.sln                    # 4 项目 Solution
├── project.godot                       # Godot 4.5 项目（assembly_name: ShunMod_Shun）
├── export_presets.cfg                  # Godot 导出预设（BasicExport，all_resources）
├── Sts2PathDiscovery.props             # 游戏路径自动探测（Steam / 注册表）
├── AGENTS.md                           # AI 编程助手速查手册
├── Rider.md                            # Rider 代码检查规则
├── docs/
│   ├── UPDATE.md                       # 文档体系增量修改指南
│   └── templates/                      # 新卡牌/新遗物/新 Patch/新休息处选项模板
├── .githooks/pre-commit                # 提交时自动 bump 触及模块的 patch 版本
│
├── ShunMod.Core/                       # 共享基础框架
│   ├── ShunMod.Core.csproj             # AssemblyName: ShunMod_Core
│   ├── ShunMod_Core.json               # 独立模组清单（has_pck: false）
│   ├── ModEntry.cs                     # [ModInitializer] → Harmony.PatchAll
│   └── Core/
│       ├── Base/
│       │   ├── ShunCard.cs             # 卡牌肖像路径工具（静态泛型 helper）
│       │   └── ShunRelic.cs            # 遗物图标路径工具（静态泛型 helper）
│       ├── Helpers/
│       │   ├── ShunModHelper.cs        # 资源路径工具
│       │   └── CreatureReflection.cs   # Creature 反射工具（Block / IsPlayer）
│       ├── Registry/
│       │   ├── ContentRegistry.cs      # 扫 [CardPool]/[RelicPool] 并注册到池
│       │   └── PoolAttribute.cs        # CardPoolAttribute / RelicPoolAttribute
│       └── CompatibilityPatchUtil.cs   # 兼容补丁共享工具（类型查找/单例发现）
│
├── ShunMod.Shun/                       # 舜角色内容
│   ├── ShunMod.Shun.csproj             # AssemblyName: ShunMod_Shun → 引用 Core
│   ├── ShunMod_Shun.json               # 模组清单（has_pck: true），依赖 ShunMod_Core
│   ├── ModEntry.cs                     # Harmony.PatchAll + ContentRegistry.RegisterAll
│   ├── Cards/
│   │   ├── ShunModStokeModified.cs     # 添柴·改
│   │   └── ShunModSuperApotheosis.cs   # 超级神化
│   ├── Patches/
│   │   ├── EnchantLocalizationPatch.cs # 附魔本地化注册（挂 NMainMenu._Ready）
│   │   └── RelicRightClickPatch.cs     # 遗物右键交互
│   ├── Relics/
│   │   ├── ShunModBossTrophy.cs        # 首领奖杯
│   │   ├── ShunModBountifulFrond.cs    # 丰饶叶
│   │   ├── ShunModEndlessLife.cs       # 生生不息
│   │   └── ShunModInfiniteGirya.cs     # 无限壶铃
│   ├── RestSite/
│   │   ├── EnchantRestSiteOption.cs    # 休息处附魔选项（5 层）
│   │   ├── EnchantRestSitePatch.cs     # 注入 RestSiteOption.Generate
│   │   ├── RestSiteOptionsPatch.cs     # 选项汇总注入
│   │   └── RestSiteLayoutHelper.cs     # 选项布局工具
│   └── assets/                         # Godot 资源
│       ├── mod_image.png               # 模组封面
│       ├── images/
│       │   ├── cards/shunCards/colorless/   # 卡牌立绘
│       │   ├── relics/shunRelics/           # 遗物图标（含 _outline）
│       │   └── ui/rest_site/                # 休息处选项图标
│       └── localization/               # zhs / eng 各 14 份 JSON（同文件名成对）
│           ├── cards.json              # 卡牌标题/描述（有内容）
│           ├── relics.json             # 遗物标题/描述（有内容）
│           ├── rest_site_ui.json       # 休息处选项文案（有内容，但缺代码注入的那个自定义描述键，见 AGENTS.md 坑点 11）
│           └── 其余 11 份              # ancients / card_reward_ui / characters / enchantments /
│                                       # encounters / gameplay_ui / modifiers / monsters / orbs /
│                                       # powers / settings_ui 目前都是 {} 占位，改原版内容时才需要填
│
├── ShunMod.Tweaks/                     # 数值/机制修改
│   ├── ShunMod.Tweaks.csproj           # AssemblyName: ShunMod_Tweaks → 引用 Core
│   ├── ShunMod_Tweaks.json             # 模组清单（has_pck: true），依赖 ShunMod_Core
│   ├── ModEntry.cs                     # Harmony.PatchAll
│   ├── assets/images/                  # 超限护盾/超限生命图标（PowerModel 图标）
│   └── Patches/
│       ├── Cards/
│       │   ├── EternalRemovalPatch.cs      # 永恒卡牌移除/变化限制解除
│       │   └── InfiniteUpgrade.cs          # 无限升级
│       ├── Combat/
│       │   ├── BlockRetentionPatch.cs          # 格挡保留
│       │   ├── DynamicVarSetDamagePatch.cs     # 动态伤害变量崩溃修复
│       │   ├── EnergyRetentionPatch.cs         # 能量保留（冰激凌）
│       │   ├── ForgePullBladesToHandPatch.cs   # 锻造拉回君王之剑
│       │   ├── HardenedShellPatch.cs           # 硬化外壳修复
│       │   ├── HardToKillPatch.cs              # 难以杀灭解除 9 点限伤
│       │   ├── HardToKillLocalizationPatch.cs  # 该能力的描述改写
│       │   └── ShowTotalDamage.cs              # 显示总伤害
│       ├── Overflow/                           # 护盾超限记账 + 超限生命
│       │   ├── OverflowConfig.cs               # 开关 + 阈值（9,999,999）
│       │   ├── OverflowPower.cs                # 「超限护盾」Power
│       │   ├── OverflowGainBlockPatch.cs       # 加格挡时转存超限层
│       │   ├── OverflowDamageBlockPatch.cs     # 受伤时拆层抵扣
│       │   ├── OverflowClearBlockPatch.cs      # 与格挡同生共灭
│       │   ├── OverflowRemovePowerPatch.cs     # 不可被移除类效果清除
│       │   ├── OverflowIconPathPatch.cs        # 图标路径带 ShunMod.Tweaks 前缀
│       │   ├── OverflowLocalizationPatch.cs    # 「超限护盾」本地化
│       │   ├── OverflowLifeConfig.cs           # 命银行开关
│       │   ├── OverflowLifePower.cs            # 「超限生命」Power（1 层 = 1 条命）
│       │   ├── OverflowLifeHealPatch.cs        # 溢出治疗折命
│       │   ├── OverflowLifeMaxHpPatch.cs       # 生命上限顶格后折命
│       │   ├── OverflowLifeRevivePatch.cs      # 濒死消耗一条命复活
│       │   └── OverflowLifeLocalizationPatch.cs# 「超限生命」本地化
│       └── PowersPersist/
│           ├── PersistPowersPatch.cs       # 能力跨战斗持久化
│           ├── PersistTracker.cs           # 快照存取
│           ├── PowersPersistStore.cs       # 快照落盘（powers_persist.json）
│           ├── PowerOriginPatch.cs         # 能力来源标记（战斗/战斗外）
│           ├── RemoveOnPlayPatch.cs        # 打出 Power 牌移出牌组（开关）
│           └── PowersPersistConfig.cs      # 配置开关
│
├── ShunMod.Compat/                     # 兼容性补丁
│   ├── ShunMod.Compat.csproj           # AssemblyName: ShunMod_Compat → 引用 Core
│   ├── ShunMod_Compat.json             # 模组清单（has_pck: false），依赖 ShunMod_Core
│   ├── ModEntry.cs                     # Harmony.PatchAll + CompatibilityPatches.ApplyAll
│   └── Patches/Compatibility/
│       ├── CompatibilityPatches.cs         # 统一入口
│       ├── ABStS2Mod/
│       │   └── EchoOfTheFallenPatch.cs     # 噬魂·回响之坠奖励 40% → 100%
│       ├── Shadowverse/
│       │   ├── LimitPatchHelper.cs                  # 限制类补丁共享 Transpiler
│       │   ├── ShadowverseEvolutionPointPatch.cs    # 进化点解除
│       │   ├── ShadowverseSkinLimitPatch.cs         # 皮肤限制解除
│       │   └── ShadowverseBgLimitPatch.cs           # 背景包限制解除
│       ├── MoreEnchantments/
│       │   ├── MoreEnchantStackPatch.cs             # 附魔叠加上限解除
│       │   └── MoreEnchantPayCheckPatch.cs          # 附魔已满拦截解除
│       └── Hextech/
│           └── SolidTimeRunePatch.cs                # 凝固时间符文 pile.Type == 6 限制解除
│
└── .github/workflows/
    ├── ci.yml                          # push/PR 构建 + 打包 5 个 zip
    ├── release.yml                     # 手动发版（GitHub Release + NexusMods）
    ├── update-nxm-description.yml      # 同步 NexusMods 描述
    └── dingtalk-notify.yml             # push / PR / Issue 钉钉通知
```

---

## 开发

### 添加新卡牌

继承 `CardModel`，加 `[CardPool]` 特性即可自动注册（模板见 `docs/templates/NewCard.cs.txt`）：

```csharp
[CardPool(typeof(ColorlessCardPool))]
public class MyCard : CardModel
{
    public MyCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.Self)
    {
    }

    public override string PortraitPath => ShunCard.PortraitPath<MyCard>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 卡牌效果
    }
}
```

> 目标类型（`TargetType.*`）与能量数请按卡牌实际需求填；**仓库里目前只出现过 `TargetType.Self`**（两张新卡都是自目标），其余成员名本机没有 `sts2.dll`，无法核实，别照抄 AI 给的枚举名。完整签名与检查清单见 `docs/templates/NewCard.cs.txt`。

`ShunMod.Shun/ModEntry.cs` 里的 `ContentRegistry.RegisterAll()` 会在启动时扫描所有 `[CardPool]` / `[RelicPool]` 类并注册到对应池。**一个类只能标记一种 Pool 类型**，多重标记会被跳过。路径工具类 `ShunCard` / `ShunRelic` 自动生成资源路径，非无色卡需传 `color` 参数（如 `ShunCard.PortraitPath<T>("ironclad")`）。

### 添加新遗物

继承 `ShunRelicModel<自身类>` + `[RelicPool(typeof(SharedRelicPool))]`，泛型参数必须填自身类，否则图标路径生成失败。遗物类**没有构造函数**，稀有度写属性 `public override RelicRarity Rarity => RelicRarity.Rare;`；图标路径三个属性基类已覆写，别自己写。可用的 hook 里仓库内实证过的有 `TryModifyRestSiteOptions`（见 `ShunModInfiniteGirya.cs:64`）与 `TryModifyRewards`（见 `ShunModBossTrophy.cs:23`）。模板见 `docs/templates/NewRelic.cs.txt`。

### 添加新休息处选项

放在 `ShunMod.Shun/RestSite/`，继承 `RestSiteOption(owner)`，并按「是不是跟着遗物走」选注入方式：

- 全局常驻 → 同目录建 Patch 类，Postfix `RestSiteOption.Generate` 里 `__result.Add(new XxxOption(player))`（参照 `EnchantRestSitePatch.cs`）。
- 需要先满足条件（如持有某遗物）→ 覆写遗物的 `TryModifyRestSiteOptions(player, options)`（参照 `ShunModInfiniteGirya.cs:64-70`）。

本地化必须走挂 `NMainMenu._Ready` 的 Patch（参照 `ShunMod.Shun/Patches/EnchantLocalizationPatch.cs`，带 `_registered` 幂等标志），键写进 zhs + eng 两份 `rest_site_ui.json`。模板见 `docs/templates/NewRestSite.cs.txt`。

### 添加新补丁

写入对应模块的 `Patches/` 子目录即可（Tweaks 下现有 `Combat` / `Cards` / `Overflow` / `PowersPersist`）。命名约定 `{功能}Patch`，已有两个例外（`InfiniteUpgrade.cs`、`ShowTotalDamage.cs` 没带后缀，不必为对齐去改名）。目标类型编译期拿不到时用裸 `[HarmonyPatch]` + `private static MethodInfo? TargetMethod()` 反射定位（参照 `Patches/Combat/BlockRetentionPatch.cs:13-19`）。

```csharp
namespace ShunMod.Tweaks.Patches.Combat;

[HarmonyPatch(typeof(TargetClass), nameof(TargetClass.MethodName))]
public static class MyPatch
{
    static void Postfix(ref int __result) => __result = 42;
}
```

各模块的 `ModEntry.Initialize()` 中 `_harmony.PatchAll()` 自动应用，无需手工登记。

### 添加新兼容补丁

在 `CompatibilityPatches.ApplyAll()` 中追加调用，并按目标模组厂商建子目录：

```csharp
internal static class CompatibilityPatches
{
    public static void ApplyAll(Harmony harmony)
    {
        // ── 在此追加新的兼容补丁 ──
        MyNewPatch.Apply(harmony);
    }
}
```

### 本地化

改 `ShunMod.Shun/assets/localization/{zhs,eng}/*.json`，两侧文件名一一对应。已落地的键名格式（实测）：

- 卡牌 / 遗物：`SHUN_MOD_{类名大写下划线}.title` / `.description`，如 `ShunModBossTrophy` → `SHUN_MOD_BOSS_TROPHY.title`。**前缀由类名推导**，改类名等于改键，zhs / eng 两份要一起改（见 AGENTS.md 坑点 10）。
- 休息处选项：`OPTION_{OptionId}.name` / `.description` / `.prompt`（如 `OPTION_ENCHANT.name`），**不是** `.title/.description`。附魔那条还有个自定义描述键只写在 C# 里，JSON 没有（坑点 11）。
- Power 类没有 assets 本地化文件，统一由各 `*LocalizationPatch` 在 `NMainMenu._Ready` 时 `MergeWith` 注入（键名 = `ModelDb` 对类名的 slugify，如 `OVERFLOW_POWER`）。

### 版本号

`.githooks/pre-commit` 会在提交时检测 staged 文件触及了哪个模块目录，自动把该模块 JSON 里的 patch 版本 +1 并重新 `git add`。启用：

```bash
git config core.hooksPath .githooks
```

两个坑（实测）：

- 这是**每个克隆各自手动**开的配置，别人没开就不会 bump，所以四个模块的 JSON 版本可能悄悄不动（当前：Core `v0.0.32` / Shun `v0.0.132` / Tweaks `v0.0.111` / Compat `v0.0.71`，值本身带 `v` 前缀）。改完内容自己核对一眼。
- 钩子是 Python 脚本（`#!/usr/bin/env python3`）。本机实测：`python3` 解析不到（PATH 里那个 `WindowsApps/python3.exe` 是 Microsoft Store 的执行别名，跑它 `exit=9009` 且无输出；只有 `python` 是真 3.12.10），于是 Git Bash（bash 5.3.20 / git 2.56.0.windows.4）不认这个 shebang、把钩子当 shell 脚本执行，直接报 `.githooks/pre-commit: line 20: syntax error near unexpected token '('` 并以退出码 2 中止 `git commit`。要么保证 `python3` 真能用，要么别启用这个钩子。

---

## 构建

### 环境要求

- .NET 9.0 SDK
- Godot 4.5.1（导出 `.pck` 用；只构建 dll 时可省）
- 能拿到 `sts2.dll` + `0Harmony.dll` 两个引用：**装了游戏**（csproj 从 `$(Sts2DataDir)` 取，即 `<Sts2Path>/data_sts2_windows_x86_64`），或者**没装游戏**就把这两个 dll 放进任意目录（CI 放 `deps/`）并传 `-p:Sts2DataDir=<该目录>`

### 本地构建

```bash
# 情况 A：装了游戏，路径探测能命中（Steam 默认库 / 注册表 InstallLocation）
dotnet build STS2_ShunMod.sln -c Release

# 情况 B：没装游戏，手动指引用 dll 目录（与 CI 同一招）
dotnet build STS2_ShunMod.sln -c Release -p:Sts2DataDir="$PWD/deps"
```

要长期固定路径，就在仓库根建 `Directory.Build.props`（已在 `.gitignore` 里，不会提交）写 `<Sts2Path>` 或 `<Sts2DataDir>`；MSBuild 会先读它，`Sts2PathDiscovery.props` 只在变量为空时探测，**不需要也不应该去改 props 文件本体**（它注释里提的 `local.props` 其实没有任何地方 import，写了不生效）。

探测不到 dll 时构建直接硬失败，报错原文：` Slay the Spire 2 data not found at path '<...>'`（来自 `ShunMod.Core.csproj` 的 `CheckDependencyPaths`）。

`Sts2PathDiscovery.props` 会自动探测 Steam / 注册表路径；Windows 下 `ModsPath = $(Sts2Path)/mods/`，构建后 dll + json 自动复制到该目录。

产物在 `.godot/mono/temp/bin/Release/`，每个模块独立 dll：

| 文件 | 说明 |
|---|---|
| `ShunMod_Core.dll` | 框架 |
| `ShunMod_Shun.dll` + `ShunMod_Shun.pck` | PckPacker 自动打包 `assets/` |
| `ShunMod_Tweaks.dll` + `ShunMod_Tweaks.pck` | PckPacker 自动打包 `assets/`（Power 图标） |
| `ShunMod_Compat.dll` | 兼容补丁 |

### 按需构建单个模块

```bash
dotnet build ShunMod.Shun/ShunMod.Shun.csproj -c Release
```

Debug 配置默认 `PublicizeSts=false`，跳过 Publicizer 以加快构建。

### CI

`ci.yml` 在 push / PR 到 `main` 时触发（也可手动 `workflow_dispatch`）：从本仓 release `0.107.1` 拉 `sts2.dll` + `0Harmony.dll` 到 `deps/`（带 actions/cache），`dotnet build STS2_ShunMod.sln -c Release -m -p:Sts2DataDir="$(realpath deps)" --no-restore`，再用 Godot headless（`4.5.1-stable`，导出预设 `BasicExport`）导出 `.pck`，最后打 5 个 zip（4 个单模块 + `STS2_ShunMod.zip`）。`DEPS_VERSION` / `GODOT_VERSION` 都在 `ci.yml` 顶部的 `env:` 里改。

> CI 绿不等于产物齐：Godot 下载失败或导出失败那两步是 `exit 0` / 只打 ⚠️ 的软失败，Tweaks 的 `.pck` 找不到时也只是警告。发版前去看 artifact 里到底有没有 pck。同理，release 上没有对应版本的 `sts2.dll` 时，CI 会在 Check deps 这步明确失败并提示 `gh release upload <版本> sts2.dll 0Harmony.dll`。

`release.yml` 为手动触发（`workflow_dispatch`）：tag 默认取四个模块 JSON 里的最高版本，自动生成按 feat/fix/refactor 分组的 release notes，上传 NexusMods 并创建 GitHub Release。

---

## 技术栈

- **游戏引擎** Godot 4.5（.NET）
- **目标框架** .NET 9.0
- **Mod 框架** Harmony（运行时 IL 补丁）+ 游戏原生 `[ModInitializer]` 入口
- **程序集公开化** Krafs.Publicizer（构建时把 `sts2.dll` 的 internal 成员公开化；Debug 配置跳过）
- **资源打包** BSchneppe.StS2.PckPacker（`Shun` 与 `Tweaks` 两个模块）
- **CI/CD** GitHub Actions + NexusMods 自动上传

---

## 鸣谢

- **[STS2Plus](https://github.com/StephenSHorton/STS2Plus)**
- **[YuWanCard / 鱼丸](https://github.com/YuWan886/Sts2-YuWanCard)**
- **[onakasuitanie](https://space.bilibili.com/3493298765301961)**

---

## 许可

MIT，条款见仓库根的 [`LICENSE`](./LICENSE) 文件。

---

## 作者

**yehuoshun** 和卷王龙虾，干就完了 🦞
