using GorillaCosmetics.UI;
using GorillaNetworking;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(CosmeticsController))]
[HarmonyPatch("PressWardrobeFunctionButton", MethodType.Normal)]
internal class WardrobeFunctionButtonPatch
{
	internal static bool Prefix()
	{
		return !ToggleEnableButton.isEnabled;
	}
}
