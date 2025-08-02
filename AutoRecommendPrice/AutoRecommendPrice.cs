using MelonLoader;
using HarmonyPatch = HarmonyLib.HarmonyPatch;
using Object = UnityEngine.Object;

[assembly: MelonInfo(typeof(AutoRecommendPrice.Mod), "AutoRecommendPriceSet", "1.0.0", "robbmanes", null)]
[assembly: MelonGame("Alcedo Games", "Old Market Simulator")]

namespace AutoRecommendPrice
{
    public class Mod : MelonMod
    {
        public static Unity.Netcode.NetworkBehaviour localNetworkBehaviour = null;
        public static GameManager gameManager = null;
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("Old Market Simulator price changer mod is now initialized.");
        }
    }

    [HarmonyPatch(typeof(Item), "OnDayChanged")]
    public static class OnDayChanged_Patch
    {
        public static void Postfix(Item __instance)
        {
            int newPrice;
            if (Mod.localNetworkBehaviour == null)
            {
                Mod.localNetworkBehaviour = Object.FindObjectsOfType<Unity.Netcode.NetworkBehaviour>()[0];
            }
            if (Mod.gameManager == null)
            {
                Mod.gameManager = Object.FindObjectsOfType<GameManager>()[0];
            }
            if (Mod.localNetworkBehaviour.IsServer)
            {
                ProductSO productSO = __instance.itemSO as ProductSO;
                newPrice = Mod.gameManager.GetRecommendedPrice(productSO);
                Mod.gameManager.UpdatePriceServerRpc(productSO.id, newPrice);
                MelonLogger.Msg($"Updated price of item \"{productSO.name}\" to {newPrice})");
            }

        }
    }
}