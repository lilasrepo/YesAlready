namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[AddonFeature(AddonEvent.PostUpdate, "SalvageAutoDialog")]
[Bother(nameof(Configuration.DesynthesisResults), BotherCategory.Desynthesis, "Automatically closes the SalvageResults window when done desynthesizing.")]
internal class SalvageResult : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (!GenericHelpers.IsAddonReady(atk)) return;

        switch (addonInfo.AddonName)
        {
            case "SalvageResult":
                new AddonMaster.SalvageResult(atk).Close();
                break;

            case "SalvageAutoDialog":
                if (GenericHelpers.TryGetAddonMaster<AddonMaster.SalvageAutoDialog>(out var am) && am.DesynthesisInactive)
                    am.EndDesynthesis();
                break;
        }
    }
}
