using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.UsageAnalytics.Analysis;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("4C361537-B423-497C-925C-A5396CD085FF")]
public sealed class SimpleUsageAnalyticsJob : AnalyticsJobBase
{
	public const string AnalysisName = "UsageAnalytics";

	private const int UpdateRelationShipCacheThreshold = 7;

	private const int JobVersion = 2;

	[Persisted]
	private int processedDaysCount;

	private string uaTimerJobId;

	private AnalyticsTenantConfigCollection tenantConfig;

	private SearchServiceApplication searchApp;

	private Dictionary<string, string> config;

	public override string DisplayName => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_TimerJobName, CultureInfo.CurrentCulture), new object[1] { base.SsaId });

	public override string Description => StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_TimerJobDesc, CultureInfo.CurrentCulture);

	internal override string AnalysisTypeName => "Microsoft.Ceres.UsageAnalytics.Analysis.MasterAnalysis, Microsoft.Ceres.UsageAnalytics.Analysis, Version={0}, Culture=neutral, PublicKeyToken={1}";

	protected override int CurrentStateVersion => 2;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromMinutes(10.0);

	private string UATimerJobId
	{
		get
		{
			if (uaTimerJobId == null)
			{
				uaTimerJobId = string.Format(CultureInfo.InvariantCulture, "SimpleUsageAnalyticsTimerJob-{0}", new object[1] { base.SsaId });
			}
			return uaTimerJobId;
		}
	}

	private Dictionary<string, string> Config
	{
		get
		{
			if (config == null)
			{
				try
				{
					config = base.AnalysisEngineAgent.GetAnalysisConfiguration("UsageAnalytics");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24937870u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} Unable to get Analysis Configuration for Usage Analytics: {1}.", new object[2] { base.UlsPrefix, ex.Message }));
					throw;
				}
			}
			return config;
		}
	}

	private SearchServiceApplication SearchApp
	{
		get
		{
			if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
			{
				try
				{
					searchApp = AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24937871u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} Unable to get Search Service Application:: {1}.", new object[2] { base.UlsPrefix, ex.Message }));
					throw;
				}
			}
			return searchApp;
		}
	}

	private int ProcessedDaysCount
	{
		get
		{
			return processedDaysCount;
		}
		set
		{
			SetValue(ref processedDaysCount, value);
		}
	}

	public SimpleUsageAnalyticsJob()
	{
		SetAnalysisSchedule();
	}

	public SimpleUsageAnalyticsJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "UsageAnalytics", parent)
	{
		SetAnalysisSchedule();
		base.UlsPrefix = string.Format(CultureInfo.InvariantCulture, "[{0} Job]", new object[1] { "SimpleUsageAnalytics" });
	}

	protected override void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		if (!Flighting.IsFeatureEnabled("TWSSimpleUsageAnalyticsJob"))
		{
			ULS.SendTraceTag(24937872u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} The SimpleUsageAnalyticsJob is not flighted yet.", new object[1] { base.UlsPrefix });
		}
		else
		{
			base.ExecuteInternal(analysisEngine);
		}
	}

	internal override void PreStartTasks()
	{
		if (tenantConfig != null)
		{
			Dictionary<Guid, Dictionary<long, EventType>> dictionary = UsageAnalyticsUtils.ConvertEventTypeConfig(tenantConfig);
			Config[UsageAnalyticsConstants.UaEventTypeConfiguration] = UsageAnalyticsConfig.SerializeToBase64<Dictionary<Guid, Dictionary<long, EventType>>>(dictionary);
		}
		UsageAnalyticsUtils.HandleTenantMoveImportRename(Config, SearchApp, "UsageAnalytics");
		Config[UsageAnalyticsConstants.UaTimerJobServer] = string.Empty;
		Config[UsageAnalyticsConstants.UaDayOffset] = "0";
		Config[UsageAnalyticsConstants.UaDeleteConfig] = UsageAnalyticsConfig.SerializeToBase64<Dictionary<Guid, List<DeleteConfig>>>(UsageAnalyticsUtils.GetDeleteConfig(SearchApp, UATimerJobId));
		if (GetAnalysisInfo().CacheClear)
		{
			UsageAnalyticsUtils.HandleAzureUpload(SearchApp, Config);
		}
		SaveModifiedAnalysisConfig();
		base.PreStartTasks();
	}

	internal override bool TimeToStart()
	{
		if (base.TimeToStart())
		{
			return TimeToStartUa();
		}
		return false;
	}

	internal override bool CanStart()
	{
		if (!UsageAnalyticsUtils.CheckEventStore(SearchApp, UATimerJobId))
		{
			ULS.SendTraceTag(24937873u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} EventStore not available. Try again later.", new object[1] { base.UlsPrefix });
			return false;
		}
		bool initialRun = ((!Config.ContainsKey(UsageAnalyticsConstants.UaEventTypeConfiguration) || Config[UsageAnalyticsConstants.UaEventTypeConfiguration].Length <= 0) ? true : false);
		if (!UsageAnalyticsUtils.GetEventTypeConfiguration(SearchApp, UATimerJobId, out tenantConfig, initialRun))
		{
			ULS.SendTraceTag(24937874u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Couldn't fetch event type configuration. Try again later.", new object[1] { base.UlsPrefix });
			return false;
		}
		return true;
	}

	internal override void OnSuccessfulStart()
	{
		base.OnSuccessfulStart();
		string text = $"{base.UlsPrefix} Processing events from {Config[UsageAnalyticsConstants.UaAnalysisStartDate]} to {Config[UsageAnalyticsConstants.UaAnalysisEndDate]}.";
		ULS.SendTraceTag(24937875u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, text);
	}

	internal override void OnAnalysisCompleted()
	{
		ProcessedDaysCount++;
		ULS.SendTraceTag(24937876u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "Processed days count increased to {0}", new object[1] { ProcessedDaysCount });
		IEnumerable<SearchAnalyticsReportingDatabase> databases = SearchApp.AnalyticsReportingStores.Select((AnalyticsReportingStore store) => store.Database);
		AnalyticsJobUtils.DropImportTablesForAnalysis("UsageAnalytics", databases);
		UsageAnalyticsUtils.ClearPendingDeletes(Config, SearchApp);
		Config[UsageAnalyticsConstants.UaRefeedFromCache] = bool.FalseString;
		SaveModifiedAnalysisConfig();
		base.OnAnalysisCompleted();
	}

	internal override void RunFailureModel()
	{
		ULS.SendTraceTag(24937877u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Last Analysis Run failed ({1} consecutive failed runs), try again", new object[2] { base.UlsPrefix, base.NumFailedAnalysisRuns });
		if (base.NumFailedAnalysisRuns > FailureModel.RetriesBeforeClearCache && GetAnalysisInfo().LastRunCompletedTime.HasValue && GetAnalysisInfo().LastRunCompletedTime < DateTime.UtcNow.AddDays(-2.0))
		{
			string text = $"{base.UlsPrefix} Clear analysis before starting since analysis has failed more than {FailureModel.RetriesBeforeClearCache} consecutive runs, and time since last successful analysis completion is more than 2 days";
			ULS.SendTraceTag(24937878u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, text);
			base.AnalysisEngineAgent.ClearAnalysis("UsageAnalytics");
		}
	}

	private bool TimeToStartUa()
	{
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Invalid comparison between Unknown and I4
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow.Date.AddDays(-1.0);
		DateTime dateTime2 = utcNow.Date.AddDays(-14.0);
		config = null;
		DateTime dateTime3;
		if (!Config.ContainsKey("ProcessingDate") || Config["ProcessingDate"] == string.Empty)
		{
			dateTime3 = dateTime;
			ULS.SendTraceTag(24937879u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} lastProcessingDate set to yesterday since analysis config value not yet set [lastProcessingDate = {1}]", new object[2] { base.UlsPrefix, dateTime3 });
		}
		else
		{
			dateTime3 = UsageAnalyticsUtils.ParseTime(Config["ProcessingDate"]).Date;
			ULS.SendTraceTag(24937880u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} lastProcessingDate, as of midnight UTC, fetched from the analysis configuration [lastProcessingDate = {1}]", new object[2] { base.UlsPrefix, dateTime3 });
		}
		AnalysisInfo analysisInfo = GetAnalysisInfo();
		DateTime dateTime4;
		if (analysisInfo.LastRunCompleted)
		{
			dateTime4 = dateTime3.AddDays(1.0);
			ULS.SendTraceTag(24937881u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Incrementing newProcessingDate since previous run completed [newProcessingDate = {1}]", new object[2] { base.UlsPrefix, dateTime4 });
		}
		else
		{
			dateTime4 = dateTime3;
			ULS.SendTraceTag(24937882u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Skip incrementing newProcessingDate since previous run did not complete [{1}]", new object[2] { base.UlsPrefix, dateTime4 });
		}
		if (dateTime4 < dateTime2)
		{
			ULS.SendTraceTag(24937883u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} newProcessingDate [{1}] cannot be more than 14 days ago due to event file age limit. Updating to [{2}]", new object[3] { base.UlsPrefix, dateTime4, dateTime2 });
			dateTime4 = dateTime2;
		}
		if (dateTime4.Date >= utcNow.Date)
		{
			ULS.SendTraceTag(24937884u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Do not start UsageAnalytics when ProcessingDate = today or some time in the future. ProcessingDate = [{1}]", new object[2] { base.UlsPrefix, dateTime4 });
			return false;
		}
		if (analysisInfo.CacheClear && (int)analysisInfo.LastClearReason == 6)
		{
			dateTime4 = dateTime;
			ULS.SendTraceTag(25235985u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} newProcessingDate set to yesterday since analysis has not run since farm failover [ProcessingDate = {1}]", new object[2] { base.UlsPrefix, dateTime4 });
		}
		if (dateTime4.Date == dateTime.Date && utcNow.Hour < 2)
		{
			ULS.SendTraceTag(24937885u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Do not start UsageAnalytics until after 2 AM when ProcessingDate = yesterday. ProcessingDate = [{1}]", new object[2] { base.UlsPrefix, dateTime4 });
			return false;
		}
		UsageAnalyticsUtils.SetDateConfig(Config, dateTime4, 0);
		return true;
	}

	private void SaveModifiedAnalysisConfig()
	{
		try
		{
			base.AnalysisEngineAgent.SetAnalysisConfiguration("UsageAnalytics", Config);
		}
		catch (Exception ex)
		{
			ULS.SendMappedEventTag(24937886u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisConfigFailed, new object[1] { UATimerJobId });
			ULS.SendTraceTag(24937887u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} Unable to set Analysis Configuration: {1}.", new object[2] { base.UlsPrefix, ex.Message }));
			throw;
		}
	}

	private void HandleUpdateRelationShipCache(Dictionary<string, string> config)
	{
		config[UsageAnalyticsConstants.UaUpdateRelationshipCache] = bool.FalseString;
		if (ProcessedDaysCount >= 7)
		{
			ULS.SendTraceTag(24937888u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "{0} Force update of relationship cache and clear event cache.", new object[1] { base.UlsPrefix });
			config[UsageAnalyticsConstants.UaUpdateRelationshipCache] = bool.TrueString;
			ProcessedDaysCount = 0;
		}
	}
}
