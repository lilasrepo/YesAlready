global using clib.Extensions;
global using Dalamud.Game.Addon.Lifecycle;
global using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
global using ECommons;
global using ECommons.Automation;
global using ECommons.DalamudServices;
global using ECommons.Logging;
// porting-note(api13): upstream dropped this global using when it moved its features onto
// FFXIVClientStructs' typed addon structs. The TC tree still reaches those values through
// ECommons' AddonMaster (CS 6966 has neither the structs nor the members), so it stays.
global using ECommons.UIHelpers.AddonMasterImplementations;
global using FFXIVClientStructs.FFXIV.Client.UI;
global using FFXIVClientStructs.FFXIV.Component.GUI;
global using YesAlready.BaseFeatures;
global using YesAlready.Utils;
global using static YesAlready.YesAlready;
