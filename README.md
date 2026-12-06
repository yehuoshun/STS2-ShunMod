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

> 选项注入走 `RestSiteOption.Generate` + `NRestSiteRoom.UpdateRestSiteOptions` 两处 Harmony 补丁；本地化注册必须挂在 `NMainMenu._Ready`（此时 `LocManager` 才就绪），不能放在 `ModEntry.Initialize`。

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
| `UsePersistWhitelist` | `true` | 只持久化白名单内 Power |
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
│       └── localization/               # zhs / eng 双语
│           ├── cards.json              # 卡牌标题/描述
│           ├── relics.json             # 遗物标题/描述
│           └── rest_site_ui.json       # 休息处选项文案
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
        : base(1, CardType.Attack, CardRarity.Common, TargetType.Enemy)
    {
    }

    public override string PortraitPath => ShunCard.PortraitPath<MyCard>();

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 卡牌效果
    }
}
```

`ShunMod.Shun/ModEntry.cs` 里的 `ContentRegistry.RegisterAll()` 会在启动时扫描所有 `[CardPool]` / `[RelicPool]` 类并注册到对应池。**一个类只能标记一种 Pool 类型**，多重标记会被跳过。路径工具类 `ShunCard` / `ShunRelic` 自动生成资源路径，非无色卡需传 `color` 参数（如 `ShunCard.PortraitPath<T>("ironclad")`）。

### 添加新遗物

继承 `ShunRelicModel<自身类>` + `[RelicPool(typeof(SharedRelicPool))]`，泛型参数必须填自身类，否则图标路径生成失败。模板见 `docs/templates/NewRelic.cs.txt`。

### 添加新补丁

写入对应模块的 `Patches/` 目录即可，命名约定 `{功能}Patch`：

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

改 `ShunMod.Shun/assets/localization/{zhs,eng}/*.json`，键名格式 `SHUN_MOD_{大写下划线名}.title` / `.description`。Power 类没有 assets 本地化文件，统一由各 `*LocalizationPatch` 在 `NMainMenu._Ready` 时 `MergeWith` 注入（键名 = `ModelDb` 对类名的 slugify，如 `OVERFLOW_POWER`）。

### 版本号

`.githooks/pre-commit` 会在提交时检测 staged 文件触及了哪个模块目录，自动把该模块 JSON 里的 patch 版本 +1 并重新 `git add`。启用：

```bash
git config core.hooksPath .githooks
```

---

## 构建

### 环境要求

- .NET 9.0 SDK
- Godot 4.5.1（导出 `.pck` 用；只构建 dll 时可省）
- 已安装 Slay the Spire 2（提供 `sts2.dll` / `0Harmony.dll` 引用）

### 本地构建

```bash
# 编辑 Sts2PathDiscovery.props，设置 Sts2Path 指向 STS2 安装目录
dotnet build STS2_ShunMod.sln
```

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

`ci.yml` 在 push / PR 到 `main` 时触发：从 release `0.107.1` 拉 `sts2.dll` + `0Harmony.dll` 到 `deps/`，`dotnet build STS2_ShunMod.sln -c Release`，再用 Godot headless 导出 `.pck`，最后打 5 个 zip（4 个单模块 + `STS2_ShunMod.zip`）。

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

MIT

---

## 作者

**yehuoshun** 和卷王龙虾，干就完了 🦞
