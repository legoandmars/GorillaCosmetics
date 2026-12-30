using System;
using GorillaCosmetics.Data;
using UnityEngine;

namespace GorillaCosmetics.UI;

public class MaterialButton : BaseCosmeticButton
{
	private GameObject previewOrb;

	public GorillaMaterial Material { get; set; }

	public override void ButtonActivation()
	{
		base.ButtonActivation();
		if (Material != null)
		{
			if (Plugin.SelectionManager.CurrentMaterial == Material)
			{
				Plugin.SelectionManager.ResetMaterial();
			}
			else
			{
				Plugin.SelectionManager.SetMaterial(Material);
			}
		}
		else
		{
			Plugin.SelectionManager.ResetMaterial();
		}
	}

	private new void Awake()
	{
		base.Awake();
		ISelectionManager selectionManager = Plugin.SelectionManager;
		selectionManager.OnCosmeticsUpdated = (Action)Delegate.Combine(selectionManager.OnCosmeticsUpdated, new Action(UpdateButton));
	}

	public new void OnDestroy()
	{
		base.OnDestroy();
		if (Plugin.SelectionManager != null)
		{
			Plugin.SelectionManager.OnCosmeticsUpdated = (Action)Delegate.Remove(Plugin.SelectionManager.OnCosmeticsUpdated, new Action(UpdateButton));
		}
		if (previewOrb != null)
		{
			UnityEngine.Object.Destroy(previewOrb);
		}
	}

	public void SetMaterial(GorillaMaterial material)
	{
		Material = material;
		if (previewOrb != null)
		{
			UnityEngine.Object.Destroy(previewOrb);
			previewOrb = null;
		}
		if (Material != null && controlledModel != null)
		{
			previewOrb = Material.GetPreviewOrb(controlledModel.gameObject.transform);
		}
		UpdateButton();
	}

	private void UpdateButton()
	{
		bool isSelected = Material != null && Plugin.SelectionManager.CurrentMaterial == Material;
		string label = Material != null ? (Material.Descriptor?.Name ?? "MATERIAL").ToUpper() : "";
		if (myText != null) myText.text = label;
		if (myTmpText != null) myTmpText.text = label;
		if (buttonRenderer != null) buttonRenderer.material = isSelected ? pressedMaterial : unpressedMaterial;
	}
}
