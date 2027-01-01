using System.Diagnostics.CodeAnalysis;
using HarmonyLib;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using ShunMod.Shun.RestSite;

namespace ShunMod.Shun.Patches;

/// <summary>
///     延迟本地化注册 — 等 LocManager 就绪后再注入自定义条目。
///     挂载到 NMainMenu._Ready，此时 LocManager.Instance 可用；
///     订阅 LocaleChangeCallback：切语言会重建本地化表，不重注入的话覆盖会被冲掉（同 HardToKillLocalizationPatch 约定）。
/// </summary>
[HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
[SuppressMessage("ReSharper", "UnusedType.Global")]
[SuppressMessage("ReSharper", "UnusedMember.Local")]
internal static class EnchantLocalizationPatch
{
    private static bool _registered;
    private static bool _subscribed;

    [HarmonyPostfix]
    private static void Postfix()
    {
        if (_registered)
            return;
        _registered = true;

        EnchantRestSiteOption.RegisterLocalization();

        if (_subscribed)
            return;
        _subscribed = true;
        LocManager.Instance.SubscribeToLocaleChange(EnchantRestSiteOption.RegisterLocalization);
    }
}
