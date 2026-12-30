using System;
using GorillaCosmetics.Utils;
using GorillaNetworking;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(CosmeticsController))]
[HarmonyPatch("PressWardrobeItemButton", new Type[] { typeof(CosmeticsController.CosmeticItem), typeof(bool) })]
internal class WardrobeItemButtonPatch
{
	internal static void Postfix(CosmeticsController __instance, CosmeticsController.CosmeticItem item)
	{
		if (CosmeticItemUtils.ContainsHat(item))
		{
			Plugin.SelectionManager.ResetHat();
			__instance.UpdateShoppingCart();
		}
	}
}
