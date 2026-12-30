using GorillaCosmetics.Data;
using GorillaNetworking;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GorillaCosmetics;

public class CustomCosmeticsController : MonoBehaviourPunCallbacks, ICustomCosmeticsController
{
	private GameObject currentHatObject;

	private Material defaultMaterial;

	private VRRig rig;

	private Player currentPlayer;

	public int MatIndex { get; private set; }

	public GorillaHat CurrentHat { get; private set; }

	public GorillaMaterial CurrentMaterial { get; private set; }

	private void Start()
	{
		rig = GetComponent<VRRig>();
		Material[] materialsToChangeTo = rig.materialsToChangeTo;
		rig.materialsToChangeTo = new Material[materialsToChangeTo.Length + 1];
		for (int i = 0; i < materialsToChangeTo.Length; i++)
		{
			rig.materialsToChangeTo[i] = materialsToChangeTo[i];
		}
		MatIndex = rig.materialsToChangeTo.Length - 1;
		defaultMaterial = rig.materialsToChangeTo[0];
		rig.materialsToChangeTo[MatIndex] = materialsToChangeTo[0];
		currentPlayer = rig.Creator != null ? PhotonNetwork.CurrentRoom?.GetPlayer(rig.Creator.ActorNumber) : null;
		if (currentPlayer != null)
		{
			Plugin.CosmeticsNetworker.OnPlayerPropertiesUpdate(currentPlayer, currentPlayer.CustomProperties);
		}
	}

	private string GetPlayerName()
	{
		if (rig == null)
		{
			return "Unknown";
		}
		if (rig.playerText1 != null && !string.IsNullOrEmpty(rig.playerText1.text))
		{
			return rig.playerText1.text;
		}
		return rig.playerNameVisible ?? "Player";
	}

	public void SetHat(GorillaHat hat)
	{
		if (hat == null)
		{
			ResetHat();
			return;
		}
		Plugin.Log("Player: " + GetPlayerName() + " switching hat from " + CurrentHat?.Descriptor?.Name + " to " + hat?.Descriptor?.Name);
		CurrentHat = hat;
		if (currentHatObject != null)
		{
			Object.Destroy(currentHatObject);
		}
		currentHatObject = hat.GetAsset();
		currentHatObject.transform.SetParent(rig.head.rigTarget);
		currentHatObject.transform.localScale = Vector3.one * 0.25f;
		currentHatObject.transform.localPosition = new Vector3(0f, 0.365f, 0.04f);
		currentHatObject.transform.localRotation = Quaternion.Euler(0f, 90f, 10f);
	}

	public void ResetHat()
	{
		Plugin.Log("Player: " + GetPlayerName() + " resetting hat");
		if (currentHatObject != null)
		{
			Object.Destroy(currentHatObject);
			currentHatObject = null;
		}
		CurrentHat = null;
	}

	public void SetMaterial(GorillaMaterial material)
	{
		if (material == null)
		{
			ResetMaterial();
			return;
		}
		Plugin.Log("Player: " + GetPlayerName() + " switching material from " + CurrentMaterial?.Descriptor?.Name + " to " + material?.Descriptor?.Name);
		CurrentMaterial = material;
		SetVRRigMaterial(material.GetMaterial());
	}

	public void ResetMaterial()
	{
		Plugin.Log("Player: " + GetPlayerName() + " resetting material");
		CurrentMaterial = null;
		if (defaultMaterial != null)
		{
			SetVRRigMaterial(defaultMaterial);
		}
	}

	public void SetColor(float red, float green, float blue)
	{
		if (rig == null)
		{
			return;
		}
		Plugin.Log($"Player: {GetPlayerName()} changing color to {red}, {green}, {blue}");
		Color color = new Color(red, green, blue);
		defaultMaterial.color = color;
		if (CurrentMaterial != null)
		{
			Material material = rig.materialsToChangeTo[MatIndex];
			if (material != null && CurrentMaterial.Descriptor.CustomColors)
			{
				if (material.HasProperty("_Color"))
				{
					material.color = color;
				}
				if (material.HasProperty("_BaseColor"))
				{
					material.SetColor("_BaseColor", color);
				}
				ApplyMaterialToRenderers(material);
			}
		}
	}

	public void ApplyCurrentMaterial()
	{
		if (rig == null || CurrentMaterial == null || MatIndex < 0 || MatIndex >= rig.materialsToChangeTo.Length)
		{
			return;
		}
		ApplyMaterialToRenderers(rig.materialsToChangeTo[MatIndex]);
	}

	private void ApplyMaterialToRenderers(Material mat)
	{
		if (rig == null)
		{
			return;
		}
		if (rig.bodyRenderer != null)
		{
			if (mat != null)
			{
				rig.bodyRenderer.SetSkinMaterials(mat, null, true);
				var tr = Traverse.Create(rig.bodyRenderer);
				SkinnedMeshRenderer bodyDefault = tr.Field("bodyDefault").GetValue<SkinnedMeshRenderer>();
				SkinnedMeshRenderer bodyNoHead = tr.Field("bodyNoHead").GetValue<SkinnedMeshRenderer>();
				if (bodyDefault != null) bodyDefault.sharedMaterial = mat;
				if (bodyNoHead != null) bodyNoHead.sharedMaterial = mat;
			}
			else
			{
				rig.bodyRenderer.SetSkinMaterials(null, null, false);
				rig.bodyRenderer.ResetBodyMaterial();
			}
		}
		if (mat != null && rig.mainSkin != null)
		{
			rig.mainSkin.sharedMaterial = mat;
		}
	}

	private void SetVRRigMaterial(Material material)
	{
		rig.materialsToChangeTo[MatIndex] = material;
		if (rig.setMatIndex == 0)
		{
			rig.ChangeMaterialLocal(0);
			ApplyMaterialToRenderers(CurrentMaterial != null ? material : null);
		}
		rig.InitializeNoobMaterialLocal(defaultMaterial.color.r, defaultMaterial.color.g, defaultMaterial.color.b);
	}

	public override void OnLeftRoom()
	{
		base.OnLeftRoom();
		if (currentPlayer != null && !currentPlayer.IsLocal)
		{
			ResetHat();
			ResetMaterial();
		}
	}

	public override void OnPlayerLeftRoom(Player otherPlayer)
	{
		base.OnPlayerLeftRoom(otherPlayer);
		if (otherPlayer == currentPlayer)
		{
			ResetHat();
			ResetMaterial();
		}
	}
}
