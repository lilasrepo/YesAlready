namespace YesAlready.Features;

// porting-note(api13) B1: upstream cfa47060 added two desynthesis checkbox options
// ("Desynthesize entire stack" / "Guarantee NQ item results"). Both are dropped here, for
// two independent reasons, either of which alone would be disqualifying:
//   1. game axis -- upstream reads the checkboxes through a hand-written LAddonSalvageDialog
//      overlay with offsets measured on game 7.5 (checkbox slots at 0x248/0x260/0x278,
//      DesynthesizeButton at 0x290). TC runs 7.20; those offsets are unverified here and a
//      wrong one clicks through a garbage pointer.
//   2. API axis -- CS 6966 has no Click() for AtkComponentCheckBox (only AtkComponentButton),
//      so upstream's body does not compile against this reference set.
// The main feature (skip the confirmation) is kept on the CS-named DesynthesizeButton, which
// needs no offsets. Configuration.DesynthBulkDialogEnabled / DesynthGuaranteeNQEnabled stay
// declared but unsurfaced -- no [Bother] row, so the UI shows no dead toggle.
// To restore: re-measure the three slot offsets on the TC binary, then lift upstream's body
// from cfa47060 verbatim plus an AtkComponentCheckBox->AtkComponentButton.Click() hop.
// Event stays PostSetup (TC's runtime-verified form); upstream moved to PostRefresh for the
// checkbox path this file no longer has.
[AddonFeature(AddonEvent.PostSetup)]
[Bother(nameof(Configuration.DesynthDialogEnabled), BotherCategory.Desynthesis, "Remove the Desynthesis menu confirmation.")]
internal class SalvageDialog : AddonFeature
{
    protected override unsafe void HandleAddonEvent(AddonEvent eventType, AddonArgs addonInfo)
        => addonInfo.GetAddon<AddonSalvageDialog>()->DesynthesizeButton->Click();
}
