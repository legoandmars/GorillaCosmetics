using System;
using GorillaCosmetics.Data;
using UnityEngine;

namespace GorillaCosmetics.UI;

public class HatButton : BaseCosmeticButton
{
	private GameObject previewHat;

	public GorillaHat Hat { get; private set; }

	public override void ButtonActivation()
	{
		base.ButtonActivation();
		if (Hat != null)
		{
			if (Plugin.SelectionManager.CurrentHat == Hat)
			{
				Plugin.SelectionManager.ResetHat();
			}
			else
			{
				Plugin.SelectionManager.SetHat(Hat);
			}
		}
		else
		{
			Plugin.SelectionManager.ResetHat();
		}
		UpdateButton();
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
		if (previewHat != null)
		{
			UnityEngine.Object.Destroy(previewHat);
		}
	}

	public void SetHat(GorillaHat hat)
	{
		Hat = hat;
		if (previewHat != null)
		{
			UnityEngine.Object.Destroy(previewHat);
			previewHat = null;
		}
		if (Hat != null && controlledModel != null)
		{
			previewHat = Hat.GetCleanAsset();
			previewHat.transform.parent = controlledModel.gameObject.transform;
			previewHat.transform.localPosition = Constants.PreviewHatLocalPosition;
			previewHat.transform.localRotation = Constants.PreviewHatLocalRotation;
			previewHat.transform.localScale = Constants.PreviewHatLocalScale;
		}
		UpdateButton();
	}

	private void UpdateButton()
	{
		bool isSelected = Hat != null && Plugin.SelectionManager.CurrentHat == Hat;
		string label = Hat != null ? (Hat.Descriptor?.Name ?? "HAT").ToUpper() : "";
		if (myText != null) myText.text = label;
		if (myTmpText != null) myTmpText.text = label;
		if (buttonRenderer != null) buttonRenderer.material = isSelected ? pressedMaterial : unpressedMaterial;
	}
}
