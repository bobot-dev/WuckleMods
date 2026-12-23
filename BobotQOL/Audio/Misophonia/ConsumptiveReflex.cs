using System;
using BepInEx.Configuration;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace BobotQOL.Audio.Misophonia;

public class ConsumptiveReflex
{
    public static ConfigEntry<bool> disableEatSound;

    public static void Init(ConfigFile config)
    {
        disableEatSound = config.Bind("Misophonia", "Disable Consumptive Reflex Eating Sounds", false, "Disables the sounds that play when Consumptive Reflex consumes an item.");
        
        if (disableEatSound.Value)
            Plugin.harmony.PatchAll(typeof(ConsumptiveReflex));
    }
    
    [HarmonyPatch(typeof(PerkModule_AutoConsumer), nameof(PerkModule_AutoConsumer.Consume)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void PerkModule_AutoConsumerConsumeIL(ILContext il)
    {
        try
        {
            var c = new ILCursor(il);
            var label = c.DefineLabel();
        
            if (!c.TryGotoNext(MoveType.Before,
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld<PerkModule_AutoConsumer>(nameof(PerkModule_AutoConsumer.consumeAudio)),
                    x => x.MatchLdarg(0)
                ))
            {
                throw new Exception("IL Error: \"consumeAudio\" TryGotoNext has failed!");
            }
        
            c.EmitDelegate(() => disableEatSound.Value);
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
}
