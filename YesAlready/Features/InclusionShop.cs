using System;
using ECommons.EzHookManager;

namespace YesAlready.Features;

// porting-note(api13): upstream drives this entirely through AgentInclusionShop (shop id,
// category count, SelectCategory/SelectSubCategory). FFXIVClientStructs 6966 has no
// AgentInclusionShop at all (Cecil-verified), so the TC body keeps the pre-agent approach that
// works today: fire the same UI callbacks the game fires (12 = category, 13 = subcategory) and
// learn the values back out of the agent's ReceiveEvent via an ECommons hook.
//
// Consequence, stated plainly: without the agent there is no shop id to key on, so this
// remembers ONE panel globally rather than one per scrip-exchange shop. That is exactly the
// behaviour the TC build has shipped all along; it is stored in upstream's new
// Configuration.InclusionShopSaves list under the reserved ShopId 0 so the config shape stays
// upstream's and no TC-only field is introduced.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.InclusionShopRememberEnabled), BotherCategory.Shops, "Remember the last panel visited on the scrip exchange window.")]
internal class InclusionShop : AddonFeature
{
    /// <summary>Reserved shop id for the single global memory this api13 build can maintain.</summary>
    private const uint GlobalShopId = 0;

    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (!GenericHelpers.IsAddonReady(atk)) return;

        if (!TryGetRemembered(out var category, out var subCategory))
            return;

        Log($"Firing 12,{category}");
        using var categoryValues = new AtkValueArray(12, category);
        atk->FireCallback(2, categoryValues);

        Log($"Firing 13,{subCategory}");
        using var subcategoryValues = new AtkValueArray(13, subCategory);
        atk->FireCallback(2, subcategoryValues);
    }

    [EzHook("40 53 48 83 EC ?? 48 8B DA 4D 8B D0", detourName: nameof(AgentReceiveEventDetour), true)]
    private readonly EzHook<AgentReceiveEventDelegate> agentReceiveEventHook = null!;
    private unsafe delegate IntPtr AgentReceiveEventDelegate(IntPtr agent, IntPtr eventData, AtkValue* values, uint valueCount, ulong eventKind);

    public InclusionShop()
    {
        EzSignatureHelper.Initialize(this);
    }

    private unsafe IntPtr AgentReceiveEventDetour(IntPtr agent, IntPtr eventData, AtkValue* values, uint valueCount, ulong eventKind)
    {
        IntPtr Original() => agentReceiveEventHook.Original(agent, eventData, values, valueCount, eventKind);

        if (valueCount != 2)
            return Original();

        var atkValue0 = values[0];
        if (atkValue0.Type != FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Int)
            return Original();

        var val0 = atkValue0.Int;
        if (val0 == 12)
            Remember(category: (byte)values[1].UInt, subCategory: 0);
        else if (val0 == 13)
        {
            TryGetRemembered(out var category, out _);
            Remember(category, (byte)values[1].UInt);
        }

        return Original();
    }

    private static void Remember(byte category, byte subCategory)
    {
        var saves = C.InclusionShopSaves;
        var index = saves.FindIndex(m => m.ShopId == GlobalShopId);
        if (index >= 0 && saves[index].Category == category && saves[index].SubCategory == subCategory)
            return;

        PluginLog.Debug($"Remembering InclusionShop panel: category={category}, subcategory={subCategory}");
        var memory = new Configuration.InclusionShopSave
        {
            ShopId = GlobalShopId,
            Category = category,
            SubCategory = subCategory,
        };

        if (index >= 0)
            saves[index] = memory;
        else
            saves.Add(memory);

        C.Save();
    }

    private static bool TryGetRemembered(out byte category, out byte subCategory)
    {
        category = 0;
        subCategory = 0;

        var index = C.InclusionShopSaves.FindIndex(m => m.ShopId == GlobalShopId);
        if (index < 0)
            return false;

        var memory = C.InclusionShopSaves[index];
        category = memory.Category;
        subCategory = memory.SubCategory;
        return true;
    }
}
