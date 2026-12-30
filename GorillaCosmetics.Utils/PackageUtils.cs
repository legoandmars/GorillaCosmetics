using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using GorillaCosmetics.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace GorillaCosmetics.Utils;

public static class PackageUtils
{
	public static (AssetBundle bundle, PackageJSON json) AssetBundleAndJSONFromPackage(string path)
	{
		AssetBundle item = null;
		PackageJSON packageJSON = null;
		using (ZipArchive zipArchive = ZipFile.OpenRead(path))
		{
			ZipArchiveEntry zipArchiveEntry = zipArchive.Entries.First((ZipArchiveEntry i) => i.Name == "package.json");
			if (zipArchiveEntry != null)
			{
				StreamReader streamReader = new StreamReader(zipArchiveEntry.Open(), Encoding.Default);
				string value = streamReader.ReadToEnd();
				packageJSON = JsonConvert.DeserializeObject<PackageJSON>(value);
			}
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				if (packageJSON != null && entry.Name == packageJSON.pcFileName)
				{
					using MemoryStream memoryStream = new MemoryStream();
					using Stream entryStream = entry.Open();
					entryStream.CopyTo(memoryStream);
					item = AssetBundle.LoadFromMemory(memoryStream.ToArray());
				}
			}
		}
		return (bundle: item, json: packageJSON);
	}

	public static AssetBundle AssetBundleFromPackage(string path)
	{
		return AssetBundleAndJSONFromPackage(path).bundle;
	}

	public static CosmeticDescriptor ConvertJsonToDescriptor(PackageJSON json)
	{
		CosmeticDescriptor cosmeticDescriptor = new CosmeticDescriptor();
		cosmeticDescriptor.Name = json.descriptor.objectName;
		cosmeticDescriptor.AuthorName = json.descriptor.author;
		cosmeticDescriptor.Description = json.descriptor.description;
		cosmeticDescriptor.CustomColors = json.config.customColors;
		cosmeticDescriptor.DisablePublicLobbies = json.config.disableInPublicLobbies;
		return cosmeticDescriptor;
	}

	public static void UpgradeMaterialsForURP(GameObject root)
	{
		if (root == null)
		{
			return;
		}
		foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				UpgradeMaterialForURP(sharedMaterials[i]);
			}
		}
	}

	public static void UpgradeMaterialForURP(Material mat)
	{
		if (mat == null)
		{
			return;
		}
		string shaderName = mat.shader != null ? mat.shader.name : "";
		bool needsUpgrade = mat.shader == null || !mat.shader.isSupported || shaderName == "Standard" || shaderName.StartsWith("Legacy Shaders") || shaderName.Contains("Error");
		if (!needsUpgrade)
		{
			return;
		}
		Shader urpShader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Simple Lit") ?? Shader.Find("GorillaTag/UberShader");
		if (urpShader == null)
		{
			return;
		}
		Texture mainTex = mat.HasProperty("_MainTex") ? mat.GetTexture("_MainTex") : null;
		Color col = mat.HasProperty("_Color") ? mat.GetColor("_Color") : Color.white;
		mat.shader = urpShader;
		if (mainTex != null && mat.HasProperty("_BaseMap"))
		{
			mat.SetTexture("_BaseMap", mainTex);
		}
		if (mat.HasProperty("_BaseColor"))
		{
			mat.SetColor("_BaseColor", col);
		}
		if (mainTex != null && mat.HasProperty("_MainTex"))
		{
			mat.SetTexture("_MainTex", mainTex);
		}
		if (mat.HasProperty("_Color"))
		{
			mat.SetColor("_Color", col);
		}
	}
}
