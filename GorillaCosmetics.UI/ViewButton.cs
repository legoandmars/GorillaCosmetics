using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace GorillaCosmetics.UI;

public class ViewButton : GorillaPressableButton
{
	private ISelectionManager.SelectionView view;

	public float buttonFadeTime = 0.25f;

	private GorillaPressableButton originalButton;

	private bool sendPress = false;

	private string defaultText;

	private string defaultTmpText;

	private List<SpriteRenderer> hiddenSprites = new List<SpriteRenderer>();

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
		foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>(true))
		{
			if (sr != null && sr.enabled)
			{
				sr.enabled = false;
				hiddenSprites.Add(sr);
			}
		}
		if (originalButton is CosmeticCategoryButton catBtn)
		{
			var tr = Traverse.Create(catBtn);
			SpriteRenderer[] catIcons = new SpriteRenderer[]
			{
				tr.Field("equippedIcon").GetValue<SpriteRenderer>(),
				tr.Field("equippedLeftIcon").GetValue<SpriteRenderer>(),
				tr.Field("equippedRightIcon").GetValue<SpriteRenderer>()
			};
			foreach (SpriteRenderer sr in catIcons)
			{
				if (sr != null && sr.enabled && !hiddenSprites.Contains(sr))
				{
					sr.enabled = false;
					hiddenSprites.Add(sr);
				}
			}
		}
		defaultText = myText != null ? myText.text : null;
		defaultTmpText = myTmpText != null ? myTmpText.text : null;
		onPressButton = new UnityEvent();
	}

	public void OnDestroy()
	{
		if (originalButton != null)
		{
			originalButton.enabled = true;
		}
		foreach (SpriteRenderer sr in hiddenSprites)
		{
			if (sr != null)
			{
				sr.enabled = true;
			}
		}
		hiddenSprites.Clear();
		if (myText != null) myText.text = defaultText;
		if (myTmpText != null) myTmpText.text = defaultTmpText;
	}

	public void Update()
	{
		if (sendPress)
		{
			sendPress = false;
			Plugin.SelectionManager.SetView(view);
		}
	}

	public void SetView(ISelectionManager.SelectionView view)
	{
		this.view = view;
		string label = view == ISelectionManager.SelectionView.Hat ? "HATS" : "MATERIAL";
		if (myText != null)
		{
			myText.enabled = true;
			myText.text = label;
		}
		if (myTmpText != null)
		{
			myTmpText.enabled = true;
			myTmpText.text = label;
		}
	}

	public override void ButtonActivation()
	{
		base.ButtonActivation();
		sendPress = true;
		StartCoroutine(ButtonColorUpdate());
	}

	public override void UpdateColor()
	{
	}

	private IEnumerator ButtonColorUpdate()
	{
		try
		{
		}
		catch (Exception ex)
		{
			Exception e = ex;
			Debug.LogException(e);
		}
		buttonRenderer.material = pressedMaterial;
		yield return new WaitForSeconds(buttonFadeTime);
		buttonRenderer.material = unpressedMaterial;
	}
}
