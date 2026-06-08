using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchAnalytics.Analytics.DataExtractor;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.SignalStore;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("195ED9AC-6757-49EB-A395-172F1A67B6E2")]
public sealed class SignalStoreInputJob : AnalyticsJobBase
{
	public const string AnalysisName = "SignalStoreInput";

	internal const string SignalStoreConnectionStringKey = "LinkDBConnectionString";

	private const string LinkDBChunkingInfoKey = "ChunkingInfo";

	private const string FullRematchKey = "FullRematch";

	private const string FullRematchIntervalKey = "FullRematchInterval";

	private const string LookupItemsInLinksStoreKey = "LookupItemsInLinksStore";

	private const int JobVersion = 2;

	[Persisted]
	private string localUlsLogSourceName;

	[Persisted]
	private DateTime lastFullRematch = DateTime.MinValue;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromMinutes(60.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 2;

	internal string LocalUlsLogSourceName
	{
		get
		{
			return localUlsLogSourceName;
		}
		set
		{
			SetValue(ref localUlsLogSourceName, value);
		}
	}

	internal DateTime LastFullRematch
	{
		get
		{
			return lastFullRematch;
		}
		set
		{
			SetValue(ref lastFullRematch, value);
		}
	}

	internal TimeSpan FullRematchInteval => TimeSpan.FromHours(6.0);

	protected override TimeSpan MaxTimespanWithUnsuccessfulAnalysis => TimeSpan.FromHours(72.0);

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.SignalStoreInput.SignalStoreInput, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public SignalStoreInputJob()
	{
		SetAnalysisSchedule();
	}

	public SignalStoreInputJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "SignalStoreInput", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		if (SearchAnalyticsJobBase.IsAllLinkDbPartitionsAvailable(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName, UlsCategory, base.UlsPrefix))
		{
			ULS.SendTraceTag(3687648u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} All link DB partitions available", new object[1] { base.UlsPrefix });
			return true;
		}
		ULS.SendMappedEventTag(3687649u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsLinkDatabaseNotAvailable, new object[1] { LocalUlsLogSourceName });
		ULS.SendTraceTag(3687650u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Link DB is not available, attempting to start a new run of the {1} analysis is hence postponed until next timerjob poll", new object[2] { base.UlsPrefix, "SignalStoreInput" });
		return false;
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		searchAnalyticsApi.SignalStore.IncrementSignalstoreIncrementalTimestamps();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("SignalStoreInput");
		analysisConfiguration["ChunkingInfo"] = LinkDBChunkingInfo.GetSerializedChunkingInfo(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		if (analysisConfiguration.ContainsKey("FullRematchInterval") && TimeSpan.TryParse(analysisConfiguration["FullRematchInterval"], out var result))
		{
			ULS.SendTraceTag(4981272u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Full rematch time interval set to {1}. Next full rematch: {2}", new object[3]
			{
				LocalUlsLogSourceName,
				result,
				LastFullRematch + result
			});
		}
		else
		{
			result = FullRematchInteval;
		}
		if (DateTime.UtcNow.Subtract(LastFullRematch) > result)
		{
			analysisConfiguration["FullRematch"] = "true";
			LastFullRematch = DateTime.UtcNow;
			ULS.SendTraceTag(4981273u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Perform full rematch. Next rematch: {1}", new object[2]
			{
				LocalUlsLogSourceName,
				LastFullRematch + result
			});
		}
		else
		{
			analysisConfiguration["FullRematch"] = "false";
		}
		analysisConfiguration["LinkDBConnectionString"] = searchAnalyticsApi.SignalStore.GetReportingStorePartition().DatabaseConnectionString;
		ULS.SendTraceTag(5854737u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: Using Signal Store in Reporting Database", new object[1] { LocalUlsLogSourceName });
		string text = (analysisConfiguration["DataExtractorLoggingLevel"] = DataExtractor.GetDataExtractorLoggingLevelFromAnalysisConfig(base.AnalysisEngineAgent.GetAnalysisConfiguration("PopularWithPeople")));
		ULS.SendTraceTag(5817798u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0}: DataExtractor logging level is {1}", new object[2] { LocalUlsLogSourceName, text });
		LinksStoreCollection linksStores = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).LinksStores;
		FollowsTableAndSprocsHelper followsTableAndSprocsHelper = new FollowsTableAndSprocsHelper(new LinksStoreCollectionWrapper(linksStores));
		ULS.SendTraceTag(6387654u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "Ensuring Follows Table & Sprocs exists. Provision what is missing.");
		followsTableAndSprocsHelper.CreateObjects();
		bool result2 = true;
		if ((analysisConfiguration.ContainsKey("LookupItemsInLinksStore") && bool.TryParse(analysisConfiguration["LookupItemsInLinksStore"], out result2)) || result2)
		{
			SignalStoreInputTableAndSprocsHelper signalStoreInputTableAndSprocsHelper = new SignalStoreInputTableAndSprocsHelper(new LinksStoreCollectionWrapper(linksStores));
			signalStoreInputTableAndSprocsHelper.CreateBatchLookupTypeAndSproc();
		}
		IEnumerable<SearchLinksDatabase> databases = linksStores.Select((LinksStore store) => store.Database);
		AnalyticsJobUtils.RenameImportTablesForAnalysis("SignalStoreInput", databases);
		analysisConfiguration["ProcessImportTables"] = (AnalyticsJobUtils.ProcessingTablesExists("SignalStoreInput", databases) ? bool.TrueString : bool.FalseString);
		base.AnalysisEngineAgent.SetAnalysisConfiguration("SignalStoreInput", analysisConfiguration);
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		searchAnalyticsApi.SignalStore.UpdateSignalstoreIncrementalTimestamps();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("SignalStoreInput");
		if (analysisConfiguration.ContainsKey("ProcessImportTables") && analysisConfiguration["ProcessImportTables"] == bool.TrueString)
		{
			SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			analysisConfiguration["ProcessImportTables"] = bool.FalseString;
			IEnumerable<SearchLinksDatabase> databases = searchServiceApplication.LinksStores.Select((LinksStore store) => store.Database);
			AnalyticsJobUtils.DropImportTablesForAnalysis("SignalStoreInput", databases);
		}
		base.AnalysisEngineAgent.SetAnalysisConfiguration("SignalStoreInput", analysisConfiguration);
	}

	internal override void OnNoRecentCompletions()
	{
		base.OnNoRecentCompletions();
		ULS.SendMappedEventTag(3687651u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisDown3Days, new object[3]
		{
			LocalUlsLogSourceName,
			((int)MaxTimespanWithUnsuccessfulAnalysis.TotalHours).ToString(CultureInfo.InvariantCulture),
			base.LastRunCompletedTime.ToString(CultureInfo.CurrentCulture)
		});
	}

	internal override void RunFailureModel()
	{
		AnalysisInfo analysis = base.AnalysisEngineAgent.GetAnalysis("SignalStoreInput");
		if (!SearchAnalyticsJobBase.IsAllLinkDbPartitionsAvailable(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName, UlsCategory, base.UlsPrefix))
		{
			NextScheduledRun = DateTime.Now.AddMinutes(1.0);
		}
		else if (analysis.LastRunFailedErrorMsg.Contains("hard dependancy cache"))
		{
			ULS.SendTraceTag(3687680u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)20, "Not running failure model as analysis failed due to hard dependency. Last error msg was: {0}", new object[1] { analysis.LastRunFailedErrorMsg });
		}
		else
		{
			base.RunFailureModel();
		}
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		LocalUlsLogSourceName = string.Format(CultureInfo.InvariantCulture, "{0}Timerjob-{1}", new object[2]
		{
			((SPPersistedObject)this).Name,
			base.SsaId
		});
		base.ExecuteInternal(analysisEngine);
	}
}
