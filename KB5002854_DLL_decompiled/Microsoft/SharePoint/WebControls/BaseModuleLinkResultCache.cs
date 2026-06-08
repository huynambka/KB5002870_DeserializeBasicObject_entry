using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebControls;

internal class BaseModuleLinkResultCache<T> where T : class
{
	internal sealed class ModuleLinkScenarioCacheValue<V> where V : class
	{
		public ModuleLinkBuildCacheValue<V> OldBuild { get; set; }

		public ModuleLinkBuildCacheValue<V> NewBuild { get; set; }

		public ModuleLinkBuildCacheValue<V> GetCachedBuild(string build)
		{
			if (OldBuild != null && string.CompareOrdinal(OldBuild.Build, build) == 0)
			{
				return OldBuild;
			}
			if (NewBuild != null && string.CompareOrdinal(NewBuild.Build, build) == 0)
			{
				return NewBuild;
			}
			return null;
		}
	}

	internal sealed class ModuleLinkBuildCacheValue<V> where V : class
	{
		private SPVolatileCache<string, ModuleLinkClientResourcesCacheValue<V>> buildCache = new SPVolatileCache<string, ModuleLinkClientResourcesCacheValue<V>>();

		public string Build { get; set; }

		public string BaseUrl { get; set; }

		public int Size => buildCache.Count;

		public ModuleLinkClientResourcesCacheValue<V> GetCacheClientResources(string culture)
		{
			ModuleLinkClientResourcesCacheValue<V> retval = null;
			buildCache.TryGetValue(culture, out retval);
			return retval;
		}

		public void UpdateData(string culture, ModuleLinkClientResourcesCacheValue<V> value)
		{
			buildCache[culture] = value;
		}
	}

	internal sealed class ModuleLinkClientResourcesCacheValue<V> where V : class
	{
		private SPVolatileCache<ClientResourcesVersion, V> scenarioCache = new SPVolatileCache<ClientResourcesVersion, V>();

		public V GetCachedModuleLink(ClientResourcesVersion resourcesVersion)
		{
			V retval = null;
			scenarioCache.TryGetValue(resourcesVersion, out retval);
			return retval;
		}

		public void UpdateData(ClientResourcesVersion resourcesVersion, V value)
		{
			scenarioCache[resourcesVersion] = value;
		}
	}

	private SPVolatileCache<string, ModuleLinkScenarioCacheValue<T>> cache = new SPVolatileCache<string, ModuleLinkScenarioCacheValue<T>>("ModuleLinkResultCache");

	public int Size
	{
		get
		{
			int num = 0;
			string[] keys = cache.Keys;
			string[] array = keys;
			foreach (string key in array)
			{
				ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue = cache[key];
				num += ((moduleLinkScenarioCacheValue != null) ? GetBuildCacheTotalSize(moduleLinkScenarioCacheValue.NewBuild) : 0);
				num += ((moduleLinkScenarioCacheValue != null) ? GetBuildCacheTotalSize(moduleLinkScenarioCacheValue.OldBuild) : 0);
			}
			return num;
		}
	}

	public T GetData(string manifestName, string build, string baseUrl, string culture, ClientResourcesVersion resourcesVersion)
	{
		ModuleLinkScenarioCacheValue<T> retval = null;
		ModuleLinkBuildCacheValue<T> moduleLinkBuildCacheValue = null;
		ModuleLinkClientResourcesCacheValue<T> moduleLinkClientResourcesCacheValue = null;
		T val = null;
		cache.TryGetValue(manifestName, out retval);
		if (retval != null)
		{
			moduleLinkBuildCacheValue = retval.GetCachedBuild(build);
			if (moduleLinkBuildCacheValue != null && string.CompareOrdinal(moduleLinkBuildCacheValue.BaseUrl, baseUrl) == 0)
			{
				moduleLinkClientResourcesCacheValue = moduleLinkBuildCacheValue.GetCacheClientResources(culture);
				if (moduleLinkClientResourcesCacheValue != null)
				{
					val = moduleLinkClientResourcesCacheValue.GetCachedModuleLink(resourcesVersion);
				}
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(34928096u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink Result Cache {0} for manifest: {1} - build: {2} - baseUrl: {3} - culture: {4} - resourcesVersion: {5}.", (val == null) ? "miss" : "hit", manifestName, build, baseUrl, culture, resourcesVersion);
		}
		return val;
	}

	public void UpdateData(string manifestName, string build, string baseUrl, string culture, ClientResourcesVersion resourcesVersion, T cacheValue)
	{
		ModuleLinkClientResourcesCacheValue<T> moduleLinkClientResourcesCacheValue = new ModuleLinkClientResourcesCacheValue<T>();
		moduleLinkClientResourcesCacheValue.UpdateData(resourcesVersion, cacheValue);
		ModuleLinkBuildCacheValue<T> moduleLinkBuildCacheValue = new ModuleLinkBuildCacheValue<T>();
		moduleLinkBuildCacheValue.Build = build;
		moduleLinkBuildCacheValue.BaseUrl = baseUrl;
		moduleLinkBuildCacheValue.UpdateData(culture, moduleLinkClientResourcesCacheValue);
		ModuleLinkScenarioCacheValue<T> retval = null;
		cache.TryGetValue(manifestName, out retval);
		ModuleLinkBuildCacheValue<T> moduleLinkBuildCacheValue2 = null;
		if (retval != null)
		{
			ModuleLinkBuildCacheValue<T> cachedBuild = retval.GetCachedBuild(build);
			if (cachedBuild == null)
			{
				moduleLinkBuildCacheValue2 = retval.OldBuild;
				retval.OldBuild = retval.NewBuild;
				retval.NewBuild = moduleLinkBuildCacheValue;
			}
			else if (string.CompareOrdinal(cachedBuild.BaseUrl, baseUrl) != 0)
			{
				if (retval.NewBuild != null && string.CompareOrdinal(retval.NewBuild.Build, cachedBuild.Build) == 0)
				{
					moduleLinkBuildCacheValue2 = retval.NewBuild;
					retval.NewBuild = moduleLinkBuildCacheValue;
				}
				else
				{
					moduleLinkBuildCacheValue2 = retval.OldBuild;
					retval.OldBuild = moduleLinkBuildCacheValue;
				}
			}
			else
			{
				ModuleLinkClientResourcesCacheValue<T> cacheClientResources = cachedBuild.GetCacheClientResources(culture);
				if (cacheClientResources == null)
				{
					cachedBuild.UpdateData(culture, moduleLinkClientResourcesCacheValue);
				}
				else
				{
					cacheClientResources.UpdateData(resourcesVersion, cacheValue);
				}
			}
		}
		else
		{
			ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue = new ModuleLinkScenarioCacheValue<T>();
			moduleLinkScenarioCacheValue.NewBuild = moduleLinkBuildCacheValue;
			cache[manifestName] = moduleLinkScenarioCacheValue;
		}
		string text = ((moduleLinkBuildCacheValue2 == null) ? ", no old build removed from cache." : string.Format(CultureInfo.InvariantCulture, ", and removed old build from cache: {0}-{1}-{2}.", new object[3] { manifestName, moduleLinkBuildCacheValue2.Build, moduleLinkBuildCacheValue2.BaseUrl }));
		ULS.SendTraceTag(34928097u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ModuleLinkCache has cached a new entry: {0}-{1}-{2}-{3}-{4}{5}. Current cache size: {5}", manifestName, build, baseUrl, culture, "resourceVersion " + resourcesVersion, text, Size);
	}

	private int GetBuildCacheTotalSize(ModuleLinkBuildCacheValue<T> build)
	{
		return build?.Size ?? 0;
	}
}
