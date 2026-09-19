using System.Linq;

namespace YesAlready.Features;

[AddonFeature(AddonEvent.PostSetup)]
[AddonFeature(AddonEvent.PreFinalize)]
internal class SelectString : TextMatchingFeature
{
    protected override unsafe string GetSetLastSeenText(AtkUnitBase* atk)
    {
        var entries = PopupMenuEntries.GetIndexed((PopupMenu*)&((AddonSelectString*)atk)->PopupMenu);
        Service.Watcher.LastSeenListEntries = [.. entries];
        return string.Join(", ", entries.Select(x => x.Text));
    }

    protected override unsafe object? ShouldProceed(string text, AtkUnitBase* atk)
    {
        string[] entries = PopupMenuEntries.GetTexts((PopupMenu*)&((AddonSelectString*)atk)->PopupMenu);

        var nodes = C.GetAllNodes().OfType<ListEntryNode>();
        foreach (var node in nodes)
        {
            if (!node.Enabled || string.IsNullOrEmpty(node.Text))
                continue;

            if (!CheckRestrictions(node))
                continue;

            if (Service.Watcher.LastSelectedListEntry is { } last && last.TargetDataId == Svc.Targets.Target?.BaseId && last.Node == node)
            {
                Log($"Skipping match because it was the same as last");
                continue;
            }

            var index = GetMatchingIndex(entries, node.Text, node.IsTextRegex);
            if (index.HasValue)
            {
                Service.Watcher.LastSelectedListEntry = new() { TargetDataId = Svc.Targets.Target?.BaseId ?? 0, Node = node };
                return index.Value;
            }
        }

        return null;
    }

    protected override unsafe void Proceed(AtkUnitBase* atk, object? matchingNode)
    {
        if (matchingNode is not int index) return;
        // porting-note(api13) MUST RE-APPLY: upstream calls clib's AddonSelectString.Select(index),
        // which re-fetches the addon by name and gates on FFXIVClientStructs' AtkUnitBase.IsReady --
        // implemented as (Flags1A1 & 1) != 0, a hardcoded struct flag at offset 0x1A1. On TC 7.20 that
        // bit is still 0 at PostSetup, so Select() returns without firing anything: the match is found
        // and logged as "Proceeding", but the menu never advances -- no exception, no log line
        // (observed 2026-09-10). ECommons' IsAddonReady, which TextMatchingFeature already gated on
        // above, passes at that point because it checks IsVisible / LoadedState / IsFullyLoaded()
        // instead. Fire on the pointer we were handed -- same callback shape the working 1.15.2.7
        // build sent via AddonMaster.SelectString.Entry.Select(), and what SelectIconString does.
        // 2026-09-19: upstream converged on this exact line at cfa47060, so the two sides now agree;
        // the GATE row stays because a future upstream swap back to clib would be silent again.
        Callback.Fire(atk, true, index);
    }
}
