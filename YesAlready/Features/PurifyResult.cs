using Lumina.Excel.Sheets;
using System.Linq;

namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostUpdate)]
[Bother(nameof(Configuration.AetherialReductionResults), BotherCategory.Desynthesis, "Automatically closes the PurifyResult window when done reducing.")]
internal class PurifyResult : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (!GenericHelpers.IsAddonReady(atk)) return;

        if (atk->GetTextNodeById(2)->NodeText.GetText() == Svc.Data.GetExcelSheet<Addon>().First(x => x.RowId == 2171).Text)
        {
            PluginLog.Debug("Closing Purify Results menu");
            Callback.Fire(atk, true, -1);
        }
    }
}
