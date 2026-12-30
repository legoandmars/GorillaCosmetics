using System;
using GorillaCosmetics.Utils;
using UnityEngine;

namespace GorillaCosmetics.Data;

public class GorillaHat : IAsset
{
	private AssetBundle assetBundle;

	private GameObject assetTemplate;

	public string FileName { get; }

	public CosmeticDescriptor Descriptor { get; }

	public GorillaHat(string path)
	{
		if (path != "Default")
		{
			try
			{
				FileName = path;
				(AssetBundle, PackageJSON) tuple = PackageUtils.AssetBundleAndJSONFromPackage(FileName);
				assetBundle = tuple.Item1;
				PackageJSON item = tuple.Item2;
				assetTemplate = assetBundle.LoadAsset<GameObject>("_Hat");
				PackageUtils.UpgradeMaterialsForURP(assetTemplate);
				Collider[] componentsInChildren = assetTemplate.GetComponentsInChildren<Collider>();
				foreach (Collider collider in componentsInChildren)
				{
					collider.enabled = false;
				}
				assetTemplate.SetActive(value: false);
				Descriptor = PackageUtils.ConvertJsonToDescriptor(item);
				assetBundle.Unload(false);
				assetBundle = null;
				return;
			}
			catch (Exception message)
			{
				Debug.LogError(message);
				throw new Exception("Loading hat at " + path + " failed.");
			}
		}
		Descriptor = new CosmeticDescriptor();
		Descriptor.Name = "Default";
		assetTemplate = null;
	}

	public GameObject GetAsset()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(assetTemplate);
		gameObject.SetActive(value: true);
		return gameObject;
	}

	public GameObject GetCleanAsset()
	{
		GameObject gameObject = GetAsset();
		DestroyComponent<Light>();
		DestroyComponent<Camera>();
		DestroyComponent<AudioSource>();
		DestroyComponent<ParticleSystem>();
		return gameObject;
		void DestroyComponent<T>() where T : Component
		{
			T[] componentsInChildren = gameObject.GetComponentsInChildren<T>();
			T[] array = componentsInChildren;
			foreach (T obj in array)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
	}
}
