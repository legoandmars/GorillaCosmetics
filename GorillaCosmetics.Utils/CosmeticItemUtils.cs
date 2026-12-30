using System.Linq;
using GorillaNetworking;

namespace GorillaCosmetics.Utils;

public static class CosmeticItemUtils
{
	public static bool ContainsHat(CosmeticsController.CosmeticItem cosmeticItem)
	{
		return Plugin.SelectionManager.CurrentHat != null && (cosmeticItem.itemCategory == CosmeticsController.CosmeticCategory.Hat || (cosmeticItem.itemCategory == CosmeticsController.CosmeticCategory.Back && cosmeticItem.bundledItems.Any((string id) => CosmeticsController.instance.GetItemFromDict(id).itemCategory == CosmeticsController.CosmeticCategory.Back)));
	}
}
