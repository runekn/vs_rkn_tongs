using System;
using System.Collections.Generic;
using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.Common;

namespace rknTongs.Patches;

/**
 * Hot items always go to active hotslot
 */
[HarmonyPatch(typeof(PlayerInventoryManager), "GetBestSuitedSlot", typeof(ItemSlot), typeof(bool), typeof(ItemStackMoveOperation), typeof(List<ItemSlot>))]
public class PlayerInventoryManagerPatch
{
    static bool Prefix(ItemSlot sourceSlot, bool onlyPlayerInventory, ItemStackMoveOperation op, List<ItemSlot> skipSlots, ref ItemSlot __result, PlayerInventoryManager __instance)
    {
        if (sourceSlot.Itemstack!.Collectible.GetTemperature(__instance.player.Entity.World, sourceSlot.Itemstack) > (double)GlobalConstants.TooHotToTouchTemperature)
        {
            __result = __instance.ActiveHotbarSlot;
            return false;
        }
        return true;
    }
}