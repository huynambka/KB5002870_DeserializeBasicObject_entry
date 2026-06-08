using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class AnalyticsTenantSettingsCacheManager
{
	private static ThreadSafeDictionary<Guid, AnalyticsTenantSettingsCache> _analyticsTenantSettingsCaches = new ThreadSafeDictionary<Guid, AnalyticsTenantSettingsCache>();

	internal static AnalyticsTenantSettingsCache GetAnalyticsTenantSettingsCache(SearchServiceApplication searchApp)
	{
		return GetAnalyticsTenantSettingsCache(searchApp, forceRefresh: false);
	}

	internal static AnalyticsTenantSettingsCache GetAnalyticsTenantSettingsCache(SearchServiceApplication searchApp, bool forceRefresh)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			return null;
		}
		if (forceRefresh || !_analyticsTenantSettingsCaches.TryGetValue(((SPPersistedObject)searchApp).Id, out var value))
		{
			ULS.SendTraceTag(1345743u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Creating new AnalyticsTenantSettings cache (force = {0}) for {1}", forceRefresh, ((SPPersistedObject)searchApp).DisplayName);
			value = new AnalyticsTenantSettingsCache(searchApp);
			_analyticsTenantSettingsCaches[((SPPersistedObject)searchApp).Id] = value;
		}
		return value;
	}

	internal static AnalyticsTenantSettingsCache GetAnalyticsTenantSettingsCache(SearchServiceApplicationProxy searchProxy)
	{
		return GetAnalyticsTenantSettingsCache(searchProxy, asynchronous: false, forceRefresh: false);
	}

	internal static AnalyticsTenantSettingsCache GetAnalyticsTenantSettingsCache(SearchServiceApplicationProxy searchProxy, bool asynchronous, bool forceRefresh)
	{
		if ((SPPersistedObject)(object)searchProxy == (SPPersistedObject)null)
		{
			return null;
		}
		if (forceRefresh || !_analyticsTenantSettingsCaches.TryGetValue(((SPPersistedObject)searchProxy).Id, out var value))
		{
			ULS.SendTraceTag(1345747u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Creating new AnalyticsTenantSettings cache (force = {0}) for {1}", forceRefresh, ((SPPersistedObject)searchProxy).Name);
			value = new AnalyticsTenantSettingsCache(searchProxy, asynchronous);
			_analyticsTenantSettingsCaches[((SPPersistedObject)searchProxy).Id] = value;
		}
		return value;
	}
}
