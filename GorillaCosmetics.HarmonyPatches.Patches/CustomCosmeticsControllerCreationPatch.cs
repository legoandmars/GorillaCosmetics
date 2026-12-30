using System.Threading.Tasks;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(VRRig))]
[HarmonyPatch("SharedStart", MethodType.Normal)]
internal class CustomCosmeticsControllerCreationPatch
{
	internal static async void Postfix(VRRig __instance)
	{
		await Task.Delay(400);
		Plugin.Log("GorillaCosmetics: Creating CustomCosmeticsController for " + (__instance.Creator?.NickName ?? "SELF"));
		if (__instance.GetComponent<CustomCosmeticsController>() == null)
		{
			__instance.gameObject.AddComponent<CustomCosmeticsController>();
		}
	}
}
