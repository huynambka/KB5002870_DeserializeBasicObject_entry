using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002209 RID: 8713
	internal class BaseModuleLinkResultCache<T> where T : class
	{
		// Token: 0x170065BF RID: 26047
		// (get) Token: 0x0601565E RID: 87646 RVA: 0x0083AEA4 File Offset: 0x008390A4
		public int Size
		{
			get
			{
				int num = 0;
				string[] keys = this.cache.Keys;
				foreach (string text in keys)
				{
					BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue = this.cache[text];
					num += ((moduleLinkScenarioCacheValue == null) ? 0 : this.GetBuildCacheTotalSize(moduleLinkScenarioCacheValue.NewBuild));
					num += ((moduleLinkScenarioCacheValue == null) ? 0 : this.GetBuildCacheTotalSize(moduleLinkScenarioCacheValue.OldBuild));
				}
				return num;
			}
		}

		// Token: 0x0601565F RID: 87647 RVA: 0x0083AF14 File Offset: 0x00839114
		public T GetData(string manifestName, string build, string baseUrl, string culture, ClientResourcesVersion resourcesVersion)
		{
			BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue = null;
			T t = default(T);
			this.cache.TryGetValue(manifestName, out moduleLinkScenarioCacheValue);
			if (moduleLinkScenarioCacheValue != null)
			{
				BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T> cachedBuild = moduleLinkScenarioCacheValue.GetCachedBuild(build);
				if (cachedBuild != null && string.CompareOrdinal(cachedBuild.BaseUrl, baseUrl) == 0)
				{
					BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<T> cacheClientResources = cachedBuild.GetCacheClientResources(culture);
					if (cacheClientResources != null)
					{
						t = cacheClientResources.GetCachedModuleLink(resourcesVersion);
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(34928096U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "ModuleLink Result Cache {0} for manifest: {1} - build: {2} - baseUrl: {3} - culture: {4} - resourcesVersion: {5}.", new object[]
				{
					(t == null) ? "miss" : "hit",
					manifestName,
					build,
					baseUrl,
					culture,
					resourcesVersion
				});
			}
			return t;
		}

		// Token: 0x06015660 RID: 87648 RVA: 0x0083AFD8 File Offset: 0x008391D8
		public void UpdateData(string manifestName, string build, string baseUrl, string culture, ClientResourcesVersion resourcesVersion, T cacheValue)
		{
			BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<T> moduleLinkClientResourcesCacheValue = new BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<T>();
			moduleLinkClientResourcesCacheValue.UpdateData(resourcesVersion, cacheValue);
			BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T> moduleLinkBuildCacheValue = new BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T>();
			moduleLinkBuildCacheValue.Build = build;
			moduleLinkBuildCacheValue.BaseUrl = baseUrl;
			moduleLinkBuildCacheValue.UpdateData(culture, moduleLinkClientResourcesCacheValue);
			BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue = null;
			this.cache.TryGetValue(manifestName, out moduleLinkScenarioCacheValue);
			BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T> moduleLinkBuildCacheValue2 = null;
			if (moduleLinkScenarioCacheValue != null)
			{
				BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T> cachedBuild = moduleLinkScenarioCacheValue.GetCachedBuild(build);
				if (cachedBuild == null)
				{
					moduleLinkBuildCacheValue2 = moduleLinkScenarioCacheValue.OldBuild;
					moduleLinkScenarioCacheValue.OldBuild = moduleLinkScenarioCacheValue.NewBuild;
					moduleLinkScenarioCacheValue.NewBuild = moduleLinkBuildCacheValue;
				}
				else if (string.CompareOrdinal(cachedBuild.BaseUrl, baseUrl) != 0)
				{
					if (moduleLinkScenarioCacheValue.NewBuild != null && string.CompareOrdinal(moduleLinkScenarioCacheValue.NewBuild.Build, cachedBuild.Build) == 0)
					{
						moduleLinkBuildCacheValue2 = moduleLinkScenarioCacheValue.NewBuild;
						moduleLinkScenarioCacheValue.NewBuild = moduleLinkBuildCacheValue;
					}
					else
					{
						moduleLinkBuildCacheValue2 = moduleLinkScenarioCacheValue.OldBuild;
						moduleLinkScenarioCacheValue.OldBuild = moduleLinkBuildCacheValue;
					}
				}
				else
				{
					BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<T> cacheClientResources = cachedBuild.GetCacheClientResources(culture);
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
				BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T> moduleLinkScenarioCacheValue2 = new BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T>();
				moduleLinkScenarioCacheValue2.NewBuild = moduleLinkBuildCacheValue;
				this.cache[manifestName] = moduleLinkScenarioCacheValue2;
			}
			string text = ((moduleLinkBuildCacheValue2 == null) ? ", no old build removed from cache." : string.Format(CultureInfo.InvariantCulture, ", and removed old build from cache: {0}-{1}-{2}.", new object[] { manifestName, moduleLinkBuildCacheValue2.Build, moduleLinkBuildCacheValue2.BaseUrl }));
			ULS.SendTraceTag(34928097U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ModuleLinkCache has cached a new entry: {0}-{1}-{2}-{3}-{4}{5}. Current cache size: {5}", new object[]
			{
				manifestName,
				build,
				baseUrl,
				culture,
				"resourceVersion " + resourcesVersion,
				text,
				this.Size
			});
		}

		// Token: 0x06015661 RID: 87649 RVA: 0x0083B189 File Offset: 0x00839389
		private int GetBuildCacheTotalSize(BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<T> build)
		{
			if (build != null)
			{
				return build.Size;
			}
			return 0;
		}

		// Token: 0x0400DDF8 RID: 56824
		private SPVolatileCache<string, BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T>> cache = new SPVolatileCache<string, BaseModuleLinkResultCache<T>.ModuleLinkScenarioCacheValue<T>>("ModuleLinkResultCache");

		// Token: 0x0200220A RID: 8714
		internal sealed class ModuleLinkScenarioCacheValue<V> where V : class
		{
			// Token: 0x170065C0 RID: 26048
			// (get) Token: 0x06015663 RID: 87651 RVA: 0x0083B1AE File Offset: 0x008393AE
			// (set) Token: 0x06015664 RID: 87652 RVA: 0x0083B1B6 File Offset: 0x008393B6
			public BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<V> OldBuild { get; set; }

			// Token: 0x170065C1 RID: 26049
			// (get) Token: 0x06015665 RID: 87653 RVA: 0x0083B1BF File Offset: 0x008393BF
			// (set) Token: 0x06015666 RID: 87654 RVA: 0x0083B1C7 File Offset: 0x008393C7
			public BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<V> NewBuild { get; set; }

			// Token: 0x06015667 RID: 87655 RVA: 0x0083B1D0 File Offset: 0x008393D0
			public BaseModuleLinkResultCache<T>.ModuleLinkBuildCacheValue<V> GetCachedBuild(string build)
			{
				if (this.OldBuild != null && string.CompareOrdinal(this.OldBuild.Build, build) == 0)
				{
					return this.OldBuild;
				}
				if (this.NewBuild != null && string.CompareOrdinal(this.NewBuild.Build, build) == 0)
				{
					return this.NewBuild;
				}
				return null;
			}
		}

		// Token: 0x0200220B RID: 8715
		internal sealed class ModuleLinkBuildCacheValue<V> where V : class
		{
			// Token: 0x170065C2 RID: 26050
			// (get) Token: 0x06015669 RID: 87657 RVA: 0x0083B22A File Offset: 0x0083942A
			// (set) Token: 0x0601566A RID: 87658 RVA: 0x0083B232 File Offset: 0x00839432
			public string Build { get; set; }

			// Token: 0x170065C3 RID: 26051
			// (get) Token: 0x0601566B RID: 87659 RVA: 0x0083B23B File Offset: 0x0083943B
			// (set) Token: 0x0601566C RID: 87660 RVA: 0x0083B243 File Offset: 0x00839443
			public string BaseUrl { get; set; }

			// Token: 0x170065C4 RID: 26052
			// (get) Token: 0x0601566D RID: 87661 RVA: 0x0083B24C File Offset: 0x0083944C
			public int Size
			{
				get
				{
					return this.buildCache.Count;
				}
			}

			// Token: 0x0601566E RID: 87662 RVA: 0x0083B25C File Offset: 0x0083945C
			public BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<V> GetCacheClientResources(string culture)
			{
				BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<V> moduleLinkClientResourcesCacheValue = null;
				this.buildCache.TryGetValue(culture, out moduleLinkClientResourcesCacheValue);
				return moduleLinkClientResourcesCacheValue;
			}

			// Token: 0x0601566F RID: 87663 RVA: 0x0083B27B File Offset: 0x0083947B
			public void UpdateData(string culture, BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<V> value)
			{
				this.buildCache[culture] = value;
			}

			// Token: 0x0400DDFB RID: 56827
			private SPVolatileCache<string, BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<V>> buildCache = new SPVolatileCache<string, BaseModuleLinkResultCache<T>.ModuleLinkClientResourcesCacheValue<V>>();
		}

		// Token: 0x0200220C RID: 8716
		internal sealed class ModuleLinkClientResourcesCacheValue<V> where V : class
		{
			// Token: 0x06015671 RID: 87665 RVA: 0x0083B2A0 File Offset: 0x008394A0
			public V GetCachedModuleLink(ClientResourcesVersion resourcesVersion)
			{
				V v = default(V);
				this.scenarioCache.TryGetValue(resourcesVersion, out v);
				return v;
			}

			// Token: 0x06015672 RID: 87666 RVA: 0x0083B2C5 File Offset: 0x008394C5
			public void UpdateData(ClientResourcesVersion resourcesVersion, V value)
			{
				this.scenarioCache[resourcesVersion] = value;
			}

			// Token: 0x0400DDFE RID: 56830
			private SPVolatileCache<ClientResourcesVersion, V> scenarioCache = new SPVolatileCache<ClientResourcesVersion, V>();
		}
	}
}
