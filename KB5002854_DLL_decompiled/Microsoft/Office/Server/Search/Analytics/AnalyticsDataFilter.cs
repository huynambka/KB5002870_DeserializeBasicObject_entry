using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class AnalyticsDataFilter
{
	internal static bool FilterOutRequestUsageEntry(SPRequestUsageDefinition requestUsageDefinition, SPRequestUsageEntry entry)
	{
		if (entry.WebApplicationId == Guid.Empty)
		{
			ULS.SendTraceTag(284510u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry filtered out. WebApplicationId missing.");
			return true;
		}
		if (entry.SiteId == Guid.Empty)
		{
			ULS.SendTraceTag(99528u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry filtered out. SiteId missing.");
			return true;
		}
		if (string.Compare(entry.RequestType, "GET", StringComparison.OrdinalIgnoreCase) != 0)
		{
			ULS.SendTraceTag(1855971u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. Non GET request.", entry.DocNameAndPath);
			return true;
		}
		if (!string.IsNullOrEmpty(entry.RequestManagementRoutedServerUrl) || entry.RequestManagementThrottled)
		{
			ULS.SendTraceTag(1671637u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.VerboseEx, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. Web Router entry.", entry.DocNameAndPath);
			return true;
		}
		if (string.IsNullOrEmpty(entry.DocNameAndPath))
		{
			ULS.SendTraceTag(1127642u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry filtered out. Empty DocNameAndPath.");
			return true;
		}
		if ((SPPersistedObject)(object)requestUsageDefinition != (SPPersistedObject)null && requestUsageDefinition.FilterRequest((int)entry.HttpStatus, entry.DocNameAndPath, entry.UserAgent, ((SPUsageEntry)entry).User))
		{
			ULS.SendTraceTag(99529u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. Doesn't pass the page view filters.", entry.DocNameAndPath);
			return true;
		}
		if (!string.IsNullOrEmpty(entry.UserAgent))
		{
			if (entry.UserAgent.StartsWith("MSWAC", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1708485u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. MSWAC entry.", entry.DocNameAndPath);
				return true;
			}
			if (entry.UserAgent.IndexOf("OneNote", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				ULS.SendTraceTag(930461u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. OneNote entry.", entry.DocNameAndPath);
				return true;
			}
			if (entry.UserAgent.IndexOf("Microsoft Office Existence Discovery", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				ULS.SendTraceTag(1602327u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilterr: SPRequestUsageEntry '<name>{0}</name>' filtered out. UserAgent 'Microsoft Office Existence Discovery' entry.", entry.DocNameAndPath);
				return true;
			}
			if (entry.UserAgent.IndexOf("Microsoft Office Protocol Discovery", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				ULS.SendTraceTag(1708486u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilterr: SPRequestUsageEntry '<name>{0}</name>' filtered out. UserAgent 'Microsoft Office Protocol Discovery' entry.", entry.DocNameAndPath);
				return true;
			}
		}
		if (entry.DocNameAndPath.Contains("/_layouts/"))
		{
			ULS.SendTraceTag(1127643u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. _layouts page.", entry.DocNameAndPath);
			return true;
		}
		if (entry.DocNameAndPath.Contains("/_vti_"))
		{
			ULS.SendTraceTag(1127644u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. _vti_* page.", entry.DocNameAndPath);
			return true;
		}
		if (entry.DocNameAndPath.Contains("/_api/"))
		{
			ULS.SendTraceTag(20797192u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. _api page.", entry.DocNameAndPath);
			return true;
		}
		if (entry.DocNameAndPath.IndexOf("/Forms/", StringComparison.OrdinalIgnoreCase) >= 0 && entry.DocNameAndPath.IndexOf("videoplayerpage.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			ULS.SendTraceTag(2130064u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPRequestUsageEntry '<name>{0}</name>' filtered out. videoplayerpage.aspx page.", entry.DocNameAndPath);
			return true;
		}
		return false;
	}

	internal static bool FilterOutAnalyticsUsageEntryCustom(SPAnalyticsUsageEntry analyticsUsageEntry, SearchServiceApplicationProxy proxy)
	{
		AnalyticsTenantSettingsCache analyticsTenantSettingsCache = AnalyticsTenantSettingsCacheManager.GetAnalyticsTenantSettingsCache(proxy);
		AnalyticsTenantConfig analyticsTenantConfig = analyticsTenantSettingsCache[((SPUsageEntry)analyticsUsageEntry).SiteSubscriptionId];
		bool flag = ((SPUsageEntry)analyticsUsageEntry).SiteSubscriptionId != Guid.Empty;
		AnalyticsTenantConfig analyticsTenantConfig2 = (flag ? analyticsTenantSettingsCache[Guid.Empty] : analyticsTenantConfig);
		AnalyticsEventTypeDefinition analyticsEventTypeDefinition = null;
		bool bHashUserName = true;
		if (flag && FilterOutRequestUsageEntryCustomHelper(analyticsUsageEntry, analyticsTenantConfig2, ref bHashUserName))
		{
			return true;
		}
		if (analyticsTenantConfig != null)
		{
			if (FilterOutRequestUsageEntryCustomHelper(analyticsUsageEntry, analyticsTenantConfig, ref bHashUserName))
			{
				return true;
			}
			if (analyticsUsageEntry.EventTypeId == 0)
			{
				analyticsEventTypeDefinition = analyticsTenantConfig.EventTypeDefinitions[analyticsUsageEntry.AppEventTypeId];
				if (analyticsEventTypeDefinition == null)
				{
					return true;
				}
				analyticsUsageEntry.EventTypeId = analyticsEventTypeDefinition.EventTypeId;
			}
			if (FilterOutValueAgainstFilters(analyticsUsageEntry.ItemId, analyticsTenantConfig.EventUrlFilters) || FilterOutValueAgainstFilters(((SPUsageEntry)analyticsUsageEntry).User, analyticsTenantConfig.EventUserFilters))
			{
				return true;
			}
		}
		else
		{
			if (!analyticsTenantSettingsCache.PreFetchSucceeded)
			{
				ULS.SendTraceTag(1622537u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "FilterOutAnalyticsUsageEntryCustom: SPAnalyticsUsageEntry filtered out because tenant settings could not be loaded.");
				return true;
			}
			if (analyticsUsageEntry.EventTypeId == 0)
			{
				ULS.SendTraceTag(1671638u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "FilterOutAnalyticsUsageEntryCustom: SPAnalyticsUsageEntry filtered out because the custom event type id was not registered.");
				return true;
			}
		}
		if (analyticsEventTypeDefinition == null)
		{
			analyticsEventTypeDefinition = analyticsTenantConfig2.EventTypeDefinitions[analyticsUsageEntry.EventTypeId];
		}
		ULS.ShipAssertTag(2472078u, ULSCat.msoulscat_SEARCH_Analytics, analyticsEventTypeDefinition != null);
		if (analyticsEventTypeDefinition == null)
		{
			ULS.SendTraceTag(2472079u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "FilterOutAnalyticsUsageEntryCustom: SPAnalyticsUsageEntry filtered out because the event type was not registered.");
			return true;
		}
		if (((SPUsageEntry)analyticsUsageEntry).User.StartsWith("anon:", StringComparison.OrdinalIgnoreCase) && (analyticsEventTypeDefinition.Options & EventOptions.AllowAnonymousWrite) != EventOptions.AllowAnonymousWrite)
		{
			ULS.SendTraceTag(2472080u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "FilterOutAnalyticsUsageEntryCustom: SPAnalyticsUsageEntry filtered out because the event was logged anonymously, which is disabled per the event type definition.");
			return true;
		}
		analyticsUsageEntry.ItemId = AnalyticsUtils.RemapUrl(analyticsUsageEntry.SiteId, analyticsUsageEntry.ItemId);
		if (bHashUserName)
		{
			((SPUsageEntry)analyticsUsageEntry).User = AnalyticsUtils.GenerateUserHash(((SPUsageEntry)analyticsUsageEntry).User);
		}
		return false;
	}

	private static bool FilterOutRequestUsageEntryCustomHelper(SPAnalyticsUsageEntry analyticsUsageEntry, AnalyticsTenantConfig tenantConfig, ref bool bHashUserName)
	{
		if (tenantConfig != null)
		{
			if ((tenantConfig.Options & AnalyticsTenantSettingOptions.AnalyticsDisabled) == AnalyticsTenantSettingOptions.AnalyticsDisabled)
			{
				return true;
			}
			if ((tenantConfig.Options & AnalyticsTenantSettingOptions.DoNotHashUserName) == AnalyticsTenantSettingOptions.DoNotHashUserName)
			{
				bHashUserName = false;
			}
			if (FilterOutValueAgainstFilters(analyticsUsageEntry.ItemId, tenantConfig.EventUrlFilters) || FilterOutValueAgainstFilters(((SPUsageEntry)analyticsUsageEntry).User, tenantConfig.EventUserFilters))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool FilterOutRequestUsageEntryCustom(SPRequestUsageEntry entry, SearchServiceApplicationProxy proxy)
	{
		AnalyticsTenantSettingsCache analyticsTenantSettingsCache = AnalyticsTenantSettingsCacheManager.GetAnalyticsTenantSettingsCache(proxy);
		bool bHashUserName = true;
		if (FilterOutRequestUsageEntryCustomHelper(entry, analyticsTenantSettingsCache, Guid.Empty, ref bHashUserName) || (((SPUsageEntry)entry).SiteSubscriptionId != Guid.Empty && FilterOutRequestUsageEntryCustomHelper(entry, analyticsTenantSettingsCache, ((SPUsageEntry)entry).SiteSubscriptionId, ref bHashUserName)))
		{
			return true;
		}
		entry.ServerUrl = AnalyticsUtils.RemapUrl(entry.SiteId, entry.ServerUrl);
		if (bHashUserName)
		{
			((SPUsageEntry)entry).User = AnalyticsUtils.GenerateUserHash(((SPUsageEntry)entry).User);
		}
		return false;
	}

	private static bool FilterOutRequestUsageEntryCustomHelper(SPRequestUsageEntry entry, AnalyticsTenantSettingsCache settingsCache, Guid tenantId, ref bool bHashUserName)
	{
		AnalyticsTenantConfig analyticsTenantConfig = settingsCache[tenantId];
		if (analyticsTenantConfig != null)
		{
			if ((analyticsTenantConfig.Options & AnalyticsTenantSettingOptions.AnalyticsDisabled) == AnalyticsTenantSettingOptions.AnalyticsDisabled)
			{
				return true;
			}
			if ((analyticsTenantConfig.Options & AnalyticsTenantSettingOptions.DoNotHashUserName) == AnalyticsTenantSettingOptions.DoNotHashUserName)
			{
				bHashUserName = false;
			}
			if (FilterOutValueAgainstFilters(entry.DocNameAndPath, analyticsTenantConfig.EventUrlFilters) || FilterOutValueAgainstFilters(entry.UserAgent, analyticsTenantConfig.EventUserAgentFilters) || FilterOutValueAgainstFilters(((SPUsageEntry)entry).User, analyticsTenantConfig.EventUserFilters))
			{
				return true;
			}
		}
		else if (!settingsCache.PreFetchSucceeded)
		{
			ULS.SendTraceTag(1622538u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "AnalyticsDataFilter: SPRequestUsageEntry filtered out because tenant settings could not be loaded.");
			return true;
		}
		return false;
	}

	private static bool FilterOutValueAgainstFilters(string entryValue, IList<string> filters)
	{
		if (!string.IsNullOrEmpty(entryValue) && filters != null && filters.Count > 0)
		{
			foreach (string filter in filters)
			{
				if (!string.IsNullOrEmpty(filter) && entryValue.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool FilterOutAnalyticsUsageEntry(SPAnalyticsUsageEntry entry)
	{
		if (entry.WebApplicationId == Guid.Empty)
		{
			ULS.SendTraceTag(284511u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPAnalyticsUsageEntry filtered out. WebApplicationId missing.");
			return true;
		}
		if (entry.SiteId == Guid.Empty)
		{
			ULS.SendTraceTag(272193u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "AnalyticsDataFilter: SPAnalyticsUsageEntry filtered out. SiteId missing.");
			return true;
		}
		return false;
	}
}
