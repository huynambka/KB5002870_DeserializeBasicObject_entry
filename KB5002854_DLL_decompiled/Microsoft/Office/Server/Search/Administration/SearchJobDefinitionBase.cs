using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class SearchJobDefinitionBase : SPJobDefinition
{
	protected delegate T CreateTimerJobDelegate<T>();

	[Persisted]
	protected string failureMessage;

	[Persisted]
	protected string exceptionStackTrace;

	[Persisted]
	protected Guid applicationId;

	private SearchServiceApplication searchApplication;

	public string FailureMessage => failureMessage;

	public string ExceptionStackTrace => exceptionStackTrace;

	protected SearchServiceApplication SearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)searchApplication == (SPPersistedObject)null)
			{
				searchApplication = ((SPPersistedObject)this).Farm.GetObject(applicationId) as SearchServiceApplication;
			}
			return searchApplication;
		}
	}

	public SearchJobDefinitionBase()
	{
	}

	protected SearchJobDefinitionBase(string name, string localizedName, SearchServiceApplication application, SPServer server, SPJobLockType lockType = (SPJobLockType)0)
		: base(name, (SPService)(object)SearchService.Service, server, lockType)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("application");
		}
		applicationId = ((SPPersistedObject)application).Id;
		((SPJobDefinition)this).Title = localizedName;
	}

	protected virtual void ReportError(string message, string stackTrace)
	{
		failureMessage = message;
		exceptionStackTrace = stackTrace;
		ULS.SendTraceTag(1684760885u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology timer job has failed. Timer job name: '{0}'. Error message: {1}", ((SPPersistedObject)this).Name, message);
	}

	protected abstract void SetSchedule();

	protected abstract void ExecuteTimerJob();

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

	protected void ScheduleNow()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		((SPJobDefinition)this).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
		((SPPersistedObject)this).Update(true);
	}

	protected static T GetJob<T>(string name) where T : SearchJobDefinitionBase
	{
		return ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)SearchService.Service).JobDefinitions).GetValue<T>(name);
	}

	protected static void EnsureSearchTimerJob<T>(SearchServiceApplication application, string name, CreateTimerJobDelegate<T> newTimerJobDelegate) where T : SearchJobDefinitionBase
	{
		T job = GetJob<T>(name);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684760886u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Search Timer job {0} for SearchApplication '{1}' alredy exists.", typeof(T).Name, ((SPPersistedObject)application).Name);
		}
		else if ((SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684760887u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating new Search Timer job {0} for SearchApplication '{1}'.", typeof(T).Name, ((SPPersistedObject)application).Name);
			job = newTimerJobDelegate();
			job.SetSchedule();
			((SPPersistedObject)job/*cast due to .constrained prefix*/).Update(true);
		}
	}

	protected static SPServer GetServer(SearchServiceApplication application)
	{
		SPServer result = null;
		if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
		{
			SearchServiceInstance searchServiceInstance = null;
			try
			{
				if (application.AdminComponent != null)
				{
					searchServiceInstance = application.AdminComponent.Server;
				}
			}
			catch (Exception)
			{
			}
			result = ((!((SPPersistedObject)(object)searchServiceInstance != (SPPersistedObject)null)) ? SPServer.Local : ((SPServiceInstance)searchServiceInstance).Server);
		}
		return result;
	}
}
