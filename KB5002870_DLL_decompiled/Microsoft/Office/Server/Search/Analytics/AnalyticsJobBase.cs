using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.AnalysisEngine.Shared;
using Microsoft.Ceres.AnalysisEngine.Shared.Services;
using Microsoft.Ceres.CoreServices.Tools.Management.Client;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

public abstract class AnalyticsJobBase : SPPersistedObject
{
	private const int MaxPersistedRunTimes = 720;

	internal const string HardCacheDependencyFailureString = "hard dependancy cache";

	[Persisted]
	private int _persistedStateVersion = 1;

	[Persisted]
	private TimeSpan _schedulingInterval = new TimeSpan(12, 0, 0);

	[Persisted]
	private TimeSpan _schedulingStartTime = new TimeSpan(0, 0, 0);

	[Persisted]
	internal List<List<DateTime>> AnalysisRunTimes = new List<List<DateTime>>();

	private JobScheduler scheduler;

	private AnalyticsJobFailureModel failureModel;

	[Persisted]
	private Guid _ssaIdVal;

	[Persisted]
	private string _ulsPrefix;

	[Persisted]
	private DateTime _nextScheduledRun = new DateTime(0L);

	[Persisted]
	private bool _isDisabled;

	[Persisted]
	private long _completedRuns;

	[Persisted]
	private DateTime _provisionTime = DateTime.Now;

	[Persisted]
	private DateTime _currentRunStartTime;

	[Persisted]
	private DateTime _lastRunCompletedStartTime = DateTime.Now.AddMinutes(-1.0);

	[Persisted]
	private int _numFailedAnalysisRuns;

	[Persisted]
	private DateTime _lastRunCompletedTime = DateTime.Now;

	internal virtual ULSCat UlsCategory => ULSCat.msoulscat_SEARCH_SearchAnalytics;

	protected virtual int CurrentStateVersion => 1;

	internal int PersistedStateVersion
	{
		get
		{
			return _persistedStateVersion;
		}
		set
		{
			_persistedStateVersion = value;
		}
	}

	internal TimeSpan SchedulingInterval => _schedulingInterval;

	protected virtual TimeSpan DefaultSchedulingInterval => SchedulingInterval;

	internal TimeSpan SchedulingStartTime => _schedulingStartTime;

	protected virtual TimeSpan DefaultSchedulingStartTime => SchedulingStartTime;

	protected internal IAnalysisEngineAgent AnalysisEngineAgent { get; set; }

	protected virtual TimeSpan MaxTimespanWithUnsuccessfulAnalysis => TimeSpan.FromHours(72.0);

	protected virtual int MaxAnalysisRunTimesThreshold => 5;

	internal virtual JobScheduler Scheduler
	{
		get
		{
			if (scheduler == null)
			{
				scheduler = new JobScheduler(this);
			}
			return scheduler;
		}
	}

	internal virtual AnalyticsJobFailureModel FailureModel
	{
		get
		{
			if (failureModel == null)
			{
				failureModel = new AnalyticsJobFailureModel(Scheduler);
			}
			return failureModel;
		}
	}

	public virtual string Description => string.Empty;

	public override string DisplayName => string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetStringWithCultureInfo(LocStringId.SearchAnalytics_JobName, CultureInfo.CurrentCulture), new object[1] { SsaId });

	internal abstract string AnalysisTypeName { get; }

	internal string UlsLogSourceName => string.Format(CultureInfo.InvariantCulture, "{0} job-{1}", new object[2]
	{
		((SPPersistedObject)this).Name,
		SsaId
	});

	internal bool AnalysisStartDisabled { get; set; }

	internal Guid SsaId
	{
		get
		{
			return _ssaIdVal;
		}
		set
		{
			SetValue(ref _ssaIdVal, value);
		}
	}

	protected string UlsPrefix
	{
		get
		{
			return _ulsPrefix;
		}
		set
		{
			SetValue(ref _ulsPrefix, value);
		}
	}

	public virtual DateTime NextScheduledRun
	{
		get
		{
			return _nextScheduledRun;
		}
		set
		{
			if (_nextScheduledRun != value)
			{
				ULS.SendTraceTag(3150158u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_AnalysisEngine, (ULSTraceLevel)50, "{0} Changing next scheduled run: {1} -> {2}", new object[3] { UlsPrefix, _nextScheduledRun, value });
			}
			SetValue(ref _nextScheduledRun, value);
		}
	}

	public bool JobScheduleDisabled
	{
		get
		{
			return _isDisabled;
		}
		set
		{
			SetValue(ref _isDisabled, value);
		}
	}

	protected long CompletedRuns
	{
		get
		{
			return _completedRuns;
		}
		set
		{
			SetValue(ref _completedRuns, value);
		}
	}

	protected bool IsDirty { get; set; }

	internal DateTime ProvisionTime
	{
		get
		{
			return _provisionTime;
		}
		set
		{
			SetValue(ref _provisionTime, value);
		}
	}

	internal virtual DateTime CurrentRunStartTime
	{
		get
		{
			return _currentRunStartTime;
		}
		set
		{
			SetValue(ref _currentRunStartTime, value);
		}
	}

	internal virtual DateTime LastRunCompletedStartTime
	{
		get
		{
			return _lastRunCompletedStartTime;
		}
		set
		{
			SetValue(ref _lastRunCompletedStartTime, value);
		}
	}

	protected int NumFailedAnalysisRuns
	{
		get
		{
			return _numFailedAnalysisRuns;
		}
		set
		{
			SetValue(ref _numFailedAnalysisRuns, value);
		}
	}

	protected DateTime LastRunCompletedTime
	{
		get
		{
			return _lastRunCompletedTime;
		}
		set
		{
			SetValue(ref _lastRunCompletedTime, value);
		}
	}

	protected AnalyticsJobBase()
	{
	}

	protected AnalyticsJobBase(Guid ssaId, string name, SPPersistedObject parent)
		: base(name, parent)
	{
		SsaId = ssaId;
		UlsPrefix = string.Format(CultureInfo.InvariantCulture, "[{0} Job]", new object[1] { name });
	}

	internal virtual void UpgradeJob()
	{
	}

	internal virtual void PersistState()
	{
		SetStateVersion(CurrentStateVersion);
		SetSchedule(DefaultSchedulingInterval, DefaultSchedulingStartTime, persist: true);
	}

	protected void SetStateVersion(int version)
	{
		SetValue(ref _persistedStateVersion, version);
	}

	protected internal void AddAnalysisRunTime(DateTime start, DateTime stop)
	{
		DateTime dateTime = DateTime.Now.AddDays(-MaxAnalysisRunTimesThreshold);
		while ((AnalysisRunTimes.Count > 0 && AnalysisRunTimes[0][1] < dateTime) || AnalysisRunTimes.Count >= 720)
		{
			AnalysisRunTimes.RemoveAt(0);
		}
		AnalysisRunTimes.Add(new List<DateTime> { start, stop });
		IsDirty = true;
	}

	protected void SetSchedule(TimeSpan interval, TimeSpan starttime, bool persist)
	{
		if (interval < TimeSpan.Zero)
		{
			throw new ArgumentException("Interval must be non-negative");
		}
		if (starttime.TotalHours >= 24.0)
		{
			throw new ArgumentException("Start time must be less than 24 hours");
		}
		if (starttime < TimeSpan.Zero)
		{
			throw new ArgumentException("Start time must be non-negative");
		}
		SetValue(ref _schedulingInterval, interval);
		SetValue(ref _schedulingStartTime, starttime);
		if (persist)
		{
			NextScheduledRun = Scheduler.NextStartTime;
			SetStateVersion(CurrentStateVersion);
			ULS.SendTraceTag(3150154u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Persisting new schedule @ {1} for analysis with interval {2} and startime {3}", new object[4] { UlsPrefix, NextScheduledRun, SchedulingInterval, SchedulingStartTime });
			SaveStateIfChanged();
			ULS.SendTraceTag(3150155u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} New schedule has been persisted: Interval={1}, StartTime={2}, NextScheduledRun={3}", new object[4] { UlsPrefix, SchedulingInterval, SchedulingStartTime, NextScheduledRun });
		}
	}

	public virtual void SetSchedule(TimeSpan interval, TimeSpan starttime)
	{
		SetSchedule(interval, starttime, persist: true);
	}

	protected void SetAnalysisSchedule()
	{
		SetSchedule(DefaultSchedulingInterval, DefaultSchedulingStartTime, persist: false);
	}

	protected void SkipCurrentSchedule()
	{
		NextScheduledRun = Scheduler.GetNextIntervalStartTime(Scheduler.CurrentTime);
	}

	protected virtual void ExecuteInternal(IAnalysisEngineAgent analysisEngine)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (analysisEngine == null)
		{
			throw new ArgumentNullException("analysisEngine");
		}
		AnalysisEngineAgent = analysisEngine;
		TimeSpan timeSpan = Scheduler.CurrentTime - LastRunCompletedTime;
		if (timeSpan >= MaxTimespanWithUnsuccessfulAnalysis)
		{
			if (SchedulingInterval > MaxTimespanWithUnsuccessfulAnalysis)
			{
				ULS.SendTraceTag(3150156u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Scheduling interval {1} is higher than MaxTimespanWithUnsuccessfulAnalysis {2}, you may receive false alerts", new object[3] { UlsPrefix, SchedulingInterval, MaxTimespanWithUnsuccessfulAnalysis });
			}
			OnNoRecentCompletions();
		}
		if (!Scheduler.IsRunning && !Scheduler.TimeToStart)
		{
			ULS.SendTraceTag(3150157u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Not time to run analysis yet. Next run is @ {1}", new object[2] { UlsPrefix, NextScheduledRun });
			return;
		}
		AnalysisInfo analysis = AnalysisEngineAgent.GetAnalysis(((SPPersistedObject)this).Name);
		if (analysis.CompletedRuns < CompletedRuns)
		{
			LastRunCompletedStartTime = Scheduler.CurrentTime;
			LastRunCompletedTime = LastRunCompletedStartTime;
		}
		if (RunTimerJob(analysis.State))
		{
			if (Scheduler.IsRunning)
			{
				CheckProgress(analysis);
			}
			if (Scheduler.NeverScheduledRun)
			{
				NextScheduledRun = Scheduler.NextStartTime;
			}
			if (TimeToStart())
			{
				DoStartAnalysis();
			}
		}
	}

	internal void Execute(IAnalysisEngineAgent analysisEngine)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (JobScheduleDisabled || (int)((SPPersistedObject)this).Status != 0)
		{
			ULS.SendTraceTag(1975113u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Job is disabled or service not online: IsDisabled={1} Status={2}", new object[3]
			{
				UlsPrefix,
				JobScheduleDisabled,
				((SPPersistedObject)this).Status
			});
			return;
		}
		ULS.SendTraceTag(1975114u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Initiating timerjob", new object[1] { UlsPrefix });
		try
		{
			if (CurrentStateVersion > PersistedStateVersion)
			{
				ULS.SendTraceTag(20801377u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} State version has increased. Will persist default values. Current state version {1} > persisted state version {2}", new object[3] { UlsPrefix, CurrentStateVersion, PersistedStateVersion });
				PersistState();
			}
			ExecuteInternal(analysisEngine);
		}
		finally
		{
			SaveStateIfChanged();
		}
	}

	protected bool CompletedRunsIsIncremented(long numFromEngine)
	{
		if (numFromEngine > CompletedRuns)
		{
			CompletedRuns = numFromEngine;
			return true;
		}
		return false;
	}

	public void DisableJobSchedule()
	{
		AnalyticsJobBase analyticsJobBase = (AnalyticsJobBase)((SPPersistedObject)this).Clone();
		analyticsJobBase.JobScheduleDisabled = true;
		analyticsJobBase.SaveStateIfChanged();
	}

	public void EnableJobSchedule()
	{
		AnalyticsJobBase analyticsJobBase = (AnalyticsJobBase)((SPPersistedObject)this).Clone();
		analyticsJobBase.JobScheduleDisabled = false;
		analyticsJobBase.SaveStateIfChanged();
	}

	public virtual void StopAnalysis()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Invalid comparison between Unknown and I4
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
			if ((int)analysis.State != 0 && (int)analysis.State != 1)
			{
				analysisEngine.StopAnalysis(((SPPersistedObject)this).Name);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void StartAnalysis()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			AnalyticsJobBase analyticsJobBase = (AnalyticsJobBase)((SPPersistedObject)this).Clone();
			analyticsJobBase.AnalysisStartDisabled = true;
			analyticsJobBase.ExecuteInternal(analysisEngine);
			analyticsJobBase.AnalysisStartDisabled = false;
			analyticsJobBase.SaveStateIfChanged();
			AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis needs to be in state stopped or failed to perform a start. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analyticsJobBase.NextScheduledRun = DateTime.Now.AddHours(-1.0);
			analyticsJobBase.ExecuteInternal(analysisEngine);
			analyticsJobBase.SaveStateIfChanged();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void ResumeAnalysis()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
			if ((int)analysis.State != 4)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis resume requires state to be paused. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.StartAnalysis(((SPPersistedObject)this).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void SuspendAnalysis()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			AnalysisInfo analysis = analysisEngine.GetAnalysis(((SPPersistedObject)this).Name);
			if ((int)analysis.State != 3)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis not in state running. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.SuspendAnalysis(((SPPersistedObject)this).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void ClearAnalysis()
	{
		ClearAnalysis(((SPPersistedObject)this).Name);
	}

	internal void ClearAnalysis(string analysisName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			IAnalysisEngineAgent analysisEngine = AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
			AnalysisInfo analysis = analysisEngine.GetAnalysis(analysisName);
			if ((int)analysis.State != 0 && (int)analysis.State != 7)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Analysis needs to be in state stopped or failed to clear cache. Current state: {0}", new object[1] { analysis.State });
				throw new InvalidOperationException(message);
			}
			analysisEngine.ClearAnalysis(analysisName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual AnalysisInfo GetAnalysisInfo()
	{
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			return AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName).GetAnalysis(((SPPersistedObject)this).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual Dictionary<string, string> GetAnalysisConfiguration()
	{
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			return AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName).GetAnalysisConfiguration(((SPPersistedObject)this).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public virtual void RefreshAnalysisConfiguration()
	{
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName).RefreshAnalysisConfiguration(((SPPersistedObject)this).Name);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual void SetAnalysisConfiguration(Dictionary<string, string> configuration)
	{
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName).SetAnalysisConfiguration(((SPPersistedObject)this).Name, configuration);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual void SetAnalysisEngineConfiguration(Dictionary<string, string> configuration)
	{
		SystemClient val = AnalyticsJobUtils.AnalyticsSystemClient(((SPPersistedObject)this).Farm, SsaId, UlsLogSourceName, ((SPPersistedObject)this).DisplayName);
		try
		{
			AnalyticsJobUtils.GetAnalysisEngine(val, UlsLogSourceName, ((SPPersistedObject)this).DisplayName).SetAnalysisEngineConfiguration(configuration);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected void SetValue<T>(ref T field, T value)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			IsDirty = true;
		}
	}

	protected void SaveStateIfChanged()
	{
		if (IsDirty)
		{
			ULS.SendTraceTag(1975115u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Timer job data has changed, saving to DB", new object[1] { UlsPrefix });
			((SPPersistedObject)this).Update();
			IsDirty = false;
		}
		else
		{
			ULS.SendTraceTag(1975116u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Timer job data is un-changed, not saving to DB", new object[1] { UlsPrefix });
		}
	}

	internal virtual bool TimeToStart()
	{
		if (AnalysisStartDisabled)
		{
			ULS.SendTraceTag(4585431u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Flag is set to prevent analysis start.", new object[1] { UlsPrefix });
			return false;
		}
		if (Scheduler.TimeToStart)
		{
			return CanStart();
		}
		return false;
	}

	internal virtual bool CanStart()
	{
		return true;
	}

	internal bool HasAnyOfDependenciesRunSinceLastSchedule(List<Tuple<string, bool>> deps)
	{
		string name = ((SPPersistedObject)this).Name;
		Dictionary<string, string> analysisConfiguration = AnalysisEngineAgent.GetAnalysisConfiguration(name);
		AnalysisInfo analysis = AnalysisEngineAgent.GetAnalysis(name);
		DateTime? lastRunCompletedStartTime = analysis.LastRunCompletedStartTime;
		bool flag = !analysisConfiguration.ContainsKey("EnforceDependencies") || Convert.ToBoolean(analysisConfiguration["EnforceDependencies"], CultureInfo.InvariantCulture);
		if (!flag || !lastRunCompletedStartTime.HasValue)
		{
			ULS.SendTraceTag(5567104u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Skipping dependency check. Check={1}, LastCompletedStartTime={2}", new object[3] { UlsPrefix, flag, lastRunCompletedStartTime });
			return true;
		}
		List<string> list = (from dep in deps
			where dep.Item2
			select dep.Item1).ToList();
		foreach (string item in list)
		{
			AnalysisInfo analysis2 = AnalysisEngineAgent.GetAnalysis(item);
			DateTime dateTime = analysis2.LastRunCompletedTime ?? DateTime.MinValue;
			DateTime value = dateTime;
			DateTime? dateTime2 = lastRunCompletedStartTime;
			if (value > dateTime2)
			{
				ULS.SendTraceTag(5567105u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} {1} has completed succesfully since last time {2} started.", new object[3] { UlsPrefix, item, name });
				return true;
			}
		}
		if (list.Any())
		{
			ULS.SendTraceTag(5567106u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} None of the dependent analyses have completed sucessfully since last schedule.", new object[1] { UlsPrefix });
			return false;
		}
		return true;
	}

	internal virtual void DoStartAnalysis()
	{
		try
		{
			PreStartTasks();
			CompletedRuns = AnalysisEngineAgent.GetAnalysis(((SPPersistedObject)this).Name).CompletedRuns;
			AnalysisEngineAgent.StartAnalysis(((SPPersistedObject)this).Name);
		}
		catch (Exception e)
		{
			OnFailedToStart(e);
			return;
		}
		CurrentRunStartTime = Scheduler.CurrentTime;
		NextScheduledRun = Scheduler.NextStartTime;
		OnSuccessfulStart();
	}

	internal virtual void PreStartTasks()
	{
		ULS.SendTraceTag(3150159u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Starting analysis", new object[1] { UlsPrefix });
	}

	internal virtual void OnSuccessfulStart()
	{
		ULS.SendTraceTag(3150160u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Started analysis", new object[1] { UlsPrefix });
	}

	internal virtual void OnNoRecentCompletions()
	{
		ULS.SendTraceTag(3150161u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)10, "{0} Analysis has not had a successful run during the last {1} hours.  Last successful run was {2}", new object[3]
		{
			UlsPrefix,
			(int)MaxTimespanWithUnsuccessfulAnalysis.TotalHours,
			LastRunCompletedTime
		});
	}

	internal virtual void OnFailedToStart(Exception e)
	{
		ULS.SendTraceTag(3150162u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Failed to start analysis: {1}", new object[2] { UlsPrefix, e });
	}

	internal virtual bool RunTimerJob(AnalysisState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 0 || (int)state == 7)
		{
			return true;
		}
		if (Scheduler.TimeToStart)
		{
			ULS.SendTraceTag(3150163u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)50, "{0} Time to start new analysis run is overdue, but skipping due to AnalysisState {1}", new object[2] { UlsPrefix, state });
		}
		else
		{
			ULS.SendTraceTag(3150164u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)100, "{0} Timerjob is skipped due to AnalysisState: {1}", new object[2] { UlsPrefix, state });
		}
		return false;
	}

	internal virtual void CheckProgress(AnalysisInfo analysisInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((int)analysisInfo.State == 0)
		{
			AnalysisStopped(analysisInfo);
		}
		else if ((int)analysisInfo.State == 7)
		{
			AnalysisFailed(analysisInfo);
		}
	}

	internal virtual void AnalysisStopped(AnalysisInfo analysisInfo)
	{
		if (CompletedRunsIsIncremented(analysisInfo.CompletedRuns))
		{
			OnAnalysisCompleted();
			try
			{
				AddAnalysisRunTime(analysisInfo.LastRunCompletedStartTime.Value, analysisInfo.LastRunCompletedTime.Value);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8765659u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Unable to preserve run time for Analysis {1}. Start time:{2} Stop time:{3}. Exception: {4}", new object[5]
				{
					UlsPrefix,
					((SPPersistedObject)this).Name,
					analysisInfo.LastRunCompletedStartTime,
					analysisInfo.LastRunCompletedTime,
					ex.Message
				});
			}
			LastRunCompletedStartTime = CurrentRunStartTime;
			LastRunCompletedTime = Scheduler.CurrentTime;
			NumFailedAnalysisRuns = 0;
			NextScheduledRun = Scheduler.NextStartTime;
		}
		else
		{
			OnAnalysisAborted(analysisInfo);
		}
		CurrentRunStartTime = DateTime.MinValue;
	}

	internal virtual void OnAnalysisCompleted()
	{
		ULS.SendTraceTag(3150165u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Analysis {1} started at {2} has completed successfully", new object[3]
		{
			UlsPrefix,
			((SPPersistedObject)this).Name,
			CurrentRunStartTime
		});
	}

	internal virtual void OnAnalysisAborted(AnalysisInfo analysisInfo)
	{
		ULS.SendTraceTag(3150166u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Analysis {1} started at {2} was stopped before reaching completion ({3} percent completed)", new object[4]
		{
			UlsPrefix,
			((SPPersistedObject)this).Name,
			CurrentRunStartTime,
			analysisInfo.Progress
		});
	}

	internal virtual void AnalysisFailed(AnalysisInfo analysisInfo)
	{
		OnAnalysisFailed();
		NumFailedAnalysisRuns++;
		CurrentRunStartTime = DateTime.MinValue;
		RunFailureModel();
	}

	internal virtual void RunFailureModel()
	{
		AnalysisInfo analysis = AnalysisEngineAgent.GetAnalysis(((SPPersistedObject)this).Name);
		if (analysis.LastRunFailedErrorMsg.Contains("hard dependancy cache"))
		{
			ULS.SendTraceTag(4585432u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)20, "{0} Hard dependency failure. Last error msg was: {1}", new object[2] { UlsPrefix, analysis.LastRunFailedErrorMsg });
			NextScheduledRun = FailureModel.NextStartTimeAfterHardDependencyFailure;
		}
		else if (NumFailedAnalysisRuns > FailureModel.RetriesBeforeClearCache)
		{
			AnalysisEngineAgent.ClearAnalysis(((SPPersistedObject)this).Name);
			if (NumFailedAnalysisRuns > FailureModel.RetriesBeforeClearCache + 3)
			{
				NextScheduledRun = FailureModel.NextStartTimeAfterFailure;
			}
			else
			{
				NextScheduledRun = FailureModel.NextStartTimeAfterClear;
			}
		}
		else
		{
			NextScheduledRun = FailureModel.NextStartTimeAfterFailure;
		}
	}

	internal virtual void OnAnalysisFailed()
	{
		ULS.SendTraceTag(3150167u, (ULSCatBase)(object)UlsCategory, (ULSTraceLevel)15, "{0} Analysis {1} started at {2} failed (consecutive failed runs: {3})", new object[4]
		{
			UlsPrefix,
			((SPPersistedObject)this).Name,
			CurrentRunStartTime,
			NumFailedAnalysisRuns + 1
		});
	}
}
