using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Navigation;

[ClientCallableType(ServerTypeId = "F3724139-55ED-4C05-8576-2C3830831C10", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public static class TaxonomyNavigation
{
	private class TaxonomyNavigationElevationScope : IDisposable
	{
		private List<IDisposable> elevations;

		private HttpContext httpContextForCsomRestrictions;

		public TaxonomyNavigationElevationScope(List<IDisposable> elevations)
		{
			this.elevations = elevations;
		}

		public TaxonomyNavigationElevationScope(HttpContext httpContextForCsomRestrictions)
		{
			this.httpContextForCsomRestrictions = httpContextForCsomRestrictions;
		}

		public void Dispose()
		{
			if (elevations != null)
			{
				foreach (IDisposable elevation in elevations)
				{
					elevation?.Dispose();
				}
				elevations = null;
			}
			if (httpContextForCsomRestrictions != null)
			{
				httpContextForCsomRestrictions.Items["_TaxonomyNavigation_RemovingCsomRestrictions"] = false;
			}
		}
	}

	private const string BeginElevationRemovingCsomRestrictionsKey = "_TaxonomyNavigation_RemovingCsomRestrictions";

	private static TaxonomyNavigationCache cache = new TaxonomyNavigationCache();

	private static Regex aspxFileExtensionRegex = new Regex("^/[^?]*\\.aspx$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public static TaxonomyNavigationCacheConfig CacheConfig => cache.CacheConfig;

	public static TaxonomyNavigationCacheStatistics CacheStatistics => cache.CacheStatistics;

	internal static bool IsElevatedForCsom
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			return (current.Items["_TaxonomyNavigation_RemovingCsomRestrictions"] as bool?) ?? false;
		}
	}

	internal static void RemoveAttachedWeb(SPWeb web, Guid termStoreId, Guid termSetId, TaxonomySession taxonomySession, Dictionary<Guid, TermStore> termStoresToCommit)
	{
		ULS.SendTraceTag(2212505u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "WebNavigationSettings: Attempting to detach WebId={0} from TermSetId={1}", web.ID.ToString(), termSetId.ToString());
		try
		{
			TermSet termSetFromTaxonomy = NavigationHelpers.GetTermSetFromTaxonomy(taxonomySession, termStoreId, termSetId, exceptionIfNotFound: false);
			if (termSetFromTaxonomy == null)
			{
				ULS.SendTraceTag(2212506u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "WebNavigationSettings: Ignoring nonexistent TermSetId=" + termSetId.ToString());
				return;
			}
			NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(termSetFromTaxonomy, NavigationTermSetView.Empty);
			NavigationTermSetAttachedWeb attachedWeb = asResolvedByView.GetAttachedWeb();
			if (attachedWeb != null)
			{
				if (attachedWeb.WebId == web.ID)
				{
					asResolvedByView.SetAttachedWeb((NavigationTermSetAttachedWeb)null);
					termStoresToCommit[termSetFromTaxonomy.TermStore.Id] = termSetFromTaxonomy.TermStore;
				}
				else
				{
					ULS.SendTraceTag(2212507u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "WebNavigationSettings: Ignoring TermSetId={0} because it was attached to a different WebId={1}", termSetId.ToString(), attachedWeb.WebId.ToString());
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2212508u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "WebNavigationSettings: Ignoring failure to detach WebId={0} from TermSetId={1}: {2}", web.ID, termSetId.ToString(), ex.Message);
		}
	}

	internal static void AssignAttachedWeb(SPWeb web, Guid termStoreId, Guid termSetId, TaxonomySession taxonomySession, Dictionary<Guid, TermStore> termStoresToCommit)
	{
		TermSet termSetFromTaxonomy = NavigationHelpers.GetTermSetFromTaxonomy(taxonomySession, termStoreId, termSetId, exceptionIfNotFound: true);
		termSetFromTaxonomy.IsAvailableForTagging = false;
		NavigationTermSet asResolvedByView = NavigationTermSet.GetAsResolvedByView(termSetFromTaxonomy, NavigationTermSetView.Empty);
		asResolvedByView.IsNavigationTermSet = true;
		asResolvedByView.SetAttachedWeb(web);
		termStoresToCommit[termSetFromTaxonomy.TermStore.Id] = termSetFromTaxonomy.TermStore;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static WebNavigationSettings GetWebNavigationSettings(SPWeb web)
	{
		return GetWebNavigationSettings(new CachedAreaLookupBase(web));
	}

	internal static WebNavigationSettings GetWebNavigationSettings(CachedAreaLookupBase cachedArea)
	{
		CachedAreaLookupBase parentCachedArea;
		Exception loadError;
		return cache.GetWebNavigationSettings(cachedArea, out parentCachedArea, out loadError);
	}

	private static List<Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase>> GetEffectiveProviderSettingsList(CachedAreaLookupBase cachedArea, bool includeInheritedSettings)
	{
		List<Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase>> list = new List<Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase>>();
		HashSet<string> hashSet = null;
		CachedAreaLookupBase cachedAreaLookupBase = cachedArea;
		int num = 0;
		while (true)
		{
			CachedAreaLookupBase parentCachedArea;
			Exception loadError;
			WebNavigationSettings webNavigationSettings = cache.GetWebNavigationSettings(cachedAreaLookupBase, out parentCachedArea, out loadError);
			if (webNavigationSettings == null || webNavigationSettings.LoadError != null)
			{
				break;
			}
			if (hashSet == null)
			{
				hashSet = new HashSet<string>(webNavigationSettings.SiteMapProviderSettingsList.Select((SiteMapProviderSettingsBase provider) => provider.Name), NavigationHelpers.SiteMapProviderNameComparer);
			}
			string[] array = hashSet.ToArray();
			foreach (string text in array)
			{
				SiteMapProviderSettingsBase siteMapProviderSettings = webNavigationSettings.GetSiteMapProviderSettings<SiteMapProviderSettingsBase>(text, nullIfWrongType: false);
				if (!siteMapProviderSettings.UseParentSiteMap || siteMapProviderSettings.Disabled)
				{
					hashSet.Remove(text);
					if (siteMapProviderSettings != null && !siteMapProviderSettings.Disabled)
					{
						list.Add(Tuple.Create(siteMapProviderSettings, cachedAreaLookupBase));
					}
				}
			}
			if (!includeInheritedSettings || hashSet.Count == 0 || parentCachedArea == null)
			{
				break;
			}
			cachedAreaLookupBase = parentCachedArea;
			if (num > 1000)
			{
				ULS.ShipAssertTag(1340883u, ULSCat.msoulscat_CMS_Publishing, false, "Infinite loop encountered in CachedAreaUtils.Parent reference after traversing {0} nodes", num);
				break;
			}
			num = checked(num + 1);
		}
		return list;
	}

	internal static Exception GetWebNavigationSettingsLoadError(CachedAreaLookupBase cachedArea)
	{
		cache.GetWebNavigationSettings(cachedArea, out var _, out var loadError);
		return loadError;
	}

	internal static T GetEffectiveProviderSettings<T>(CachedAreaLookupBase cachedArea, string siteMapProviderName, bool includeInheritedSettings, out CachedAreaLookupBase cachedAreaWithSettings) where T : SiteMapProviderSettingsBase
	{
		cachedAreaWithSettings = null;
		foreach (Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase> effectiveProviderSettings in GetEffectiveProviderSettingsList(cachedArea, includeInheritedSettings))
		{
			if (NavigationHelpers.SiteMapProviderNameComparer.Equals(effectiveProviderSettings.Item1.Name, siteMapProviderName))
			{
				T val = effectiveProviderSettings.Item1 as T;
				if (val != null)
				{
					cachedAreaWithSettings = effectiveProviderSettings.Item2;
				}
				return val;
			}
		}
		return null;
	}

	internal static T GetEffectiveProviderSettings<T>(SPWeb web, string siteMapProviderName, bool includeInheritedSettings) where T : SiteMapProviderSettingsBase
	{
		CachedAreaLookupBase cachedAreaWithSettings;
		return GetEffectiveProviderSettings<T>(new CachedAreaLookupBase(web), siteMapProviderName, includeInheritedSettings, out cachedAreaWithSettings);
	}

	internal static NavigationTermSet GetTermSetForWeb(CachedAreaLookupBase cachedAreaLookup, string siteMapProviderName, bool includeInheritedSettings, bool errorsAsExceptions)
	{
		CommonUtility.ConfirmNotNull(cachedAreaLookup, "CachedAreaLookupBase");
		CachedAreaLookupBase cachedAreaWithSettings;
		TaxonomySiteMapProviderSettings effectiveProviderSettings = GetEffectiveProviderSettings<TaxonomySiteMapProviderSettings>(cachedAreaLookup, siteMapProviderName, includeInheritedSettings, out cachedAreaWithSettings);
		if (effectiveProviderSettings == null)
		{
			return null;
		}
		Exception error;
		NavigationTermSet navigationTermSetForProvider = cache.GetNavigationTermSetForProvider(cachedAreaWithSettings, effectiveProviderSettings, out error);
		if (errorsAsExceptions)
		{
			if (navigationTermSetForProvider == null && error == null)
			{
				throw new InvalidOperationException(Resources.GetString("TaxonomyNavCannotLoadResyncedTree"));
			}
			if (error != null)
			{
				ULS.SendTraceTag(2368595u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Rethrowing cached exception: {0}", error.ToString());
				throw error;
			}
		}
		return navigationTermSetForProvider;
	}

	[ClientCallableMethod(ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static NavigationTermSet GetTermSetForWeb(SPWeb web, string siteMapProviderName, bool includeInheritedSettings)
	{
		return GetTermSetForWeb(new CachedAreaLookupBase(web), siteMapProviderName, includeInheritedSettings, errorsAsExceptions: false);
	}

	public static bool TryParseFriendlyUrl(SPSite site, string inputUrl, out NavigationTerm friendlyUrlTerm, out string[] catalogUrlSegments)
	{
		friendlyUrlTerm = null;
		catalogUrlSegments = new string[0];
		if (!HttpUrlBuilder.TryCreate(inputUrl, out var builder))
		{
			return false;
		}
		return TryParseFriendlyUrl(site, builder, out friendlyUrlTerm, out catalogUrlSegments);
	}

	internal static bool TryParseFriendlyUrl(SPSite site, HttpUrlBuilder urlBuilder, out NavigationTerm friendlyUrlTerm, out string[] catalogUrlSegments)
	{
		friendlyUrlTerm = null;
		catalogUrlSegments = new string[0];
		if (!IsFriendlyUrlCandidate(urlBuilder))
		{
			return false;
		}
		if (!PublishingHttpModule.IsSitePublishingSite(site))
		{
			return false;
		}
		return TryParseFriendlyUrlInternal(site, urlBuilder, out friendlyUrlTerm, out catalogUrlSegments);
	}

	internal static bool TryParseFriendlyUrlInternal(SPSite site, HttpUrlBuilder inputUrl, out NavigationTerm friendlyUrlTerm, out string[] catalogUrlSegments, out ICachedArea cachedAreaForUrl)
	{
		cachedAreaForUrl = null;
		friendlyUrlTerm = null;
		catalogUrlSegments = new string[0];
		checked
		{
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TaxonomyNavigation: TryParseFriendlyUrlInternal", TaggingUtilities.ReserveTag(22950934u), TaggingUtilities.ReserveTag(22950935u), TaggingUtilities.ReserveTag(22950936u), (SPLogType)0))
			{
				inputUrl = NavigationHelpers.GetNormalizedUrlBuilder(inputUrl);
				if (!NavigationHelpers.TryParseUrlUntilWeb(inputUrl, site, out cachedAreaForUrl, out var segmentIndexAfterWeb))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22950937u), "Unable to parse the url till the last web");
					return false;
				}
				CachedAreaLookupBase cachedAreaLookupBase = new CachedAreaLookupBase(site, cachedAreaForUrl);
				WebNavigationSettings webNavigationSettings = GetWebNavigationSettings(cachedAreaLookupBase);
				if (webNavigationSettings == null)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22950938u), "Unable to fetch the web navigation settings");
					return false;
				}
				int segmentIndexAfterNavNode = -1;
				NavigationTerm navigationTerm = null;
				foreach (SiteMapProviderSettingsBase siteMapProviderSettings in webNavigationSettings.SiteMapProviderSettingsList)
				{
					if (!(siteMapProviderSettings is TaxonomySiteMapProviderSettings { Disabled: false } taxonomySiteMapProviderSettings))
					{
						continue;
					}
					NavigationTermSet navigationTermSet = GetTermSetForWeb(cachedAreaLookupBase, taxonomySiteMapProviderSettings.Name, includeInheritedSettings: false, errorsAsExceptions: false);
					if (navigationTermSet != null)
					{
						if (navigationTermSet.View.ExcludeTermsByPermissions || navigationTermSet.View.ExcludeTermsByProvider)
						{
							NavigationTermSetView copy = navigationTermSet.View.GetCopy();
							copy.ExcludeTermsByPermissions = false;
							copy.ExcludeTermsByProvider = false;
							navigationTermSet = navigationTermSet.GetWithNewView(copy);
						}
						NavigationTerm navigationTerm2 = NavigationHelpers.TryParseUrlUntilNavigationTerm(inputUrl, segmentIndexAfterWeb, navigationTermSet, out segmentIndexAfterNavNode);
						if (navigationTerm2 != null && navigationTerm2.LinkType == NavigationLinkType.FriendlyUrl)
						{
							navigationTerm = navigationTerm2;
							break;
						}
					}
				}
				if (navigationTerm == null)
				{
					if (segmentIndexAfterWeb == inputUrl.Path.Segments.Count && EnumerateNavigationTermSetsForWeb(cachedAreaLookupBase, includeInheritedSettings: true, enableExclusions: false).Any())
					{
						sPReliabilityMonitor.Success();
						return true;
					}
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22950939u), "No matching term, this is not a FURL");
					return false;
				}
				string[] array = new string[inputUrl.Path.Segments.Count - segmentIndexAfterNavNode];
				if (array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = inputUrl.Path.Segments[segmentIndexAfterNavNode + i];
					}
					if (string.IsNullOrEmpty(navigationTerm.CatalogTargetUrl.Value))
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22950940u), "Partial FURL match. No catalog URL");
						return false;
					}
				}
				friendlyUrlTerm = navigationTerm;
				catalogUrlSegments = array;
				sPReliabilityMonitor.Success();
			}
			return true;
		}
	}

	internal static bool TryParseFriendlyUrlInternal(SPSite site, HttpUrlBuilder inputUrl, out NavigationTerm friendlyUrlTerm, out string[] catalogUrlSegments)
	{
		ICachedArea cachedAreaForUrl;
		return TryParseFriendlyUrlInternal(site, inputUrl, out friendlyUrlTerm, out catalogUrlSegments, out cachedAreaForUrl);
	}

	internal static bool IsFriendlyUrlCandidate(HttpUrlBuilder url)
	{
		IList<string> segments = url.Path.Segments;
		if (segments.Count == 0)
		{
			return true;
		}
		string text = segments[checked(segments.Count - 1)];
		if (text.IndexOf('.') >= 0)
		{
			return false;
		}
		if (segments.Contains("_layouts", StringComparer.OrdinalIgnoreCase))
		{
			return false;
		}
		if (segments.Contains("_vti_bin", StringComparer.OrdinalIgnoreCase))
		{
			return false;
		}
		if (segments.Contains("_api", StringComparer.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	internal static NavigationTerm GetNavigationTermById(SPSite site, Guid webId, Guid termSetId, Guid termId, bool includeInheritedSettings, bool enableExclusions)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(site, webId);
		Func<TaxonomySiteMapProviderSettings, bool> settingsFilter = (TaxonomySiteMapProviderSettings settings) => settings.TermSetId == termSetId;
		using (IEnumerator<NavigationTermSet> enumerator = EnumerateNavigationTermSetsForWeb(cachedAreaLookup, includeInheritedSettings, enableExclusions, settingsFilter).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				NavigationTermSet current = enumerator.Current;
				return current.GetTerm(termId);
			}
		}
		return null;
	}

	internal static NavigationTerm GetNavigationTermFromTargetUrlGuids(SPWeb contextWeb, Guid termStoreId, Guid termSetId, Guid termId, bool includeInheritedSettings, bool enableExclusions)
	{
		CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(contextWeb);
		Func<TaxonomySiteMapProviderSettings, bool> settingsFilter = (TaxonomySiteMapProviderSettings settings) => settings.TermStoreId == termStoreId && settings.TermSetId == termSetId;
		using (IEnumerator<NavigationTermSet> enumerator = EnumerateNavigationTermSetsForWeb(cachedAreaLookup, includeInheritedSettings, enableExclusions, settingsFilter).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				NavigationTermSet current = enumerator.Current;
				return current.GetTerm(termId);
			}
		}
		return null;
	}

	internal static NavigationTerm FindFirstFriendlyUrlWithTermId(CachedAreaLookupBase cachedAreaLookup, Guid termId, bool includeInheritedSettings, bool enableExclusions)
	{
		foreach (NavigationTerm item in EnumerateNavigationTermsForWeb(cachedAreaLookup, includeInheritedSettings, enableExclusions))
		{
			if (!(item.Id != termId) && item.LinkType == NavigationLinkType.FriendlyUrl)
			{
				string resolvedDisplayUrl = item.GetResolvedDisplayUrl();
				if (resolvedDisplayUrl != null)
				{
					return item;
				}
			}
		}
		return null;
	}

	internal static IDictionary<string, NavigationTerm> GetNavigationTermsByFriendlyUrl(CachedAreaLookupBase cachedAreaLookup, bool includeInheritedSettings, bool enableExclusions, bool errorsAsExceptions = false, bool errorIfPersistedData = false)
	{
		Dictionary<string, NavigationTerm> dictionary = new Dictionary<string, NavigationTerm>(StringComparer.OrdinalIgnoreCase);
		foreach (NavigationTerm item in EnumerateNavigationTermsForWeb(cachedAreaLookup, includeInheritedSettings, enableExclusions, errorsAsExceptions, errorIfPersistedData))
		{
			if (item.LinkType == NavigationLinkType.FriendlyUrl)
			{
				string resolvedDisplayUrl = item.GetResolvedDisplayUrl();
				if (resolvedDisplayUrl != null && !dictionary.ContainsKey(resolvedDisplayUrl.ToString()))
				{
					dictionary.Add(resolvedDisplayUrl.ToString(), item);
				}
			}
		}
		return dictionary;
	}

	internal static IEnumerable<NavigationTerm> EnumerateNavigationTermsForWeb(CachedAreaLookupBase cachedAreaLookup, bool includeInheritedSettings, bool enableExclusions, bool errorsAsExceptions = false, bool errorIfPersistedData = false)
	{
		foreach (NavigationTermSet termSet in EnumerateNavigationTermSetsForWeb(cachedAreaLookup, includeInheritedSettings, enableExclusions, null, errorsAsExceptions))
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexGenericUnexperiment1) && errorIfPersistedData && termSet.LoadedFromPersistedData)
			{
				throw new InvalidOperationException(Resources.GetString("TaxonomyNavMetadataServiceOfflineTerse"));
			}
			foreach (NavigationTerm item in termSet.EnumerateAllTerms())
			{
				yield return item;
			}
		}
	}

	internal static IEnumerable<NavigationTermSet> EnumerateNavigationTermSetsForWeb(CachedAreaLookupBase cachedAreaLookup, bool includeInheritedSettings, bool enableExclusions, Func<TaxonomySiteMapProviderSettings, bool> settingsFilter = null, bool errorsAsExceptions = false)
	{
		HashSet<Tuple<Guid, Guid>> processedTermSetInfos = new HashSet<Tuple<Guid, Guid>>();
		foreach (Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase> tuple in GetEffectiveProviderSettingsList(cachedAreaLookup, includeInheritedSettings))
		{
			if (!(tuple.Item1 is TaxonomySiteMapProviderSettings taxonomySettings))
			{
				continue;
			}
			Tuple<Guid, Guid> termSetInfo = new Tuple<Guid, Guid>(taxonomySettings.TermStoreId, taxonomySettings.TermSetId);
			if (processedTermSetInfos.Contains(termSetInfo))
			{
				continue;
			}
			processedTermSetInfos.Add(termSetInfo);
			if (settingsFilter == null || settingsFilter(taxonomySettings))
			{
				CachedAreaLookupBase cachedAreaWithSettings = tuple.Item2;
				NavigationTermSet termSet = GetTermSetForWeb(cachedAreaWithSettings, taxonomySettings.Name, includeInheritedSettings: false, errorsAsExceptions);
				if (termSet != null)
				{
					NavigationTermSetView view = termSet.View.GetCopy();
					view.SetAllExclusions(enableExclusions);
					view.ExcludeTermsByProvider = false;
					yield return termSet.GetWithNewView(view);
				}
			}
		}
	}

	internal static bool AreFriendlyUrlsEnabledForWeb(CachedAreaLookupBase cachedAreaLookup)
	{
		try
		{
			if (!PublishingHttpModule.IsSitePublishingSite(cachedAreaLookup.Site))
			{
				return false;
			}
			return EnumerateNavigationTermSetsForWeb(cachedAreaLookup, includeInheritedSettings: true, enableExclusions: false).Any();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1865730u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomyNavigation: AreFriendlyUrlsEnabledForWeb() discarded configuration exception: {0}", ex.Message);
		}
		return false;
	}

	internal static bool AreFriendlyUrlsEnabledForWeb(SPWeb web)
	{
		return AreFriendlyUrlsEnabledForWeb(new CachedAreaLookupBase(web));
	}

	internal static bool AreFriendlyUrlsPossiblyAttachedToWeb(ICachedArea cachedArea)
	{
		WebNavigationSettings webNavigationSettings = null;
		try
		{
			webNavigationSettings = new WebNavigationSettings(cachedArea);
		}
		catch (Exception)
		{
			return false;
		}
		foreach (SiteMapProviderSettingsBase siteMapProviderSettings in webNavigationSettings.SiteMapProviderSettingsList)
		{
			if (siteMapProviderSettings is TaxonomySiteMapProviderSettings { Disabled: false, UseParentSiteMap: false })
			{
				return true;
			}
		}
		return false;
	}

	public static IList<NavigationTerm> GetFriendlyUrlsForListItem(SPListItem listItem, bool includeInheritedSettings)
	{
		CommonUtilities.ConfirmNotNull(listItem, "listItem");
		SPWeb web = listItem.Web;
		return GetFriendlyUrlsForTargetUrl(web, SPUtility.ConcatUrls(web.ServerRelativeUrl, listItem.Url), includeInheritedSettings);
	}

	internal static IList<NavigationTerm> GetFriendlyUrlsForTargetUrl(SPWeb web, string listItemServerRelativeUrl, bool includeInheritedSettings)
	{
		IDictionary<string, NavigationTerm> navigationTermsByFriendlyUrl = GetNavigationTermsByFriendlyUrl(new CachedAreaLookupBase(web), includeInheritedSettings, enableExclusions: false);
		if (navigationTermsByFriendlyUrl == null || navigationTermsByFriendlyUrl.Count == 0 || !HttpUrlBuilder.TryCreate(listItemServerRelativeUrl, out var builder))
		{
			return new NavigationTerm[0];
		}
		builder.RemoveExtraSlashes();
		builder.RequireRelativity(HttpUrlRelativity.ServerRelative);
		List<NavigationTerm> list = new List<NavigationTerm>(navigationTermsByFriendlyUrl.Count);
		foreach (KeyValuePair<string, NavigationTerm> item in navigationTermsByFriendlyUrl)
		{
			NavigationTerm value = item.Value;
			HttpUrlBuilder resolvedTargetUrlBuilder = value.GetResolvedTargetUrlBuilder(null, null);
			if (resolvedTargetUrlBuilder != null)
			{
				resolvedTargetUrlBuilder.Query.AsString = string.Empty;
				resolvedTargetUrlBuilder.RemoveExtraSlashes();
				if (resolvedTargetUrlBuilder.Relativity == HttpUrlRelativity.ServerRelative && StringComparer.OrdinalIgnoreCase.Equals(resolvedTargetUrlBuilder.ToString(), builder.ToString()))
				{
					list.Add(value);
				}
			}
		}
		return list.ToArray();
	}

	public static string GetTargetForRootFriendlyUrl(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		return GetTargetForRootFriendlyUrl(new CachedAreaLookupBase(web), checkFeatureEnabled: true);
	}

	internal static string GetTargetForRootFriendlyUrl(CachedAreaLookupBase cachedAreaLookup, bool checkFeatureEnabled)
	{
		if (checkFeatureEnabled && !AreFriendlyUrlsEnabledForWeb(cachedAreaLookup))
		{
			return string.Empty;
		}
		ICachedArea cachedAreaOrException = cachedAreaLookup.GetCachedAreaOrException();
		if (string.IsNullOrEmpty(cachedAreaOrException.DefaultPageUrl))
		{
			return string.Empty;
		}
		string text = SPUtility.ConcatUrls(cachedAreaOrException.Url, cachedAreaOrException.DefaultPageUrl);
		if (!IsValidTargetForRootFriendlyUrl(cachedAreaLookup, text))
		{
			return string.Empty;
		}
		return text;
	}

	public static bool IsValidTargetForRootFriendlyUrl(SPWeb web, string serverRelativeUrl)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		return IsValidTargetForRootFriendlyUrl(new CachedAreaLookupBase(web), serverRelativeUrl);
	}

	internal static bool IsValidTargetForRootFriendlyUrl(CachedAreaLookupBase cachedAreaLookup, string serverRelativeUrl)
	{
		if (!aspxFileExtensionRegex.IsMatch(serverRelativeUrl))
		{
			return false;
		}
		ICachedArea cachedAreaOrException = cachedAreaLookup.GetCachedAreaOrException();
		if (string.IsNullOrEmpty(cachedAreaOrException.PagesListName))
		{
			return false;
		}
		string value = SPUtility.ConcatUrls(cachedAreaOrException.Url, cachedAreaOrException.PagesListName) + "/";
		if (!serverRelativeUrl.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		return true;
	}

	public static string GetPageUrlForFriendlyUrl(SPSite contextSite, string inputUrl)
	{
		CommonUtilities.ConfirmNotNull(contextSite, "contextSite");
		CommonUtilities.ConfirmNotNull(inputUrl, "inputUrl");
		if (!HttpUrlBuilder.TryCreate(inputUrl, out var builder))
		{
			return string.Empty;
		}
		if (!IsFriendlyUrlCandidate(builder))
		{
			return string.Empty;
		}
		if (!PublishingHttpModule.IsSitePublishingSite(contextSite))
		{
			return string.Empty;
		}
		if (!TryParseFriendlyUrlInternal(contextSite, builder, out var friendlyUrlTerm, out var catalogUrlSegments, out var cachedAreaForUrl))
		{
			return string.Empty;
		}
		if (friendlyUrlTerm != null)
		{
			HttpUrlBuilder resolvedTargetUrlBuilder = friendlyUrlTerm.GetResolvedTargetUrlBuilder(builder.Query, catalogUrlSegments);
			if (resolvedTargetUrlBuilder == null)
			{
				return string.Empty;
			}
			resolvedTargetUrlBuilder.Query.AsString = string.Empty;
			return resolvedTargetUrlBuilder.ToString();
		}
		CachedAreaLookupBase cachedAreaLookup = new CachedAreaLookupBase(contextSite, cachedAreaForUrl);
		return GetTargetForRootFriendlyUrl(cachedAreaLookup, checkFeatureEnabled: false);
	}

	internal static string GetFriendlyUrlForResolvedTargetUrl(SPWeb contextWeb, string serverRelativeTargetUrl)
	{
		CommonUtilities.ConfirmNotNull(serverRelativeTargetUrl, "serverRelativeTargetUrl");
		if (!TaxonomyNavigationContext.IsPossiblyATargetUrl(serverRelativeTargetUrl))
		{
			return null;
		}
		if (!HttpUrlBuilder.TryCreate(serverRelativeTargetUrl, out var builder))
		{
			return null;
		}
		if (builder.Relativity != HttpUrlRelativity.ServerRelative)
		{
			return null;
		}
		if (!TaxonomyNavigationContext.TryParseTargetUrlQuery(builder.Query, out var termStoreId, out var termSetId, out var termId, out var remainingUrlSegments))
		{
			return null;
		}
		NavigationTerm navigationTermFromTargetUrlGuids = GetNavigationTermFromTargetUrlGuids(contextWeb, termStoreId, termSetId, termId, includeInheritedSettings: true, enableExclusions: false);
		if (navigationTermFromTargetUrlGuids == null)
		{
			ULS.SendTraceTag(2099026u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigation.GetFriendlyUrlForResolvedTargetUrl() failed to find a term with ID={0}", termId);
			return null;
		}
		if (navigationTermFromTargetUrlGuids.LinkType != NavigationLinkType.FriendlyUrl)
		{
			return null;
		}
		HttpUrlBuilder httpUrlBuilder = ((remainingUrlSegments.Length != 0) ? navigationTermFromTargetUrlGuids.View.GetResolvedUrl(navigationTermFromTargetUrlGuids.CatalogTargetUrl.Value, null, null) : navigationTermFromTargetUrlGuids.View.GetResolvedUrl(navigationTermFromTargetUrlGuids.TargetUrl.Value, null, null));
		if (httpUrlBuilder == null)
		{
			return null;
		}
		if (httpUrlBuilder.Relativity != HttpUrlRelativity.ServerRelative)
		{
			return null;
		}
		httpUrlBuilder.RemoveExtraSlashes();
		builder.RemoveExtraSlashes();
		if (!StringComparer.OrdinalIgnoreCase.Equals(httpUrlBuilder.Path.AsString, builder.Path.AsString))
		{
			ULS.SendTraceTag(2099027u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomyNavigation.GetFriendlyUrlForResolvedTargetUrl() did not map the URL because the Friendly URL's target points to a different page: {0}", serverRelativeTargetUrl);
			return null;
		}
		HttpUrlQueryBuilder httpUrlQueryBuilder = new HttpUrlQueryBuilder(builder.Query);
		TaxonomyNavigationContext.RemoveTargetUrlQueryParameters(httpUrlQueryBuilder);
		HttpUrlBuilder resolvedDisplayUrlBuilder = navigationTermFromTargetUrlGuids.GetResolvedDisplayUrlBuilder(httpUrlQueryBuilder);
		if (resolvedDisplayUrlBuilder == null)
		{
			ULS.SendTraceTag(2099028u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigation.GetFriendlyUrlForResolvedTargetUrl() Failed to resolve display URL for term with ID={0}", navigationTermFromTargetUrlGuids.Id);
			return null;
		}
		if (remainingUrlSegments.Length > 0)
		{
			resolvedDisplayUrlBuilder.Path.Segments.AddRange(remainingUrlSegments);
		}
		return resolvedDisplayUrlBuilder.ToString();
	}

	internal static bool DoesTargetUrlHaveMultipleFriendlyUrls(SPListItem item, bool includeInheritedSettings)
	{
		IList<NavigationTerm> friendlyUrlsForListItem = GetFriendlyUrlsForListItem(item, includeInheritedSettings);
		if (friendlyUrlsForListItem != null)
		{
			return friendlyUrlsForListItem.Count > 1;
		}
		return false;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static bool SetCrawlAsFriendlyUrlPage(NavigationTerm navigationTerm, bool crawlAsFriendlyUrlPage)
	{
		//IL_01a0: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Invalid comparison between Unknown and I4
		if (navigationTerm == null)
		{
			return false;
		}
		NavigationTermSetAttachedWeb attachedWeb = navigationTerm.TermSet.GetAttachedWeb();
		if (attachedWeb == null || attachedWeb.SiteId != SPContext.Current.Site.ID)
		{
			return false;
		}
		if (!DoesUserHaveNavigationAuthorPermissions(navigationTerm.TermSet, SPContext.Current.Web))
		{
			return false;
		}
		SPWeb val = SPContext.Current.Site.OpenWeb(attachedWeb.WebId);
		try
		{
			foreach (Tuple<SiteMapProviderSettingsBase, CachedAreaLookupBase> effectiveProviderSettings in GetEffectiveProviderSettingsList(new CachedAreaLookupBase(val), includeInheritedSettings: true))
			{
				if (!(effectiveProviderSettings.Item1 is TaxonomySiteMapProviderSettings { Disabled: false } taxonomySiteMapProviderSettings) || taxonomySiteMapProviderSettings.TermSetId != navigationTerm.TermSet.Id)
				{
					continue;
				}
				NavigationTermSetView newView = new NavigationTermSetView(val, taxonomySiteMapProviderSettings.Name);
				NavigationTerm withNewView = navigationTerm.GetWithNewView(newView);
				HttpUrlBuilder resolvedTargetUrlBuilder = withNewView.GetResolvedTargetUrlBuilder(null, null);
				string text = "/" + resolvedTargetUrlBuilder.Path.ToString();
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(val);
				PublishingPage publishingPage = publishingWeb.GetPublishingPage(text);
				if (publishingPage == null)
				{
					continue;
				}
				if (publishingPage.IsFriendlyUrlPage == crawlAsFriendlyUrlPage)
				{
					return true;
				}
				SPFile file = publishingPage.ListItem.File;
				if ((int)file.CheckOutType != 2 && ConsoleUtilities.IsCheckedOutByOtherUser(file))
				{
					return false;
				}
				try
				{
					publishingPage.IsFriendlyUrlPage = crawlAsFriendlyUrlPage;
					publishingPage.ListItem.SystemUpdate();
					ULS.SendTraceTag(2422033u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Updated CrawlAsFriendlyUrlPage flag to {0} for PublishingPage at {1}", crawlAsFriendlyUrlPage, text);
					return true;
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(2422034u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Unable to update CrawlAsFriendlyUrlPage flag on page {0}: {1}", text, ((object)ex2).ToString());
					return false;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static int GetNavigationLcidForWeb(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		CachedAreaLookupBase cachedAreaLookupBase = new CachedAreaLookupBase(web);
		return GetNavigationLcidForWeb(cachedAreaLookupBase.GetCachedAreaOrException());
	}

	internal static int GetNavigationLcidForWeb(ICachedArea cachedArea)
	{
		if (cachedArea.VariationLocaleLcid != -1)
		{
			return cachedArea.VariationLocaleLcid;
		}
		return cachedArea.LanguageLcid;
	}

	internal static void ForceCheckForTaxonomyChanges(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		new TaxonomySession(web, updateCache: true);
	}

	public static void FlushAllCacheContents(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		cache.FlushAllCacheContents(site);
	}

	internal static void FlushSiteFromCacheWithoutSecurityCheck(Guid subscriptionId, Guid siteId)
	{
		cache.FlushSiteFromCacheWithoutSecurityCheck(subscriptionId, siteId);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void FlushSiteFromCache(SPSite site)
	{
		CommonUtilities.ConfirmNotNull(site, "site");
		cache.FlushSiteFromCache(site);
	}

	internal static void FlushWebFromCacheWithoutSecurityCheck(Guid subscriptionId, Guid siteId, Guid webId)
	{
		cache.FlushWebFromCacheWithoutSecurityCheck(subscriptionId, siteId, webId);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void FlushWebFromCache(SPWeb web)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		cache.FlushWebFromCache(web);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public static void FlushTermSetFromCache(SPWeb webForPermissions, Guid termStoreId, Guid termSetId)
	{
		CommonUtilities.ConfirmNotNull(webForPermissions, "webForPermissions");
		cache.FlushTermSetFromCache(webForPermissions, termStoreId, termSetId);
	}

	internal static void FlushTermSetFromCacheWithoutSecurityCheck(SPSite site, Guid termStoreId, Guid termSetId)
	{
		cache.FlushTermSetFromCacheWithoutSecurityCheck(site, termStoreId, termSetId);
	}

	public static void FlushTermSetFromCache(SPWeb webForPermissions, TermSet termSet)
	{
		CommonUtilities.ConfirmNotNull(webForPermissions, "webForPermissions");
		CommonUtilities.ConfirmNotNull(termSet, "termSet");
		TermStore termStore = termSet.TermStore;
		cache.FlushTermSetFromCache(webForPermissions, termStore.Id, termSet.Id);
	}

	public static void FlushTermSetFromCache(SPWeb webForPermissions, NavigationTermSet termSet)
	{
		CommonUtilities.ConfirmNotNull(webForPermissions, "webForPermissions");
		CommonUtilities.ConfirmNotNull(termSet, "termSet");
		cache.FlushTermSetFromCache(webForPermissions, termSet.TermStoreId, termSet.Id);
	}

	public static TaxonomySession CreateTaxonomySessionForEdit(SPWeb contextWeb)
	{
		CommonUtilities.ConfirmNotNull(contextWeb, "contextWeb");
		SPList val = null;
		if (PublishingWeb.IsPublishingWeb(contextWeb))
		{
			PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(contextWeb);
			val = publishingWeb.GetPublishingListWithCleanup(PublishingWeb.PublishingListType.Pages, throwExceptionOnInvalidWeb: false);
		}
		TaxonomySession taxonomySession = null;
		if (val != null)
		{
			ULS.SendTraceTag(1954272u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "TaxonomyNavigation.CreateTaxonomySessionForEdit(): Using \"Pages\" library for Site Collection Group permissions");
			taxonomySession = new TaxonomySession(val, updateCache: true);
		}
		else
		{
			ULS.SendTraceTag(1954273u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "TaxonomyNavigation.CreateTaxonomySessionForEdit(): Unable to find \"Pages\" library; using SPWeb for Site Collection Group permissions");
			taxonomySession = new TaxonomySession(contextWeb, updateCache: true);
		}
		int navigationLcidForWeb = GetNavigationLcidForWeb(contextWeb);
		foreach (TermStore termStore in taxonomySession.TermStores)
		{
			termStore.WorkingLanguage = navigationLcidForWeb;
		}
		return taxonomySession;
	}

	internal static bool DoesUserHaveNavigationAuthorPermissions(Guid attachedSiteId, Guid attachedWebId, SPWeb contextWeb)
	{
		CommonUtilities.ConfirmNotNull(contextWeb, "contextWeb");
		if (contextWeb.CurrentUser == null)
		{
			return false;
		}
		if (attachedSiteId != contextWeb.Site.ID)
		{
			return false;
		}
		string key = string.Join(".", "TaxonomyNavigation.IsCurrentUserAPageAuthor", attachedSiteId.ToString(), attachedWebId.ToString(), ((SPMember)contextWeb.CurrentUser).ID.ToString(CultureInfo.InvariantCulture));
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			bool? flag = current.Items[key] as bool?;
			if (flag.HasValue)
			{
				return flag.Value;
			}
		}
		bool flag2 = false;
		CachedAreaLookupBase cachedAreaLookupBase = new CachedAreaLookupBase(contextWeb.Site, attachedWebId);
		ICachedArea cachedAreaOrNull = cachedAreaLookupBase.GetCachedAreaOrNull();
		if (cachedAreaOrNull != null)
		{
			ICachedList childListByGuid = cachedAreaOrNull.GetChildListByGuid(cachedAreaOrNull.PagesListId);
			if (childListByGuid != null)
			{
				WebNavigationSettings webNavigationSettings = GetWebNavigationSettings(cachedAreaLookupBase);
				if (webNavigationSettings != null)
				{
					flag2 = ((!webNavigationSettings.NavigationEditableByPageAuthors) ? childListByGuid.UserHasRights(contextWeb, (SPBasePermissions)2048) : childListByGuid.UserHasRights(contextWeb, (SPBasePermissions)2));
				}
			}
		}
		if (current != null)
		{
			current.Items[key] = flag2;
		}
		return flag2;
	}

	internal static bool DoesUserHaveNavigationAuthorPermissions(NavigationTermSet termSet, SPWeb contextWeb)
	{
		if (termSet.LoadedFromPersistedData)
		{
			return false;
		}
		NavigationTermSetAttachedWeb attachedWeb = termSet.GetAttachedWeb();
		if (attachedWeb == null)
		{
			return false;
		}
		return DoesUserHaveNavigationAuthorPermissions(attachedWeb.SiteId, attachedWeb.WebId, contextWeb);
	}

	internal static Term GetReaderElevatedNavigationTermIfAuthorized(NavigationTerm navigationTerm, TaxonomySession taxonomySession)
	{
		SPWeb webForPermissions = taxonomySession.WebForPermissions;
		if (webForPermissions == null)
		{
			return null;
		}
		NavigationTermSet termSet = navigationTerm.TermSet;
		Guid termStoreId = termSet.TermStoreId;
		TermStore termStore = taxonomySession.TermStores.FirstOrDefault((TermStore ts) => ts.Id == termStoreId);
		if (termStore == null)
		{
			return null;
		}
		NavigationTermSetView view = navigationTerm.View;
		NavigationTermSetAttachedWeb attachedWeb = termSet.GetAttachedWeb();
		IDisposable disposable = null;
		try
		{
			if (!termSet.LoadedFromPersistedData && attachedWeb != null && attachedWeb.SiteId == webForPermissions.Site.ID && view.ExcludeTermsByPermissions && view.ExcludeDeprecatedTerms && view.IsVisibleInView(navigationTerm))
			{
				disposable = termStore.BeginTermSetElevation(termSet.Id);
			}
			TermSet termSet2 = termStore.GetTermSet(termSet.Id);
			if (termSet2 == null)
			{
				return null;
			}
			Term term = termSet2.GetTerm(navigationTerm.Id);
			if (term == null)
			{
				return null;
			}
			CachedAreaLookupBase cachedAreaLookupBase = ((!(attachedWeb.WebId == webForPermissions.ID)) ? new CachedAreaLookupBase(webForPermissions.Site, attachedWeb.WebId) : new CachedAreaLookupBase(webForPermissions));
			termStore.WorkingLanguage = GetNavigationLcidForWeb(cachedAreaLookupBase.GetCachedAreaOrException());
			return term;
		}
		finally
		{
			disposable?.Dispose();
		}
	}

	internal static IDisposable BeginReaderElevationForTermStores(TaxonomySession taxonomySession)
	{
		List<IDisposable> list = new List<IDisposable>();
		foreach (TermStore termStore in taxonomySession.TermStores)
		{
			list.Add(termStore.BeginReaderElevation());
		}
		return new TaxonomyNavigationElevationScope(list);
	}

	internal static IDisposable BeginElevationIfAuthorized(TaxonomySession taxonomySession)
	{
		SPWeb webForPermissions = taxonomySession.WebForPermissions;
		if (webForPermissions == null)
		{
			return null;
		}
		List<IDisposable> list = new List<IDisposable>();
		foreach (NavigationTermSet termSet in EnumerateNavigationTermSetsForWeb(new CachedAreaLookupBase(webForPermissions), includeInheritedSettings: true, enableExclusions: true))
		{
			if (!DoesUserHaveNavigationAuthorPermissions(termSet, webForPermissions))
			{
				continue;
			}
			TermStore termStore = taxonomySession.TermStores.FirstOrDefault((TermStore ts) => ts.Id == termSet.TermStoreId);
			if (termStore != null)
			{
				IDisposable disposable = termStore.BeginTermSetElevation(termSet.Id);
				if (disposable != null)
				{
					list.Add(disposable);
				}
			}
		}
		return new TaxonomyNavigationElevationScope(list);
	}

	internal static IDisposable BeginElevationRemovingCsomRestrictions()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && !IsElevatedForCsom)
		{
			current.Items["_TaxonomyNavigation_RemovingCsomRestrictions"] = true;
			return new TaxonomyNavigationElevationScope(current);
		}
		return new TaxonomyNavigationElevationScope((HttpContext)null);
	}
}
