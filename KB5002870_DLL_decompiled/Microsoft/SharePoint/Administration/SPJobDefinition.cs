using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("3F9F635F-0036-42fe-9C2D-3284162732DB")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPJobDefinition : SPPersistedObject, IBackupRestore
{
	internal enum JobFlags
	{
		None = 0,
		Disabled = 1,
		ConfigRefresh = 2,
		Retry = 4,
		DisableStatus = 8,
		RunInWarning = 0x10,
		RunWhenBusy = 0x20,
		RunOnDisabledInstances = 0x40
	}

	private const int JobPollingIntervalMS = 7000;

	internal const int MaxProgressUpdates = 20;

	[Persisted]
	private SPServer m_Server;

	[Persisted]
	private Guid m_OriginatingServerId;

	[Persisted]
	private bool m_skipOriginatingServer;

	[Persisted]
	private SPJobLockType m_LockType;

	[Persisted]
	private string m_Recurrence;

	[Persisted]
	private DateTime m_OneTimeOccurrence = DateTime.Now;

	[Persisted]
	private string m_Title = string.Empty;

	[Persisted]
	private int m_Flags;

	[Persisted]
	private DateTime m_runNowTime = DateTime.MinValue;

	[Persisted]
	private bool m_verboseTracingEnabled;

	private static Random s_randomStartGenerator = new Random(DateTime.Now.Millisecond);

	private bool m_CanSelectForBackup;

	public SPService Service
	{
		get
		{
			if (base.Parent is SPService)
			{
				return base.Parent as SPService;
			}
			if (base.Parent is SPWebApplication)
			{
				return (base.Parent as SPWebApplication).Parent as SPService;
			}
			return null;
		}
	}

	public bool IsServiceJob => LockType == SPJobLockType.Job;

	public SPWebApplication WebApplication
	{
		get
		{
			if (base.Parent is SPWebApplication)
			{
				return base.Parent as SPWebApplication;
			}
			return null;
		}
	}

	public SPServer Server => m_Server;

	public SPJobLockType LockType => m_LockType;

	public SPSchedule Schedule
	{
		get
		{
			if (m_Recurrence == null)
			{
				return new SPOneTimeSchedule(m_OneTimeOccurrence);
			}
			return SPSchedule.FromString(m_Recurrence);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Schedule");
			}
			if (value is SPSecondSchedule && !(this is SPConfigurationRefreshJobDefinition) && !(this is SPDiagnosticsSqlProvider))
			{
				throw new ArgumentOutOfRangeException("Schedule");
			}
			if (!(value is SPOneTimeSchedule sPOneTimeSchedule))
			{
				if (base.WasCreated && m_Recurrence == null)
				{
					throw new SPException(SPResource.GetString("JobDefinitionScheduleInvalid"));
				}
				m_Recurrence = value.ToString();
				m_OneTimeOccurrence = DateTime.MinValue;
				return;
			}
			if (base.WasCreated && m_Recurrence != null)
			{
				throw new SPException(SPResource.GetString("JobDefinitionScheduleInvalid"));
			}
			if (sPOneTimeSchedule.Time.Year < 1900)
			{
				throw new ArgumentOutOfRangeException("Year");
			}
			m_Recurrence = null;
			m_OneTimeOccurrence = sPOneTimeSchedule.Time;
		}
	}

	public override string DisplayName => m_Title;

	public string Title
	{
		get
		{
			if (string.IsNullOrEmpty(m_Title))
			{
				return DisplayName;
			}
			return m_Title;
		}
		set
		{
			m_Title = value;
		}
	}

	public virtual string Description => string.Empty;

	public DateTime LastRunTime
	{
		get
		{
			SPTimerStore.GetLastRunTime(this, out var dtLastRun);
			if (DateTime.Compare(dtLastRun, DateTime.MinValue) != 0)
			{
				return dtLastRun.ToLocalTime();
			}
			return dtLastRun;
		}
	}

	public bool Retry
	{
		get
		{
			if ((m_Flags & 4) == 0)
			{
				return false;
			}
			return true;
		}
		set
		{
			if (base.WasCreated && value != Retry)
			{
				throw new SPException(SPResource.GetString("JobDefinitionRetryInvalid"));
			}
			if (value)
			{
				m_Flags |= 4;
			}
			else
			{
				m_Flags &= -5;
			}
		}
	}

	public bool IsDisabled
	{
		get
		{
			if ((m_Flags & 1) == 0)
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				m_Flags |= 1;
			}
			else
			{
				m_Flags &= -2;
			}
		}
	}

	protected internal bool RunWhenBusy
	{
		get
		{
			if ((m_Flags & 0x20) == 0)
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				m_Flags |= 32;
			}
			else
			{
				m_Flags &= -33;
			}
		}
	}

	internal bool RunOnDisabledServiceInstances
	{
		get
		{
			if ((m_Flags & 0x40) == 0)
			{
				return false;
			}
			return true;
		}
		set
		{
			if (value)
			{
				m_Flags |= 64;
			}
			else
			{
				m_Flags &= -65;
			}
		}
	}

	public bool VerboseTracingEnabled
	{
		get
		{
			return m_verboseTracingEnabled;
		}
		set
		{
			m_verboseTracingEnabled = value;
		}
	}

	public IEnumerable<SPJobHistory> HistoryEntries => new SPJobHistoryEntries(this);

	internal string Recurrence => m_Recurrence;

	internal int Flags
	{
		get
		{
			return m_Flags;
		}
		set
		{
			m_Flags = value;
		}
	}

	internal bool IsRecurring => m_Recurrence != null;

	internal bool UsesTargetInstances
	{
		get
		{
			if (this is SPPausableJobDefinition)
			{
				return true;
			}
			return LockType switch
			{
				SPJobLockType.Job => false, 
				SPJobLockType.None => !IsRecurring, 
				SPJobLockType.ContentDatabase => !IsRecurring, 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	internal DateTime RunNowTime
	{
		get
		{
			return m_runNowTime;
		}
		set
		{
			m_runNowTime = value;
		}
	}

	internal bool SkipOriginatingServer
	{
		get
		{
			return m_skipOriginatingServer;
		}
		set
		{
			if (value && LockType != SPJobLockType.None)
			{
				throw new InvalidOperationException();
			}
			m_skipOriginatingServer = value;
		}
	}

	internal SPServer OriginatingServer => base.Farm.GetObject(m_OriginatingServerId) as SPServer;

	public virtual bool EnableBackup => false;

	public virtual ulong DiskSizeRequired => 0uL;

	public virtual bool CanSelectForBackup
	{
		get
		{
			return m_CanSelectForBackup;
		}
		set
		{
			m_CanSelectForBackup = value;
		}
	}

	public virtual bool CanRenameOnRestore => false;

	public bool CanSelectForRestore
	{
		get
		{
			return CanSelectForBackup;
		}
		set
		{
			CanSelectForBackup = value;
		}
	}

	protected SPJobDefinition()
	{
	}

	protected SPJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
		: this(name, (SPPersistedObject)service, server, lockType)
	{
	}

	protected SPJobDefinition(string name, SPWebApplication webApplication, SPServer server, SPJobLockType lockType)
		: this(name, (SPPersistedObject)webApplication, server, lockType)
	{
	}

	private SPJobDefinition(string name, SPPersistedObject parent, SPServer server, SPJobLockType lockType)
		: base((name != null) ? name : Guid.NewGuid().ToString("D"), parent)
	{
		m_Server = server;
		m_LockType = lockType;
		if (SPServer.Local != null)
		{
			m_OriginatingServerId = SPServer.Local.Id;
		}
	}

	public override void Update()
	{
		if (Schedule != null && IsRecurring)
		{
			RandomizeJobStartTime();
		}
		if (!base.WasCreated && UsesTargetInstances)
		{
			bool isDisabled = IsDisabled;
			IsDisabled = true;
			base.Update();
			try
			{
				SPTimerStore.AddTargetInstances(this);
			}
			catch
			{
				base.Delete();
				throw;
			}
			if (isDisabled)
			{
				return;
			}
			IsDisabled = false;
		}
		base.Update();
	}

	private void RandomizeJobStartTime()
	{
		if (!(Schedule is SPMinuteSchedule) && !(Schedule is SPHourlySchedule))
		{
			return;
		}
		int num = 0;
		if (Schedule is SPMinuteSchedule sPMinuteSchedule)
		{
			lock (s_randomStartGenerator)
			{
				num = s_randomStartGenerator.Next(sPMinuteSchedule.BeginSecond, 59);
			}
			sPMinuteSchedule.BeginSecond = num;
		}
		else if (Schedule is SPHourlySchedule sPHourlySchedule)
		{
			lock (s_randomStartGenerator)
			{
				num = s_randomStartGenerator.Next(sPHourlySchedule.BeginMinute, 59);
			}
			sPHourlySchedule.BeginMinute = num;
		}
		ULS.SendTraceTag(1955213u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Verbose, "Adjusting the start time for job {0} to a start of {1}'.", Name, num);
	}

	public override void Delete()
	{
		base.Delete();
		if (base.WasCreated)
		{
			try
			{
				SPTimerStore.DeleteRunningJobs(this);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(842032185u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the running job entries of job definition {0}, id {1}. {2}", GetType().FullName, base.Id.ToString(), ex.Message);
			}
			try
			{
				SPTimerStore.DeleteScheduledJobs(this);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(842032225u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the scheduled job entries of job definition {0}, id {1}. {2}", GetType().FullName, base.Id.ToString(), ex2.Message);
			}
		}
		if (UsesTargetInstances)
		{
			try
			{
				SPTimerStore.DeleteTargetInstances(this);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(842032226u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the target instances of job definition {0}, id {1}. {2}", GetType().FullName, base.Id.ToString(), ex3.Message);
			}
		}
		if (m_LockType == SPJobLockType.Job)
		{
			try
			{
				SPTimerStore.DeleteTimerLock(this);
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(842032227u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "An error occured while deleting the timer locks of job definition {0}, id {1}. {2}", GetType().FullName, base.Id.ToString(), ex4.Message);
			}
		}
	}

	public virtual void Execute(Guid targetInstanceId)
	{
	}

	public void UpdateProgress(int newPercentage)
	{
		if (newPercentage < 0 || newPercentage > 100)
		{
			throw new ArgumentOutOfRangeException();
		}
		try
		{
			using SPRequest sPRequest = SPFarm.Request;
			sPRequest.UpdateTimerRunningJobProgress(Service.Id, (WebApplication != null) ? WebApplication.Id : Guid.Empty, base.Id, newPercentage);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946758242u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "The following exception was thrown when updating the progress of job definition {0}, id {1}. {2}", GetType().FullName, base.Id.ToString(), ex.Message);
		}
	}

	protected override void Validate()
	{
		if (m_LockType == SPJobLockType.ContentDatabase)
		{
			if (WebApplication == null)
			{
				throw new SPException(SPResource.GetString("JobDefinitionNoAppError"));
			}
			if (m_Server != null)
			{
				throw new SPException(SPResource.GetString("JobDefinitionServerError"));
			}
		}
		if (m_Recurrence != null && Retry)
		{
			throw new SPException(SPResource.GetString("JobDefinitionRetryRecurring"));
		}
		if (!SPManager.PeekIsUpgradeRunning() && !Retry && m_Server != null && m_Server.ServiceInstances.GetValue<SPTimerServiceInstance>() == null)
		{
			throw new SPException(SPResource.GetString("JobDefinitionInvalidServer"));
		}
	}

	public void RunNow()
	{
		if (IsDisabled)
		{
			throw new SPException(SPResource.GetString("CannotRunDisabledJob"));
		}
		if (!IsRecurring)
		{
			Schedule = new SPOneTimeSchedule(DateTime.Now);
		}
		else
		{
			m_runNowTime = DateTime.UtcNow;
		}
		Update();
	}

	internal void WaitForCompletion(TimeSpan timeout)
	{
		if (IsRecurring)
		{
			throw new InvalidOperationException();
		}
		ULS.SendTraceTag(1647932721u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Blocking until timer job '{0}' has completed.", base.Id.ToString());
		DateTime dateTime = DateTime.UtcNow.Add(timeout);
		while (dateTime > DateTime.UtcNow)
		{
			if (JobHasCompleted(base.Id))
			{
				bool flag = false;
				foreach (SPJobHistory historyEntry in HistoryEntries)
				{
					if (historyEntry.Status == SPRunningJobStatus.Failed)
					{
						ULS.SendTraceTag(1647932723u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Job '{0}' failed while running on server {1}. Error: {2}", Name, historyEntry.ServerName, historyEntry.ErrorMessage);
						flag = true;
					}
				}
				if (flag)
				{
					throw new SPException(SPResource.GetString("WaitJobCompletedButFailed"));
				}
				return;
			}
			Thread.Sleep(7000);
		}
		ULS.SendTraceTag(1647932722u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.High, "Job '{0}' has not completed, but the timout has elapsed.", Name);
		throw new TimeoutException(SPResource.GetString("WaitForJobTimeout"));
	}

	internal static bool JobHasCompleted(Guid jobDefinitionId)
	{
		SPJobDefinition sPJobDefinition = SPFarm.LocalOrThrow.GetObject(jobDefinitionId) as SPJobDefinition;
		if (null == sPJobDefinition)
		{
			return true;
		}
		return false;
	}

	public virtual bool OnAbort(object sender, SPBackupRestoreInformation info)
	{
		return true;
	}

	internal void RefreshScheduleOverride()
	{
		SPScheduleOverride sPScheduleOverride = new SPScheduleOverride(Name);
		SPSchedule sPSchedule = sPScheduleOverride.GetSPSchedule();
		if (sPSchedule != null && !sPSchedule.Equals(Schedule))
		{
			ULS.SendTraceTag(9258694u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Refresh SPSchedule for job [{0}]. old schedule [{1}], new schedule [{2}]", Name, (Schedule != null) ? Schedule.ToString() : "null", sPSchedule.ToString());
			Schedule = sPSchedule;
			Update();
		}
	}

	protected override void OnPreCreate()
	{
		SPScheduleOverride sPScheduleOverride = new SPScheduleOverride(Name);
		SPSchedule sPSchedule = sPScheduleOverride.GetSPSchedule();
		if (sPSchedule != null)
		{
			ULS.SendTraceTag(4839073u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Override SPSchedule for job \"{0}\" with SPFarmInitializationSettings in farm \"{1}\". old schedule: \"{2}\", new schedule: \"{3}\"", Name, SPFarm.Local.Name, (Schedule != null) ? Schedule.ToString() : "null", sPSchedule.ToString());
			Schedule = sPSchedule;
		}
		else
		{
			ULS.SendTraceTag(4839074u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Retrieved SPSchedule from SPFarmInitializationSettings is null for job \"{0}\" in farm \"{1}\", no override is done", Name, SPFarm.Local.Name);
		}
		base.OnPreCreate();
	}

	public virtual bool OnPrepareBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		return true;
	}

	public virtual bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		if (m_Server != null)
		{
			info.SetParameter("SPServerName", m_Server.Name);
		}
		if (base.Parent is SPWebApplication)
		{
			info.SetParameter("SPWebApplicationName", base.Parent.Name);
		}
		info.CurrentProgress = 50;
		return true;
	}

	public virtual bool OnBackupComplete(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 100;
		return true;
	}

	public virtual bool OnPreRestore(object sender, SPRestoreInformation info)
	{
		if (!info.Initializing && info.RestoreMethod == SPRestoreMethodType.New)
		{
			base.Id = Guid.NewGuid();
			InvalidateRowVersion();
		}
		return true;
	}

	public virtual bool OnRestore(object sender, SPRestoreInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.CurrentProgress = 50;
		return true;
	}

	public virtual bool OnPostRestore(object sender, SPRestoreInformation info)
	{
		SPServer sPServer = null;
		SPWebApplication sPWebApplication = null;
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPServerName");
		if (parameterObject != null)
		{
			sPServer = base.Farm.Servers[parameterObject.Value];
			if (sPServer == null)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreJobDefinitionServerNotFound", parameterObject.Value));
				return true;
			}
		}
		parameterObject = info.GetParameterObject("Url");
		if (parameterObject == null)
		{
			info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionWebApplicationNotFound"));
			return true;
		}
		SPJobDefinition sPJobDefinition = null;
		string value = parameterObject.Value;
		Uri requestUri = new Uri(value);
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreFindingWebApplication", value));
		sPWebApplication = SPWebApplication.Lookup(requestUri);
		if (sPWebApplication != null)
		{
			foreach (SPJobDefinition jobDefinition in sPWebApplication.JobDefinitions)
			{
				if (jobDefinition.Name == Name)
				{
					sPJobDefinition = jobDefinition;
					break;
				}
			}
			try
			{
				if (sPJobDefinition != null)
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionUpdatingLiveObject"));
					sPJobDefinition.m_Recurrence = m_Recurrence;
					sPJobDefinition.m_Flags = m_Flags;
					sPJobDefinition.Update();
				}
				else
				{
					info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RestoreJobDefinitionUpdatingRestoredObject"));
					info.ChangePersistedObjectParentId(sPWebApplication.Id);
					Update(ensure: true);
				}
			}
			catch (Exception ex)
			{
				info.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
				info.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			}
			info.CurrentProgress = 100;
			return true;
		}
		info.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("RestoreWebApplicationNotFound"));
		return true;
	}

	public void AddBackupObjects(SPBackupRestoreObject parent)
	{
		if (parent == null)
		{
			throw new ArgumentNullException("parent");
		}
		if (EnableBackup && !string.IsNullOrEmpty(Recurrence) && !(Schedule is SPOneTimeSchedule))
		{
			SPBackupRestoreObject sPBackupRestoreObject = parent.AddChild(this);
			sPBackupRestoreObject.Information.SetParameter("SPTypeName", DisplayName);
			sPBackupRestoreObject.Information.ObjectGroup = SPResource.GetString("BackupTimerJobsGroup");
		}
	}
}
