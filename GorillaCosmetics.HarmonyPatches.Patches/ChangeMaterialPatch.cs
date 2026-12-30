using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches.Patches;

[HarmonyPatch(typeof(VRRig))]
[HarmonyPatch("ChangeMaterialLocal", MethodType.Normal)]
internal class ChangeMaterialPatch
{
	internal static void Prefix(VRRig __instance, out bool __state, ref int materialIndex)
	{
		bool flag = false;
		ICustomCosmeticsController component = __instance.gameObject.GetComponent<ICustomCosmeticsController>();
		if (component != null && materialIndex == 0)
		{
			flag = true;
			materialIndex = component.MatIndex;
		}
		__state = flag;
	}

	internal static void Postfix(VRRig __instance, in bool __state)
	{
		if (__state)
		{
			__instance.setMatIndex = 0;
			ICustomCosmeticsController component = __instance.gameObject.GetComponent<ICustomCosmeticsController>();
			if (component is CustomCosmeticsController ccc && ccc.CurrentMaterial != null)
			{
				ccc.ApplyCurrentMaterial();
			}
		}
		else
		{
			__instance.bodyRenderer?.SetSkinMaterials(null, null, false);
		}
	}
}
