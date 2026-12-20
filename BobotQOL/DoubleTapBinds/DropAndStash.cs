using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using TMPro;
using UnityEngine;

namespace BobotQOL.DoubleTapBinds;

public class DropAndStash
{
    public static ConfigEntry<bool> doubleTapDrop;
    public static ConfigEntry<float> doubleTapDropDelay;
    
    public static ConfigEntry<bool> doubleTapStash;
    public static ConfigEntry<float> doubleTapStashDelay;


    static Dictionary<string, float> _stashTimers = new Dictionary<string, float>();

    public static void Init(ConfigFile config)
    {
        doubleTapStash = config.Bind("Double Tap Inputs", "Double Tap to Pocket", false, "Makes pocketing an input require 2 quick inputs.");
        doubleTapStashDelay = config.Bind("Double Tap Inputs", "Double Tap to Pocket Delay", 0.5f, "Delay.");
        
        doubleTapDrop = config.Bind("Double Tap Inputs", "Double Tap to Drop", false, "Makes dropping an input require 2 quick inputs.");
        doubleTapDropDelay = config.Bind("Double Tap Inputs", "Double Tap to Drop Delay", 0.5f, "Delay.");
        

        Plugin.harmony.PatchAll(typeof(DropAndStash));
    }

    [HarmonyPatch(typeof(Inventory), nameof(Inventory.Update)), HarmonyPrefix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void InventoryUpdate(Inventory __instance)
    {
        foreach (var pocket in __instance.pockets)
        {
            if (_stashTimers.ContainsKey(pocket.key) && _stashTimers[pocket.key] > 0)
            {
                _stashTimers[pocket.key] -= Time.deltaTime;
            }
        }
        
        foreach (var hand in __instance.player.hands)
        {
            if (_stashTimers.ContainsKey(hand.throwButton) && _stashTimers[hand.throwButton] > 0)
            {
                _stashTimers[hand.throwButton] -= Time.deltaTime;
            }
        }
    }
    
    [HarmonyPatch(typeof(ENT_Player), nameof(ENT_Player.InteractCheck)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void ENT_PlayerInteractCheckIL(ILContext il)
    {
        var c = new ILCursor(il);
        ILLabel label = null;
        var handIndex = -1;

        for (int i = 0; i < 2; i++)
        {
            if (!c.TryGotoNext(MoveType.After,
                    x => x.MatchLdloc(out handIndex),
                    x => x.MatchLdfld<ENT_Player.Hand>(nameof(ENT_Player.Hand.throwButton)),
                    x => x.MatchCallOrCallvirt<InputManager>(nameof(InputManager.GetButton)),
                    x => x.MatchCallOrCallvirt<InputManager.ButtonInput>("get_Down"),
                    x => x.MatchBrfalse(out label)
                ))
            {
                Plugin.Logger.LogError("IL Error: \"InputManager.GetButton(hand.throwButton).Down\" TryGotoNext has failed!");
            }
        
            c.Emit(OpCodes.Ldloc, handIndex);
            c.EmitDelegate<Func<ENT_Player.Hand, bool>>((hand) =>
            {
                if (!doubleTapDrop.Value)
                    return true;

                if (_stashTimers.TryGetValue(hand.throwButton, out float delay))
                {
                    if (delay > 0)
                        return true;
                
                    _stashTimers[hand.throwButton] = doubleTapDropDelay.Value;
                    return false;
                }

                _stashTimers.Add(hand.throwButton, doubleTapDropDelay.Value);
                return false;
            });
            c.Emit(OpCodes.Brfalse, label);
        }
    }
    
    
    [HarmonyPatch(typeof(Inventory), nameof(Inventory.Update)), HarmonyILManipulator, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void InventoryUpdateIL(ILContext il)
    {
        var c = new ILCursor(il);
        ILLabel label = null;
        var pocketIndex = -1;
    
        if (!c.TryGotoNext(MoveType.After,
                x => x.MatchLdloc(out pocketIndex),
                x => x.MatchLdfld<Inventory.Pocket>(nameof(Inventory.Pocket.key)),
                x => x.MatchCallOrCallvirt<InputManager>(nameof(InputManager.GetButton)),
                x => x.MatchCallOrCallvirt<InputManager.ButtonInput>("get_Down"),
                x => x.MatchBrfalse(out label)
            ))
        {
            Plugin.Logger.LogError("IL Error: \"InputManager.GetButton(pocket.key).Down\" TryGotoNext has failed!");
        }

        c.Emit(OpCodes.Ldarg_0);
        c.Emit(OpCodes.Ldloc, pocketIndex);
        c.EmitDelegate<Func<Inventory, Inventory.Pocket, bool>>((self, pocket) =>
        {
            if (!doubleTapStash.Value || self.itemHands[pocket.targetHandID].currentItem == null)
                return true;

            if (_stashTimers.TryGetValue(pocket.key, out float delay))
            {
                if (delay > 0)
                    return true;
                
                
                _stashTimers[pocket.key] = doubleTapStashDelay.Value;
                return false;
            }

            _stashTimers.Add(pocket.key, doubleTapStashDelay.Value);
            return false;
        });
        c.Emit(OpCodes.Brfalse, label);
    }
}
