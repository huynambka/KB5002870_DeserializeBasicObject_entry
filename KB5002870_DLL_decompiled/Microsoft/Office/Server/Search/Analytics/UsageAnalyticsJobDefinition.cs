using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.UsageAnalytics.Analysis;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.TenantMapping;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

[Guid("9DAEBBD0-F8A9-4746-BB26-ACEB3DAF4EF2")]
public sealed class UsageAnalyticsJobDefinition : SPJobDefinition
{
	internal enum JobPollingMode
	{
		Normal = 1,
		Failure,
		Overdue,
		Reprocess
	}

	private const string JobScheduleString = "every 10 minutes";

	private const string UsageAnalytics = "UsageAnalytics";

	internal const string AnalysisName = "UsageAnalytics";

	private const int NONE = 0;

	private const int STOPPED = 1;

	private const int FAILED = 2;

	private const int RETRYCONST = 3;

	[Persisted]
	private Guid ssaId;

	[Persisted]
	private string ssaDisplayName;

	[Persisted]
	private int _numFailed;

	[Persisted]
	private int _numOverdue;

	[Persisted]
	private int _numNoSearchApplication;

	[Persisted]
	private int _numNoAnalysisEngine;

	[Persisted]
	private int _numNoEventStore;

	[Persisted]
	private int _numNoEventConfig;

	[Persisted]
	private int _numNoPurgeScopes;

	[Persisted]
	private JobPollingMode _pollingMode = JobPollingMode.Normal;

	[Persisted]
	private DateTime _nextAnalysisRun = new DateTime(0L);

	[Persisted]
	private int _hourOfNextRun = 1;

	[Persisted]
	private DateTime _lastAnalysisStartTime = new DateTime(0L);

	[Persisted]
	private DateTime _lastAnalysisCompleteTime = DateTime.Now;

	[Persisted]
	private bool _refeedToIndexOnNextRun;

	[Persisted]
	private string _customEventLocation;

	[Persisted]
	private int _oldAnalysisState;

	[Persisted]
	private int _utcDayOffset;

	[Persisted]
	private int _retryFactor = 1;

	[Persisted]
	private DateTime _nextRetryRun;

	[Persisted]
	private int _processedDaysCount;

	[Persisted]
	private int _updateRelationShipCacheThreshold = 7;

	[Persisted]
	private bool _analysisStarted;

	private TimeSpan _maxAverageProcessingTimeFor2Days = TimeSpan.FromHours(9.0);

	private TimeSpan _maxAverageProcessingTimeFor3Days = TimeSpan.FromHours(6.0);

	private DateTime _now;

	private string _uaTimerJobId;

	private readonly int MaxFailed = 5;

	private readonly int MaxOverdue = 3;

	private readonly int MaxNoSearchApplication = 3;

	private readonly int MaxNoAnalysisEngine = 3;

	private SearchServiceApplication _searchApp;

	private IAnalysisEngineAgent _analysisEngine;

	private SystemClient _systemClient;

	private AnalysisInfo _analysisInfo;

	private AnalyticsTenantConfigCollection _tenantConfig;

	private bool isDirty;

	public override string DisplayName => string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_TimerJobName, CultureInfo.CurrentCulture), new object[1] { ssaDisplayName });

	public override string Description => StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_TimerJobDesc, CultureInfo.CurrentCulture);

	private string UATimerJobId
	{
		get
		{
			if (_uaTimerJobId == null)
			{
				_uaTimerJobId = string.Format(CultureInfo.InvariantCulture, "UsageAnalyticsTimerJob-{0}", new object[1] { ssaId });
			}
			return _uaTimerJobId;
		}
	}

	private static DateTime Now => DateTime.Now;

	private int NumFailed
	{
		get
		{
			return _numFailed;
		}
		set
		{
			SetValue(ref _numFailed, value);
		}
	}

	private int NumOverdue
	{
		get
		{
			return _numOverdue;
		}
		set
		{
			SetValue(ref _numOverdue, value);
		}
	}

	private int NumNoSearchApplication
	{
		get
		{
			return _numNoSearchApplication;
		}
		set
		{
			SetValue(ref _numNoSearchApplication, value);
		}
	}

	private int NumNoAnalysisEngine
	{
		get
		{
			return _numNoAnalysisEngine;
		}
		set
		{
			SetValue(ref _numNoAnalysisEngine, value);
		}
	}

	private int NumNoEventStore
	{
		get
		{
			return _numNoEventStore;
		}
		set
		{
			SetValue(ref _numNoEventStore, value);
		}
	}

	private int NumNoEventConfig
	{
		get
		{
			return _numNoEventConfig;
		}
		set
		{
			SetValue(ref _numNoEventConfig, value);
		}
	}

	private int NumNoPurgeScopes
	{
		get
		{
			return _numNoPurgeScopes;
		}
		set
		{
			SetValue(ref _numNoPurgeScopes, value);
		}
	}

	private JobPollingMode PollingMode
	{
		get
		{
			return _pollingMode;
		}
		set
		{
			SetValue(ref _pollingMode, value);
		}
	}

	private DateTime NextAnalysisRun
	{
		get
		{
			return _nextAnalysisRun;
		}
		set
		{
			SetValue(ref _nextAnalysisRun, value);
		}
	}

	private int HourOfNextRun
	{
		get
		{
			int num = _hourOfNextRun;
			if (DateTime.Now.Date.AddHours(num).ToUniversalTime().Hour == 0)
			{
				ULS.SendTraceTag(3220356u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Scheduled analysis start hour will be postponed 1h.");
				num++;
			}
			return num;
		}
		set
		{
			SetValue(ref _hourOfNextRun, value);
		}
	}

	private DateTime LastAnalysisStartTime
	{
		get
		{
			return _lastAnalysisStartTime;
		}
		set
		{
			SetValue(ref _lastAnalysisStartTime, value);
		}
	}

	private DateTime LastAnalysisCompleteTime
	{
		get
		{
			return _lastAnalysisCompleteTime;
		}
		set
		{
			SetValue(ref _lastAnalysisCompleteTime, value);
		}
	}

	private bool RefeedToIndexOnNextRun
	{
		get
		{
			return _refeedToIndexOnNextRun;
		}
		set
		{
			SetValue(ref _refeedToIndexOnNextRun, value);
		}
	}

	private bool AnalysisStarted
	{
		get
		{
			return _analysisStarted;
		}
		set
		{
			SetValue(ref _analysisStarted, value);
		}
	}

	private string CustomEventLocation
	{
		get
		{
			return _customEventLocation;
		}
		set
		{
			SetValue(ref _customEventLocation, value);
		}
	}

	private int OldAnalysisState
	{
		get
		{
			return _oldAnalysisState;
		}
		set
		{
			SetValue(ref _oldAnalysisState, value);
		}
	}

	private int DayOffset
	{
		get
		{
			return 0;
		}
		set
		{
			SetValue(ref _utcDayOffset, 0);
		}
	}

	private int RetryFactor
	{
		get
		{
			return _retryFactor;
		}
		set
		{
			SetValue(ref _retryFactor, value);
		}
	}

	private DateTime NextRetryRun
	{
		get
		{
			return _nextRetryRun;
		}
		set
		{
			SetValue(ref _nextRetryRun, value);
			ULS.SendTraceTag(1906881u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Scheduled next potential retry on failure to {0}", new object[1] { _nextRetryRun });
		}
	}

	private int ProcessedDaysCount
	{
		get
		{
			return _processedDaysCount;
		}
		set
		{
			SetValue(ref _processedDaysCount, value);
		}
	}

	public int UpdateRelationShipCacheThreshold
	{
		get
		{
			return _updateRelationShipCacheThreshold;
		}
		set
		{
			SetValue(ref _updateRelationShipCacheThreshold, value);
			ULS.SendTraceTag(1906882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Set UpdateRelationShipCacheThreshold to {0}", new object[1] { _updateRelationShipCacheThreshold });
		}
	}

	public bool RecommendationsSecurityTrimmingEnabled
	{
		get
		{
			RecommendationsProperties recommendationsProperties = new RecommendationsProperties(GetSearchServiceApplication());
			if (recommendationsProperties.FailedToRetrieve)
			{
				throw new UsageAnalyticsJobException(StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_RecommendationsFailedToRetrieveProperties, CultureInfo.CurrentCulture));
			}
			return recommendationsProperties.SecurityTrimmingEnabled;
		}
		set
		{
			RecommendationsProperties recommendationsProperties = new RecommendationsProperties(GetSearchServiceApplication());
			if (recommendationsProperties.FailedToRetrieve)
			{
				throw new UsageAnalyticsJobException(StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_RecommendationsFailedToRetrieveProperties, CultureInfo.CurrentCulture));
			}
			if (recommendationsProperties.SecurityTrimmingEnabled != value)
			{
				recommendationsProperties.SecurityTrimmingEnabled = value;
				recommendationsProperties.UpdateProperties(throwOnError: true, persistToDb: true);
			}
		}
	}

	public UsageAnalyticsJobDefinition()
	{
	}

	internal UsageAnalyticsJobDefinition(SearchServiceApplication ssa)
		: base(GetName(((SPPersistedObject)ssa).Id), (SPService)(object)SearchService.Service, GetServer(ssa), (SPJobLockType)2)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		ssaId = ((SPPersistedObject)ssa).Id;
		ssaDisplayName = ((SPPersistedObject)ssa).DisplayName;
	}

	internal static string GetName(Guid ssaId)
	{
		return string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetInvariantCultureString(LocStringId.Search_UsageAnalytics_TimerJobName), new object[1] { ssaId.ToString() });
	}

	private SearchServiceApplication GetSearchServiceApplication()
	{
		SearchServiceApplication searchServiceApplication = ((SPPersistedObject)this).Farm.GetObject(ssaId) as SearchServiceApplication;
		if ((SPPersistedObject)(object)searchServiceApplication == (SPPersistedObject)null)
		{
			NumNoSearchApplication++;
			ULS.SendMappedEventTag(1406348u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsSSANotAvailable, new object[1] { UATimerJobId });
			ULS.SendTraceTag(1364096u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)((NumNoSearchApplication >= MaxNoSearchApplication) ? 15 : 20), "Unable to get Search Application with id {0}. Skipping analysis.", new object[1] { ssaId });
			throw new ServiceNotFoundException("Failed to locate Search Service Application");
		}
		NumNoSearchApplication = 0;
		return searchServiceApplication;
	}

	private SystemClient AnalyticsSystemClient()
	{
		return GetSearchServiceApplication().AnalyticsTopology.GetSystemClient();
	}

	internal void ResetState()
	{
		ULS.SendTraceTag(1364097u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Resetting timer job state");
		int num = (NumNoEventConfig = 0);
		int num3 = (NumNoEventStore = num);
		int num5 = (NumNoAnalysisEngine = num3);
		int num7 = (NumNoSearchApplication = num5);
		int numFailed = (NumOverdue = num7);
		NumFailed = numFailed;
		LastAnalysisStartTime = new DateTime(0L);
		LastAnalysisCompleteTime = new DateTime(0L);
		NextAnalysisRun = new DateTime(0L);
		OldAnalysisState = 0;
		SetPollingMode(JobPollingMode.Normal);
	}

	internal void SetNextAnalysisRun(DateTime when)
	{
		ULS.SendTraceTag(1406349u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Setting NextAnalysisRun to {0}", new object[1] { when });
		NextAnalysisRun = when;
		((SPPersistedObject)this).Update();
	}

	public void SetDailyAnalysisScheduleHour(int newHour)
	{
		if (newHour < 0 || newHour > 23)
		{
			string text = newHour + " is outside valid range. Hour parameter must be in the range 0 - 23.";
			ULS.SendTraceTag(1364099u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, text);
			throw new ArgumentException(text);
		}
		HourOfNextRun = newHour;
		try
		{
			_searchApp = GetSearchServiceApplication();
			if (_analysisEngine == null && !GetAnalysisEngine())
			{
				NextAnalysisRun = new DateTime(NextAnalysisRun.Year, NextAnalysisRun.Month, NextAnalysisRun.Day, HourOfNextRun, 0, 0);
			}
			else
			{
				_now = Now;
				HandleInitialTimerjobRun();
			}
		}
		finally
		{
			DisposeSystemClient();
			((SPPersistedObject)this).Update();
		}
		ULS.SendTraceTag(1364100u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Updating execution time for UsageAnalytics. Next run is set to {0}", new object[1] { NextAnalysisRun });
	}

	public void SetDayOffset(int offset)
	{
		if (offset < -23 || offset > 23)
		{
			throw new ArgumentException("Offset must be between -23 and 23");
		}
		ULS.SendTraceTag(1877892u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Updating DayOffset. Old value {0}. New value {1}", new object[2] { DayOffset, offset });
		DayOffset = offset;
		((SPPersistedObject)this).Update();
	}

	public void SetRefeedToSearchIndexOnNextRun()
	{
		ULS.SendTraceTag(1364101u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Setting flag to indicate that the UA parameter RefeedFromCache will be set to true before next UsageAnalysis run.");
		RefeedToIndexOnNextRun = true;
		((SPPersistedObject)this).Update();
	}

	public void StopAnalysis()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		CheckTimerjobDisabled();
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 0 && (int)analysis.State != 1)
			{
				analysisEngine.StopAnalysis("UsageAnalytics");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void StartAnalysis()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CheckTimerjobDisabled();
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis start require state to be stopped or failed. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			NextAnalysisRun = Now.AddDays(-1.0);
			try
			{
				ExecuteUsageAnalytics();
			}
			finally
			{
				DisposeSystemClient();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public string StartAnalysis(string directory)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(directory))
		{
			throw new ArgumentNullException("directory");
		}
		if (!directory.StartsWith("\\\\", StringComparison.Ordinal))
		{
			throw new ArgumentException(StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_StartAnalysis_UNCException, CultureInfo.CurrentCulture));
		}
		if (!Directory.Exists(directory))
		{
			throw new DirectoryNotFoundException(directory);
		}
		CustomEventLocation = directory;
		string result = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_StartAnalysis_Postponed, CultureInfo.CurrentCulture), new object[1] { ((SPJobDefinition)this).Schedule });
		try
		{
			CheckTimerjobDisabled();
		}
		catch (InvalidOperationException)
		{
			SaveStateIfChanged();
			ULS.SendTraceTag(1906765u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "The timer job was not disabled, postponed custom processing run");
			return result;
		}
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				SaveStateIfChanged();
				ULS.SendTraceTag(2762054u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Analysis was still active ({0}), postponed custom processing run", new object[1] { analysis.State });
				return result;
			}
			try
			{
				ExecuteUsageAnalytics();
			}
			finally
			{
				DisposeSystemClient();
				CustomEventLocation = null;
				SaveStateIfChanged();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return StringResourceManager.GetStringWithCultureInfo(LocStringId.Search_UsageAnalytics_StartAnalysis_ProcessingInitiated, CultureInfo.CurrentCulture);
	}

	public void ResumeAnalysis()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		CheckTimerjobDisabled();
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 4)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis resume require state to be paused. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.StartAnalysis("UsageAnalytics");
			AnalysisStarted = true;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void SuspendAnalysis()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		CheckTimerjobDisabled();
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 3)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis not in state running. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.SuspendAnalysis("UsageAnalytics");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void ClearAnalysis()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CheckTimerjobDisabled();
		SystemClient val = AnalyticsSystemClient();
		try
		{
			IAnalysisEngineAgent analysisEngine = GetAnalysisEngine(val);
			AnalysisInfo analysis = analysisEngine.GetAnalysis("UsageAnalytics");
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis needs to be in state stopped or failed to clear cache. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.ClearAnalysis("UsageAnalytics");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public AnalysisInfo GetAnalysisInfo()
	{
		SystemClient val = AnalyticsSystemClient();
		try
		{
			return GetAnalysisEngine(val).GetAnalysis("UsageAnalytics");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public Dictionary<string, string> GetAnalysisConfiguration()
	{
		SystemClient val = AnalyticsSystemClient();
		try
		{
			return GetAnalysisEngine(val).GetAnalysisConfiguration("UsageAnalytics");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void RefreshAnalysisConfiguration()
	{
		SystemClient val = AnalyticsSystemClient();
		try
		{
			GetAnalysisEngine(val).RefreshAnalysisConfiguration("UsageAnalytics");
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal void SetAnalysisConfiguration(Dictionary<string, string> configuration)
	{
		SystemClient val = AnalyticsSystemClient();
		try
		{
			GetAnalysisEngine(val).SetAnalysisConfiguration("UsageAnalytics", configuration);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static IAnalysisEngineAgent GetAnalysisEngine(SystemClient systemClient)
	{
		IAnalysisEngineAgent managementAgentClient = ((AbstractSystemClient)systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)systemClient).NodeName, "AnalysisEngineComponent");
		if (managementAgentClient == null)
		{
			throw new ServiceNotFoundException("Failed to connect to Analysis Engine");
		}
		return managementAgentClient;
	}

	private bool IsTimerjobCurrentlyRunning()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		SPServiceCollection services = SPFarm.Local.Services;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)services)
		{
			SPRunningJobCollection runningJobs = item.RunningJobs;
			foreach (SPRunningJob item2 in (SPBaseCollection)runningJobs)
			{
				SPRunningJob val = item2;
				if (val.JobDefinitionId.CompareTo(((SPPersistedObject)this).Id) == 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void CheckTimerjobDisabled()
	{
		if (!((SPJobDefinition)this).IsDisabled)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "This timerjob command require that the timerjob schedule is disabled. Do run tj.DisableTimerjobSchedule() and when finished using the commands do run tj.EnableTimerjobSchedule()");
			throw new InvalidOperationException(message);
		}
		if (IsTimerjobCurrentlyRunning())
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Command could not be executed since timerjob is currently running. Try command again.");
			throw new InvalidOperationException(message2);
		}
	}

	public void DisableTimerjobSchedule()
	{
		((SPJobDefinition)this).IsDisabled = true;
		((SPPersistedObject)this).Update();
	}

	public void EnableTimerjobSchedule()
	{
		((SPJobDefinition)this).IsDisabled = false;
		((SPPersistedObject)this).Update();
	}

	private void DisposeSystemClient()
	{
		if (_systemClient != null)
		{
			((AbstractSystemClient)_systemClient).Dispose();
			_systemClient = null;
		}
	}

	private bool GetAnalysisEngine()
	{
		try
		{
			_systemClient = _searchApp.AnalyticsTopology.GetSystemClient();
			_analysisEngine = ((AbstractSystemClient)_systemClient).GetManagementAgentClient<IAnalysisEngineAgent>(((AbstractSystemClient)_systemClient).NodeName, "AnalysisEngineComponent");
			if (_analysisEngine == null)
			{
				((AbstractSystemClient)_systemClient).Dispose();
				_systemClient = null;
				throw new UsageAnalyticsJobException("Failed to connect to Analysis Engine");
			}
		}
		catch (Exception ex)
		{
			NumNoAnalysisEngine++;
			ULS.SendMappedEventTag(1406352u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAPENotAvailable, new object[1] { UATimerJobId });
			ULS.SendTraceTag(1364102u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)((NumNoAnalysisEngine >= MaxNoAnalysisEngine) ? 15 : 20), "Unable to get Analysis Engine: {0}. Skipping analysis.", new object[1] { ex });
			return false;
		}
		NumNoAnalysisEngine = 0;
		return true;
	}

	private void SetPollingMode(JobPollingMode mode)
	{
		ULS.SendTraceTag(1364107u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Switching polling mode from {0} to {1}", new object[2] { PollingMode, mode });
		PollingMode = mode;
	}

	private void HandleUpdateRelationShipCache(Dictionary<string, string> config, bool isCustomProcessing)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		AnalysisState val = _analysisInfo.State;
		if (OldAnalysisState != 0)
		{
			val = (AnalysisState)((OldAnalysisState != 1) ? 7 : 0);
		}
		if (PollingMode == JobPollingMode.Normal && (int)val != 7)
		{
			ProcessedDaysCount++;
			ULS.SendTraceTag(1906851u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Processed days count increased to {0}", new object[1] { ProcessedDaysCount });
		}
		config[UsageAnalyticsConstants.UaUpdateRelationshipCache] = bool.FalseString;
		if (!isCustomProcessing && ProcessedDaysCount >= UpdateRelationShipCacheThreshold)
		{
			ULS.SendTraceTag(1364109u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Force update of relationship cache and clear event cache.");
			config[UsageAnalyticsConstants.UaUpdateRelationshipCache] = bool.TrueString;
			ProcessedDaysCount = 0;
		}
	}

	private bool HandleInitialTimerjobRun()
	{
		bool flag = false;
		Dictionary<string, string> analysisConfiguration = _analysisEngine.GetAnalysisConfiguration("UsageAnalytics");
		string text = (analysisConfiguration.ContainsKey(UsageAnalyticsConstants.UaProcessingDate) ? analysisConfiguration[UsageAnalyticsConstants.UaProcessingDate] : string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			DateTime dateTime = UsageAnalyticsUtils.ParseTime(text);
			if (_analysisInfo != null && _analysisInfo.LastRunCompletedTime < dateTime)
			{
				ULS.SendTraceTag(6330327u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "LastRunCompletedTime {0} < last processing date {1}, meaning that the analysis has been paused without completing. Forcing run of analysis now", new object[2] { _analysisInfo.LastRunCompletedTime, dateTime });
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(5251653u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Initial timer job run with previously run analysis (COU). Checking if we should run now.");
				DateTime start = DateTime.UtcNow.Date.AddDays(-1.0);
				UsageAnalyticsUtils.SetDateConfig(analysisConfiguration, start, DayOffset);
				string text2 = analysisConfiguration[UsageAnalyticsConstants.UaProcessingDate];
				if (text2 != text)
				{
					ULS.SendTraceTag(5251654u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Last processing date {0} != new processing date {1}. Forcing scheduling of analysis now", new object[2] { text, text2 });
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(5251655u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Running now would process the same day, not scheduling immediately.");
				}
			}
		}
		if (flag)
		{
			NextAnalysisRun = _now;
		}
		else if (_now.Hour >= HourOfNextRun)
		{
			NextAnalysisRun = new DateTime(_now.Year, _now.Month, _now.Day, HourOfNextRun, 0, 0).AddDays(1.0);
		}
		else
		{
			NextAnalysisRun = new DateTime(_now.Year, _now.Month, _now.Day, HourOfNextRun, 0, 0);
		}
		return flag;
	}

	private bool TimeToRunAnalysis()
	{
		if (NextAnalysisRun.Ticks == 0)
		{
			bool result = HandleInitialTimerjobRun();
			ULS.SendTraceTag(1607119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "First UA timerjob run. Setting first analysis run time to : {0}", new object[1] { NextAnalysisRun });
			return result;
		}
		if (NextAnalysisRun.CompareTo(_now) <= 0)
		{
			return true;
		}
		return false;
	}

	private void SetCustomProcessingDate(Dictionary<string, string> config, DateTime start)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DateTime dateTime;
		try
		{
			string value = null;
			config.TryGetValue(UsageAnalyticsConstants.UaProcessingDate, out value);
			if (string.IsNullOrEmpty(value))
			{
				throw new ConfigException();
			}
			dateTime = UsageAnalyticsConfig.GetDateTimeValue(UsageAnalyticsConstants.UaProcessingDate, config).AddSeconds(1.0);
		}
		catch (ConfigException)
		{
			dateTime = start.AddHours(DayOffset).AddHours(-2.0);
		}
		config[UsageAnalyticsConstants.UaProcessingDate] = dateTime.ToString(UsageAnalyticsConstants.UaDateFormatWithSeconds, UsageAnalyticsConstants.UaCultureInfo);
	}

	private bool RunStartAnalysis(bool useExistingDates = false)
	{
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Invalid comparison between Unknown and I4
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> dictionary = null;
		try
		{
			dictionary = _analysisEngine.GetAnalysisConfiguration("UsageAnalytics");
		}
		catch (Exception ex)
		{
			ULS.SendMappedEventTag(1663903u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisConfigFailed, new object[1] { UATimerJobId });
			ULS.SendTraceTag(1663904u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Unable to get Analysis Configuration: {0}.", new object[1] { ex.Message }));
			throw;
		}
		if (_tenantConfig != null)
		{
			Dictionary<Guid, Dictionary<long, EventType>> dictionary2 = UsageAnalyticsUtils.ConvertEventTypeConfig(_tenantConfig);
			dictionary[UsageAnalyticsConstants.UaEventTypeConfiguration] = UsageAnalyticsConfig.SerializeToBase64<Dictionary<Guid, Dictionary<long, EventType>>>(dictionary2);
		}
		dictionary[UsageAnalyticsConstants.UaEventStoreLocation] = string.Empty;
		bool flag = !string.IsNullOrEmpty(CustomEventLocation);
		TimeSpan timeSpan = _now.Subtract(LastAnalysisStartTime);
		if (timeSpan.Days > 2 && LastAnalysisStartTime.Ticks != 0)
		{
			ULS.SendTraceTag(1364108u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Analysis has not started in {0} days.", new object[1] { timeSpan.Days });
		}
		DateTime dateTime = (useExistingDates ? NextAnalysisRun : new DateTime(_now.Year, _now.Month, _now.Day, HourOfNextRun, 0, 0).AddDays(1.0));
		TimeSpan timeSpan2;
		if (_analysisInfo != null && _analysisInfo.LastRunCompletedDurationTime.HasValue)
		{
			timeSpan2 = _analysisInfo.LastRunCompletedDurationTime.Value;
		}
		else
		{
			timeSpan2 = _maxAverageProcessingTimeFor2Days;
			ULS.SendTraceTag(1607120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "Unable to determine runtime of last Usage Analytics analysis. This is expected behaviour if UA has never run. Setting UA runtime to {0}.", new object[1] { timeSpan2 });
		}
		DateTime date = DateTime.UtcNow.Date;
		bool flag2 = false;
		int num = 0;
		if (!flag && (timeSpan.Days == 2 || timeSpan.Days == 3))
		{
			TimeSpan timeSpan3 = ((timeSpan.Days == 2) ? _maxAverageProcessingTimeFor2Days : _maxAverageProcessingTimeFor3Days);
			if (timeSpan2 < timeSpan3)
			{
				ULS.SendTraceTag(1406356u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Reprocessing mode for {0} days reprocess entered.", new object[1] { timeSpan.Days });
				PollingMode = JobPollingMode.Reprocess;
				UsageAnalyticsUtils.SetDateConfig(dictionary, date.AddDays(-timeSpan.Days), DayOffset);
				flag2 = true;
				num = timeSpan.Days - 1;
			}
			else
			{
				ULS.SendTraceTag(1406357u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Runtime for previous successful analysis {0}. This is more than the limit of {1}, so we proceed as normal with data from yesterday. Events two days back are skipped.", new object[2] { timeSpan2, timeSpan3 });
				UsageAnalyticsUtils.SetDateConfig(dictionary, date.AddDays(-1.0), DayOffset);
			}
		}
		else if (flag)
		{
			SetCustomProcessingDate(dictionary, date.AddDays(-1.0));
			dictionary[UsageAnalyticsConstants.UaEventStoreLocation] = CustomEventLocation;
			CustomEventLocation = null;
		}
		else if (!useExistingDates)
		{
			UsageAnalyticsUtils.SetDateConfig(dictionary, date.AddDays(-1.0), DayOffset);
		}
		HandlePostSCSFullRefeed(dictionary);
		dictionary[UsageAnalyticsConstants.UaRefeedFromCache] = bool.FalseString;
		if (RefeedToIndexOnNextRun)
		{
			dictionary[UsageAnalyticsConstants.UaRefeedFromCache] = bool.TrueString;
			RefeedToIndexOnNextRun = false;
		}
		AnalyticsJobUtils.PreFullSCSRefeed(dictionary, UsageAnalyticsConstants.UaRefeedFromCache, "UsageAnalytics");
		if ((PollingMode == JobPollingMode.Normal && (int)_analysisInfo.State != 7) ? true : false)
		{
			UsageAnalyticsUtils.ClearPendingDeletes(dictionary, _searchApp);
		}
		dictionary[UsageAnalyticsConstants.UaDeleteConfig] = UsageAnalyticsConfig.SerializeToBase64<Dictionary<Guid, List<DeleteConfig>>>(UsageAnalyticsUtils.GetDeleteConfig(_searchApp, UATimerJobId));
		HandleUpdateRelationShipCache(dictionary, flag);
		HandlePendingTenantRefeed(dictionary);
		UsageAnalyticsUtils.HandleTenantMoveImportRename(dictionary, _searchApp, "UsageAnalytics");
		if (_analysisInfo != null && _analysisInfo.CacheClear)
		{
			UsageAnalyticsUtils.HandleAzureUpload(_searchApp, dictionary);
		}
		dictionary[UsageAnalyticsConstants.UaTimerJobServer] = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { ((SPPersistedObject)(object)((SPJobDefinition)this).Server == (SPPersistedObject)null) ? "N/A" : ((SPJobDefinition)this).Server.Address });
		dictionary[UsageAnalyticsConstants.UaDayOffset] = DayOffset.ToString(CultureInfo.InvariantCulture);
		try
		{
			_analysisEngine.SetAnalysisConfiguration("UsageAnalytics", dictionary);
		}
		catch (Exception ex2)
		{
			ULS.SendMappedEventTag(1663936u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisConfigFailed, new object[1] { UATimerJobId });
			ULS.SendTraceTag(1663937u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "Unable to set Analysis Configuration: {0}.", new object[1] { ex2.Message }));
			throw;
		}
		if (!flag)
		{
			ULS.SendTraceTag(1364111u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Eventstore dates used in Usage Analysis: StartDate: {0} EndDate: {1}. State was {2}", new object[3]
			{
				dictionary[UsageAnalyticsConstants.UaAnalysisStartDate],
				dictionary[UsageAnalyticsConstants.UaAnalysisEndDate],
				_analysisInfo.State
			});
		}
		try
		{
			_analysisEngine.StartAnalysis("UsageAnalytics");
			AnalysisStarted = true;
			ULS.SendTraceTag(1705354u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Starting analysis {0}", new object[1] { "UsageAnalytics" });
			ULS.SendMappedEventTag(1406360u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisStarted, new object[3]
			{
				UATimerJobId,
				dictionary[UsageAnalyticsConstants.UaAnalysisStartDate],
				dictionary[UsageAnalyticsConstants.UaAnalysisEndDate]
			});
			if (!flag && OldAnalysisState != 0)
			{
				ULS.SendTraceTag(1877893u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Resetting stored state tracked since last custom event store location run");
				OldAnalysisState = 0;
			}
		}
		catch (Exception ex3)
		{
			ULS.SendMappedEventTag(1406361u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisFailedToStart, new object[1] { UATimerJobId });
			ULS.SendTraceTag(1364112u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)((NumFailed >= MaxFailed) ? 15 : 20), "Failed to start {0} due to Exception: {1}", new object[2] { "UsageAnalytics", ex3 });
			return false;
		}
		LastAnalysisStartTime = _now.AddDays(-num);
		NextAnalysisRun = (flag2 ? _now : dateTime);
		NextRetryRun = _now.AddHours(3.0);
		return true;
	}

	private void HandleNormalMode(AnalysisState state)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (!TimeToRunAnalysis())
		{
			if ((int)state == 0)
			{
				ULS.SendTraceTag(1364119u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Not time to run analysis yet. Next run is @ {0}", new object[1] { NextAnalysisRun });
			}
			else if ((int)state == 7 && _now >= NextRetryRun)
			{
				NumFailed++;
				ULS.SendMappedEventTag(1647764u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisFailed, new object[2]
				{
					UATimerJobId,
					NumFailed.ToString(CultureInfo.InvariantCulture)
				});
				ULS.SendTraceTag(1647765u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Analysis failed, Consecutive failures: {0}", new object[1] { NumFailed });
				RunStartAnalysis(useExistingDates: true);
				RetryFactor *= 2;
				DateTime dateTime = _now.AddHours(3 * RetryFactor);
				NextRetryRun = ((dateTime > NextAnalysisRun) ? NextAnalysisRun : dateTime);
			}
			return;
		}
		RetryFactor = 1;
		ULS.SendTraceTag(1364120u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "It's about time to run analysis.");
		if ((int)state != 0 && (int)state != 7)
		{
			NumOverdue++;
			ULS.SendTraceTag(1364121u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)((NumOverdue >= MaxOverdue) ? 20 : 50), "Analysis has not completed processing, postponing. State was {0}", new object[1] { _analysisInfo.State });
			SetPollingMode(JobPollingMode.Overdue);
			return;
		}
		if ((int)state == 7)
		{
			NumFailed++;
			ULS.SendMappedEventTag(1406363u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisFailed, new object[2]
			{
				UATimerJobId,
				NumFailed.ToString(CultureInfo.InvariantCulture)
			});
			ULS.SendTraceTag(1364122u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)((NumFailed >= MaxFailed) ? 15 : 20), "Analysis has failed for {0} consecutive runs. Entering failure mode.", new object[1] { NumFailed.ToString(CultureInfo.InvariantCulture) });
			SetPollingMode(JobPollingMode.Failure);
		}
		else
		{
			NumFailed = 0;
			ULS.SendMappedEventTag(1406364u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisSucceeded, new object[1] { UATimerJobId });
		}
		RunStartAnalysis();
	}

	private void HandleFailureMode(AnalysisState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		SetPollingMode(JobPollingMode.Normal);
		if ((int)state == 7)
		{
			NumFailed++;
			ULS.SendMappedEventTag(1406362u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisFailed, new object[2]
			{
				UATimerJobId,
				NumFailed.ToString(CultureInfo.InvariantCulture)
			});
			if (NumFailed >= MaxFailed)
			{
				ULS.SendTraceTag(1364115u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "Analysis has failed {0} times in a row.", new object[1] { NumFailed });
			}
			ULS.SendTraceTag(1364116u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Clearing cache and scheduling analysis restart");
			_analysisEngine.ClearAnalysis("UsageAnalytics");
			NextRetryRun = _now;
		}
	}

	private void HandleOverdueMode(AnalysisState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		NumOverdue = 0;
		if ((int)state == 7)
		{
			NumFailed++;
			ULS.SendTraceTag(1364117u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Overdue Analysis failed. Entering failure mode");
			SetPollingMode(JobPollingMode.Failure);
		}
		else if ((int)state == 0)
		{
			ULS.SendTraceTag(1364118u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Overdue Analysis completed. Starting todays analysis.");
			SetPollingMode(JobPollingMode.Normal);
		}
		RunStartAnalysis();
	}

	private void HandleReprocessMode(AnalysisState state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		TimeSpan timeSpan = _now.Subtract(LastAnalysisStartTime);
		if ((int)state == 7)
		{
			ULS.SendTraceTag(1406365u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "Processing events from {0} failed", new object[1] { LastAnalysisStartTime });
		}
		TimeSpan timeSpan2 = TimeSpan.FromDays(1.0).Add(TimeSpan.FromHours(1.0));
		if (timeSpan <= timeSpan2)
		{
			SetPollingMode(JobPollingMode.Normal);
		}
		RunStartAnalysis();
	}

	private void ExecuteUsageAnalytics()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Invalid comparison between Unknown and I4
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		_now = Now;
		Flighting.InitializeSharePointFlighting();
		if (IsSPFSKU() || Flighting.IsFeatureEnabled("TWSSimpleUsageAnalyticsJob"))
		{
			return;
		}
		try
		{
			_searchApp = GetSearchServiceApplication();
		}
		catch (ServiceNotFoundException)
		{
			return;
		}
		if (!GetAnalysisEngine())
		{
			return;
		}
		_analysisInfo = _analysisEngine.GetAnalysis("UsageAnalytics");
		if (AnalysisStarted && (int)_analysisInfo.State == 0)
		{
			ULS.SendTraceTag(2396227u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Detected that previous analysis succeeded.");
			IEnumerable<SearchAnalyticsReportingDatabase> databases = _searchApp.AnalyticsReportingStores.Select((AnalyticsReportingStore store) => store.Database);
			AnalyticsJobUtils.DropImportTablesForAnalysis("UsageAnalytics", databases);
			DateTime? lastRunCompletedTime = _analysisInfo.LastRunCompletedTime;
			if (lastRunCompletedTime.HasValue)
			{
				ULS.SendMappedEventTag(2396228u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisSucceeded, new object[1] { UATimerJobId });
				LastAnalysisCompleteTime = lastRunCompletedTime.Value;
				AnalysisStarted = false;
			}
			else
			{
				ULS.SendTraceTag(2396229u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Could not determine last time Usage Analytics finished.");
			}
		}
		TimeSpan timeSpan = _now.Subtract(LastAnalysisCompleteTime);
		if (timeSpan.TotalHours >= 72.0)
		{
			ULS.SendMappedEventTag(2396226u, (ULSEventBase)(object)ULSEvent.eventSearch_UsageAnalyticsAnalysisNotRun, new object[2]
			{
				UATimerJobId,
				((int)timeSpan.TotalHours).ToString(CultureInfo.InvariantCulture)
			});
		}
		if (PollingMode != JobPollingMode.Normal && (int)_analysisInfo.State != 7 && (int)_analysisInfo.State != 0)
		{
			ULS.SendTraceTag(1364113u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Analysis is still running. Polling mode = {0}", new object[1] { PollingMode });
		}
		else
		{
			if (!UsageAnalyticsUtils.CheckEventStore(_searchApp, UATimerJobId))
			{
				return;
			}
			bool initialRun = LastAnalysisStartTime.Ticks == 0;
			if (!UsageAnalyticsUtils.GetEventTypeConfiguration(_searchApp, UATimerJobId, out _tenantConfig, initialRun))
			{
				return;
			}
			if (!string.IsNullOrEmpty(CustomEventLocation))
			{
				ULS.SendTraceTag(1877894u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Running custom events processing on events from {0}", new object[1] { CustomEventLocation });
				if (OldAnalysisState == 0)
				{
					OldAnalysisState = (((int)_analysisInfo.State == 0) ? 1 : 2);
				}
				RunStartAnalysis();
				CustomEventLocation = null;
				return;
			}
			AnalysisState val = _analysisInfo.State;
			if (OldAnalysisState != 0)
			{
				val = (AnalysisState)((OldAnalysisState != 1) ? 7 : 0);
				ULS.SendTraceTag(1877895u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Using stored analysis state: {0}", new object[1] { val });
			}
			switch (PollingMode)
			{
			case JobPollingMode.Normal:
				HandleNormalMode(val);
				break;
			case JobPollingMode.Failure:
				HandleFailureMode(val);
				break;
			case JobPollingMode.Overdue:
				HandleOverdueMode(val);
				break;
			case JobPollingMode.Reprocess:
				HandleReprocessMode(val);
				break;
			default:
				throw new UsageAnalyticsJobException(string.Format(CultureInfo.InvariantCulture, "Invalid polling mode: {0}", new object[1] { PollingMode }));
			}
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ULS.CorrelationStart(default(Guid));
		if (((SPJobDefinition)this).IsDisabled || (int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1364123u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Usage Analytics Timer Job is not enabled: IsDisabled={0} Status={1}", new object[2]
			{
				((SPJobDefinition)this).IsDisabled,
				((SPPersistedObject)this).Status
			});
			return;
		}
		ULS.SendTraceTag(1364124u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)200, "Usage Analytics Timer job Exceute()");
		try
		{
			ExecuteUsageAnalytics();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1406366u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)15, "Unexpected error in execute: {0}", new object[1] { ex });
		}
		finally
		{
			DisposeSystemClient();
			SaveStateIfChanged();
		}
		ULS.CorrelationEnd();
	}

	private bool IsSPFSKU()
	{
		if (SearchAdminUtils.IsSPFSKU())
		{
			if (TimeToRunAnalysis())
			{
				ULS.SendTraceTag(1979840u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Usage Analytics is disabled for the SPF SKU");
				NextAnalysisRun = new DateTime(_now.Year, _now.Month, _now.Day, HourOfNextRun, 0, 0).AddDays(1.0);
			}
			return true;
		}
		return false;
	}

	private void SaveStateIfChanged()
	{
		if (isDirty)
		{
			ULS.SendTraceTag(1364125u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Timer job data has changed, saving to DB");
			((SPPersistedObject)this).Update();
			isDirty = false;
		}
		else
		{
			ULS.SendTraceTag(1364126u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Timer job data is un-changed, not saving to DB");
		}
	}

	private void HandlePendingTenantRefeed(Dictionary<string, string> config)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		SearchServiceApplicationAccessor ssa = new SearchServiceApplicationAccessor(_searchApp);
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa);
		if (PollingMode == JobPollingMode.Normal && (int)_analysisInfo.State != 7 && config.ContainsKey("TenantRefeedList"))
		{
			string tenants = config["TenantRefeedList"];
			AnalyticsJobUtils.ClearTenantsFromRefeedList(tenantRepository, "UsageAnalytics", tenants);
		}
		config["TenantRefeedList"] = AnalyticsJobUtils.GetPendingTenantIdsForRefeed(tenantRepository, "UsageAnalytics");
	}

	private void HandlePostSCSFullRefeed(Dictionary<string, string> config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (PollingMode == JobPollingMode.Normal && (int)_analysisInfo.State != 7)
		{
			AnalyticsJobUtils.PostFullSCSRefeed(config, UsageAnalyticsConstants.UaRefeedFromCache, "UsageAnalytics");
		}
	}

	internal static void RegisterJob(SearchServiceApplication ssa)
	{
		UsageAnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)ssa.SearchService).JobDefinitions).GetValue<UsageAnalyticsJobDefinition>(GetName(((SPPersistedObject)ssa).Id));
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1364127u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "RegisterJob: Usage Analytics timer job already registered for ssa {0}", new object[1] { ((SPPersistedObject)ssa).Id });
			return;
		}
		value = new UsageAnalyticsJobDefinition(ssa);
		SPSchedule schedule = SPSchedule.FromString("every 10 minutes");
		((SPJobDefinition)value).Schedule = schedule;
		((SPPersistedObject)value).Update();
		ULS.SendTraceTag(1364128u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "RegisterJob: Registered Usage Analytics timer job for ssa {0}", new object[1] { ((SPPersistedObject)ssa).Id });
	}

	internal static void UnregisterJob(SearchServiceApplication ssa)
	{
		SearchService searchService = ssa.SearchService;
		if ((SPPersistedObject)(object)searchService == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1364129u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "UnregisterJob: Failed to get Search Service. Aborting job unregistration");
			return;
		}
		UsageAnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)searchService).JobDefinitions).GetValue<UsageAnalyticsJobDefinition>(GetName(((SPPersistedObject)ssa).Id));
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1364130u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "UnregisterJob: Unregistered Usage Analytics timer job for ssa {0}", new object[1] { ((SPPersistedObject)ssa).Id });
			((SPPersistedObject)value).Delete();
		}
		else
		{
			ULS.SendTraceTag(1679578u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "UnregisterJob: Usage Analytics timer job for ssa {0} was not registered", new object[1] { ((SPPersistedObject)ssa).Id });
		}
	}

	private void StopAndClearAnalysis()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		SystemClient val = AnalyticsSystemClient();
		try
		{
			AnalysisState state = GetAnalysisEngine(val).GetAnalysis("UsageAnalytics").State;
			if ((int)state != 0 && (int)state != 1 && (int)state != 7)
			{
				GetAnalysisEngine(val).StopAnalysis("UsageAnalytics");
			}
			for (int i = 0; i < 600; i++)
			{
				Thread.Sleep(1000);
				state = GetAnalysisEngine(val).GetAnalysis("UsageAnalytics").State;
				if ((int)state == 0 || (int)state == 7)
				{
					GetAnalysisEngine(val).ClearAnalysis("UsageAnalytics");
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

	internal static void UpgradeJob(SearchServiceApplication application)
	{
		string name = GetName(((SPPersistedObject)application).Id);
		ULS.SendTraceTag(1679579u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)20, "Upgrading timer job {0}", new object[1] { name });
		SearchService local = SearchService.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1679580u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Failed to get Search Service. Aborting job upgrade");
			return;
		}
		UsageAnalyticsJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)local).JobDefinitions).GetValue<UsageAnalyticsJobDefinition>(name);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1679581u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "Timer job {0} not registered. Aborting job upgrade", new object[1] { name });
			return;
		}
		value.StopAndClearAnalysis();
		((SPPersistedObject)value).Update();
		ULS.SendTraceTag(1679582u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "Upgrade of timer job {0} complete", new object[1] { name });
	}

	private static SPServer GetServer(SearchServiceApplication application)
	{
		SPServer val = null;
		if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
		{
			SearchServiceInstance searchServiceInstance = null;
			try
			{
				if (application.AdminComponent != null)
				{
					searchServiceInstance = application.AdminComponent.Server;
				}
				else
				{
					ULS.SendTraceTag(1647766u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "GetServer: SSA.AdminComponent == null");
				}
			}
			catch (Exception)
			{
			}
			if ((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)
			{
				ULS.SendTraceTag(1647767u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "GetServer: Binding timer job to AdminComponent server");
				val = ((SPServiceInstance)searchServiceInstance).Server;
			}
			else
			{
				ULS.SendTraceTag(1647768u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "GetServer: Binding timer job to local server, no AdminComponent exists");
				val = SPServer.Local;
			}
		}
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && val.Address != null)
		{
			ULS.SendTraceTag(1647769u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)50, "GetServer: Bound timer job to {0}", new object[1] { val.Address });
		}
		return val;
	}

	internal void DebugDumpTimerJobValues()
	{
		ULS.SendTraceTag(1406369u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "---- UA-TimerJob values ----");
		ULS.SendTraceTag(1406370u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "_pollingMode={0}", new object[1] { _pollingMode });
		ULS.SendTraceTag(1406371u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "_nextAnalysisRun={0}", new object[1] { _nextAnalysisRun });
		ULS.SendTraceTag(1406400u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "_lastAnalysisStartTime={0}", new object[1] { _lastAnalysisStartTime });
		ULS.SendTraceTag(1406402u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_UsageAnalytics, (ULSTraceLevel)100, "_RefeedToIndexOnNextRun={0}", new object[1] { _refeedToIndexOnNextRun });
	}

	private void SetValue<T>(ref T field, T value)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			isDirty = true;
		}
	}
}
