using UnityEngine;
using UnityEngine.Events;

namespace GorillaCosmetics.UI;

public class BaseCosmeticButton : GorillaPressableButton
{
	protected GorillaPressableButton originalButton;

	protected HeadModel controlledModel;

	public void Initialize(GorillaPressableButton original, HeadModel headModel)
	{
		originalButton = original;
		controlledModel = headModel;
		if (originalButton != null)
		{
			originalButton.enabled = false;
			pressedMaterial = originalButton.pressedMaterial;
			unpressedMaterial = originalButton.unpressedMaterial;
			buttonRenderer = originalButton.buttonRenderer;
			debounceTime = originalButton.debounceTime;
			offText = originalButton.offText;
			onText = originalButton.onText;
			myText = originalButton.myText;
			myTmpText = originalButton.myTmpText;
		}
		if (controlledModel != null)
		{
			foreach (Transform item in controlledModel.transform)
			{
				item.gameObject.SetActive(value: false);
			}
		}
		onPressButton = new UnityEvent();
	}

	public void Awake()
	{
		onPressButton = new UnityEvent();
	}

	public void OnDestroy()
	{
		if (myText != null) myText.text = offText;
		if (myTmpText != null) myTmpText.text = offText;
		if (originalButton != null)
		{
			originalButton.enabled = true;
		}
		if (controlledModel != null)
		{
			foreach (Transform item in controlledModel.transform)
			{
				if (!item.name.ToLower().Contains("coming soon"))
				{
					item.gameObject.SetActive(value: true);
				}
			}
		}
	}
}
