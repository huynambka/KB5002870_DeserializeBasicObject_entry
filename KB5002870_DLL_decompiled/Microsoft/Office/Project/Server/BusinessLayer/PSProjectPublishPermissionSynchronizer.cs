using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.Queue;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PSProjectPublishPermissionSynchronizer : PSProjectPermissionSynchronizer
{
	private Guid _projectUid;

	public PSProjectPublishPermissionSynchronizer(IPlatformContext context, Guid projectUid)
		: base(context, new HashSet<Guid> { projectUid })
	{
		_projectUid = projectUid;
	}

	public PSProjectPublishPermissionSynchronizer(IPlatformContext context, Guid projectUid, int revCounter)
		: base(context, new HashSet<Guid> { projectUid }, revCounter)
	{
		_projectUid = projectUid;
		if (revCounter < 0)
		{
			throw new ArgumentException("Revision counter cannot be negative. Use the other constructure instead", "revCounter");
		}
		EnsureDeltaSyncVolume();
	}

	public PSProjectPublishPermissionSynchronizer(IPlatformContext context, PSPermissionSyncState categoryBaseline, Guid projectUid, int revCounter)
		: base(context, shouldSyncProjectSites: true, categoryBaseline, new HashSet<Guid> { projectUid }, revCounter)
	{
		_context.Error.SendTraceTag(17666958u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "PSProjectPublishPermissionSynchronizer: Triggered from project permission sync queue handler");
		_projectUid = projectUid;
		EnsureDeltaSyncVolume();
	}

	protected override PSPermissionSyncState ComputeCategoryPermissionDifference()
	{
		return ComputeCategoryPermissionDifferenceInternal();
	}

	protected override void SendPreparePSPermissionSynchronizationMessage()
	{
		if (!ShouldSyncProjectSite(_projectUid))
		{
			_context.Error.SendTraceTag(22378630u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "SendPreparePSPermissionSynchronizationMessage: Not sending prep message because EPT says this project {0} shouldn't sync.", _projectUid);
			return;
		}
		QueueSystem queueSystem = new QueueSystem(_context);
		try
		{
			Guid guid = (PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline) ? Guid.Empty : _affectedUserCategoryPermissionsBaseline.StateUid);
			Guid projectUid = _projectUid;
			Sender queueSender = queueSystem.GetQueueSender();
			queueSender.BeginMessageGroup(QueueConstants.QueueMsgType.PreparePSProjectPermissionSynchronization, QueueConstants.QueueMsgPriority.StandardPriority, projectUid, base.PreparationJobUid, useDerivedCorrelation: true);
			queueSender.Send(new PreparePSProjectPublishPermissionSynchronizationMessage(guid, _projectUid, _revCounter));
			queueSender.EndMessageGroup();
			_context.Error.SendTraceTag(17666959u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPublishPermissionSynchronizer.SendPreparePSPermissionSynchronizationMessage: Project permission sync preparation job enqueued (categoryBaseline={0}, syncProjectSites={1}, projectUid={2}, revCounter={3})", guid, ShouldSyncProjectSite(_projectUid), base.ProjectFilter, _revCounter);
		}
		catch (CorrelationBlockedException ex)
		{
			ULS.SendExceptionTag(17666960u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ex, "SendPreparePSPermissionSynchronizationMessage: Ran into a blocking correlation");
		}
	}

	public override void QueueSynchronizeUsers()
	{
		_context.Error.SendTraceTag(17666961u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers(): Entering...");
		if (_revCounter == -1 || base.DeltaSyncVolume > 0)
		{
			_context.Error.SendTraceTag(17666962u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers(): This is a publish operation that wants to do a full sync");
			base.QueueSynchronizeUsers();
		}
		else
		{
			_context.Error.SendTraceTag(17666963u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers(): Skipping SynchronizeProjectSite for incremental project publish");
		}
		_context.Error.SendTraceTag(17666964u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers(): Leaving...");
	}

	public override void QueueSynchronizeUsers(Guid prepJobUid)
	{
		_context.Error.SendTraceTag(17666965u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): Entering...", prepJobUid);
		if (!base.ShouldSyncAnyProjectSites)
		{
			_context.Error.SendTraceTag(18494407u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): Skipping SynchronizeProjectSite because Project Site Sync is disabled", prepJobUid);
		}
		else if (_revCounter == -1)
		{
			_context.Error.SendTraceTag(17666966u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): This is a publish operation that wants to do a full sync", prepJobUid);
			ULS.ShipAssertTag(17666967u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, base.ClearExistingPermissions);
			base.QueueSynchronizeUsers();
		}
		else if (base.DeltaSyncVolume > 0)
		{
			_context.Error.SendTraceTag(17666968u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): This is a publish incremental operation truncating the groups first", prepJobUid);
			ULS.ShipAssertTag(17666969u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, !base.ClearExistingPermissions);
			SPWeb val = _context.Site.OpenWeb(_context.PWAWebId);
			try
			{
				TruncateAffectedProjectSites(val, _deltaState);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			base.QueueSynchronizeUsers(prepJobUid);
		}
		else
		{
			_context.Error.SendTraceTag(17666970u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): Skipping SynchronizeProjectSite for incremental project publish", prepJobUid);
		}
		_context.Error.SendTraceTag(17666971u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "[QUEUE] PSProjectPublishPermissionSynchronizer.QueueSynchronizeUsers('{0}'): Leaving...", prepJobUid);
	}

	private void EnsureDeltaSyncVolume()
	{
		if (PSPermissionSyncState.IsEmpty(_affectedUserCategoryPermissionsBaseline))
		{
			if (_revCounter != -1)
			{
				_affectedUserCategoryPermissionsBaseline = ComputeCategoryPermissionDifferenceInternal();
				base.DeltaSyncVolume = ((_affectedUserCategoryPermissionsBaseline != null) ? (_affectedUserCategoryPermissionsBaseline.AffectedResources.Count * base.ProjectFilter.Count) : 0);
			}
		}
		else
		{
			_deltaState = new PSPermissionSyncState(_context, _affectedUserCategoryPermissionsBaseline.StateUid);
		}
	}

	private PSPermissionSyncState ComputeCategoryPermissionDifferenceInternal()
	{
		if (_deltaState == null)
		{
			if (base.ClearExistingPermissions)
			{
				return base.ComputeCategoryPermissionDifference();
			}
			if (_revCounter != -1)
			{
				_context.Error.SendTraceTag(17666972u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPublishPermissionSynchronizer.ComputeCategoryPermissionDifference: Create permission difference with revision ({0}) on ({1}) projects", _revCounter, base.ProjectFilter.Count);
				Guid guid = new Guid("b64b9bd1-6578-41d3-9295-3489648e2112");
				int num = 0;
				if (((!UserSyncLastRev4DatabaseUpgrade.IsInstalled(_context.Dal) || SPKillSwitch.IsActivated(guid, "6/18/2018", "ProjectServer_LastRevisionUserSync4")) ? _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProjectSinceLastRevision3_Obsolete(base.ProjectFilter, _revCounter) : _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProjectSinceLastRevision4(base.ProjectFilter, _revCounter)) != 0)
				{
					Guid empty = Guid.Empty;
					empty = ((!ApplyReaderCategoryPermissionDatabaseUpgrade.IsInstalled(_context.Dal) || KillSwitch.ProjectReaderPermissionKillSwitch_IsActivated) ? _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProject_Obsolete(base.ProjectFilter) : _context.Dal.Security.PSPermSyncComputeCategoryPermissionDifferenceForProject3(base.ProjectFilter));
					_deltaState = ((empty == Guid.Empty) ? null : new PSPermissionSyncState(_context, empty));
				}
			}
			else
			{
				_context.Error.SendTraceTag(17666973u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PSProjectPublishPermissionSynchronizer.ComputeCategoryPermissionDifference: Invoke base method because affected users are supplied");
				_deltaState = base.ComputeCategoryPermissionDifference();
			}
		}
		return _deltaState;
	}
}
