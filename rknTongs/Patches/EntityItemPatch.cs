using HarmonyLib;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;

namespace rknTongs.Patches;

/**
 * Prevent auto-picking up hot items if not protected
 */
[HarmonyPatch(typeof(EntityItem), "CanCollect")]
public class EntityItemPatch
{
    static bool Prefix(Entity byEntity, ref bool __result, EntityItem __instance)
    {
        ItemStack stack = __instance.OnCollected(byEntity);
        if (byEntity is EntityPlayer ep && ShouldBlock(stack, ep.Player.InventoryManager, __instance.World))
        {
            __result = false;
            return false;
        }
        return true;
    }

    private static bool ShouldBlock(ItemStack stack, IPlayerInventoryManager invManager, IWorldAccessor world)
    {
        ItemSlot? leftHandItemSlot = invManager.OffhandHotbarSlot;
        bool tongs = leftHandItemSlot?.Itemstack?.Collectible.Attributes?.IsTrue("heatResistant") ?? false;
        return stack.Collectible.GetTemperature(world, stack) > (double)GlobalConstants.TooHotToTouchTemperature
               && !tongs;
    }
}