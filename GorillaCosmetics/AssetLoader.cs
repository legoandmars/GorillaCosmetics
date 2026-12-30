using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GorillaCosmetics.Data;
using UnityEngine;

namespace GorillaCosmetics;

public class AssetLoader : IAssetLoader
{
	private const string MaterialsLocation = "Materials";

	private const string HatsLocation = "Hats";

	private Dictionary<Type, List<IAsset>> assets;

	public AssetLoader()
	{
		assets = GetAllAssets();
	}

	public T GetAsset<T>(string name) where T : IAsset
	{
		if (name == null)
		{
			return default(T);
		}
		string text = name.Trim().ToLower();
		if (assets.TryGetValue(typeof(T), out var value))
		{
			foreach (IAsset item in value)
			{
				if (item.Descriptor.Name.Trim().ToLower() == text)
				{
					return (T)item;
				}
			}
		}
		return default(T);
	}

	public List<T> GetAssets<T>() where T : IAsset
	{
		if (assets.TryGetValue(typeof(T), out var value))
		{
			List<T> list = new List<T>();
			foreach (IAsset item in value)
			{
				list.Add((T)item);
			}
			return list;
		}
		return null;
	}

	private static Dictionary<Type, List<IAsset>> GetAllAssets()
	{
		Dictionary<Type, List<IAsset>> dictionary = new Dictionary<Type, List<IAsset>>();
		string directoryName = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
		string materialsDir = Path.Combine(directoryName, MaterialsLocation);
		string hatsDir = Path.Combine(directoryName, HatsLocation);
		Directory.CreateDirectory(materialsDir);
		Directory.CreateDirectory(hatsDir);
		IEnumerable<string> filters = new List<string> { "*.material", "*.gmat" };
		IEnumerable<string> fileNames = GetFileNames(materialsDir, filters, SearchOption.TopDirectoryOnly);
		IEnumerable<IAsset> source = LoadMaterials(fileNames);
		dictionary.Add(typeof(GorillaMaterial), source.ToList());
		IEnumerable<string> filters2 = new List<string> { "*.hat", "*.ghat" };
		IEnumerable<string> fileNames2 = GetFileNames(hatsDir, filters2, SearchOption.TopDirectoryOnly);
		IEnumerable<IAsset> source2 = LoadHats(fileNames2);
		dictionary.Add(typeof(GorillaHat), source2.ToList());
		return dictionary;
	}

	private static IEnumerable<GorillaMaterial> LoadMaterials(IEnumerable<string> materialFiles)
	{
		List<GorillaMaterial> list = new List<GorillaMaterial>();
		foreach (string materialFile in materialFiles)
		{
			try
			{
				list.Add(new GorillaMaterial(materialFile));
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load material cosmetic " + materialFile + ": " + ex);
			}
		}
		return list;
	}

	private static IEnumerable<GorillaHat> LoadHats(IEnumerable<string> hatFiles)
	{
		List<GorillaHat> list = new List<GorillaHat>();
		foreach (string hatFile in hatFiles)
		{
			try
			{
				list.Add(new GorillaHat(hatFile));
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load hat cosmetic " + hatFile + ": " + ex);
			}
		}
		return list;
	}

	public static IEnumerable<string> GetFileNames(string path, IEnumerable<string> filters, SearchOption searchOption, bool returnShortPath = false)
	{
		IList<string> list = new List<string>();
		foreach (string filter in filters)
		{
			IEnumerable<string> files = Directory.GetFiles(path, filter, searchOption);
			if (returnShortPath)
			{
				foreach (string item in files)
				{
					string text = item.Replace(path, "");
					if (text.Length > 0 && text.StartsWith("\\"))
					{
						text = text.Substring(1, text.Length - 1);
					}
					if (!string.IsNullOrWhiteSpace(text) && !list.Contains(text))
					{
						list.Add(text);
					}
				}
			}
			else
			{
				list = list.Union(files).ToList();
			}
		}
		return list.Distinct();
	}
}
