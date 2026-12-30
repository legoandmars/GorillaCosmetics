using GorillaCosmetics.Utils;
using GorillaNetworking;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(CosmeticsController))]
[HarmonyPatch("PressFittingRoomButton", MethodType.Normal)]
internal class FittingRoomButtonPressPatch
{
	internal static void Postfix(CosmeticsController __instance, FittingRoomButton pressedFittingRoomButton)
	{
		if (CosmeticItemUtils.ContainsHat(pressedFittingRoomButton.currentCosmeticItem))
		{
			Plugin.SelectionManager.ResetHat();
			__instance.UpdateShoppingCart();
		}
	}
}
