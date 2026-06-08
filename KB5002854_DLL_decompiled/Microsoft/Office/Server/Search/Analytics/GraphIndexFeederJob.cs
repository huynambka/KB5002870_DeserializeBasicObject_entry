using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("2284E4E2-52A7-446B-A242-E58B7517B7B2")]
public sealed class GraphIndexFeederJob : AnalyticsJobBase
{
	public const string AnalysisName = "GraphIndexFeeder";

	private const string InfeedRematchKey = "FullRematch";

	private const string InfeedRematchIntervalKey = "InfeedRematchInterval";

	private const int DefaultInfeedRematchInterval = 24;

	private const int DefaultLogIntervalInHours = 24;

	private const string LogIntervalInHoursConfigKey = "LogIntervalInHours";

	private const string LogEdgeStatisticsConfigKey = "LogEdgeStatistics";

	private const string FeedToScsConfigKey = "FeedToScs";

	private const int FeedToScsInterval = 12;

	private const int DbExpireTime = 30;

	private const int DbPurgeInterval = 1;

	private const int JobVersion = 2;

	[Persisted]
	private DateTime lastFeedToScsTime = DateTime.MinValue;

	[Persisted]
	private DateTime lastDbPurgeTime;

	[Persisted]
	private DateTime lastInfeedRematchTime;

	[Persisted]
	private DateTime lastLogTime;

	internal DateTime LastFeedToScsTime
	{
		get
		{
			return lastFeedToScsTime;
		}
		set
		{
			SetValue(ref lastFeedToScsTime, value);
		}
	}

	internal DateTime LastDbPurgeTime
	{
		get
		{
			return lastDbPurgeTime;
		}
		set
		{
			SetValue(ref lastDbPurgeTime, value);
		}
	}

	internal DateTime LastInfeedRematchTime
	{
		get
		{
			return lastInfeedRematchTime;
		}
		set
		{
			SetValue(ref lastInfeedRematchTime, value);
		}
	}

	internal DateTime LastLogTime
	{
		get
		{
			return lastLogTime;
		}
		set
		{
			SetValue(ref lastLogTime, value);
		}
	}

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromMinutes(20.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.GraphIndexFeeder.GraphIndexFeeder, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public GraphIndexFeederJob()
	{
		SetAnalysisSchedule();
	}

	public GraphIndexFeederJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "GraphIndexFeeder", parent)
	{
		SetAnalysisSchedule();
	}

	internal override void PreStartTasks()
	{
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		InfeedTableAndSprocsHelper infeedTableAndSprocsHelper = new InfeedTableAndSprocsHelper(new LinksStoreCollectionWrapper(searchServiceApplication.LinksStores));
		ULS.SendTraceTag(5019527u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Ensuring Infeed table, indexes, type and sproc exists. Provision what is missing.", new object[1] { base.UlsPrefix });
		infeedTableAndSprocsHelper.CreateInfeedTablesAndSprocs();
		HandlePurgeExpiredEntriesFromInfeedTable(infeedTableAndSprocsHelper);
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("GraphIndexFeeder");
		HandleInfeedRematch(analysisConfiguration);
		HandleFullLogInterval(analysisConfiguration);
		HandleSetTenantRefeedConfig(analysisConfiguration, searchServiceApplication);
		HandlePreSCSFullRefeed(analysisConfiguration);
		HandleFeedToScsConfig(analysisConfiguration);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("GraphIndexFeeder", analysisConfiguration);
	}

	internal override void OnAnalysisCompleted()
	{
		ResetLogFlagInConfig();
		HandleClearTenantRefeed();
		HandlePostSCSFullRefeed();
	}

	private void HandleFeedToScsConfig(Dictionary<string, string> analysisConfig)
	{
		DateTime utcNow = DateTime.UtcNow;
		analysisConfig["FeedToScs"] = bool.FalseString;
		if (LastFeedToScsTime.AddHours(12.0) <= utcNow)
		{
			ULS.SendTraceTag(19997761u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "{0} Time to do a run with feeding through SCS", new object[1] { base.UlsPrefix });
			analysisConfig["FeedToScs"] = bool.TrueString;
			LastFeedToScsTime = utcNow;
		}
	}

	private void HandleSetTenantRefeedConfig(Dictionary<string, string> analysisConfig, SearchServiceApplication ssa)
	{
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(new SearchServiceApplicationAccessor(ssa));
		analysisConfig["TenantRefeedList"] = AnalyticsJobUtils.GetPendingTenantIdsForRefeed(tenantRepository, "GraphIndexFeeder");
	}

	private void HandlePreSCSFullRefeed(Dictionary<string, string> analysisConfig)
	{
		if (SearchAdminUtils.IsSpo() && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSDisableAnalyticsSCSFeeding))
		{
			AnalyticsJobUtils.PreFullSCSRefeed(analysisConfig, "FullRefeed", "GraphIndexFeeder");
		}
	}

	private void HandleClearTenantRefeed()
	{
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("GraphIndexFeeder");
		if (analysisConfiguration.ContainsKey("TenantRefeedList"))
		{
			SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
			ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
			string tenants = analysisConfiguration["TenantRefeedList"];
			AnalyticsJobUtils.ClearTenantsFromRefeedList(tenantRepository, "GraphIndexFeeder", tenants);
		}
	}

	private void HandlePostSCSFullRefeed()
	{
		if (SearchAdminUtils.IsSpo() && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.TWSDisableAnalyticsSCSFeeding))
		{
			Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("GraphIndexFeeder");
			AnalyticsJobUtils.PostFullSCSRefeed(analysisConfiguration, "FullRefeed", "GraphIndexFeeder");
			base.AnalysisEngineAgent.SetAnalysisConfiguration("GraphIndexFeeder", analysisConfiguration);
		}
	}

	private void HandleInfeedRematch(Dictionary<string, string> analysisConfig)
	{
		int num = (analysisConfig.ContainsKey("InfeedRematchInterval") ? int.Parse(analysisConfig["InfeedRematchInterval"], CultureInfo.InvariantCulture) : 24);
		DateTime utcNow = DateTime.UtcNow;
		analysisConfig["FullRematch"] = bool.FalseString;
		if (LastInfeedRematchTime.AddHours(num) <= utcNow)
		{
			ULS.SendTraceTag(5325026u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "{0} Time to do a full rematch for infeed content ids", new object[1] { base.UlsPrefix });
			analysisConfig["FullRematch"] = bool.TrueString;
			LastInfeedRematchTime = utcNow;
		}
	}

	private void HandlePurgeExpiredEntriesFromInfeedTable(InfeedTableAndSprocsHelper infeedSqlHelper)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (!(utcNow < LastDbPurgeTime.AddDays(1.0)))
		{
			DateTime dateTime = utcNow.AddDays(-30.0);
			ULS.SendTraceTag(5019528u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "{0} Time to purge expired entries from db table. Expiring entries older than {1}", new object[2] { base.UlsPrefix, dateTime });
			try
			{
				infeedSqlHelper.PurgeExpiredItems(dateTime);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5019529u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)15, "{0} Purging of entries from infeed table failed: {1}", new object[2] { base.UlsPrefix, ex });
				return;
			}
			LastDbPurgeTime = utcNow;
		}
	}

	internal void HandleFullLogInterval(Dictionary<string, string> analysisConfig)
	{
		DateTime utcNow = DateTime.UtcNow;
		int num = ((analysisConfig.ContainsKey("LogIntervalInHours") && int.TryParse(analysisConfig["LogIntervalInHours"], out num)) ? num : 24);
		if (utcNow >= lastLogTime.AddHours(num))
		{
			analysisConfig["LogEdgeStatistics"] = bool.TrueString;
			LastLogTime = utcNow;
		}
	}

	internal void ResetLogFlagInConfig()
	{
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("GraphIndexFeeder");
		if (analysisConfiguration.ContainsKey("LogEdgeStatistics") && Convert.ToBoolean(analysisConfiguration["LogEdgeStatistics"], CultureInfo.InvariantCulture))
		{
			analysisConfiguration["LogEdgeStatistics"] = bool.FalseString;
			base.AnalysisEngineAgent.SetAnalysisConfiguration("GraphIndexFeeder", analysisConfiguration);
		}
	}

	internal override bool CanStart()
	{
		List<Tuple<string, bool>> list = new List<Tuple<string, bool>>();
		list.Add(new Tuple<string, bool>("SignalStoreInput", item2: true));
		list.Add(new Tuple<string, bool>("PopularWithPeople", item2: true));
		list.Add(new Tuple<string, bool>("PeopleRelations", item2: true));
		list.Add(new Tuple<string, bool>("Tags", item2: true));
		List<Tuple<string, bool>> deps = list;
		return HasAnyOfDependenciesRunSinceLastSchedule(deps);
	}
}
