using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics.AzureClient;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("f5abc6a0-b81a-458d-bd93-aa69c16883bd")]
public sealed class SearchAnalyticsJob : SearchAnalyticsJobBase
{
	public const string AnalysisName = "SearchAnalytics";

	private const string RefeedFromCacheMode = "RefeedFromCacheMode";

	[Persisted]
	private bool _forceRefeed;

	[Persisted]
	private RunStatus _lastRunStatusVal;

	internal override ULSCat UlsCategory => ULSCat.msoulscat_SEARCH_SearchAnalytics;

	public override string Description => StringResourceManager.GetStringWithCultureInfo(LocStringId.SearchAnalytics_JobDesc, CultureInfo.CurrentCulture);

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.MasterAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	protected override TimeSpan MaxTimespanWithUnsuccessfulAnalysis => TimeSpan.FromHours(96.0);

	public string GetDailyRunSchedule
	{
		get
		{
			SearchAnalyticsJob searchAnalyticsJob = (SearchAnalyticsJob)((SPPersistedObject)this).Clone();
			return searchAnalyticsJob.RunSheduleTimeOfDay.ToString("HH:mm", CultureInfo.InvariantCulture);
		}
	}

	private bool ForceRefeed
	{
		get
		{
			return _forceRefeed;
		}
		set
		{
			SetValue(ref _forceRefeed, value);
		}
	}

	private RunStatus LastRunStatus
	{
		get
		{
			return _lastRunStatusVal;
		}
		set
		{
			SetValue(ref _lastRunStatusVal, value);
		}
	}

	public SearchAnalyticsJob()
	{
	}

	public SearchAnalyticsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "SearchAnalytics", parent)
	{
	}

	internal override void PersistState()
	{
	}

	internal override void UpgradeJob()
	{
		StopAndClearAnalysis();
	}

	internal bool UseChangelogAnalysis()
	{
		if (SearchAdminUtils.IsSpo() && Flighting.IsFeatureEnabled("TWSUseChangelogCaches", TimeSpan.FromMinutes(5.0)))
		{
			return true;
		}
		return false;
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		ExecuteInternal(analysisEngine, startAnalysis: true);
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine, bool startAnalysis)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Invalid comparison between Unknown and I4
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Invalid comparison between Unknown and I4
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Invalid comparison between Unknown and I4
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		if (analysisEngine == null)
		{
			throw new ArgumentNullException("analysisEngine");
		}
		bool flag = CurrentRunStartTime != DateTime.MinValue;
		base.LocalUlsLogSourceName = string.Format(CultureInfo.InvariantCulture, "{0}Timerjob-{1}", new object[2]
		{
			((SPPersistedObject)this).Name,
			base.SsaId
		});
		if ((DateTime.Now - base.LastRunCompletedTime).TotalHours >= MaxTimespanWithUnsuccessfulAnalysis.TotalHours)
		{
			ULS.SendMappedEventTag(2122971u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisDown3Days, new object[3]
			{
				base.LocalUlsLogSourceName,
				((int)MaxTimespanWithUnsuccessfulAnalysis.TotalHours).ToString(CultureInfo.InvariantCulture),
				base.LastRunCompletedTime.ToString(CultureInfo.CurrentCulture)
			});
		}
		if (!flag && NextScheduledRun > DateTime.Now)
		{
			ULS.SendTraceTag(1975172u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Not time to run analysis yet. Next run is @ {1}", new object[2] { base.UlsPrefix, NextScheduledRun });
			return;
		}
		AnalysisInfo analysis = analysisEngine.GetAnalysis("SearchAnalytics");
		if (analysis.CompletedRuns < base.CompletedRuns)
		{
			base.LastRunCompletedTime = DateTime.Now;
		}
		if ((int)analysis.State != 0 && (int)analysis.State != 7)
		{
			if ((int)analysis.State == 3 && NextScheduledRun <= DateTime.Now)
			{
				ULS.SendMappedEventTag(2122967u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsStartAnalysisOverdue, new object[1] { base.LocalUlsLogSourceName });
			}
			else
			{
				ULS.SendTraceTag(1975174u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Timerjob is skipped due to AnalysisState: {1}", new object[2] { base.UlsPrefix, analysis.State });
			}
			return;
		}
		if (flag)
		{
			if ((int)analysis.State == 0)
			{
				if (CompletedRunsIsIncremented(analysis.CompletedRuns))
				{
					ULS.SendTraceTag(1975175u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Analysis {1} started at {2} has completed successfully", new object[3] { base.UlsPrefix, "SearchAnalytics", CurrentRunStartTime });
					ULS.SendMappedEventTag(2122968u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisCompleted, new object[2]
					{
						base.LocalUlsLogSourceName,
						analysis.Progress.ToString(CultureInfo.InvariantCulture)
					});
					base.LastRunCompletedTime = DateTime.Now;
					base.NumFailedAnalysisRuns = 0;
					Dictionary<string, string> analysisConfiguration = analysisEngine.GetAnalysisConfiguration("SearchAnalytics");
					SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsPrefix, "SearchAnalytics"));
					ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
					AnalyticsJobUtils.ClearTenantsFromRefeedList(tenantRepository, "SearchAnalytics", analysisConfiguration.ContainsKey("TenantRefeedList") ? analysisConfiguration["TenantRefeedList"] : string.Empty);
					AnalyticsJobUtils.PostFullSCSRefeed(analysisConfiguration, "RefeedFromCacheMode", "SearchAnalytics");
					analysisEngine.SetAnalysisConfiguration("SearchAnalytics", analysisConfiguration);
				}
				else
				{
					ULS.SendMappedEventTag(2122969u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisStoppedBeforeCompletion, new object[2]
					{
						base.LocalUlsLogSourceName,
						analysis.Progress.ToString(CultureInfo.InvariantCulture)
					});
				}
				LastRunCompletedStartTime = CurrentRunStartTime;
				CurrentRunStartTime = DateTime.MinValue;
				LastRunStatus = RunStatus.Successful;
			}
			else if ((int)analysis.State == 7)
			{
				if (LastRunStatus == RunStatus.Successful)
				{
					if (UseChangelogAnalysis())
					{
						if (ChangelogIsCleared(analysisEngine))
						{
							ULS.SendTraceTag(25736923u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} SearchAnalytics failed but Changelog analysis was in cleared state. Restarting analysis next poll.", new object[1] { base.UlsPrefix });
							UpdateNextScheduledRun(NextAnalysisRunSchedule.NextTimerjobPoll);
						}
						else
						{
							UpdateNextScheduledRun(NextAnalysisRunSchedule.ThreeHours);
							LastRunStatus = RunStatus.FailedOnce;
						}
					}
					else if (LinksStoreInputIsCleared(analysisEngine))
					{
						ULS.SendTraceTag(3463239u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} SearchAnalytics failed but LinksStoreInput analysis was in cleared state. Restarting analysis next poll.", new object[1] { base.UlsPrefix });
						UpdateNextScheduledRun(NextAnalysisRunSchedule.NextTimerjobPoll);
					}
					else
					{
						analysisEngine.ClearAnalysis("SearchAnalytics");
						try
						{
							EnsureLinksStoreInputStopped(analysisEngine);
						}
						catch (InvalidOperationException ex)
						{
							string message = string.Format(CultureInfo.InvariantCulture, "Unable to stop {0}: {1}", new object[2] { "LinksStoreInput", ex.Message });
							throw new InvalidOperationException(message);
						}
						try
						{
							analysisEngine.ClearAnalysis("LinksStoreInput");
						}
						catch (InvalidOperationException ex2)
						{
							string message2 = string.Format(CultureInfo.InvariantCulture, "Unable to clear {0}: {1}", new object[2] { "LinksStoreInput", ex2.Message });
							throw new InvalidOperationException(message2);
						}
						UpdateNextScheduledRun(NextAnalysisRunSchedule.ThreeHours);
						LastRunStatus = RunStatus.FailedOnce;
					}
				}
				else if (LastRunStatus == RunStatus.FailedOnce)
				{
					UpdateNextScheduledRun(NextAnalysisRunSchedule.SixHours);
					LastRunStatus = RunStatus.FailedTwiceOrMore;
				}
				else
				{
					UpdateNextScheduledRun(NextAnalysisRunSchedule.TwelveHours);
				}
				base.NumFailedAnalysisRuns++;
				ULS.SendMappedEventTag(2122970u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisFailed, new object[2]
				{
					base.LocalUlsLogSourceName,
					base.NumFailedAnalysisRuns.ToString(CultureInfo.InvariantCulture)
				});
				CurrentRunStartTime = DateTime.MinValue;
			}
		}
		if (NextScheduledRun.Ticks == 0)
		{
			HandleInitialAnalysisRun(analysisEngine);
		}
		if (!startAnalysis || !(NextScheduledRun <= DateTime.Now))
		{
			return;
		}
		if (UseChangelogAnalysis())
		{
			if (ChangelogIsCleared(analysisEngine))
			{
				ULS.SendTraceTag(25736924u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Changelog analysis is in cleared state, postponing start.", new object[1] { base.UlsPrefix });
				UpdateNextScheduledRun(NextAnalysisRunSchedule.NextTimerjobPoll);
				return;
			}
		}
		else if (LinksStoreInputIsCleared(analysisEngine))
		{
			ULS.SendTraceTag(3463240u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} LinksStoreInput analysis is in cleared state, postponing start.", new object[1] { base.UlsPrefix });
			UpdateNextScheduledRun(NextAnalysisRunSchedule.NextTimerjobPoll);
			return;
		}
		ULS.SendTraceTag(1975183u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Starting analysis", new object[1] { base.UlsPrefix });
		try
		{
			StartAnalysis(analysisEngine);
			ULS.SendMappedEventTag(2122972u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsAnalysisStarted, new object[1] { base.LocalUlsLogSourceName });
		}
		catch (Exception ex3)
		{
			ULS.SendMappedEventTag(2122973u, (ULSEventBase)(object)ULSEvent.eventSearch_SearchAnalyticsFailedToStartAnalysis, new object[1] { base.LocalUlsLogSourceName });
			ULS.SendTraceTag(1975186u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Failed to start analysis due to Exception: {1}", new object[2] { base.UlsPrefix, ex3 });
			UpdateNextScheduledRun(NextAnalysisRunSchedule.TwoHours);
		}
	}

	internal void HandleInitialAnalysisRun(IAnalysisEngineAgent analysisEngine)
	{
		AnalysisInfo analysis = analysisEngine.GetAnalysis("SearchAnalytics");
		if (analysis.CacheClear)
		{
			ULS.SendTraceTag(6058701u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Initial run. Analysis is cleared. Scheduling run immediately", new object[1] { base.UlsPrefix });
			UpdateNextScheduledRun(NextAnalysisRunSchedule.Immediately);
		}
		else if (analysis.CurrentRunStartedTime.HasValue && analysis.LastRunCompletedStartTime.HasValue && analysis.CurrentRunStartedTime > analysis.LastRunCompletedStartTime)
		{
			ULS.SendTraceTag(6058702u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Initial run. Last analysis started did not complete. Scheduling run immediately", new object[1] { base.UlsPrefix });
			UpdateNextScheduledRun(NextAnalysisRunSchedule.Immediately);
		}
		else if (analysis.LastRunCompletedStartTime.HasValue && (DateTime.Now - analysis.LastRunCompletedStartTime.Value).Days >= 1)
		{
			ULS.SendTraceTag(6058703u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Initial run. >=24 Hours since last completed run. Scheduling run immediately", new object[1] { base.UlsPrefix });
			UpdateNextScheduledRun(NextAnalysisRunSchedule.Immediately);
		}
		else
		{
			UpdateNextScheduledRun(NextAnalysisRunSchedule.NormalSchedule);
		}
	}

	private void StartAnalysis(IAnalysisEngineAgent analysisEngine)
	{
		Dictionary<string, string> analysisConfiguration = analysisEngine.GetAnalysisConfiguration("SearchAnalytics");
		analysisConfiguration["RefeedFromCacheMode"] = bool.FalseString;
		bool flag = false;
		if (ForceRefeed)
		{
			analysisConfiguration["RefeedFromCacheMode"] = bool.TrueString;
			ForceRefeed = false;
			flag = true;
		}
		AnalysisInfo analysis = analysisEngine.GetAnalysis("SearchAnalytics");
		SearchServiceApplication searchServiceApplication = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsPrefix, "SearchAnalytics");
		SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(searchServiceApplication);
		bool flag2 = false;
		if (SearchAdminUtils.IsSpo() && Flighting.IsFeatureEnabled("TWSDisableLinksStoreWrites", TimeSpan.FromMinutes(5.0)))
		{
			flag2 = true;
			ULS.SendTraceTag(33560791u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} Azure is enabled.", new object[1] { base.UlsPrefix });
			EnableAzure(analysisConfiguration);
		}
		if (!analysis.CacheClear)
		{
			flag = AnalyticsJobUtils.PreFullSCSRefeed(analysisConfiguration, "RefeedFromCacheMode", "SearchAnalytics");
		}
		else if (flag2)
		{
			ULS.SendTraceTag(33560792u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_SearchAnalytics, (ULSTraceLevel)50, "{0} CacheClear and Azure is enabled. Getting info on latest state file generations", new object[1] { base.UlsPrefix });
			GetLatestStateFiles(searchServiceApplication, analysisConfiguration);
		}
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
		analysisConfiguration["TenantRefeedList"] = AnalyticsJobUtils.GetPendingTenantIdsForRefeed(tenantRepository, "SearchAnalytics");
		analysisEngine.SetAnalysisConfiguration("SearchAnalytics", analysisConfiguration);
		UpdateNextScheduledRun(NextAnalysisRunSchedule.NormalSchedule);
		ULS.SendTraceTag(1975188u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Starting analysis. Mode = {1}", new object[2]
		{
			base.UlsPrefix,
			flag ? "Refeed" : "Normal"
		});
		base.CompletedRuns = analysisEngine.GetAnalysis("SearchAnalytics").CompletedRuns;
		analysisEngine.StartAnalysis("SearchAnalytics");
		CurrentRunStartTime = DateTime.Now;
	}

	internal void GetLatestStateFiles(SearchServiceApplication ssa, Dictionary<string, string> analysisConfig)
	{
		AzureConfiguration options = AzureConfiguration.CreateFromSsaProperties(ssa);
		StateFileClient api = new StateFileClient(options);
		string latestCacheVersion = GetLatestCacheVersion(api, "cachedFeaturesById");
		string latestCacheVersion2 = GetLatestCacheVersion(api, "cachedFollowingsById");
		analysisConfig["DocumentsLatestCache"] = latestCacheVersion;
		analysisConfig["PeopleLatestCache"] = latestCacheVersion2;
	}

	internal void EnableAzure(Dictionary<string, string> analysisConfig)
	{
		analysisConfig["IsAzureEnabled"] = bool.TrueString;
	}

	private string GetLatestCacheVersion(StateFileClient api, string cache)
	{
		try
		{
			ULS.SendTraceTag(33560793u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Getting latest cache version for cache: {1}", new object[2] { base.UlsPrefix, cache });
			string text = api.LatestCache("SearchAnalytics", cache);
			ULS.SendTraceTag(33560794u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Found latest cache version for cache {1}: {2}", new object[3] { base.UlsPrefix, cache, text });
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(33560795u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Unable to get latest cache version from Azure for cache {1}. Error: {2}", new object[3] { base.UlsPrefix, cache, ex });
			throw;
		}
	}

	private void StopAndClearAnalysis()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Invalid comparison between Unknown and I4
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			AnalysisState state = AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).GetAnalysis(((SPPersistedObject)this).Name).State;
			if ((int)state != 0 && (int)state != 1 && (int)state != 7)
			{
				AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).StopAnalysis(((SPPersistedObject)this).Name);
			}
			for (int i = 0; i < 600; i++)
			{
				Thread.Sleep(1000);
				state = AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).GetAnalysis(((SPPersistedObject)this).Name).State;
				if ((int)state == 0 || (int)state == 7)
				{
					AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName).ClearAnalysis(((SPPersistedObject)this).Name);
					return;
				}
			}
			throw new TimeoutException("Timed out getting analysis into stopped state. Clear cache not performed.");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SetDailyRunSchedule(string hourOfDayParam, string minutesParam)
	{
		int num = int.Parse(hourOfDayParam, CultureInfo.InvariantCulture);
		int num2 = int.Parse(minutesParam, CultureInfo.InvariantCulture);
		if (num >= 24 || num < 0 || num2 >= 60 || num2 < 0)
		{
			throw new ArgumentException("HourOfDay or minute parameter outside boundaries");
		}
		ULS.SendTraceTag(1975189u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Updating analysis daily run schedule.", new object[1] { base.UlsPrefix });
		SearchAnalyticsJob searchAnalyticsJob = (SearchAnalyticsJob)((SPPersistedObject)this).Clone();
		searchAnalyticsJob.RunSheduleTimeOfDay = new DateTime(0L).AddHours(num).AddMinutes(num2);
		DateTime dateTime = DateTime.Today.AddHours(num).AddMinutes(num2);
		if (dateTime < DateTime.Now)
		{
			dateTime = dateTime.AddDays(1.0);
		}
		searchAnalyticsJob.NextScheduledRun = dateTime;
		ULS.SendTraceTag(1975190u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Updating analysis run with new daily schedule. Next scheduled run @ {1}", new object[2]
		{
			base.UlsPrefix,
			searchAnalyticsJob.NextScheduledRun.ToString(CultureInfo.InvariantCulture)
		});
		searchAnalyticsJob.SaveStateIfChanged();
	}

	public void ForceFullIndexUpdate()
	{
		SearchAnalyticsJob searchAnalyticsJob = (SearchAnalyticsJob)((SPPersistedObject)this).Clone();
		searchAnalyticsJob.StopAnalysis();
		searchAnalyticsJob.ForceRefeed = true;
		searchAnalyticsJob.SaveStateIfChanged();
		searchAnalyticsJob.StartAnalysis();
	}

	public override void ClearAnalysis()
	{
		if (!UseChangelogAnalysis())
		{
			SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			try
			{
				IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
				try
				{
					EnsureLinksStoreInputStopped(analysisEngine);
				}
				catch (InvalidOperationException ex)
				{
					string message = string.Format(CultureInfo.InvariantCulture, "Unable to stop {0}: {1}", new object[2] { "LinksStoreInput", ex.Message });
					throw new InvalidOperationException(message);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			try
			{
				ClearAnalysis("LinksStoreInput");
			}
			catch (InvalidOperationException ex2)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "Unable to clear {0}: {1}", new object[2] { "LinksStoreInput", ex2.Message });
				throw new InvalidOperationException(message2);
			}
		}
		base.ClearAnalysis();
	}

	private bool ChangelogIsCleared(IAnalysisEngineAgent analysisEngine)
	{
		AnalysisInfo analysis = analysisEngine.GetAnalysis("Changelog");
		return analysis.CacheClear;
	}

	private bool LinksStoreInputIsCleared(IAnalysisEngineAgent analysisEngine)
	{
		AnalysisInfo analysis = analysisEngine.GetAnalysis("LinksStoreInput");
		return analysis.CacheClear;
	}

	private void EnsureLinksStoreInputStopped(IAnalysisEngineAgent analysisEngine)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		AnalysisInfo analysis = analysisEngine.GetAnalysis("LinksStoreInput");
		if ((int)analysis.State != 0 && (int)analysis.State != 1)
		{
			analysisEngine.StopAnalysis("LinksStoreInput");
		}
		int num = 180;
		while ((int)analysisEngine.GetAnalysis("LinksStoreInput").State != 0)
		{
			Thread.Sleep(TimeSpan.FromSeconds(1.0));
			num--;
			if (num < 0)
			{
				throw new TimeoutException("Stop LinksStoreInput analysis timed out");
			}
		}
	}
}
