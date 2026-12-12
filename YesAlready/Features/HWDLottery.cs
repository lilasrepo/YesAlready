using System.Linq;

namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostSetup)]
[AddonFeature(AddonEvent.PostUpdate)]
[Bother(nameof(Configuration.KupoOfFortune), BotherCategory.Minigames, "Automatically select a kupo of fortune reward. This will instantly complete a single kupo ticket but is unable to continue to the next automatically.")]
public class HWDLottery : AddonFeature
{
    public enum Side
    {
        Left,
        Right,
    }

    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        switch (eventType)
        {
            case AddonEvent.PostSetup:
                Callback.Fire(atk, true, 0, 1);
                break;
            case AddonEvent.PostUpdate:
                var closeButton = atk->UldManager.NodeList[7]->GetAsAtkComponentButton();
                if (Enumerable.Range(32, 5).Select(i => atk->AtkValues[i].UInt).ToList().All(x => x != 0) && closeButton != null && closeButton->IsEnabled)
                {
                    var eventData = new AtkEvent();
                    var inputData = stackalloc int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
                    atk->ReceiveEvent(AtkEventType.ButtonClick, 0, &eventData);
                }
                break;
        }
    }
}
