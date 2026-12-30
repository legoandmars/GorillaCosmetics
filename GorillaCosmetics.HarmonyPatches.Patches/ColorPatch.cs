using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(VRRig))]
[HarmonyPatch("SetColor", MethodType.Normal)]
[HarmonyWrapSafe]
internal class ColorPatch
{
	internal static bool Prefix(VRRig __instance, Color color)
	{
		ICustomCosmeticsController customCosmeticsController = __instance.gameObject.GetComponent<ICustomCosmeticsController>();
		if (customCosmeticsController == null)
		{
			customCosmeticsController = __instance.gameObject.AddComponent<CustomCosmeticsController>();
		}
		customCosmeticsController.SetColor(color.r, color.g, color.b);
		return true;
	}
}
