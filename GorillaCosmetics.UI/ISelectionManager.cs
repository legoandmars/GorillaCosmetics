using System;
using GorillaCosmetics.Data;

namespace GorillaCosmetics.UI;

public interface ISelectionManager
{
	public enum SelectionView
	{
		Hat,
		Material
	}

	Action OnCosmeticsUpdated { get; set; }

	GorillaHat CurrentHat { get; }

	GorillaMaterial CurrentMaterial { get; }

	void Enable();

	void Disable();

	void SetView(SelectionView view);

	void NextPage();

	void PreviousPage();

	void SetHat(GorillaHat hat);

	void ResetHat();

	void SetMaterial(GorillaMaterial material);

	void ResetMaterial();
}
