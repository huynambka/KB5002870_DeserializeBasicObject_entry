using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PSProjectPermissionSynchronizer : PSPermissionSynchronizer
{
	internal const int InitialRevision = -1;

	protected int _revCounter = -1;

	protected PSPermissionSyncState _deltaState;

	public PSProjectPermissionSynchronizer(IPlatformContext context, ISet<Guid> projectFilter)
		: base(context, shouldSyncPWA: false, shouldSyncProjectSites: true, clearExistingPermissions: true)
	{
		base.ProjectFilter = projectFilter;
	}

	public PSProjectPermissionSynchronizer(IPlatformContext context, bool shouldSyncProjectSites, ISet<Guid> affectedUsers, ISet<Guid> projectFilter)
		: base(context, shouldSyncPWA: false, shouldSyncProjectSites, affectedUsers, projectFilter)
	{
	}

	protected PSProjectPermissionSynchronizer(IPlatformContext context, ISet<Guid> projectFilter, int revCounter)
		: base(context, shouldSyncPWA: false, shouldSyncProjectSites: true, clearExistingPermissions: false)
	{
		base.ProjectFilter = projectFilter;
		_revCounter = revCounter;
	}

	protected PSProjectPermissionSynchronizer(IPlatformContext context, bool shouldSyncProjectSites, PSPermissionSyncState categoryBaseline, ISet<Guid> projectFilter, int revCounter)
		: base(context, shouldSyncPWA: false, shouldSyncProjectSites, PSPermissionSyncState.IsEmpty(categoryBaseline) && revCounter == -1)
	{
		base.InPermissionSyncQueueHandler = true;
		_affectedUserCategoryPermissionsBaseline = categoryBaseline;
		base.ProjectFilter = projectFilter;
		_revCounter = revCounter;
	}

	public PSProjectPermissionSynchronizer(IPlatformContext context, bool shouldSyncProjectSites, PSPermissionSyncState categoryBaseline, ISet<Guid> projectFilter)
		: base(context, shouldSyncPWA: false, shouldSyncProjectSites, PSPermissionSyncState.IsEmpty(categoryBaseline))
	{
		_context.Error.SendTraceTag(1979910u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSProjectPermissionSynchronizer: Triggered from project permission sync queue handler");
		base.InPermissionSyncQueueHandler = true;
		_affectedUserCategoryPermissionsBaseline = categoryBaseline;
		base.ProjectFilter = projectFilter;
	}

	protected override PSPermissionSyncState ComputeCategoryPermissionDifference()
	{
		return ComputeCategoryPermissionDifferenceInternal();
	}

	protected override void SendPreparePSPermissionSynchronizationMessage()
	{
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Guid guid = (PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline) ? Guid.Empty : _affectedUserCategoryPermissionsBaseline.StateUid);
			Guid preparationCorrelationId = PSPermissionSynchronizer.PreparationCorrelationId;
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization, QueueConstants.QueueMsgPriority.StandardPriority, preparationCorrelationId, base.PreparationJobUid);
			queueSender.Send(new PreparePSProjectPermissionSynchronizationMessage(guid, base.ShouldSyncAnyProjectSites, base.ProjectFilter.ToArray(), _revCounter));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(906322u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPermissionSynchronizer.SendPreparePSPermissionSynchronizationMessage: Project permission sync preparation job enqueued (categoryBaseline={0}, syncProjectSites={1}, projectUid={2}, revCounter={3})", guid, base.ShouldSyncAnyProjectSites, base.ProjectFilter, _revCounter);
		}
		catch (CorrelationBlockedException ex)
		{
			ULS.SendExceptionTag(906323u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "SendPreparePSPermissionSynchronizationMessage: Ran into a blocking correlation");
		}
	}

	private PSPermissionSyncState ComputeCategoryPermissionDifferenceInternal()
	{
		if (_deltaState == null)
		{
			if (base.ClearExistingPermissions)
			{
				_context.Error.SendTraceTag(906319u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPermissionSynchronizer.ComputeCategoryPermissionDifference: Create permission difference for full sync for ({0}) projects because revision counter is not supplied", base.ProjectFilter.Count);
				Guid empty = Guid.Empty;
				empty = ((!ApplyReaderCategoryPermissionDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectReaderPermissionKillSwitch_IsActivated) ? _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProject_Obsolete(base.ProjectFilter) : _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProject3(base.ProjectFilter));
				_deltaState = ((empty == Guid.Empty) ? null : new PSPermissionSyncState(_context, empty));
			}
			else
			{
				_context.Error.SendTraceTag(906321u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPermissionSynchronizer.ComputeCategoryPermissionDifference: Invoke base method because affected users are supplied");
				_deltaState = base.ComputeCategoryPermissionDifference();
			}
		}
		return _deltaState;
	}
}
