namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.AirShipExplorationResultFinalize), BotherCategory.Retainers,
    "Automatically finalize submersible reports when the AirShipExplorationResult window opens.",
    label: "Finalize",
    MutuallyExclusiveWith = nameof(Configuration.AirShipExplorationResultRedeploy))]
[Bother(nameof(Configuration.AirShipExplorationResultRedeploy), BotherCategory.Retainers,
    "Automatically redeploy submersibles when the AirShipExplorationResult window opens.",
    label: "Redeploy",
    MutuallyExclusiveWith = nameof(Configuration.AirShipExplorationResultFinalize))]
internal class AirShipExplorationResult : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        var addon = new AddonMaster.AirShipExplorationResult(atk);

        if (C.AirShipExplorationResultFinalize)
            addon.FinalizeReport();

        if (C.AirShipExplorationResultRedeploy)
            addon.Redeploy();
    }
}
