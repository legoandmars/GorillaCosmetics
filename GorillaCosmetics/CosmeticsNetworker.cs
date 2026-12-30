using System;
using System.Linq;
using ExitGames.Client.Photon;
using GorillaCosmetics.Data;
using GorillaCosmetics.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace GorillaCosmetics;

public class CosmeticsNetworker : MonoBehaviourPunCallbacks, ICosmeticsNetworker
{
	private const string CustomHatKey = "GorillaCosmetics::CustomHat";

	private const string CustomMaterialKey = "GorillaCosmetics::Material";

	private void Start()
	{
		ISelectionManager selectionManager = Plugin.SelectionManager;
		selectionManager.OnCosmeticsUpdated = (Action)Delegate.Combine(selectionManager.OnCosmeticsUpdated, new Action(UpdatePlayerCosmetics));
	}

	public override void OnJoinedRoom()
	{
		UpdatePlayerCosmetics();
	}

	private void UpdatePlayerCosmetics()
	{
		if (PhotonNetwork.InRoom)
		{
			Hashtable hashtable = new Hashtable();
			hashtable.Add("GorillaCosmetics::CustomHat", Plugin.SelectionManager.CurrentHat?.Descriptor?.Name);
			hashtable.Add("GorillaCosmetics::Material", Plugin.SelectionManager.CurrentMaterial?.Descriptor?.Name);
			if (hashtable.Count > 0)
			{
				PhotonNetwork.LocalPlayer.SetCustomProperties(hashtable);
			}
		}
	}

	public override void OnPlayerPropertiesUpdate(Player targetPlayer, Hashtable changedProps)
	{
		try
		{
			base.OnPlayerPropertiesUpdate(targetPlayer, changedProps);
			if (targetPlayer == null)
			{
				return;
			}
			VRRig vRRig = VRRigCache.ActiveRigs?.FirstOrDefault(r => r != null && r.Creator != null && r.Creator.ActorNumber == targetPlayer.ActorNumber);
			if (vRRig == null && targetPlayer.IsLocal)
			{
				vRRig = VRRig.LocalRig != null ? VRRig.LocalRig : GorillaTagger.Instance?.offlineVRRig;
			}
			if (vRRig == null)
			{
				return;
			}
			ICustomCosmeticsController customCosmeticsController = vRRig.GetComponent<ICustomCosmeticsController>();
			if (customCosmeticsController == null)
			{
				customCosmeticsController = vRRig.gameObject.AddComponent<CustomCosmeticsController>();
			}
			if (changedProps.TryGetValue("GorillaCosmetics::CustomHat", out var value))
			{
				if (value is string)
				{
					Plugin.Log($"Player {targetPlayer.NickName} changed hat to {value}");
					GorillaHat asset = Plugin.AssetLoader.GetAsset<GorillaHat>(value as string);
					if (asset != null)
					{
						customCosmeticsController.SetHat(asset);
					}
					else
					{
						customCosmeticsController.ResetHat();
					}
				}
				else
				{
					customCosmeticsController.ResetHat();
				}
			}
			if (!changedProps.TryGetValue("GorillaCosmetics::Material", out var value2))
			{
				return;
			}
			if (value2 is string)
			{
				Plugin.Log($"Player {targetPlayer.NickName} changed material to {value2}");
				GorillaMaterial asset2 = Plugin.AssetLoader.GetAsset<GorillaMaterial>(value2 as string);
				if (asset2 != null)
				{
					customCosmeticsController.SetMaterial(asset2);
				}
				else
				{
					customCosmeticsController.ResetMaterial();
				}
			}
			else
			{
				customCosmeticsController.ResetMaterial();
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Error while updating player cosmetics for {targetPlayer.NickName}: {arg}");
		}
	}
}
