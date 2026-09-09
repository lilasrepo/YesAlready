using Dalamud.Memory;
using Lumina.Excel.Sheets;
using System.Linq;

namespace YesAlready.Features;

// porting-note(api13): TC body kept. Upstream HEAD rewrote this feature onto
// FFXIVClientStructs types the api13 reference set (CS 6966) does not carry; the shape
// below is upstream's (two-argument HandleAddonEvent + [Bother] attributes), only the
// value source stays TC's. See SESSION_LOG.md 2026-09-07.
[AddonFeature(AddonEvent.PostUpdate)]
[Bother(nameof(Configuration.RetainerTransferProgressConfirm), BotherCategory.Retainers, "Automatically closes the RetainerItemTransferProgress window when finished entrusting items.")]
internal class RetainerItemTransferProgress : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        var atk = (AtkUnitBase*)addonInfo.Addon.Address;
        if (!GenericHelpers.TryGetAddonMaster<AddonMaster.RetainerItemTransferProgress>(out var am)) return;

        if (MemoryHelper.ReadSeStringNullTerminated(new nint(am.Base->AtkValues[0].String)).GetText() == Svc.Data.GetExcelSheet<Addon>().First(x => x.RowId == 13528).Text)
        {
            PluginLog.Debug("Closing Entrust Duplicates menu");
            am.Close();
        }
    }
}
