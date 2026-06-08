using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class QueueCleanupDataJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	private IPlatformContext _context;

	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_queuecleanup_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_queuecleanup_title");

	public string Name => "QueueCleanupData";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	internal void SendQueueCleanupJobsAndUnlockStaleServerGroups()
	{
		QueueConstants.GroupState[] groupStates = new QueueConstants.GroupState[1] { QueueConstants.GroupState.CompletedSuccess };
		QueueConstants.GroupState[] groupStates2 = new QueueConstants.GroupState[4]
		{
			QueueConstants.GroupState.CompletedFailure,
			QueueConstants.GroupState.CompletedFailureNotBlocking,
			QueueConstants.GroupState.Skipped,
			QueueConstants.GroupState.Canceled
		};
		try
		{
			QueueSystem queueSystem = new QueueSystem(_context);
			QueueSettings settings = ProjectQueueService.Local.Settings;
			queueSystem.SendQueueCleanupMessageGroup(PSUtility.NewSequentialUid(), null, null, groupStates, settings.CleanupSuccessAgeLimit);
			queueSystem.SendQueueCleanupMessageGroup(PSUtility.NewSequentialUid(), null, null, groupStates2, settings.CleanupNonSuccessAgeLimit);
			_context.Error.SendTraceTag(644106u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Enqueued cleanup job for {0}", new object[1] { _context.Site.Url }));
			queueSystem.UnlockStaleServerGroups();
			_context.Error.SendTraceTag(6411747u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Unlocked stale server groups for {0}", new object[1] { _context.Site.Url }));
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(6411776u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.High, "Got exception while enqueueing cleanup job or unlocking stale server groups for {0}, exception was {1}", _context.Site.Url, ex);
			throw;
		}
	}

	public void Execute(IPlatformContext context)
	{
		_context = context;
		SendQueueCleanupJobsAndUnlockStaleServerGroups();
	}
}
