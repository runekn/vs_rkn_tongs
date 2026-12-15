using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.Client.NoObf;

namespace rknTongs;

public class RknTongsModSystem : ModSystem
{
    private Harmony? harmony;
    private ICoreClientAPI capi;
    
    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        harmony = new Harmony(Mod.Info.ModID);
        harmony.PatchAll();
    }

    public override void StartClientSide(ICoreClientAPI api)
    {
        base.StartClientSide(api);
        capi = api;
        capi.Event.BeforeActiveSlotChanged += BeforeActiveSlotChanged;
    }

    /*
     * Prevents player from changing hotslot if holding a hot item.
     */
    private EnumHandling BeforeActiveSlotChanged(ActiveSlotChangeEventArgs args)
    {
        if (capi.World.Player.WorldData.CurrentGameMode != EnumGameMode.Survival)
        {
            return EnumHandling.Handled; 
        }
        ItemStack? stack = capi.World.Player.InventoryManager.GetHotbarItemstack(args.FromSlot);
        if (stack?.Collectible.GetTemperature(capi.World, stack) > (double)GlobalConstants.TooHotToTouchTemperature)
        {
            return EnumHandling.PreventDefault;
        }
        return EnumHandling.Handled;
    }

    public override void Dispose()
    {
        harmony?.UnpatchAll(Mod.Info.ModID);
    }
}
