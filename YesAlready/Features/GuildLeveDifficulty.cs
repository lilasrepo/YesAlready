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
        // RUNTIME-VERIFY(2026-09-19): upstream fixed its own body MinValue -> MaxValue at cfa47060
        // (the [Bother] text has always promised "highest difficulty"). Its DifficultySlider path is
        // unavailable here -- AddonGuildLeveDifficulty/DifficultySlider are both absent from CS 6966 --
        // so this keeps firing AtkValues[1], which has NOT been checked against min-vs-max on TC 7.20.
        // If leves start at the lowest difficulty, this index is the one to re-measure.
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        Callback.Fire(atk, true, 0, atk->AtkValues[1].Int);
    }
}
