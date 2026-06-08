using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("4BFD59B4-5AF9-410D-A799-2AC3AB1324BF")]
public sealed class BuzzCountsJob : AnalyticsJobBase
{
	private const int JobVersion = 2;

	public const string AnalysisName = "BuzzCounts";

	private const string LastSuccessfulProcessingTimeKey = "LastSuccessfulProcessingTime";

	private const string CurrentProcessingTimeKey = "CurrentProcessingTime";

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(2.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.BuzzCounts.BuzzCounts, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public BuzzCountsJob()
	{
		SetAnalysisSchedule();
	}

	public BuzzCountsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "BuzzCounts", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		if (!searchAnalyticsApi.SignalStore.GetSignalstoreIncrementalTimestamps(out var incrementalStart, out var incrementalStop) || !incrementalStop.HasValue)
		{
			ULS.SendTraceTag(4788829u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Unable to determine time window from signal store, not starting BuzzCounts job");
			return false;
		}
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("BuzzCounts");
		if (analysisConfiguration.ContainsKey("CurrentProcessingTime") && analysisConfiguration.ContainsKey("LastSuccessfulProcessingTime") && analysisConfiguration["CurrentProcessingTime"] == analysisConfiguration["LastSuccessfulProcessingTime"] && analysisConfiguration["CurrentProcessingTime"] == incrementalStart.Value.Ticks.ToString(CultureInfo.InvariantCulture))
		{
			ULS.SendTraceTag(4788830u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "No new data in signal store, not running BuzzCounts job.");
			return false;
		}
		return base.CanStart();
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(searchServiceApplication);
		if (!searchAnalyticsApi.SignalStore.GetSignalstoreIncrementalTimestamps(out var incrementalStart, out var _) || !incrementalStart.HasValue)
		{
			ULS.SendTraceTag(4764675u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Not starting Buzz timer job");
			return;
		}
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("BuzzCounts");
		if (!analysisConfiguration.TryGetValue("LastSuccessfulProcessingTime", out var value))
		{
			value = "0";
		}
		if (!analysisConfiguration.TryGetValue("CurrentProcessingTime", out var value2))
		{
			value2 = "0";
		}
		if (DateTime.FromBinary(Convert.ToInt64(value2, CultureInfo.InvariantCulture)) <= DateTime.FromBinary(Convert.ToInt64(value, CultureInfo.InvariantCulture)))
		{
			ULS.SendTraceTag(4788831u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Buzz analysis ready for the {0} - {1} window", new object[2]
			{
				DateTime.FromBinary(Convert.ToInt64(value)),
				incrementalStart.Value
			});
			if (value == "0")
			{
				analysisConfiguration["LastSuccessfulProcessingTime"] = "0";
			}
			analysisConfiguration["CurrentProcessingTime"] = incrementalStart.Value.Ticks.ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			ULS.SendTraceTag(4788832u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Last Buzz analysis did not complete, ready to rerun the {0} - {1} window", new object[2]
			{
				DateTime.FromBinary(Convert.ToInt64(value, CultureInfo.InvariantCulture)),
				DateTime.FromBinary(Convert.ToInt64(value2, CultureInfo.InvariantCulture))
			});
		}
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(new SearchServiceApplicationAccessor(searchServiceApplication));
		analysisConfiguration["TenantRefeedList"] = AnalyticsJobUtils.GetPendingTenantIdsForRefeed(tenantRepository, "BuzzCounts");
		AnalyticsJobUtils.PreFullSCSRefeed(analysisConfiguration, "FullRefeed", "BuzzCounts");
		LinksStoreCollection linksStores = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).LinksStores;
		BuzzCountTableAndSprocsHelper buzzCountTableAndSprocsHelper = new BuzzCountTableAndSprocsHelper(new LinksStoreCollectionWrapper(linksStores));
		ULS.SendTraceTag(4788833u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Ensuring BuzzCountsTable & Sprocs exists. Provision what is missing.");
		buzzCountTableAndSprocsHelper.CreateBuzzCountsTablesAndSprocs();
		IEnumerable<SearchLinksDatabase> databases = linksStores.Select((LinksStore store) => store.Database);
		AnalyticsJobUtils.RenameImportTablesForAnalysis("BuzzCounts", databases);
		analysisConfiguration["ProcessImportTables"] = (AnalyticsJobUtils.ProcessingTablesExists("BuzzCounts", databases) ? bool.TrueString : bool.FalseString);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("BuzzCounts", analysisConfiguration);
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("BuzzCounts");
		if (!analysisConfiguration.ContainsKey("CurrentProcessingTime"))
		{
			ULS.SendTraceTag(4788835u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Buzz analysis configuration has no \"{0}\" variable", new object[1] { "CurrentProcessingTime" });
			return;
		}
		ULS.SendTraceTag(4788864u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Buzz analysis completed successfully for the window; \"{0}\" - \"{1}\"", new object[2]
		{
			DateTime.FromBinary(Convert.ToInt64(analysisConfiguration["LastSuccessfulProcessingTime"], CultureInfo.InvariantCulture)),
			DateTime.FromBinary(Convert.ToInt64(analysisConfiguration["CurrentProcessingTime"], CultureInfo.InvariantCulture))
		});
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		if (analysisConfiguration.ContainsKey("ProcessImportTables") && analysisConfiguration["ProcessImportTables"] == bool.TrueString)
		{
			analysisConfiguration["ProcessImportTables"] = bool.FalseString;
			IEnumerable<SearchLinksDatabase> databases = searchServiceApplication.LinksStores.Select((LinksStore store) => store.Database);
			AnalyticsJobUtils.DropImportTablesForAnalysis("BuzzCounts", databases);
		}
		if (analysisConfiguration.ContainsKey("TenantRefeedList"))
		{
			ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(new SearchServiceApplicationAccessor(searchServiceApplication));
			string tenants = analysisConfiguration["TenantRefeedList"];
			AnalyticsJobUtils.ClearTenantsFromRefeedList(tenantRepository, "BuzzCounts", tenants);
			analysisConfiguration["TenantRefeedList"] = string.Empty;
		}
		analysisConfiguration["LastSuccessfulProcessingTime"] = analysisConfiguration["CurrentProcessingTime"];
		AnalyticsJobUtils.PostFullSCSRefeed(analysisConfiguration, "FullRefeed", "BuzzCounts");
		base.AnalysisEngineAgent.SetAnalysisConfiguration("BuzzCounts", analysisConfiguration);
	}
}
