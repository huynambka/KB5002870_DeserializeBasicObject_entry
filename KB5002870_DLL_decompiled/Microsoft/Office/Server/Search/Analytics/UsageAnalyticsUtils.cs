using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.UsageAnalytics.Analysis;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.AzureClient;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class UsageAnalyticsUtils
{
	internal static void HandleAzureUpload(SearchServiceApplication ssa, Dictionary<string, string> analysisConfig)
	{
		bool flag = SearchAdminUtils.IsSpo() && analysisConfig.ContainsKey(UsageAnalyticsConstants.UaIsAzureUploadEnabled) && Convert.ToBoolean(analysisConfig[UsageAnalyticsConstants.UaIsAzureUploadEnabled]);
		bool flag2 = SearchAdminUtils.IsSpo() && !analysisConfig.ContainsKey(UsageAnalyticsConstants.UaIsAzureUploadEnabled) && Flighting.IsFeatureEnabled("TWSUseChangelogCachesUA");
		if (flag || flag2)
		{
			GetLatestStateFiles(ssa, analysisConfig);
		}
	}

	private static void GetLatestStateFiles(SearchServiceApplication ssa, Dictionary<string, string> analysisConfig)
	{
		AzureConfiguration options = AzureConfiguration.CreateFromSsaProperties(ssa);
		StateFileClient api = new StateFileClient(options);
		string latestCacheVersion = GetLatestCacheVersion(api, "pre-cacheTableMain");
		string latestCacheVersion2 = GetLatestCacheVersion(api, "pre-cacheTableRelationships");
		analysisConfig[UsageAnalyticsConstants.UaLatestMainCache] = latestCacheVersion;
		analysisConfig[UsageAnalyticsConstants.UaLatestRelationsCache] = latestCacheVersion2;
	}

	private static string GetLatestCacheVersion(StateFileClient api, string cache)
	{
		try
		{
			ULS.SendTraceTag(36219010u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "[UsageAnalytics] Getting latest cache version for cache: {0}", new object[1] { cache });
			string text = api.LatestCache("UsageAnalytics", cache);
			ULS.SendTraceTag(36219011u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "[UsageAnalytics] Found latest cache version for cache {0}: {1}", new object[2] { cache, text });
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36219012u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "[UsageAnalytics] Unable to get latest cache version from Azure for cache {0}. Error: {1}", new object[2] { cache, ex });
			throw;
		}
	}

	internal static bool CheckEventStore(SearchServiceApplication searchApp, string UATimerJobId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		try
		{
			AnalyticsEventStore val = new AnalyticsEventStore(searchApp);
			DateTime utcNow = DateTime.UtcNow;
			val.GetFileList(utcNow, utcNow);
		}
		catch (Exception ex)
		{
			ULS.SendMappedEventTag(24937889u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsEventStoreNotAvailable, new object[1] { UATimerJobId });
			ULS.SendTraceTag(24937890u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Unable to get event store: {0}. Skipping analysis.", new object[1] { ex });
			return false;
		}
		return true;
	}

	internal static bool GetEventTypeConfiguration(SearchServiceApplication searchApp, string UATimerJobId, out AnalyticsTenantConfigCollection tenantConfig, bool initialRun)
	{
		if (VariantConfiguration.IsFeatureEnabled((ExpFeatureId)20915769))
		{
			try
			{
				AnalyticsEventTypeDefinitionCollection.EnsureOOBEventTypeDefinitionsCurrent(searchApp);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24937891u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)10, "Unable to validate whether OOB event type definition collection is up to date and update it: {0}", new object[1] { ex });
			}
		}
		try
		{
			tenantConfig = AnalyticsTenantConfigCollection.GetLocal(searchApp);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(24937920u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "Unable to instantiate AnalyticsTenantConfigCollection(): {0}", new object[1] { ex2 });
			tenantConfig = null;
		}
		if (tenantConfig == null)
		{
			ULS.SendMappedEventTag(24937921u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsEventConfigNotAvailable, new object[1] { UATimerJobId });
			if (initialRun)
			{
				ULS.SendTraceTag(24937922u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Unable to get event configuration. Skipping analysis.");
				return false;
			}
			ULS.SendTraceTag(24937923u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Unable to get event configuration, using old configuration.");
		}
		return true;
	}

	internal static Dictionary<Guid, Dictionary<long, EventType>> ConvertEventTypeConfig(AnalyticsTenantConfigCollection tenantConfig)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Guid, Dictionary<long, EventType>> dictionary = new Dictionary<Guid, Dictionary<long, EventType>>();
		foreach (AnalyticsTenantConfig item in tenantConfig)
		{
			AnalyticsTenantConfig val = item;
			Dictionary<long, EventType> dictionary2 = new Dictionary<long, EventType>();
			dictionary[val.RawTenantId] = dictionary2;
			ULS.SendTraceTag(24937924u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Adding {0} event type definitions for tenant id {1}, raw tenant id {2}", new object[3]
			{
				val.EventTypeDefinitions.Count,
				val.TenantId,
				val.RawTenantId
			});
			foreach (AnalyticsEventTypeDefinition eventTypeDefinition in val.EventTypeDefinitions)
			{
				EventType val2 = new EventType();
				val2.EventTypeId = eventTypeDefinition.EventTypeId;
				val2.AggregationType = eventTypeDefinition.AggregationType;
				val2.RecentPopularityTimeframe = eventTypeDefinition.RecentPopularityTimeframe;
				val2.RecommendationWeight = eventTypeDefinition.RecommendationWeight;
				val2.TailTrimming = eventTypeDefinition.TailTrimming;
				val2.EventRateWeight = eventTypeDefinition.RelevanceWeight;
				dictionary2[eventTypeDefinition.EventTypeId] = val2;
			}
		}
		return dictionary;
	}

	internal static void ClearPendingDeletes(Dictionary<string, string> config, SearchServiceApplication searchApp)
	{
		//IL_010d: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!config.ContainsKey(UsageAnalyticsConstants.UaDeleteConfig) || string.IsNullOrEmpty(config[UsageAnalyticsConstants.UaDeleteConfig]))
			{
				return;
			}
			AnalyticsReportingApi val = new AnalyticsReportingApi(searchApp);
			Dictionary<Guid, List<DeleteConfig>> dictionary;
			try
			{
				dictionary = UsageAnalyticsConfig.DeserializeFromBase64<Dictionary<Guid, List<DeleteConfig>>>(config[UsageAnalyticsConstants.UaDeleteConfig]);
			}
			catch (Exception ex)
			{
				try
				{
					dictionary = UsageAnalyticsConfig.DeserializeFromBase64WithVersionConversion<Dictionary<Guid, List<DeleteConfig>>>(ex, config[UsageAnalyticsConstants.UaDeleteConfig]);
				}
				catch (SerializationException)
				{
					dictionary = new Dictionary<Guid, List<DeleteConfig>>();
					ULS.SendTraceTag(24937925u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Unable to deserialize DeleteConfig from previous analysis run. Ignoring it.");
				}
			}
			foreach (Guid key in dictionary.Keys)
			{
				foreach (DeleteConfig item in dictionary[key])
				{
					val.ResetPendingDelete(key, item.SiteId, item.Scope, item.EventTypeId);
				}
			}
			ULS.SendTraceTag(24937926u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Cleared delete config from previous run.");
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(24937927u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Unable to clear pending deletes: {0}", new object[1] { ex4 });
		}
	}

	internal static void HandleTenantMoveImportRename(Dictionary<string, string> config, SearchServiceApplication searchApp, string analysisName)
	{
		IEnumerable<SearchAnalyticsReportingDatabase> databases = searchApp.AnalyticsReportingStores.Select((AnalyticsReportingStore store) => store.Database);
		AnalyticsJobUtils.RenameImportTablesForAnalysis(analysisName, databases);
		config["ProcessImportTables"] = (AnalyticsJobUtils.ProcessingTablesExists(analysisName, databases) ? bool.TrueString : bool.FalseString);
	}

	internal static DateTime ParseTime(string inputDate)
	{
		if (!DateTime.TryParseExact(inputDate, UsageAnalyticsConstants.UaDateFormat, UsageAnalyticsConstants.UaCultureInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var result) && !DateTime.TryParseExact(inputDate, UsageAnalyticsConstants.UaDateFormatWithSeconds, UsageAnalyticsConstants.UaCultureInfo, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out result))
		{
			throw new Exception(string.Format(CultureInfo.InvariantCulture, "Processing time is not on the expected format: {0}.", new object[1] { UsageAnalyticsConstants.UaDateFormat }));
		}
		return result;
	}

	internal static void SetDateConfig(Dictionary<string, string> config, DateTime start, int dayOffset)
	{
		string uaDateFormat = UsageAnalyticsConstants.UaDateFormat;
		CultureInfo uaCultureInfo = UsageAnalyticsConstants.UaCultureInfo;
		start = start.AddHours(-dayOffset);
		config[UsageAnalyticsConstants.UaAnalysisStartDate] = start.ToString(uaDateFormat, uaCultureInfo);
		config[UsageAnalyticsConstants.UaAnalysisEndDate] = start.AddDays(1.0).AddHours(-1.0).ToString(uaDateFormat, uaCultureInfo);
		config[UsageAnalyticsConstants.UaProcessingDate] = config[UsageAnalyticsConstants.UaAnalysisEndDate];
	}

	internal static Dictionary<Guid, List<DeleteConfig>> GetDeleteConfig(SearchServiceApplication searchApp, string UATimerJobId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		AnalyticsReportingApi val = new AnalyticsReportingApi(searchApp);
		int num = 8192;
		byte[] array = null;
		List<AnalyticsDataPendingDelete> list = new List<AnalyticsDataPendingDelete>();
		try
		{
			List<AnalyticsDataPendingDelete> allPendingDeletes = val.GetAllPendingDeletes(num, ref array);
			while (allPendingDeletes != null && allPendingDeletes.Count > 0)
			{
				list.AddRange(allPendingDeletes);
				allPendingDeletes = val.GetAllPendingDeletes(num, ref array);
			}
		}
		catch (Exception ex)
		{
			ULS.SendMappedEventTag(24937928u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsDeleteConfigNotAvailable, new object[1] { UATimerJobId });
			ULS.SendTraceTag(24937929u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Unable to retrieve pending deletes): {0}", new object[1] { ex });
		}
		Dictionary<Guid, List<DeleteConfig>> dictionary = new Dictionary<Guid, List<DeleteConfig>>();
		foreach (AnalyticsDataPendingDelete item in list)
		{
			if (!dictionary.TryGetValue(item.RawTenantId, out var value))
			{
				value = new List<DeleteConfig>();
				dictionary[item.RawTenantId] = value;
			}
			List<DeleteConfig> list2 = value;
			DeleteConfig val2 = new DeleteConfig();
			val2.EventTypeId = item.EventType;
			val2.SiteId = item.SiteId;
			val2.Scope = item.DeleteScope;
			list2.Add(val2);
		}
		return dictionary;
	}
}
