using GorillaNetworking;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(GorillaTagger))]
[HarmonyPatch("UpdateColor", MethodType.Normal)]
internal class UpdateColorPatch
{
	internal static bool Prefix(GorillaTagger __instance, ref float red, ref float green, ref float blue)
	{
		__instance.offlineVRRig.InitializeNoobMaterialLocal(red, green, blue);
		__instance.offlineVRRig.ChangeMaterialLocal(0);
		return false;
	}
}
