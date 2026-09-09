using Dalamud.Game.Text.SeStringHandling.Payloads;

namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.ItemInspectionResultEnabled), BotherCategory.Forays,
    "Eureka/Bozja lockboxes, forgotten fragments, and more. Warning: this does not check if you are maxed on items. Rate limiter (pause after N items).")]
internal class ItemInspectionResult : AddonFeature
{
    private int itemInspectionCount = 0;

    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (GenericHelpers.TryGetAddonMaster<AddonMaster.ItemInspectionResult>(out var am))
        {
            if (am.Base->UldManager.NodeListCount < 64) return;
            if (!am.NameNode->IsVisible() || !am.DescNode->IsVisible()) return;

            // This is hackish, but works well enough (for now).
            // Languages that dont contain the magic character will need special handling.
            if (am.Description.TextValue.Contains('※') || am.Description.TextValue.Contains("liées à Garde-la-Reine"))
            {
                am.ItemName.Payloads.Insert(0, new TextPayload("Received: "));
                Svc.Chat.PrintPluginMessage(am.ItemName);
            }

            itemInspectionCount++;
            var rateLimiter = C.ItemInspectionResultRateLimiter;
            if (rateLimiter != 0 && itemInspectionCount % rateLimiter == 0)
            {
                itemInspectionCount = 0;
                Svc.Chat.PrintPluginMessage("Rate limited, pausing item inspection loop.");
                return;
            }

            if (am.NextButton->IsEnabled)
                am.Next();
            else
                am.Close();
        }
    }
}
