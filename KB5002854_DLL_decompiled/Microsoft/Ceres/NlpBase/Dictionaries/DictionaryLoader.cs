using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.DictionaryInterface;
using Microsoft.Ceres.NlpBase.DictionaryInterface.Resource;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public class DictionaryLoader
{
	private const string ComponentName = "Dictionary Loader";

	private const int CleanupInterval = 50;

	private static volatile DictionaryLoader Singleton = null;

	private static object syncRoot = new object();

	private readonly NlpResourceManager resourceManager = NlpResourceManager.Instance;

	private readonly DictionaryProvisioner dictionaryProvisioning = DictionaryProvisioner.Instance;

	private readonly ConcurrentDictionary<string, CacheReference> loadedDictionaries = new ConcurrentDictionary<string, CacheReference>();

	private int nextCleanup = 50;

	public static DictionaryLoader Instance
	{
		get
		{
			if (Singleton == null)
			{
				lock (syncRoot)
				{
					if (Singleton == null)
					{
						Singleton = new DictionaryLoader();
					}
				}
			}
			return Singleton;
		}
	}

	protected DictionaryLoader()
	{
	}

	public static void SetTestingDictionary(DictionaryLoader dictionaryLoader)
	{
		Singleton = dictionaryLoader;
	}

	public IStringDictionary Get(string fileName)
	{
		CleanupCacheIfNecessary();
		AssemblyName assemblyName = AssemblyName.GetAssemblyName(fileName);
		if (loadedDictionaries.ContainsKey(assemblyName.FullName) && loadedDictionaries[assemblyName.FullName].Target is IStringDictionary result)
		{
			return result;
		}
		INlpResource resource = NlpResourceManager.Instance.GetResource(fileName);
		DictionaryResource dictionaryResource = new DictionaryResource(resource);
		return LoadDictionary(resource.Name, dictionaryResource);
	}

	public IStringDictionary Get(byte[] bytes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		INlpResource val = (INlpResource)new FileBasedNlpResource(bytes);
		DictionaryResource dictionaryResource = new DictionaryResource(val);
		return LoadDictionary(val.Name, dictionaryResource, insertIntoCache: false);
	}

	public IStringDictionary Get(string fileName, Transformation transformation)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Stream stream = File.OpenRead(fileName);
		return Get(stream, transformation);
	}

	public IStringDictionary Get(Stream stream, Transformation transformation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		IDictionaryResourceInternal dictionaryResource = new LegacyDictionaryResource(stream, transformation);
		return new StringDictionary(dictionaryResource);
	}

	public virtual IStringDictionary Get(Stream zipFile)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		INlpResource dictionaryResource = (INlpResource)new ZipFileBasedNlpResource(zipFile);
		DictionaryResource dictionaryResource2 = new DictionaryResource(dictionaryResource);
		return new StringDictionary(dictionaryResource2);
	}

	public virtual IStringDictionary Get(AssemblyName resourceName)
	{
		if (!TryGet(resourceName, out var stringDictionary))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Dictionary {0} not found.", new object[1] { resourceName }));
		}
		return stringDictionary;
	}

	public bool TryGet(AssemblyName resourceName, out IStringDictionary stringDictionary)
	{
		IStringDictionary stringDictionary2 = null;
		CleanupCacheIfNecessary();
		if (loadedDictionaries.ContainsKey(resourceName.FullName))
		{
			stringDictionary2 = loadedDictionaries[resourceName.FullName].Target as IStringDictionary;
			if (stringDictionary2 != null && resourceName.Version != null)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2220044u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Dictionary Loader: Using cached dictionary instance: " + resourceName);
				}
				stringDictionary = stringDictionary2;
				return true;
			}
		}
		INlpResource val = dictionaryProvisioning.FindNewestVersionOfDictionary(resourceName.Name);
		if (val != null)
		{
			if (stringDictionary2 != null && val.Name.Version <= stringDictionary2.Properties.Version)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2220045u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Dictionary Loader: Using cached user dictionary instance: " + resourceName);
				}
				stringDictionary = stringDictionary2;
				return true;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220046u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Dictionary Loader: Loading user dictionary: " + resourceName);
			}
			ProvisionedDictionaryResource dictionaryResource = new ProvisionedDictionaryResource(resourceName.Name, val);
			stringDictionary = LoadDictionary(resourceName, dictionaryResource);
			return true;
		}
		INlpResource resource = resourceManager.GetResource(resourceName);
		if (resource != null)
		{
			if (stringDictionary2 != null && resource.Name.Version <= stringDictionary2.Properties.Version)
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(2220047u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)100, "Dictionary Loader: Using cached system dictionary instance: " + resourceName);
				}
				stringDictionary = stringDictionary2;
				return true;
			}
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50))
			{
				ULS.SendTraceTag(2220048u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)50, "Dictionary Loader: Loading system dictionary: " + resourceName);
			}
			DictionaryResource dictionaryResource2 = new DictionaryResource(resource);
			stringDictionary = LoadDictionary(resourceName, dictionaryResource2);
			return true;
		}
		stringDictionary = null;
		return false;
	}

	private IStringDictionary LoadDictionary(AssemblyName resourceName, DictionaryResource dictionaryResource, bool insertIntoCache = true)
	{
		IStringDictionary stringDictionary = new StringDictionary(dictionaryResource);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2220049u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Linguistics, (ULSTraceLevel)200, "Dictionary Loader: Insert dictionary into cache: " + resourceName);
		}
		if (insertIntoCache)
		{
			InsertDictionaryIntoCache(resourceName.FullName, stringDictionary);
		}
		return stringDictionary;
	}

	public bool Exists(AssemblyName resourceName)
	{
		IStringDictionary stringDictionary;
		return TryGet(resourceName, out stringDictionary);
	}

	private void CleanupCacheIfNecessary()
	{
		if (nextCleanup-- == 0)
		{
			CleanupOldItems();
		}
	}

	internal void InsertDictionaryIntoCache(string name, IStringDictionary dictionary)
	{
		CacheReference value = new CacheReference(dictionary);
		loadedDictionaries[name] = value;
	}

	internal void CleanupOldItems()
	{
		List<string> list = (from item in loadedDictionaries
			where !item.Value.IsAlive
			select item.Key).ToList();
		foreach (string item in list)
		{
			loadedDictionaries.TryRemove(item, out var _);
		}
		nextCleanup = 50;
	}
}
