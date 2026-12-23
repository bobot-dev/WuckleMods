using System;
using BepInEx.Configuration;
using BobotQOL.Information;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BobotQOL.Audio;

public class TinnitusSounds
{
    public static ConfigEntry<bool> enabled;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Audio", "Disable Tinnitus Sounds", false, "Disables the Tinnitus sfx from scissors and survival mode injuries.");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(TinnitusSounds));
    }
    
    [HarmonyPatch(typeof(PerkModule_DamagePlayerOnAction), nameof(PerkModule_DamagePlayerOnAction.Damage), new Type[0]), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void PerkModule_DamagePlayerOnActionDamageIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
        
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<PerkModule_DamagePlayerOnAction>(nameof(PerkModule_DamagePlayerOnAction.damageAudioClips))
                ))
            {
                throw new Exception("IL Error: \"damageAudioClips\" TryGotoNext has failed!");
            }

            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<PerkModule_DamagePlayerOnAction, bool>>(self =>
            {
                if (self.perk && self.perk.id.StartsWith("Perk_Injury") && self.perk.id == "Perk_Injury_Crashlanding" || self.perk.id == "Perk_Injury_FracturedLeg" || self.perk.id == "Perk_Injury_ShatteredArm_Left" || 
                    self.perk.id == "Perk_Injury_ShatteredArm_Right" || self.perk.id == "Perk_Injury_ShatteredArm_Right")
                {
                    return true;
                }
                return false;
            });
            c.Emit(OpCodes.Brtrue, label);
        
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCall<AudioManager>(nameof(AudioManager.PlaySound))))
            {
                Plugin.Logger.LogError("IL Error: \"AudioManager.PlaySound\" TryGotoNext has failed!");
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
        
        
    [HarmonyPatch(typeof(HandItem_Scissors), nameof(HandItem_Scissors.CutOtherHand)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void HandItem_ScissorsCutOtherHandIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();

            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<HandItem_Melee>(nameof(HandItem_Melee.aud))
                ))
            {
                throw new Exception("IL Error: \"handSliceOffSound\" TryGotoNext has failed!");
            }
            
            c.Emit(OpCodes.Br, label);
        
            if (!c.TryGotoNext(MoveType.After, x => x.MatchCallOrCallvirt<UT_AudioClipHandler>(nameof(UT_AudioClipHandler.PlaySound))))
            {
                throw new Exception("IL Error: \"UT_AudioClipHandler.PlaySound\" TryGotoNext has failed!");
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
