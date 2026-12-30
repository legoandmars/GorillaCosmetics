using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace GorillaCosmetics.UI;

public class ToggleEnableButton : GorillaPressableButton
{
	private bool sendButton = false;

	public static bool isEnabled;

	public void Awake()
	{
		GorillaPressableButton component = GetComponents<GorillaPressableButton>().FirstOrDefault((GorillaPressableButton b) => b != this);
		if (component != null)
		{
			pressedMaterial = component.pressedMaterial;
			unpressedMaterial = component.unpressedMaterial;
			buttonRenderer = component.buttonRenderer;
			debounceTime = component.debounceTime;
			myText = component.myText;
			myTmpText = component.myTmpText;
			Object.Destroy(component);
		}
		offText = "CUSTOM";
		onText = "CUSTOM";
		if (myText != null) myText.text = "CUSTOM";
		if (myTmpText != null) myTmpText.text = "CUSTOM";
		onPressButton = new UnityEvent();
	}

	public void Update()
	{
		if (sendButton)
		{
			sendButton = false;
			if (isOn)
			{
				Plugin.SelectionManager.Enable();
				isEnabled = true;
			}
			else
			{
				Plugin.SelectionManager.Disable();
				isEnabled = false;
			}
		}
	}

	public override void ButtonActivation()
	{
		base.ButtonActivation();
		sendButton = true;
		isOn = !isOn;
		UpdateColor();
	}
}
