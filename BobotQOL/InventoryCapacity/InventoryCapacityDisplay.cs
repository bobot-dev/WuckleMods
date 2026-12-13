using BepInEx.Configuration;
using HarmonyLib;
using TMPro;

namespace BobotQOL.InventoryCapacity;

public class InventoryCapacityDisplay
{
    public static ConfigEntry<bool> enabled;
    
    public static void Init(ConfigFile config)
    {
        enabled = config.Bind("Inventory", "Capacity Display", true, "Displays how much weight you're carrying and how much you can carry before being affected by encumbrance. (Default: True)");
        
        if (enabled.Value)
            Plugin.harmony.PatchAll(typeof(InventoryCapacityDisplay));
    }
    
    
    [HarmonyPatch(typeof(Inventory), nameof(Inventory.Initialize)), HarmonyPostfix, HarmonyWrapSafe]
    // ReSharper disable once InconsistentNaming
    public static void InventoryInitialize(Inventory __instance)
    {
        var text = __instance.bagHandler.transform.Find("Inventory Text")?.Find("Inventory - Button Tooltip Text");
        
        if (text && !text.GetComponent<InventoryWeightText>() && text.TryGetComponent(out TextMeshPro tmp))
        {
            var display = text.gameObject.AddComponent<InventoryWeightText>();

            display.textMeshPro = tmp;
            display.inventory = __instance;
        }
    }
}
