using System.Reflection;
using HarmonyLib;

namespace GorillaCosmetics.HarmonyPatches;

public class GorillaCosmeticsPatches
{
	private static Harmony instance;

	public const string InstanceId = "org.legoandmars.gorillatag.gorillacosmetics";

	public static bool IsPatched { get; private set; }

	internal static void ApplyHarmonyPatches()
	{
		if (!IsPatched)
		{
			if (instance == null)
			{
				instance = new Harmony("org.legoandmars.gorillatag.gorillacosmetics");
			}
			instance.PatchAll(Assembly.GetExecutingAssembly());
			IsPatched = true;
		}
	}

	internal static void RemoveHarmonyPatches()
	{
		if (instance != null && IsPatched)
		{
			instance.UnpatchSelf();
			IsPatched = false;
		}
	}
}
