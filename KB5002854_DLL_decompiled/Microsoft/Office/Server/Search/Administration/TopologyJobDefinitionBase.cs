using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal abstract class TopologyJobDefinitionBase : SearchJobDefinitionBase
{
	[Persisted]
	private TopologyTimerJobState state;

	public TopologyTimerJobState State => state;

	public TopologyJobDefinitionBase()
	{
	}

	protected TopologyJobDefinitionBase(string name, string title, SearchServiceApplication application, SPServer server)
		: base(name, title, application, server, (SPJobLockType)0)
	{
	}

	private void SetState(TopologyTimerJobState state)
	{
		bool flag = true;
		while (flag)
		{
			try
			{
				TopologyJobDefinitionBase topologyJobDefinitionBase = ((SPPersistedObject)this).Clone() as TopologyJobDefinitionBase;
				if ((SPPersistedObject)(object)topologyJobDefinitionBase != (SPPersistedObject)null)
				{
					topologyJobDefinitionBase.state = state;
					if (state != TopologyTimerJobState.Running && state != TopologyTimerJobState.Scheduled)
					{
						((SPJobDefinition)topologyJobDefinitionBase).IsDisabled = true;
					}
					((SPPersistedObject)topologyJobDefinitionBase).Update();
				}
				flag = false;
			}
			catch (SPUpdatedConcurrencyException)
			{
				ULS.SendTraceTag(1684762934u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}.SetState cought SPUpdatedConcurrencyException exception. Retrying", ((object)this).GetType().Name);
			}
		}
	}

	protected override void ReportError(string message, string stackTrace)
	{
		ULS.SendTraceTag(1684762935u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Topology timer job has failed. Timer job name: '{0}'. Error message: {1} Stack trace: {2}", ((SPPersistedObject)this).Name, message, stackTrace);
		bool flag = true;
		while (flag)
		{
			try
			{
				TopologyJobDefinitionBase topologyJobDefinitionBase = ((SPPersistedObject)this).Clone() as TopologyJobDefinitionBase;
				if ((SPPersistedObject)(object)topologyJobDefinitionBase != (SPPersistedObject)null)
				{
					topologyJobDefinitionBase.state = TopologyTimerJobState.Failed;
					topologyJobDefinitionBase.failureMessage = message;
					topologyJobDefinitionBase.exceptionStackTrace = stackTrace;
					((SPJobDefinition)topologyJobDefinitionBase).IsDisabled = true;
					((SPPersistedObject)topologyJobDefinitionBase).Update();
				}
				flag = false;
			}
			catch (SPUpdatedConcurrencyException)
			{
				ULS.SendTraceTag(1684762936u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "{0}.ReportError cought SPUpdatedConcurrencyException exception. Retrying", ((object)this).GetType().Name);
			}
		}
	}

	protected override void ExecuteTimerJob()
	{
	}

	protected abstract void ExecuteTopologyJob();

	public override void Execute(Guid targetInstanceId)
	{
		if (state != TopologyTimerJobState.Scheduled && state != TopologyTimerJobState.Running)
		{
			return;
		}
		try
		{
			SetState(TopologyTimerJobState.Running);
			ExecuteTopologyJob();
			SetState(TopologyTimerJobState.Finished);
		}
		catch (Exception ex)
		{
			ReportError(ex.Message, ex.StackTrace);
			throw;
		}
	}

	private SPRunningJob GetRunningJob()
	{
		SPRunningJob result = null;
		try
		{
			result = ((SPJobDefinition)this).Service.RunningJobs.GetInstance(((SPPersistedObject)this).Id, ((SPPersistedObject)((SPJobDefinition)this).Server).Name);
		}
		catch (ArgumentOutOfRangeException)
		{
		}
		return result;
	}

	protected static TopologyTimerJobStatus GetStatus<T>(string name) where T : TopologyJobDefinitionBase
	{
		TopologyTimerJobStatus result = new TopologyTimerJobStatus
		{
			state = TopologyTimerJobState.Inactive
		};
		TopologyJobDefinitionBase job = SearchJobDefinitionBase.GetJob<T>(name);
		if ((SPPersistedObject)(object)job != (SPPersistedObject)null)
		{
			result.state = job.State;
			if (result.state == TopologyTimerJobState.Running)
			{
				SPRunningJob runningJob = job.GetRunningJob();
				if (runningJob != null)
				{
					result.progress = runningJob.PercentageDone;
				}
			}
			else if (result.state == TopologyTimerJobState.Failed)
			{
				result.failureMessage = job.FailureMessage;
			}
		}
		return result;
	}

	protected override void SetSchedule()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPMinuteSchedule val = new SPMinuteSchedule();
		val.Interval = 1;
		((SPJobDefinition)this).Schedule = (SPSchedule)(object)val;
	}

	protected static void EnsureJob<T>(SearchServiceApplication application, string name, CreateTimerJobDelegate<T> newTimerJobDelegate) where T : TopologyJobDefinitionBase
	{
		T val = SearchJobDefinitionBase.GetJob<T>(name);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null && (val.State == TopologyTimerJobState.Finished || val.State == TopologyTimerJobState.Failed))
		{
			((SPPersistedObject)val/*cast due to .constrained prefix*/).Delete();
			val = null;
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1684762937u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Creating new {0} for SearchApplication '{1}'.", typeof(T).Name, ((SPPersistedObject)application).Name);
			val = newTimerJobDelegate();
			val.state = TopologyTimerJobState.Scheduled;
			val.SetSchedule();
			((SPJobDefinition)val).IsDisabled = false;
			((SPPersistedObject)val/*cast due to .constrained prefix*/).Update(true);
		}
	}
}
