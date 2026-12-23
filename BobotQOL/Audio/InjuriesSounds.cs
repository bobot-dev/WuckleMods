using System;
using BepInEx.Configuration;
using BobotQOL.Information;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BobotQOL.Audio;

public class InjuriesSounds
{
    public static ConfigEntry<bool> enabled;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Audio", "Disable Broken Leg Walk Sounds", false, "Disables the walk sfx from survial mode leg injuries.");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(InjuriesSounds));
    }
    
    [HarmonyPatch(typeof(PerkModule_PlayerAudioOverride), nameof(PerkModule_PlayerAudioOverride.Initialize)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void PerkModule_PlayerAudioOverrideInitialize(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
        
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchCallOrCallvirt<ENT_Player>(nameof(ENT_Player.GetPlayer)),
                    x => x.MatchLdfld<ENT_Player>(nameof(ENT_Player.clipHandler))
                ))
            {
                throw new Exception("IL Error: \"clipHandler\" TryGotoNext has failed!");
            }

            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<PerkModule_PlayerAudioOverride, bool>>(self =>
            {
                if (self.perk && self.perk.id.StartsWith("Perk_Injury") && self.perk.id == "Perk_Injury_FracturedLeg" || self.perk.id == "Perk_Injury_Crashlanding")
                {
                    return true;
                }
                return false;
            });
            c.Emit(OpCodes.Brtrue, label);
        
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCallOrCallvirt<UT_AudioClipHandler>(nameof(UT_AudioClipHandler.AddOverride))))
            {
                Plugin.Logger.LogError("IL Error: \"UT_AudioClipHandler.AddOverride\" TryGotoNext has failed!");
                return;
            }
            c.MarkLabel(label);
        }
        catch (Exception e)
        {
            Plugin.Logger.LogError(e);
            throw;
        }
    }
}
