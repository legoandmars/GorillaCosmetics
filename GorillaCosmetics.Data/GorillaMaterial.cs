using System;
using GorillaCosmetics.Utils;
using UnityEngine;

namespace GorillaCosmetics.Data;

public class GorillaMaterial : IAsset
{
	private Material material;

	public string FileName { get; }

	public AssetBundle AssetBundle { get; }

	public CosmeticDescriptor Descriptor { get; }

	public GorillaMaterial(string path)
	{
		if (path != "Default")
		{
			try
			{
				FileName = path;
				(AssetBundle, PackageJSON) tuple = PackageUtils.AssetBundleAndJSONFromPackage(FileName);
				AssetBundle = tuple.Item1;
				PackageJSON item = tuple.Item2;
				GameObject gameObject = AssetBundle.LoadAsset<GameObject>("_Material");
				material = UnityEngine.Object.Instantiate(gameObject.GetComponent<Renderer>().sharedMaterial);
				PackageUtils.UpgradeMaterialForURP(material);
				Descriptor = PackageUtils.ConvertJsonToDescriptor(item);
				AssetBundle.Unload(false);
				return;
			}
			catch (Exception message)
			{
				Debug.Log(message);
				throw new Exception("Loading material at " + path + " failed.");
			}
		}
		Descriptor = new CosmeticDescriptor();
		Descriptor.Name = "Default";
		Descriptor.CustomColors = true;
		material = Resources.Load<Material>("objects/treeroom/materials/lightfur");
	}

	public Material GetMaterial()
	{
		return UnityEngine.Object.Instantiate(material);
	}

	public GameObject GetPreviewOrb(Transform parent)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		gameObject.layer = 18;
		gameObject.transform.SetParent(parent);
		gameObject.transform.localPosition = Constants.PreviewOrbLocalPosition;
		gameObject.transform.rotation = Constants.PreviewOrbRotation;
		gameObject.transform.localScale = Constants.PreviewOrbLocalScale;
		gameObject.GetComponent<Renderer>().material = material;
		return gameObject;
	}
}
