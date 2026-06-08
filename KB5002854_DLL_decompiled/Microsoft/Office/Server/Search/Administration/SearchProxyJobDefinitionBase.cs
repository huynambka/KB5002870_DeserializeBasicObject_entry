using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class SearchProxyJobDefinitionBase : SPJobDefinition
{
	protected delegate T CreateTimerJobDelegate<T>();

	[Persisted]
	private string failureMessage;

	[Persisted]
	private string exceptionStackTrace;

	[Persisted]
	private Guid applicationProxyId;

	private SearchServiceApplicationProxy searchApplicationProxy;

	public string FailureMessage => failureMessage;

	public string ExceptionStackTrace => exceptionStackTrace;

	protected SearchServiceApplicationProxy SearchApplicationProxy
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
			{
				searchApplicationProxy = ((SPPersistedObject)this).Farm.GetObject(applicationProxyId) as SearchServiceApplicationProxy;
			}
			return searchApplicationProxy;
		}
	}

	public override void Execute(Guid targetInstanceId)
	{
		if (!SearchAdminUtils.IsPostSetupConfigurationRunning())
		{
			ExecuteTimerJob();
		}
	}

	public SPRunningJobStatus? GetRunningJobStatus()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPRunningJob item in (SPBaseCollection)((SPService)SearchService.Service).RunningJobs)
		{
			SPRunningJob val = item;
			if (object.Equals(val.JobDefinitionId, ((SPPersistedObject)this).Id))
			{
				return val.Status;
			}
		}
		return null;
	}

	protected static T GetJob<T>(string name) where T : SearchProxyJobDefinitionBase
	{
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SearchService.Service).JobDefinitions).GetValue<T>(name);
	}

	protected static void EnsureSearchTimerJob<T>(SearchServiceApplicationProxy applicationProxy, string name, CreateTimerJobDelegate<T> newTimerJobDelegate) where T : SearchProxyJobDefinitionBase
	{
		T job = GetJob<T>(name);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			if (IsValidServer(((SPJobDefinition)job).Server))
			{
				ULS.SendTraceTag(23377314u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Timer job {0} for SearchApplicationProxy '{1}' already exists.", typeof(T).Name, ((SPPersistedObject)applicationProxy).Name);
				return;
			}
			ULS.SendTraceTag(24945812u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search Timer job {0} for SearchApplicationProxy '{1}' already exists on incorrect server {2}. Reprovisioning the job.", typeof(T).Name, ((SPPersistedObject)applicationProxy).Name, ((SPJobDefinition)job).Server);
			((SPPersistedObject)job/*cast due to .constrained prefix*/).Unprovision();
			((SPPersistedObject)job/*cast due to .constrained prefix*/).Delete();
		}
		ULS.SendTraceTag(23377315u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating new Search Timer job {0} for SearchApplicationProxy '{1}'.", typeof(T).Name, ((SPPersistedObject)applicationProxy).Name);
		job = newTimerJobDelegate();
		job.SetSchedule();
		((SPPersistedObject)job/*cast due to .constrained prefix*/).Update(true);
	}

	internal static bool IsValidServer(SPServer server)
	{
		SPTimerServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)server.ServiceInstances).GetValue<SPTimerServiceInstance>();
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			return value.AllowServiceJobs;
		}
		return false;
	}

	protected static SPServer GetServer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (SPServiceInstance item in (SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)SearchService.Service).Instances)
		{
			if ((int)((SPPersistedObject)item).Status == 0 && IsValidServer(item.Server))
			{
				return item.Server;
			}
		}
		return SPServer.Local;
	}

	protected void ScheduleNow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		((SPJobDefinition)this).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		((SPPersistedObject)this).Update(true);
	}

	protected virtual void ReportError(string message, string stackTrace)
	{
		failureMessage = message;
		exceptionStackTrace = stackTrace;
		ULS.SendTraceTag(23377344u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Search proxy based timer job has failed. Timer job name: '{0}'. Error message: {1}", ((SPPersistedObject)this).Name, message);
	}

	protected abstract void SetSchedule();

	protected abstract void ExecuteTimerJob();

	protected SearchProxyJobDefinitionBase()
	{
	}

	protected SearchProxyJobDefinitionBase(string name, string localizedName, SearchServiceApplicationProxy proxy, SPJobLockType lockType = (SPJobLockType)0)
		: base(name, (SPService)(object)SearchService.Service, GetServer(), lockType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("proxy");
		}
		applicationProxyId = ((SPPersistedObject)proxy).Id;
		((SPJobDefinition)this).Title = localizedName;
	}
}
