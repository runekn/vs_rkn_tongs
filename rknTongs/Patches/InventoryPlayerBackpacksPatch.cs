using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.Common;

namespace rknTongs.Patches;

/**
 * Always drop hot items, even if not 
 */
[HarmonyPatch(typeof(InventoryPlayerBackpacks), "OnItemSlotModified")]
public class InventoryPlayerBackpacksPatch
{
    static bool Prefix(ItemSlot slot, InventoryPlayerBackpacks __instance)
    {
        // TODO: Will not drop as long as you have tongs equipped, even if slot is not the active slot.
        __instance.DropSlotIfHot(slot, __instance.Player);
        return true;
    }
}