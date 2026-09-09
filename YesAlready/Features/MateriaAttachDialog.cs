using Dalamud.Game.ClientState.Conditions;
using ECommons.UIHelpers.AddonMasterImplementations;

namespace YesAlready.Features;

// porting-note(api13): upstream reads AddonMateriaAttachDialog->TypedAtkValues->SuccessRate.
// FFXIVClientStructs 6966 has no AddonMateriaAttachDialog at all (Cecil-verified: only
// AgentMateriaAttach exists), so the TC body keeps ECommons' AddonMaster, which resolves the
// addon by name and reads the same values through AtkValues. Upstream's [Bother] attribute and
// the two-argument HandleAddonEvent signature are adopted -- only the value source differs.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.MaterialAttachDialogEnabled), BotherCategory.Materia, "Remove the materia melding confirmation menu.")]
internal class MateriaAttachDialog : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
    {
        if (!GenericHelpers.TryGetAddonMaster<AddonMaster.MateriaAttachDialog>(out var am))
            return;

        if (C.OnlyMeldWhenGuaranteed && am.SuccessRateFloat < 100)
        {
            Log($"Success rate {am.SuccessRateFloat} less than 100%, aborting meld.");
            return;
        }

        Service.TaskManager.Enqueue(() => Svc.Condition[ConditionFlag.MeldingMateria]);
        Service.TaskManager.Enqueue(am.Meld);
    }
}
