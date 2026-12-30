using System.Linq;
using UnityEngine.Events;

namespace GorillaCosmetics.UI;

public class PageButton : GorillaPressableButton
{
	private GorillaPressableButton originalButton;

	public bool Forward { get; set; } = true;

	public void Awake()
	{
		originalButton = GetComponents<GorillaPressableButton>().FirstOrDefault((GorillaPressableButton b) => b != this);
		if (originalButton != null)
		{
			originalButton.enabled = false;
			pressedMaterial = originalButton.pressedMaterial;
			unpressedMaterial = originalButton.unpressedMaterial;
			buttonRenderer = originalButton.buttonRenderer;
			debounceTime = originalButton.debounceTime;
			myText = originalButton.myText;
			myTmpText = originalButton.myTmpText;
		}
		onPressButton = new UnityEvent();
	}

	public void OnDestroy()
	{
		if (originalButton != null)
		{
			originalButton.enabled = true;
		}
	}

	public override void ButtonActivation()
	{
		base.ButtonActivation();
		if (Forward)
		{
			Plugin.SelectionManager.NextPage();
		}
		else
		{
			Plugin.SelectionManager.PreviousPage();
		}
	}
}
