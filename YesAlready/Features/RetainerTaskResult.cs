using Lumina.Excel.Sheets;

namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.RetainerTaskResultEnabled), BotherCategory.Retainers, "Automatically send a retainer on the same venture as before when receiving an item.")]
internal class RetainerTaskResult : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (GenericHelpers.TryGetAddonMaster<AddonMaster.RetainerTaskResult>(out var am))
        {
            var buttonText = am.ReassignButton->ButtonTextNode->NodeText.GetText();
            if (buttonText == Svc.Data.GetExcelSheet<Addon>(Svc.ClientState.ClientLanguage).GetRow(2365).Text) // Recall
                return;

            Service.TaskManager.Enqueue(() => am.ReassignButton->IsEnabled); // must be throttled, there's a little delay after setup before this is enabled
            Service.TaskManager.Enqueue(am.Reassign);
        }
    }
}
