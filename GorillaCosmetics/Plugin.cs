using System;
using BepInEx;
using GorillaCosmetics.HarmonyPatches;
using GorillaCosmetics.UI;
using UnityEngine;

namespace GorillaCosmetics;

[BepInPlugin("org.legoandmars.gorillatag.gorillacosmetics", "Gorilla Cosmetics", "3.0.2")]
public class Plugin : BaseUnityPlugin
{
	public static IAssetLoader AssetLoader { get; private set; }

	public static ISelectionManager SelectionManager { get; private set; }

	public static ICosmeticsNetworker CosmeticsNetworker { get; private set; }

	private void Awake()
	{
		GorillaTagger.OnPlayerSpawned(() => OnGameInitialized(this, EventArgs.Empty));
		try
		{
			GorillaCosmeticsPatches.ApplyHarmonyPatches();
		}
		catch (Exception ex)
		{
			Debug.LogError("GorillaCosmetics: Failed to apply Harmony patches: " + ex);
		}
	}

	private void OnGameInitialized(object sender, EventArgs e)
	{
		AssetLoader = new AssetLoader();
		SelectionManager = new SelectionManager();
		CosmeticsNetworker = base.gameObject.AddComponent<CosmeticsNetworker>();
	}

	public static void Log(object message)
	{
		Debug.Log(message);
	}

	private void OnGUI()
	{
		if (SelectionManager == null)
		{
			return;
		}
		int y = 50;
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Next Page"))
		{
			SelectionManager.NextPage();
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Previous Page"))
		{
			SelectionManager.PreviousPage();
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Hats"))
		{
			SelectionManager.SetView(ISelectionManager.SelectionView.Hat);
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Materials"))
		{
			SelectionManager.SetView(ISelectionManager.SelectionView.Material);
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Enable"))
		{
			SelectionManager.Enable();
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Disable"))
		{
			SelectionManager.Disable();
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Button 1"))
		{
			PressButton(0);
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Button 2"))
		{
			PressButton(1);
		}
		if (GUI.Button(new Rect(20f, GetY(), 100f, 20f), "Button 3"))
		{
			PressButton(2);
		}
		int GetY()
		{
			return y += 20;
		}
		static void PressButton(int x)
		{
			SelectionManager selectionManager = SelectionManager as SelectionManager;
			if (selectionManager == null)
			{
				return;
			}
			if (selectionManager.hatButtons != null && selectionManager.hatButtons.Count > x)
			{
				selectionManager.hatButtons[x].ButtonActivation();
			}
			else if (selectionManager.materialButtons != null && selectionManager.materialButtons.Count > x)
			{
				selectionManager.materialButtons[x].ButtonActivation();
			}
		}
	}
}
