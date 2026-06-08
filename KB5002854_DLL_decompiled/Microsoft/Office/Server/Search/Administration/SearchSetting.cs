using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Monitoring;
using Microsoft.Office.Server.Search.Query;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class SearchSetting
{
	internal enum SearchSettingDatabaseType
	{
		Schema,
		Config
	}

	internal class SearchSettingId
	{
		internal string Name { get; private set; }

		internal SearchSettingDatabaseType DatabaseTable { get; private set; }

		public SearchSettingId(string name, SearchSettingDatabaseType databaseTable)
		{
			Name = name;
			DatabaseTable = databaseTable;
		}
	}

	private SearchServiceApplication searchApp;

	private SearchSettingDatabaseType databaseType;

	private string settingName;

	private string displayName;

	private object defaultValue;

	private object value;

	private static string schemaDatabaseTable = "Schema";

	private static string configDatabaseTable = "Config";

	internal static string Setting_Refinement_MaxNumRefinersLimitUI_Warning = "Refinement_MaxNumRefinersLimitUI_Warning";

	internal static string Setting_Refinement_MaxNumRefinersLimitUI_Error = "Refinement_MaxNumRefinersLimitUI_Error";

	internal static string Setting_TenantPartitioning_ClientCacheTTLMS = "TenantPartitioning_ClientCacheTTLMS";

	internal static string Setting_TenantPartitioning_DeleteTimeoutMS = "TenantPartitioning_DeleteTimeoutMS";

	internal static string Setting_TenantPartitioning_SynchronizeIntervalMS = "TenantPartitioning_SynchronizeIntervalMS";

	internal static string Setting_TenantPartitioning_MaxMovesPerIndexSystem = "TenantPartitioning_MaxMovesPerIndexSystem";

	internal static string Setting_TenantPartitioning_MaxPendingDeleteTenant = "TenantPartitioning_MaxPendingDeleteTenant";

	internal static string Setting_TenantPartitioning_MinTenantSizeOnLargeSystems = "TenantPartitioning_MinTenantSizeOnLargeSystems";

	internal static string Setting_TenantPartitioning_TenantSizeSyncIntervalMS = "TenantPartitioning_TenantSizeSyncIntervalMS";

	internal static string Setting_TenantPartitioning_PercentageCrawledForMoveSuccess = "TenantPartitioning_PercentageCrawledForMoveSuccess";

	internal static string Setting_TenantPartitioning_UpdateGroupSyncTimeoutMS = "TenantPartitioning_UpdateGroupSyncTimeoutMS";

	internal static string Setting_TenantPartitioning_SmallFSIndexSystemsPerNode = "TenantPartitioning_SmallFSIndexSystemsPerNode";

	internal static string Setting_TenantPartitioning_SmallGSIndexSystemsPerNode = "TenantPartitioning_SmallGSIndexSystemsPerNode";

	internal static string Setting_SchemaCatalog_VersionsToKeep = "SchemaCatalog_VersionsToKeep";

	internal static string Setting_MasterMerge_MaxMasterPartSize = "MAX_MASTER_PART_SIZE";

	internal static string Setting_MasterMerge_MaxMasterPartSizePercentage = "MAX_MASTER_PART_SIZE_PERCENTAGE";

	internal static string Setting_MasterMerge_ForceMasterMergeRatio = "FORCE_MASTER_MERGE_RATIO";

	internal static string Setting_MasterMerge_MultiMasterMergeForceMasterMergeRatio = "MULTI_MASTER_FORCE_MASTER_MERGE_RATIO";

	internal static string Setting_MasterMerge_ForceMasterMergeExlistRatio = "FORCE_MASTER_MERGE_EXCLUSION_LISTED_RATIO";

	internal static string Setting_LeaveBehind_Timeout = "LEAVE_BEHIND_TIMOUT_IN_SECONDS";

	internal static string Setting_LeaveBehind_OptimisticTimeout = "LEAVE_BEHIND_OPTIMISTIC_TIMEOUT_IN_SECONDS";

	internal string DisplayName => displayName;

	internal object Value => value;

	internal object DefaultValue => defaultValue;

	protected string SettingName => settingName;

	protected SearchServiceApplication SearchApp => searchApp;

	internal SearchSetting(SearchServiceApplication searchApplication, SearchSettingDatabaseType dbType, string name, object defaultVal)
	{
		searchApp = searchApplication;
		string text = dbType switch
		{
			SearchSettingDatabaseType.Schema => schemaDatabaseTable, 
			SearchSettingDatabaseType.Config => configDatabaseTable, 
			_ => throw new InvalidEnumArgumentException("dbType", (int)dbType, typeof(SearchSettingDatabaseType)), 
		};
		databaseType = dbType;
		settingName = name;
		displayName = text + ":" + settingName;
		defaultValue = defaultVal;
		value = defaultVal;
	}

	internal SearchSetting(SearchServiceApplication searchApplication, SearchSettingId id, object defaultVal)
		: this(searchApplication, id.DatabaseTable, id.Name, defaultVal)
	{
	}

	internal static void Initialize(SearchServiceApplication searchApplication, List<SearchSetting> searchSettings)
	{
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0942: Expected O, but got Unknown
		Flighting.InitializeSharePointFlighting();
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_SecTrimCacheSize", 1000, 1, int.MaxValue));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_SecTrimMultiplier", 2.6f, 1.001f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_NearDupMultiplier", 1.8f, 1.001f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_JoinMultiplier", 10f, 1.001f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_JoinSdidMultiplier", 1.01f, 1.001f, 100f));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_MaxResultsReturned", 10000, 0, int.MaxValue));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_UseSqlFirstJoinStrategy", defaultVal: false));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_AvoidSqlOuterJoins", defaultVal: false));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "ForceAliasNormalisationEnabled", defaultVal: false));
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_MarsUrl", string.Empty));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qp_QueryMode", 2, 0, 2));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_AggregationIntervalMinutes", 1, 1, 60));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_BufferFlushThreshold", 5000, 0, 50000));
		string defaultVal = (SearchAdminUtils.IsSpo() ? "ApplicationType;TenantId;Constellation" : "ApplicationType;TenantId");
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_AggregationFilters", defaultVal));
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, TraceDiagnosticsProvider.QueryHealthMonitoringVerboseFilterValues, ""));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, TraceDiagnosticsProvider.QueryHealthMonitoringVerboseLatencyThresholdMs, 60000, 0, 1440000));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_BufferFlushThreshold", 5000, 0, 50000));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_MaxSizeMB", 12288, 1, 102400));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_RetentionPeriodDays", 14, 1, 28));
		string[] queryHealthMonitoringConfigurableComponents = TraceDiagnosticsProvider.QueryHealthMonitoringConfigurableComponents;
		foreach (string text in queryHealthMonitoringConfigurableComponents)
		{
			searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, TraceDiagnosticsProvider.QueryHealthMonitoringVerbose + "_" + text, defaultVal: false));
			searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_AggregationFilters_" + text, ""));
			searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, TraceDiagnosticsProvider.QueryHealthMonitoringVerboseFilterValues + "_" + text, ""));
			searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, TraceDiagnosticsProvider.QueryHealthMonitoringVerboseLatencyThresholdMs + "_" + text, 60000, 0, 1440000));
			searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_MaxSizeMB_" + text, -1, -1, 102400));
			if (!string.Equals(text, "Counters"))
			{
				searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_RetentionPeriodDays_" + text, -1, -1, 28));
			}
		}
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_RetentionPeriodDays_Counters", 7, -1, 28));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_LatencyTrendBucketMs", 50, 10, 1000));
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_LatencyTrendReportComponent", "OM"));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_LatencyTrendUseAggregation", defaultVal: false));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_PersistDiagnosticsCounters", defaultVal: true));
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "qhm_SubFlowCategories", ""));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingUpdateConfigurationIntervalSeconds", 60, 1, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingUpdateDecisionsIntervalSeconds", 20, 1, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingHistoryIntervalMinutes", 5, 1, int.MaxValue));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "UseAverageQueryThrottlingTrendType", defaultVal: true));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingTrendMinNumQueries", 20, 1, int.MaxValue));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string eDiscoveryClientType in QueryClientTypeUtils.EDiscoveryClientTypes)
		{
			stringBuilder.AppendFormat("{0};", eDiscoveryClientType);
		}
		searchSettings.Add(new StringSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingTrendExcludeClientTypes", stringBuilder.ToString()));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingHistoryIntervalTimeoutMinutes", 20, 1, int.MaxValue));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "LogQueryThrottlingDiagnosticsCounters", defaultVal: true));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Config, "QueryThrottlingIgnoreRemoteProviderLatencies", defaultVal: true));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "ANCHOR_FORCE_MASTER_MERGE_RATIO", 1f, 0f, 100f));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "PASSIVE_QUERY_COMPONENT_MM_BACKOFF", defaultVal: false));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MASTER_MERGE_THROTTLE_TYPE", 0f, 0f, 2f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MASTER_MERGE_THROTTLE_DELAY_TYPE", 0f, 0f, 1f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MASTER_MERGE_THROTTLE_TIME", 10f, 0f, 5000f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MASTER_MERGE_EXECUTE_TIME_INTERVAL", 50f, 0f, 3600000f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MASTER_MERGE_EXECUTE_BYTE_INTERVAL", 65536f, 0f, 1.0737418E+09f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SHADOW_MERGE_THROTTLE_TYPE", 0f, 0f, 2f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SHADOW_MERGE_THROTTLE_DELAY_TYPE", 0f, 0f, 1f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SHADOW_MERGE_THROTTLE_TIME", 10f, 0f, 5000f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SHADOW_MERGE_EXECUTE_TIME_INTERVAL", 50f, 0f, 3600000f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SHADOW_MERGE_EXECUTE_BYTE_INTERVAL", 65536f, 0f, 1.0737418E+09f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "SECONDS_BEFORE_ABORTING_PROPAGATION_TASK", 300f, 0f, 2.1474836E+09f));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "ScopeRule_UrlFolder_UseCrawlZone", defaultVal: false));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_SchemaCatalog_VersionsToKeep, 5, 1, 10000));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_MaxMasterPartSize, 2500000, 1000, int.MaxValue));
		if (Flighting.IsFeatureEnabled("TWSFourPartMultiMasterMerge"))
		{
			searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_MaxMasterPartSizePercentage, 27, 0, 100));
		}
		else
		{
			searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_MaxMasterPartSizePercentage, 35, 0, 100));
		}
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_ForceMasterMergeRatio, 5f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_MultiMasterMergeForceMasterMergeRatio, 20f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, Setting_MasterMerge_ForceMasterMergeExlistRatio, 5f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MM_RATIO_CHECK_INTERVAL", 15f, -1f, 1000000f));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "USE_MM_BLACKOUT", defaultVal: false));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "BLACKOUT_FORCE_MM_RATIO", 25f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "BLACKOUT_FORCE_MM_EXCLUSION_LISTED_RATIO", 25f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "NON_BLACKOUT_FORCE_MM_RATIO", 5f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "NON_BLACKOUT_FORCE_MM_EXCLUSION_LISTED_RATIO", 5f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MM_BLACKOUT_START_MIN_FROM_MIDNIGHT", 300f, 0f, 1439f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MM_BLACKOUT_DURATION_MINUTES", 960f, 0f, 1439f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "FORCE_MASTER_MERGE_CONCURRENT_RATIO", 50f, 0f, 100f));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MM_CONCURRENT_MIRROR_MAX", 0f, 0f, 1000f));
		searchSettings.Add(new BooleanSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "USE_MM_TRIGGER", defaultVal: false));
		searchSettings.Add(new FloatSearchSetting(searchApplication, SearchSettingDatabaseType.Schema, "MM_TRIGGER_MIN_FROM_MIDNIGHT", 5f, 0f, 1439f));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_Refinement_MaxNumRefinersLimitUI_Warning, 10, 1, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_Refinement_MaxNumRefinersLimitUI_Error, 20, 1, int.MaxValue));
		int defaultVal2 = 900;
		if (Flighting.IsFeatureEnabled("TWSShortLeaveBehindTimeout"))
		{
			defaultVal2 = 35;
			ULS.SendTraceTag(25261957u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Short Leave behind timeout Flight is enabled");
		}
		else
		{
			ULS.SendTraceTag(25261958u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Short Leave behind timeout Flight is disabled");
		}
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_LeaveBehind_Timeout, defaultVal2, 1, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_LeaveBehind_OptimisticTimeout, 10, 1, int.MaxValue));
		DefaultTopologyConfiguration val = new DefaultTopologyConfiguration();
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_ClientCacheTTLMS, (int)val.TenantPartitioningClientCacheTTL.TotalMilliseconds, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_DeleteTimeoutMS, (int)val.TenantPartitioningDeleteTimeout.TotalMilliseconds, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_SynchronizeIntervalMS, (int)val.TenantPartitioningSynchronizeInterval.TotalMilliseconds, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_MaxMovesPerIndexSystem, (int)val.TenantPartitioningMaximumMovesPerIndexSystem, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_MaxPendingDeleteTenant, (int)val.TenantPartitioningMaximumPendingDeleteTenant, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_MinTenantSizeOnLargeSystems, (int)val.TenantPartitioningMinimumTenantSizeOnLargeSystems, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_TenantSizeSyncIntervalMS, (int)val.TenantPartitioningTenantSizeSyncInterval.TotalMilliseconds, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_PercentageCrawledForMoveSuccess, val.PercentageCrawledForMoveSuccess, 0, 100));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_UpdateGroupSyncTimeoutMS, (int)val.TenantPartitioningUpdateGroupSyncTimeout.TotalMilliseconds, 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_SmallFSIndexSystemsPerNode, val.GetSmallIndexSystemsPerPartition((IndexSystemIndexType)1), 0, int.MaxValue));
		searchSettings.Add(new IntegerSearchSetting(searchApplication, SearchSettingDatabaseType.Config, Setting_TenantPartitioning_SmallGSIndexSystemsPerNode, val.GetSmallIndexSystemsPerPartition((IndexSystemIndexType)2), 0, int.MaxValue));
	}

	internal static object GetSetting(string name, List<SearchSetting> searchSettings)
	{
		SearchSetting searchSetting = FindSearchSetting(name, searchSettings);
		searchSetting.GetSettingValue();
		return searchSetting.Value;
	}

	internal static object GetSetting(SearchSettingId id, List<SearchSetting> searchSettings)
	{
		return GetSetting(id.DatabaseTable.ToString() + ":" + id.Name, searchSettings);
	}

	internal static void UpdateSetting(string name, object value, List<SearchSetting> searchSettings)
	{
		SearchSetting searchSetting = FindSearchSetting(name, searchSettings);
		searchSetting.UpdateSettingValue(value);
	}

	internal static void RestoreDefaultSetting(string name, List<SearchSetting> searchSettings)
	{
		SearchSetting searchSetting = FindSearchSetting(name, searchSettings);
		searchSetting.UpdateSettingValue(searchSetting.DefaultValue);
	}

	internal void UpdateSettingValue(object settingValue)
	{
		if (settingValue == null)
		{
			throw new ArgumentNullException("settingValue");
		}
		ULS.SendTraceTag(1714777709u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UpdateSettingValue: Changing setting '{0}' to '{1}'.", displayName, settingValue);
		if (databaseType == SearchSettingDatabaseType.Schema)
		{
			SetSchemaParameter(settingValue);
		}
		else if (databaseType == SearchSettingDatabaseType.Config)
		{
			SetConfigParameter(settingValue);
		}
	}

	internal object RetrieveSettingValue()
	{
		GetSettingValue();
		ULS.SendTraceTag(1878089u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchSetting.RetriveSettingValue: {0} = {1}", displayName, value);
		return value;
	}

	protected void GetSettingValue()
	{
		object obj = null;
		if (databaseType == SearchSettingDatabaseType.Schema)
		{
			obj = GetSchemaParameter();
		}
		else if (databaseType == SearchSettingDatabaseType.Config)
		{
			obj = GetConfigParameter();
		}
		if (obj == null)
		{
			value = defaultValue;
		}
		else
		{
			value = obj;
		}
	}

	protected abstract void SetSchemaParameter(object settingValue);

	protected abstract object GetSchemaParameter();

	protected abstract void SetConfigParameter(object settingValue);

	protected abstract object GetConfigParameter();

	private static SearchSetting FindSearchSetting(string name, List<SearchSetting> searchSettings)
	{
		if (name == null || name.Trim().Length == 0)
		{
			throw new ArgumentNullException("name");
		}
		SearchSetting searchSetting = null;
		name = name.Trim();
		foreach (SearchSetting searchSetting2 in searchSettings)
		{
			if (string.Compare(searchSetting2.DisplayName, name, StringComparison.OrdinalIgnoreCase) == 0)
			{
				searchSetting = searchSetting2;
				break;
			}
		}
		if (searchSetting == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchSetting_InvalidName), new object[1] { name }));
		}
		return searchSetting;
	}
}
