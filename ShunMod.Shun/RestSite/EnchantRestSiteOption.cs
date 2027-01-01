using System.Globalization;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;

namespace ShunMod.Shun.RestSite;

/// <summary>
///     休息处附魔：选一张牌，施加预选附魔（层数5）。已附魔的牌会被替换或叠加。
/// </summary>
public class EnchantRestSiteOption(Player owner) : RestSiteOption(owner)
{
    /// <summary>
    ///     附魔层数，默认 5 层。
    /// </summary>
    private const int EnchantStacks = 5;

    private const string CustomDescKey = "shunmod_enchant_custom_desc";

    /// <summary>
    ///     预选的附魔，在构造时随机决定，显示在选项描述中。
    /// </summary>
    private readonly EnchantmentModel _cachedEnchantment = RollRandomEnchantment(owner);

    public override string OptionId => "ENCHANT";

    /// <summary>
    ///     选项描述：附魔名 + 层数 + 附魔描述。
    /// </summary>
    public override LocString Description
    {
        get
        {
            var desc = new LocString("rest_site_ui", CustomDescKey);
            desc.Add("enchantment", _cachedEnchantment.Title.GetFormattedText());
            desc.Add("stacks", EnchantStacks.ToString(CultureInfo.InvariantCulture));
            desc.Add("enchant_desc", _cachedEnchantment.DynamicDescription.GetFormattedText());
            return desc;
        }
    }

    /// <summary>
    ///     在本地化表中注入 ENCHANT 选项条目。由 EnchantLocalizationPatch 在 LocManager 就绪后调用，
    ///     并随语言切换重新注入：按 LocManager.Instance.Language 选中/英文，不再用中文字面量覆盖英文表。
    ///     代码注册作为 .pck JSON 加载失败时的兜底；JSON 正常加载时同名键内容一致。
    /// </summary>
    internal static void RegisterLocalization()
    {
        try
        {
            var zh = LocManager.Instance.Language == "zhs";
            var table = LocManager.Instance.GetTable("rest_site_ui");
            table.MergeWith(new Dictionary<string, string>
            {
                ["OPTION_ENCHANT.name"] = zh ? "附魔" : "Enchant",
                ["OPTION_ENCHANT.description"] = zh
                    ? "为[gold]牌组[/gold]中的一张牌随机施加一个[gold]附魔[/gold]。"
                    : "Apply a random [gold]Enchantment[/gold] to a card in your [gold]deck[/gold].",
                ["OPTION_ENCHANT.prompt"] = zh ? "选择一张要附魔的牌" : "Choose a card to Enchant",
                [CustomDescKey] = zh
                    ? "为牌组中的一张牌施加 [gold]{enchantment}[/gold]（{stacks} 层）：{enchant_desc}"
                    : "Apply [gold]{enchantment}[/gold] ({stacks} stacks) to a card in your deck: {enchant_desc}"
            });
        }
        catch (Exception e)
        {
            Log.Error($"[EnchantRestSiteOption] 注册本地化失败：{e.GetType().Name}: {e.Message}");
        }
    }

    public override async Task<bool> OnSelect()
    {
        // 从牌组选一张牌（排除状态/诅咒），已有附魔也能选
        var prefs = new CardSelectorPrefs(
            new LocString("rest_site_ui", "OPTION_ENCHANT.prompt"),
            1, 1)
        {
            Cancelable = true
        };

        var cards = (await CardSelectCmd.FromDeckGeneric(
            Owner,
            prefs,
            card => card.Type != CardType.Curse
                    && card.Type != CardType.Status)).ToList();

        if (cards.Count == 0)
            return false;

        var card = cards[0];

        // CardCmd.Enchant 内部自动处理同类型叠加 + 记录历史
        // 部分 mod（如 RepeatableEnchantments）会检查兼容性，不兼容时抛异常，需兜底
        try
        {
            CardCmd.Enchant(_cachedEnchantment.ToMutable(), card, EnchantStacks);
        }
        catch (Exception e)
        {
            Log.Warn($"[EnchantRestSiteOption] 附魔失败：{e.Message}");
            return false;
        }

        return true;
    }

    /// <summary>
    ///     从所有可用附魔中随机预选一个（不依赖卡牌类型）。
    /// </summary>
    private static EnchantmentModel RollRandomEnchantment(Player owner)
    {
        var pool = ModelDb.DebugEnchantments
            .Where(e => e is not DeprecatedEnchantment)
            .ToList();

        return pool.Count > 0
            ? owner.PlayerRng.Transformations.NextItem(pool)!
            : null!;
    }
}