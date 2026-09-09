namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.GuildLeveDifficultyConfirm), BotherCategory.Other, "Automatically confirms guild leves upon initiation at the highest difficulty.")]
internal class GuildLeveDifficulty : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        Callback.Fire(atk, true, 0, atk->AtkValues[1].Int);
    }
}
