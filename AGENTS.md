# AGENTS.md — STS2-ShunMod

> 面向 AI 编程助手的项目速查手册。人类请读 README.md。

---

## 项目概要

- **是什么**：杀戮尖塔 2 (Slay the Spire 2) 原生模组，4 模块
- **技术栈**：C# / .NET 9.0 / Godot 4.5 / Harmony IL 补丁
- **入口**：`STS2_ShunMod.sln`
- **内容规模**：2 张卡 + 4 件遗物 + 1 个新增休息处选项（另改造原版「锻炼」）+ 一批数值/机制修改（Tweaks）+ 4 个第三方模组兼容（Compat）。功能清单以 README.md 为准。

---

## 模块依赖（单向无环）

```
ShunMod.Core          ← 基础框架，无依赖
  ↑
  ├── ShunMod.Shun    ← 引用 Core，舜角色内容（卡牌/遗物/休息处选项）
  ├── ShunMod.Tweaks  ← 引用 Core，游戏机制修改
  └── ShunMod.Compat  ← 引用 Core，第三方模组兼容
```

**各模块初始化流程**：`ModEntry.Initialize()` → `new Harmony(ModId)` → `PatchAll()` → （Shun 额外走 ContentRegistry 注册内容）

---

## 改 X 看哪些文件

| 需求 | 文件 |
|------|------|
| 加新卡牌 | `ShunMod.Shun/Cards/` 新建类，继承 `CardModel(能量, CardType, CardRarity, TargetType)`，加 `[CardPool(typeof(...))]`，模板 `docs/templates/NewCard.cs.txt` |
| 加新遗物 | `ShunMod.Shun/Relics/` 新建类，继承 `ShunRelicModel<T>`（T=自身类），加 `[RelicPool(typeof(...))]`，模板 `docs/templates/NewRelic.cs.txt` |
| 加休息处选项 | `ShunMod.Shun/RestSite/` 新建类，继承 `RestSiteOption`。注入两条路：全局新增走同目录 Patch `RestSiteOption.Generate`（`EnchantRestSitePatch.cs`）；跟着遗物走则覆写遗物 `TryModifyRestSiteOptions(player, options)`（`ShunModInfiniteGirya.cs:64-70`，「无限锻炼」就是这么做的）。模板 `docs/templates/NewRestSite.cs.txt` |
| 加游戏机制修改 | `ShunMod.Tweaks/Patches/{Combat,Cards,Overflow,PowersPersist}/` 新建 Harmony Patch 类，模板 `docs/templates/NewPatch.cs.txt` |
| 加护盾/生命超限（命银行） | `ShunMod.Tweaks/Patches/Overflow/`，开关与阈值在同目录 `OverflowConfig.cs` / `OverflowLifeConfig.cs`（`public static class` + 静态属性，无 Config 目录） |
| 加能力跨战斗持久化 | `ShunMod.Tweaks/Patches/PowersPersist/`，白名单与开关在同目录 `PowersPersistConfig.cs`，落盘走 `PowersPersistStore.cs` |
| 改卡牌伤害显示 | `ShunMod.Tweaks/Patches/Combat/ShowTotalDamage.cs`（多段/X 卡总伤害）；伤害结算改 `DynamicVarSetDamagePatch.cs` |
| 加第三方兼容 | `ShunMod.Compat/Patches/Compatibility/{厂商}/` 新建类，在 `CompatibilityPatches.ApplyAll()` 中注册 |
| 改 Core 框架工具 | `ShunMod.Core/Core/` 下对应工具类 |
| 改本地化文本 | `ShunMod.Shun/assets/localization/{zhs,eng}/` 下对应 JSON（键由类名推导，见坑点 10） |
| 改卡牌/遗物图片 | `ShunMod.Shun/assets/images/` |

> **事件（Event）已从本仓移除**：`ContentRegistry` 只扫 `[CardPool]` / `[RelicPool]`，没有 `[EventPool]`，也不存在 `ShunMod.Shun/Events/` 与 `EventModel` 子类。别按旧文档写事件。
>
> 旧文档提过的伤害预览入口 `Patches/Combat/DamagePreviewPatch.cs`（`DamagePreview` 静态类 + 两个 Hook）同样已不存在。

---

## 核心机制

### 内容自动注册（Core）

`ContentRegistry.RegisterAll(assembly)` 扫描 `[CardPool]` / `[RelicPool]` 特性，自动注册到游戏卡池。休息处选项**不走**这套：全局选项靠 Harmony Patch `RestSiteOption.Generate` 注入，条件选项（要持某遗物才出现）靠覆写遗物的 `TryModifyRestSiteOptions(player, options)`（实证：`ShunModInfiniteGirya.cs:64-70`）。

### 兼容补丁约定（Compat）

- 所有兼容补丁**纯反射实现**，不硬依赖目标模组 DLL
- 统一入口 `CompatibilityPatches.ApplyAll()`，按类型分组
- 每个补丁类有独立的 `Apply(Harmony)` 静态方法
- 按目标模组分目录，全部在 `ShunMod.Compat/Patches/Compatibility/` 下：`Hextech/` / `Shadowverse/` / `MoreEnchantments/` / `ABStS2Mod/`；入口 `Compatibility/CompatibilityPatches.cs`

### 共享补丁模式（LimitPatchHelper）

- `ShadowverseBgLimitPatch` / `ShadowverseSkinLimitPatch` 共用 `LimitPatchHelper` 的 Transpiler 模式
- `AppliedFlag` 包装 bool 解决闭包捕获限制（CS1628 禁止在 lambda / 匿名方法里用外层 `ref`/`in`/`out`；局部函数可以，但捕获了 `ref` 参数的局部函数不能再被转成委托，所以走引用类型包装）
- `OnAssemblyLoad` 延迟加载兜底：目标模组 DLL 未加载时订阅 AssemblyLoad 事件

---

## 编码约定

> Rider 代码检查规则（SuppressMessage、Harmony 命名约定等）详见 [`Rider.md`](./Rider.md)，修改代码前先读。

- **命名空间**按模块：`ShunMod.Core.xxx` / `ShunMod.Shun.xxx` / `ShunMod.Tweaks.xxx` / `ShunMod.Compat.xxx`，且与目录一致（`Patches/` 下再带子目录段）
- **Harmony Patch** 类命名：`{功能}Patch`，放在 `Patches/` 对应子目录下。已有例外（`InfiniteUpgrade.cs` / `ShowTotalDamage.cs` 没带后缀），新文件优先带 `Patch`，别为对齐去重命名旧文件
- **内容类命名**：`ShunMod{PascalCase}`，本地化键与图片目录都由类名转 snake_case 推导（改类名等于改键、改图片路径）
- **日志前缀**：统一用 `ModId` 常量，不要 `HarmonyId` 别名或 `var id` 中间变量
- **csproj 设定**：四个模块都是 `net9.0` + `ImplicitUsings=true` + `Nullable=enable`，`System` / `Task` / `List` 不必写 using，其余 using 保持最小集
- **资源路径**：卡牌 `ShunCard.PortraitPath<T>(color = "colorless")`；遗物 `ShunRelic.PackedIconPath<T>()` / `PackedIconOutlinePath<T>()` / `BigIconPath<T>()`（继承 `ShunRelicModel<T>` 后这三个已自动覆写），不要硬编码路径字符串
- **ModEntry 单例**：每个模块的 `Initialize()` 有 `lock` 防重入
- **守卫优先，减少嵌套**：能提前 return 就别用 if 包。嵌套控制在 2 层以内。
  ```csharp
  // ❌ 不要
  if (FindType(ns, type) is { } t) { DoSomething(t); }
  // ✅ 要
  if (FindType(ns, type) is not { } t) return;
  DoSomething(t);
  ```
- **每次修改后必须 `git commit + push`**，commit message 用中文
- 仓库内每个代码文件和 Markdown 文件均不得超过 300 行；超出时按职责拆分，门面保留原公开名。

---

## 使用指引

> 修改此文档体系（模板/结构/坑点）前先读 [`docs/UPDATE.md`](./docs/UPDATE.md)。

### 新文件模板

`docs/templates/` 目录下有 4 个模板文件，新建卡牌/遗物/Patch/休息处选项时先复制对应模板：

| 模板 | 路径 |
|------|------|
| 新卡牌 | `docs/templates/NewCard.cs.txt` |
| 新遗物 | `docs/templates/NewRelic.cs.txt` |
| 新 Harmony Patch | `docs/templates/NewPatch.cs.txt` |
| 新休息处选项 | `docs/templates/NewRestSite.cs.txt` |

每个模板内嵌了检查清单，逐项核对后再提交。模板里的 API 签名都在仓库内有行号实证，没实证的会标成「需对着 sts2.dll 核实」——**本机没有 `sts2.dll`，凡是枚举成员名和未出现过的 API 都不能当已验证事实**。改模板时同步检查本文件的索引表。

### 构建

#### 本地 build

- 全量：`dotnet build`（或 Rider 按 F9）
- 单模块：`dotnet build ShunMod.Shun/ShunMod.Shun.csproj`
- Rider 已配好 4 个独立 Build 配置（Build: Core/Shun/Tweaks/Compat），可添加到 Services 窗口管理

#### CI

GitHub Actions 自动触发，无需本地 build。

**验证流程**：

```
Agent 写代码 → 复制模板 → 填充逻辑
         ↓
git commit + push → CI build
         ↓
CI 失败 → 回传错误 → Agent 修 → 再来一轮
```

---

## 已知坑点

1. **Compat 模块的补丁是反射调用**，目标类型不存在时静默跳过，不会报错。调试时如果补丁不生效，先检查目标模组是否真的装了。
2. **ContentRegistry**：一个类只能标记一种 Pool 类型，双重标记会被静默跳过。
3. **Shun 模块的 .pck 打包**由 BSchneppe.StS2.PckPacker 在构建后自动执行，改 assets 后要重新 build。
4. **AssemblyLoad 延迟加载**：兼容补丁的 `OnAssemblyLoad` 订阅了 `AppDomain.CurrentDomain.AssemblyLoad`，改 `Apply` 逻辑时注意取消订阅，防止内存泄漏。
5. **Rider 独立模块 Build**：配置在 `.idea/runConfigurations/`，只有 build 不 run。添加到 Services 窗口后可单独 build 任意模块。
6. **RestSiteOption 的本地化注册必须走 Patch**：不能直接在 ModEntry.Initialize 中注册（此时 LocManager 未就绪），必须挂载到 `NMainMenu._Ready` 的 Harmony Postfix 中。参照 `ShunMod.Shun/Patches/EnchantLocalizationPatch.cs`（带 `_registered` 幂等标志）。
7. **ShunRelicModel 泛型**：继承 `ShunRelicModel<T>` 时 T 必须填自身类，否则图片路径生成失败。
8. **非无色卡牌需传 color 参数**：`ShunCard.PortraitPath<T>("ironclad")`，不加参数默认 "colorless"。
9. **引用 dll 的真实变量是 `Sts2DataDir` 不是 `deps/`**：四个 csproj 都写 `<Reference>` 指向 `$(Sts2DataDir)/sts2.dll`（+ `0Harmony.dll`），并由 `CheckDependencyPaths` 硬失败，报错原文 ` Slay the Spire 2 data not found at path '<...>'`。`Sts2PathDiscovery.props` 默认把 `Sts2DataDir` 拼成 `<Sts2Path>/data_sts2_{平台}`，所以装了游戏就能直接 build；没装游戏就自己放两个 dll 到某目录再 `-p:Sts2DataDir=<目录>`（CI 就是这么干的，见 `ci.yml` 的 `deps/`）。props 注释提到的 `local.props` **没有任何地方 import**，要长期固定路径就建仓库根的 `Directory.Build.props`（已被 `.gitignore` 第 10 行忽略）。CI 的 `DEPS_VERSION`（当前 `0.107.1`）取自 release，改游戏版本要同步 release 里上传的 dll。
10. **本地化键和图片目录名都从类名推导**（`ShunModHelper.cs:18-51` 的 PascalCase→snake_case 转换）：重命名内容类会同时打断 `cards.json` / `relics.json` 的键和图片目录，必须一起改。
11. **休息处自定义描述键 `shunmod_enchant_custom_desc` 已在 zhs / eng 两份 `rest_site_ui.json` 补齐，代码注入按语言兜底**：`EnchantRestSiteOption.RegisterLocalization()` 按 `LocManager.Instance.Language == "zhs"` 选中/英文（`EnchantLocalizationPatch` 在 `NMainMenu._Ready` 调用并订阅 `SubscribeToLocaleChange` 重注入，同 `HardToKillLocalizationPatch`）。新增同类键时两份 JSON 都补，代码兜底必须分语言，别用中文字面量盖掉英文表。
12. **版本号自动 bump 的钩子默认不生效**：需要每个克隆手动 `git config core.hooksPath .githooks`。`.githooks/pre-commit` 是 sh 包装器，依次探测 `python3` → `python` → `py -3` 再执行 `.githooks/pre_commit_bump.py`（旧版直派 `python3` shebang，本机没有 python3 时被 Git Bash 当 shell 脚本报 `line 20: syntax error` 并退出 2，已修）；三种解释器都找不到时打警告放行不挡提交，改完模块内容仍要自己核对四个模块 JSON 的版本有没有动（用 `python .githooks/pre_commit_bump.py` 可手动跑通，无改动时静默 exit 0）。
13. **Debug 配置不做 internal 公开化**：`Sts2PathDiscovery.props:39-42` 在 `Configuration == Debug` 时置 `PublicizeSts=false`，csproj 的 `<Publicize Include="sts2" .../>` 带 `Condition="'$(PublicizeSts)' != 'false'"`，于是 Debug 整个跳过 Krafs.Publicizer。代码一旦用到 `sts2.dll` 的 internal 成员，**Rider 默认 Debug 构建会报 CS0122，只有 `-c Release`（CI 用的就是 Release，见 `ci.yml:69-70`）能过**。别据此判定代码有问题。
