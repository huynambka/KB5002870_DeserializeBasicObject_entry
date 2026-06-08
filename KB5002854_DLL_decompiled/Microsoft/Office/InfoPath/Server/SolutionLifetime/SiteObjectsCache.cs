using System;
using System.Collections.Generic;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SiteObjectsCache
{
	internal sealed class SiteObjectsListWrapper
	{
		private SortedList<Guid, object> _featureIds;

		private List<SPLanguage> _installedLanguages;

		internal SortedList<Guid, object> FeatureIds => _featureIds;

		internal List<SPLanguage> InstalledLanguages => _installedLanguages;

		internal SiteObjectsListWrapper()
		{
			_featureIds = new SortedList<Guid, object>();
			_installedLanguages = new List<SPLanguage>();
		}
	}

	private SiteObjectsCache()
	{
	}

	internal static string BuildCacheId(SPSite site)
	{
		return "SiteFeatures_" + site.ID.ToString();
	}

	internal static void ClearCache(SPSite site)
	{
		CacheManager.Remove(BuildCacheId(site));
	}

	internal static SiteObjectsListWrapper EnsureFeaturesPerSite(SPSite site)
	{
		return SolutionCache.EnsureObjectInCache(BuildCacheId(site), (SiteObjectsListWrapper wrapper) => true, delegate
		{
			SiteObjectsListWrapper wrapper = null;
			ULS.SendWatsonOnExceptionTag(1831953251u, ULSCat.msoulscat_formservices_runtime, "EnsureFeaturesPerSite::D2 - exception.", fRethrowException: true, delegate
			{
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Expected O, but got Unknown
				wrapper = new SiteObjectsListWrapper();
				SortedList<Guid, object> featureIds = wrapper.FeatureIds;
				List<SPLanguage> installedLanguages = wrapper.InstalledLanguages;
				SPLanguage val = null;
				SPFeatureCollection features = site.Features;
				SPWeb val2 = site.OpenWeb();
				try
				{
					SPLanguageCollection installedLanguages2 = val2.RegionalSettings.InstalledLanguages;
					int language = (int)site.RootWeb.Language;
					foreach (SPLanguage item in (SPBaseCollection)installedLanguages2)
					{
						SPLanguage val3 = item;
						if (val3.LCID != language)
						{
							installedLanguages.Add(val3);
						}
						else
						{
							val = val3;
						}
					}
					if (val != null)
					{
						installedLanguages.Insert(0, val);
					}
					int count = features.Count;
					if (count <= 0)
					{
						ULS.SendTraceTag(1831953252u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Site does not have any features. SiteUrl={0}", site.Url);
						ULS.ShipAssertTag(1831953253u, ULSCat.msoulscat_formservices_runtime, false, "Site does not have any features.");
					}
					foreach (SPFeature item2 in (IEnumerable<SPFeature>)features)
					{
						featureIds.Add(item2.DefinitionId, null);
						if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1831953254u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "EnsureFeaturesPerSite::D2. Feature added={0}", item2.DefinitionId);
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}, null, null);
			return wrapper;
		}, delegate(SiteObjectsListWrapper wrapper, string cacheId)
		{
			CacheManager.Add(cacheId, wrapper, new TimeSpan(0, 5, 0));
		});
	}
}
