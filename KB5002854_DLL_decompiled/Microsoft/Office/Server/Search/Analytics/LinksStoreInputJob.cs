using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("F6A24231-435C-408F-969F-5A7DCD8A73FD")]
public sealed class LinksStoreInputJob : AnalyticsJobBase
{
	public const string AnalysisName = "LinksStoreInput";

	private const string LinkDBChunkingInfoKey = "ChunkingInfo";

	private const int JobVersion = 3;

	[Persisted]
	private string _localUlsLogSourceName;

	protected override TimeSpan DefaultSchedulingInterval => TimeSpan.FromHours(12.0);

	protected override TimeSpan DefaultSchedulingStartTime => TimeSpan.FromHours(1.0);

	protected override int CurrentStateVersion => 3;

	internal string LocalUlsLogSourceName
	{
		get
		{
			return _localUlsLogSourceName;
		}
		set
		{
			SetValue(ref _localUlsLogSourceName, value);
		}
	}

	protected override TimeSpan MaxTimespanWithUnsuccessfulAnalysis => TimeSpan.FromHours(72.0);

	internal override string AnalysisTypeName => "Microsoft.Ceres.SearchAnalytics.Analytics.LinksStoreInput.LinksStoreInputAnalysis, Microsoft.Ceres.SearchAnalytics.Analytics, Version={0}, Culture=neutral, PublicKeyToken={1}";

	public LinksStoreInputJob()
	{
		SetAnalysisSchedule();
	}

	public LinksStoreInputJob(Guid ssaId, SPPersistedObject parent)
		: base(ssaId, "LinksStoreInput", parent)
	{
		SetAnalysisSchedule();
	}

	internal override bool CanStart()
	{
		if (SearchAnalyticsJobBase.IsAllLinkDbPartitionsAvailable(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName, UlsCategory, base.UlsPrefix))
		{
			ULS.SendTraceTag(3463235u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} All link DB partitions available", new object[1] { base.UlsPrefix });
			return true;
		}
		ULS.SendMappedEventTag(3463236u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputLinkDatabaseNotAvailable, new object[1] { LocalUlsLogSourceName });
		ULS.SendTraceTag(3463237u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Link DB is not available, attempting to start a new run of the {1} analysis is hence postponed until next timerjob poll", new object[2] { base.UlsPrefix, "LinksStoreInput" });
		return false;
	}

	internal override void PreStartTasks()
	{
		base.PreStartTasks();
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		searchAnalyticsApi.IncrementIncrementalTimestamps();
		Dictionary<string, string> analysisConfiguration = base.AnalysisEngineAgent.GetAnalysisConfiguration("LinksStoreInput");
		analysisConfiguration["ChunkingInfo"] = LinkDBChunkingInfo.GetSerializedChunkingInfo(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		base.AnalysisEngineAgent.SetAnalysisConfiguration("LinksStoreInput", analysisConfiguration);
	}

	internal override void OnAnalysisCompleted()
	{
		base.OnAnalysisCompleted();
		SearchAnalyticsApi searchAnalyticsApi = new SearchAnalyticsApi(AnalyticsJobUtils.GetSearchServiceApplication(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName));
		searchAnalyticsApi.UpdateIncrementalTimestamps();
		ULS.SendMappedEventTag(16922657u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputAnalysisCompleted, new object[2] { LocalUlsLogSourceName, 100 });
	}

	internal override void OnNoRecentCompletions()
	{
		base.OnNoRecentCompletions();
		ULS.SendMappedEventTag(3463238u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputAnalysisDown3Days, new object[3]
		{
			LocalUlsLogSourceName,
			((int)MaxTimespanWithUnsuccessfulAnalysis.TotalHours).ToString(CultureInfo.InvariantCulture),
			base.LastRunCompletedTime.ToString(CultureInfo.CurrentCulture)
		});
	}

	internal override void RunFailureModel()
	{
		if (!SearchAnalyticsJobBase.IsAllLinkDbPartitionsAvailable(((SPPersistedObject)this).Farm, base.SsaId, base.UlsLogSourceName, ((SPPersistedObject)this).DisplayName, UlsCategory, base.UlsPrefix))
		{
			NextScheduledRun = DateTime.Now.AddMinutes(1.0);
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
		if (analysisEngine == null)
		{
			throw new ArgumentNullException("analysisEngine");
		}
		AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
		if (analysis.CacheClear)
		{
			ULS.SendTraceTag(7611147u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Detected cache clear, scheduling next run immediately", new object[1] { base.UlsPrefix });
			NextScheduledRun = DateTime.Now;
		}
		base.ExecuteInternal(analysisEngine);
	}

	internal override void OnAnalysisAborted(AnalysisInfo analysisInfo)
	{
		base.OnAnalysisAborted(analysisInfo);
		ULS.SendMappedEventTag(16922658u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputAnalysisStoppedBeforeCompletion, new object[2] { LocalUlsLogSourceName, analysisInfo.Progress });
	}

	internal override void OnSuccessfulStart()
	{
		base.OnSuccessfulStart();
		ULS.SendMappedEventTag(16922659u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputAnalysisStarted, new object[1] { LocalUlsLogSourceName });
	}

	internal override void OnFailedToStart(Exception e)
	{
		ULS.SendMappedEventTag(16922688u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputFailedToStartAnalysis, new object[1] { LocalUlsLogSourceName });
		base.OnFailedToStart(e);
	}

	internal override void OnAnalysisFailed()
	{
		base.OnAnalysisFailed();
		ULS.SendMappedEventTag(16922689u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputAnalysisFailed, new object[2]
		{
			LocalUlsLogSourceName,
			base.NumFailedAnalysisRuns + 1
		});
	}

	internal override bool RunTimerJob(AnalysisState state)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		bool flag = base.RunTimerJob(state);
		if (!flag)
		{
			ULS.SendMappedEventTag(16922690u, (ULSEventBase)(object)ULSEvent.eventSearch_LinksStoreInputStartAnalysisOverdue, new object[1] { LocalUlsLogSourceName });
		}
		return flag;
	}
}
