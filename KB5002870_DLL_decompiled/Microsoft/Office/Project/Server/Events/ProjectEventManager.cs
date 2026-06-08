using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

internal class ProjectEventManager
{
	public enum ProjectPostEventMethods
	{
		FireCreated,
		FireDeleted,
		FireSaved,
		FireCheckIn,
		FireSaveFailed,
		FirePublished,
		FireWssWorkspaceAddressUpdated,
		FireWssWorkspaceAddressDeleted,
		FireActivityUpgraded,
		FireUpdated,
		FireAdded,
		FireEntitiesDeleted,
		FireUpdatedScheduledProject,
		FireSummaryPublished,
		FireSyncedProjectEnterpriseEntities,
		FireUpdatedPwaProject
	}

	public class StorePostMethodsToFire
	{
		private List<ProjectPostEventMethods> _alPostEventMethods;

		private List<PostEventArgs> _alArgs;

		private ProjectEventManager _em;

		private IPlatformContext _context;

		public int NumPostMethods => _alPostEventMethods.Count;

		public StorePostMethodsToFire(IPlatformContext context, ProjectEventManager em)
		{
			_alPostEventMethods = new List<ProjectPostEventMethods>();
			_alArgs = new List<PostEventArgs>();
			_em = em;
			_context = context;
		}

		public void AddPostMethod(ProjectPostEventMethods method, PostEventArgs args)
		{
			_alPostEventMethods.Add(method);
			_alArgs.Add(args);
		}

		public void FireAllStoredPostMethods()
		{
			for (int i = 0; i < _alPostEventMethods.Count; i++)
			{
				_em.FirePostMethodByEnum(_alPostEventMethods[i], _context, _alArgs[i]);
			}
		}

		public ProjectPostEventMethods GetPostMethod(int i)
		{
			return _alPostEventMethods[i];
		}

		public PostEventArgs GetPostMethodArgs(int i)
		{
			return _alArgs[i];
		}
	}

	private ServerEventManager _manager;

	public ProjectEventManager(ServerEventManager manager)
	{
		_manager = manager;
	}

	public ProjectPreEventArgs FireCreating(IPlatformContext context, ProjectPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectCreating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectCreating, "ProjectCreating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectCreating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireCreated(IPlatformContext context, ProjectPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectCreated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectCreated, "ProjectCreated");
		}
	}

	public ProjectPreEventArgs FireDeleting(IPlatformContext context, ProjectPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectDeleting, "ProjectDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireDeleted(IPlatformContext context, ProjectPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectDeleted, "ProjectDeleted");
		}
	}

	public void FireSaved(IPlatformContext context, ProjectPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectSaved");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectSaved, "ProjectSaved");
		}
	}

	public void FireCheckIn(IPlatformContext context, ProjectPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectCheckIn");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectCheckIn, "ProjectCheckIn");
		}
	}

	public void FireSaveFailed(IPlatformContext context, ProjectPostEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectSaveFailed");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectSaveFailed, "ProjectSaveFailed");
		}
	}

	public ProjectPrePublishEventArgs FirePublishing(IPlatformContext context, ProjectPrePublishEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectPublishing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectPublishing, "ProjectPublishing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectPublishing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FirePublished(IPlatformContext context, ProjectPostPublishEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectPublished");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectPublished, "ProjectPublished");
		}
	}

	public WssWorkspaceAddressUpdatingEventArgs FireWssWorkspaceAddressUpdating(IPlatformContext context, WssWorkspaceAddressUpdatingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectWssWorkspaceAddressUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectWssWorkspaceAddressUpdating, "ProjectWssWorkspaceAddressUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectWssWorkspaceAddressUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireWssWorkspaceAddressUpdated(IPlatformContext context, WssWorkspaceAddressUpdatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectWssWorkspaceAddressUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectWssWorkspaceAddressUpdated, "ProjectWssWorkspaceAddressUpdated");
		}
	}

	public WssWorkspaceAddressDeletingEventArgs FireWssWorkspaceAddressDeleting(IPlatformContext context, WssWorkspaceAddressDeletingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectWssWorkspaceAddressDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectWssWorkspaceAddressDeleting, "ProjectWssWorkspaceAddressDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectWssWorkspaceAddressDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireWssWorkspaceAddressDeleted(IPlatformContext context, WssWorkspaceAddressDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectWssWorkspaceAddressDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectWssWorkspaceAddressDeleted, "ProjectWssWorkspaceAddressDeleted");
		}
	}

	public ActivityUpgradingEventArgs FireActivityUpgrading(IPlatformContext context, ActivityUpgradingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectActivityUpgrading");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectActivityUpgrading, "ProjectActivityUpgrading");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectActivityUpgrading");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireActivityUpgraded(IPlatformContext context, ActivityUpgradedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectActivityUpgraded");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectActivityUpgraded, "ProjectActivityUpgraded");
		}
	}

	public ProjectPreEventArgs FireUpdating(IPlatformContext context, ProjectPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectUpdating");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectUpdating, "ProjectUpdating");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectUpdating");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdated(IPlatformContext context, ProjectPostUpdatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectUpdated");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectUpdated, "ProjectUpdated");
		}
	}

	public ProjectPreEventArgs FireAdding(IPlatformContext context, ProjectPreEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectAdding");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectAdding, "ProjectAdding");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectAdding");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireAdded(IPlatformContext context, ProjectPostUpdatedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectAdded");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectAdded, "ProjectAdded");
		}
	}

	public ProjectPreEntitiesDeletingEventArgs FireEntitiesDeleting(IPlatformContext context, ProjectPreEntitiesDeletingEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectEntitiesDeleting");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectEntitiesDeleting, "ProjectEntitiesDeleting");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectEntitiesDeleting");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireEntitiesDeleted(IPlatformContext context, ProjectPostEntitiesDeletedEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectEntitiesDeleted");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectEntitiesDeleted, "ProjectEntitiesDeleted");
		}
	}

	public UpdatingScheduledProjectEventArgs FireUpdatingScheduledProject(IPlatformContext context, UpdatingScheduledProjectEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectUpdatingScheduledProject");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectUpdatingScheduledProject, "ProjectUpdatingScheduledProject");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectUpdatingScheduledProject");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdatedScheduledProject(IPlatformContext context, UpdatedScheduledProjectEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectUpdatedScheduledProject");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectUpdatedScheduledProject, "ProjectUpdatedScheduledProject");
		}
	}

	public ProjectPreSummaryPublishEventArgs FireSummaryPublishing(IPlatformContext context, ProjectPreSummaryPublishEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectSummaryPublishing");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectSummaryPublishing, "ProjectSummaryPublishing");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectSummaryPublishing");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireSummaryPublished(IPlatformContext context, ProjectPostSummaryPublishEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectSummaryPublished");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectSummaryPublished, "ProjectSummaryPublished");
		}
	}

	public SyncingProjectEnterpriseEntitiesEventArgs FireSyncingProjectEnterpriseEntities(IPlatformContext context, SyncingProjectEnterpriseEntitiesEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectSyncingProjectEnterpriseEntities");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectSyncingProjectEnterpriseEntities, "ProjectSyncingProjectEnterpriseEntities");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectSyncingProjectEnterpriseEntities");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireSyncedProjectEnterpriseEntities(IPlatformContext context, SyncedProjectEnterpriseEntitiesEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectSyncedProjectEnterpriseEntities");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectSyncedProjectEnterpriseEntities, "ProjectSyncedProjectEnterpriseEntities");
		}
	}

	public UpdatingPwaProjectEventArgs FireUpdatingPwaProject(IPlatformContext context, UpdatingPwaProjectEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339704u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PreEvent: ProjectUpdatingPwaProject");
			e = _manager.FireServerSidePreEvent(context, e, PSEventID.ProjectUpdatingPwaProject, "ProjectUpdatingPwaProject");
		}
		else
		{
			if (context != null && context.Error != null)
			{
				context.Error.AddGeneralErrorTag(1635088481u, ULSCat.msoulscat_PS_ProjectServerSideEvents, "Action canceled because the Server Event Manager failed to initialize properly.", PSErrorID.GeneralActionCanceledBecauseServerEventServiceProblem, "ProjectUpdatingPwaProject");
			}
			e.Cancel = true;
		}
		return e;
	}

	public void FireUpdatedPwaProject(IPlatformContext context, UpdatedPwaProjectEventArgs e)
	{
		if (context != null && context.Error != null && _manager != null)
		{
			ULS.SendTraceTag(1701339705u, ULSCat.msoulscat_PS_ProjectServerSideEvents, ULSTraceLevel.Verbose, "Firing PostEvent: ProjectUpdatedPwaProject");
			_manager.FireServerSidePostEvent(context, e, PSEventID.ProjectUpdatedPwaProject, "ProjectUpdatedPwaProject");
		}
	}

	public void FirePostMethodByEnum(ProjectPostEventMethods method, IPlatformContext context, PostEventArgs args)
	{
		switch (method)
		{
		case ProjectPostEventMethods.FireCreated:
			FireCreated(context, (ProjectPostEventArgs)args);
			break;
		case ProjectPostEventMethods.FireDeleted:
			FireDeleted(context, (ProjectPostEventArgs)args);
			break;
		case ProjectPostEventMethods.FireSaved:
			FireSaved(context, (ProjectPostEventArgs)args);
			break;
		case ProjectPostEventMethods.FireCheckIn:
			FireCheckIn(context, (ProjectPostEventArgs)args);
			break;
		case ProjectPostEventMethods.FireSaveFailed:
			FireSaveFailed(context, (ProjectPostEventArgs)args);
			break;
		case ProjectPostEventMethods.FirePublished:
			FirePublished(context, (ProjectPostPublishEventArgs)args);
			break;
		case ProjectPostEventMethods.FireWssWorkspaceAddressUpdated:
			FireWssWorkspaceAddressUpdated(context, (WssWorkspaceAddressUpdatedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireWssWorkspaceAddressDeleted:
			FireWssWorkspaceAddressDeleted(context, (WssWorkspaceAddressDeletedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireActivityUpgraded:
			FireActivityUpgraded(context, (ActivityUpgradedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireUpdated:
			FireUpdated(context, (ProjectPostUpdatedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireAdded:
			FireAdded(context, (ProjectPostUpdatedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireEntitiesDeleted:
			FireEntitiesDeleted(context, (ProjectPostEntitiesDeletedEventArgs)args);
			break;
		case ProjectPostEventMethods.FireUpdatedScheduledProject:
			FireUpdatedScheduledProject(context, (UpdatedScheduledProjectEventArgs)args);
			break;
		case ProjectPostEventMethods.FireSummaryPublished:
			FireSummaryPublished(context, (ProjectPostSummaryPublishEventArgs)args);
			break;
		case ProjectPostEventMethods.FireSyncedProjectEnterpriseEntities:
			FireSyncedProjectEnterpriseEntities(context, (SyncedProjectEnterpriseEntitiesEventArgs)args);
			break;
		case ProjectPostEventMethods.FireUpdatedPwaProject:
			FireUpdatedPwaProject(context, (UpdatedPwaProjectEventArgs)args);
			break;
		default:
			throw new Exception("Invalid Post Event Method ");
		}
	}
}
