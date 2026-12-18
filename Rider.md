# Rider 使用笔记

_面向 AI 编程助手的 Rider 代码检查速查手册。_

---

## Harmony 命名约定抑制

Harmony 的 `__instance` / `__result` / `__exception` 参数命名与 Rider 命名规则冲突，必须显式抑制。本仓两种写法并存，**属性形式更常见**（62 个 `.cs` 文件里 39 个用 `[SuppressMessage]`，22 个用文件级注释，不少文件两者都用）：

```csharp
// 贴在被检出的类 / 方法上（本仓主流，四个模块都这么写）
[SuppressMessage("ReSharper", "UnusedType.Global")]
[SuppressMessage("ReSharper", "InconsistentNaming", Justification = "Harmony __instance/__result 约定")]
public static class {PatchName}Patch { }
```

```csharp
// 整文件多处需要 → 文件级注释 + 中文原因（次多，如 17 个文件带下面第一行）
// ReSharper disable UnusedType.Global — Harmony 反射调用
// ReSharper disable UnusedMember.Local — Harmony 反射调用
// ReSharper disable InconsistentNaming — Harmony __instance/__result/__state 约定
```

## Rider 代码检查方式

| 操作 | 路径 |
|------|------|
| 全量检查 | 右键项目 → **代码检查** → **检查代码** |
| 快速扫描 | **分析** → **检查代码** → 选 C# 代码风格 + 冗余模式 |
| 实时检查 | 编辑器右上角色条 → 展开 **问题** 工具窗口 |
| 一键清理 | **分析** → **代码清理** → 选项目 → 配置规则 |

## 常见 Rider 警告及对应 SuppressMessage

| Rider 警告 | 场景 | 抑制方式 |
|------------|------|----------|
| `InconsistentNaming` | Harmony `__instance`/`__result`/`__exception` 参数 | `[SuppressMessage("ReSharper", "InconsistentNaming")]` |
| `RedundantAssignment` | Harmony `ref __result` 直接覆盖不读原值（如 `evolvePoints = 1`） | `[SuppressMessage("ReSharper", "RedundantAssignment")]` |
| `UnusedMember.Local` | Harmony 反射调用的 Postfix/Prefix 方法 | `[SuppressMessage("ReSharper", "UnusedMember.Local")]` |
| `UnusedType.Global` | Harmony 反射发现的 Patch 类 / ModEntry 类（26 处，最常见） | `[SuppressMessage("ReSharper", "UnusedType.Global")]` |
| `UnusedMember.Global` | 嵌套类里被反射调用的方法（如 `Patches/PowersPersist/PersistPowersPatch.cs:25`） | `[SuppressMessage("ReSharper", "UnusedMember.Global", Justification = "Harmony 反射调用")]` |
| `ClassNeverInstantiated.Global` | 只由游戏框架实例化的遗物 / Power 类（`ShunModEndlessLife.cs:24`、`OverflowPower.cs:12` 等 4 处） | `[SuppressMessage("ReSharper", "ClassNeverInstantiated.Global")]` |
| `StringLiteralTypo` | 拼写检查误报的字符串（实测 1 处：颜色值） | `[SuppressMessage("ReSharper", "StringLiteralTypo", Justification = "#ffcc00 是有效的十六进制颜色代码")]` |

> 带 `Justification = "..."` 是本仓习惯：理由写在属性里，别只留空抑制。文件级注释则用 ` — 原因` 后缀。
| `UnusedType.Instantiation` | 只由游戏框架反射实例化的类（实证 3 处都在 `ShunMod.Shun/Relics/`，遗物类） | 文件级 `// ReSharper disable UnusedType.Instantiation — 游戏框架反射实例化` 或 `[SuppressMessage(...)]` |

## Rider 代码检查体系

### 核心引擎

- 底层跑的是 **ReSharper 的静态分析引擎**
- C# 部分同时集成 **Roslyn 分析器**（微软官方 + NuGet analyzer）

### 扫描策略

| 策略 | 说明 |
|------|------|
| **全方案分析**（Solution-Wide Analysis） | 跨文件依赖追踪，修改一个文件影响全方案警告 |
| **增量分析** | 只重扫变更文件及其依赖，不改的不算 |
| **延迟/滑动窗口** | 大方案打开时，后台按优先级逐步扫描，不卡编辑器 |

### 检查分类

1. **代码质量问题** — 潜在 bug、空引用、未使用的变量等
2. **代码风格/命名规范**
3. **冗余检测** — 未使用的 using、多余的 cast、可简化的表达式
4. **通用模式** — 设计模式、最佳实践
5. **拼写检查**
6. **各语言专项** — XAML、ASP.NET、JavaScript、JSON 等

### 严重级别

```
Error → Warning → Suggestion → Hint
```

### 配置方式（优先级从高到低）

1. `.editorconfig` — 项目级，可入 Git（**本仓没有这个文件**）
2. `.sln.DotSettings` — 方案级，可入 Git 团队共享（本仓实际用的就是 `STS2_ShunMod.sln.DotSettings`）
3. Settings Layer 覆盖 — 当前层级覆盖下级

### 性能策略

- 大方案默认开 **退出延迟模式**：停止输入 2 秒后才开始扫
- 可手动切 `Full Solution Analysis` 关闭范围

---

## 我写代码必须遵守的规则

> 上面几节是「Rider 怎么查」，这一节是「本仓代码必须怎么写」。抑制写法与警告对照见前面两节，这里只列硬约束。

### 禁止的优化操作

- **不要删除 Harmony 方法的 `InconsistentNaming` 抑制** — `__result` 双下划线是 Harmony 约定，Rider 误报但必须保留
- **不要用 `// ReSharper disable All`** — 太粗暴，应为具体抑制类型
- **不要删除 `[SuppressMessage]` 属性** — 即使看起来没用，可能是 Harmony 反射调用的方法
- **不要批量修改命名空间或全局重命名** — 除非明确要求，否则只改目标文件
- **不要自动清理整个文件的 using** — 可能移除 Harmony 反射需要的隐式引用
