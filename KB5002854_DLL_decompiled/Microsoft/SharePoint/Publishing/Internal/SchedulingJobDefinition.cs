using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.Internal;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public abstract class SchedulingJobDefinition : SPWorkItemJobDefinition
{
	private class SchedulingTimerJobState : WorkItemTimerJobState
	{
		public SchedulingTimerJobState()
			: base(fetchWeb: true)
		{
		}

		protected override void OnSiteChanging()
		{
			ICacheManager manager = CacheManagerFactory.GetManager(base.Site);
			manager.FlushCache(logFlush: false);
		}
	}

	private SchedulingTimerJobState schedulingTimerJobState;

	public override string Description => Resources.GetString("SchedulingTimerJobDescription");

	protected SchedulingJobDefinition()
	{
	}

	[Obsolete("Use SchedulingJobDefinition(SPWebApplication webApp, string timerJobName) instead.")]
	protected SchedulingJobDefinition(SPWebApplication webApp, Guid workItemTypeId)
		: this(webApp, workItemTypeId.ToString())
	{
	}

	protected SchedulingJobDefinition(SPWebApplication webApp, string timerJobName)
		: base(timerJobName, webApp)
	{
	}

	internal abstract void ProcessWebWorkItem(SPWorkItem workItem, WorkItemTimerJobState timerJobState);

	public override void Execute(SPJobState jobState)
	{
		schedulingTimerJobState = new SchedulingTimerJobState();
		try
		{
			((SPWorkItemJobDefinition)this).Execute(jobState);
		}
		finally
		{
			schedulingTimerJobState.Dispose();
			schedulingTimerJobState = null;
		}
	}

	protected override bool ProcessWorkItem(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		Type type = ((object)this).GetType();
		ULS.SendTraceTag(913322851u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Entering ProcessWorkItem for class '{0}' .", type.ToString());
		bool shouldContinue = true;
		ULS.SendWatsonOnExceptionTag(946305639u, ULSCat.msoulscat_CMS_Publishing, "SchedulingJobDefinition.ProcessWorkItems() error occurred while scheduling items in a site", fRethrowException: false, delegate
		{
			TimerJobUtility timerJobUtility = new TimerJobUtility(type.Name, jobState);
			shouldContinue = timerJobUtility.ProcessWorkItem(workItems, workItem, schedulingTimerJobState, ProcessWebWorkItem);
		}, delegate(Exception ex)
		{
			ULS.SendTraceTag(946305642u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Unexpected exception occurred during scheduling of a file within site collection {0}.  Attempt to continue scheduling in other site collections. Exception {0}", schedulingTimerJobState.Site.Url, ex.Message);
		}, null);
		return shouldContinue;
	}
}
