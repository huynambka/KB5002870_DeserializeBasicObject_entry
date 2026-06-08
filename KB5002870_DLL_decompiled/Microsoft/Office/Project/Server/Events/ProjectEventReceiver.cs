using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public abstract class ProjectEventReceiver : IProjectEventReceiverRemote
{
	public virtual void OnCreating(PSContextInfo contextInfo, ProjectPreEventArgs e)
	{
	}

	public virtual ProjectPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return e;
	}

	public virtual void OnCreated(PSContextInfo contextInfo, ProjectPostEventArgs e)
	{
	}

	public virtual void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
	}

	public virtual void OnDeleting(PSContextInfo contextInfo, ProjectPreEventArgs e)
	{
	}

	public virtual ProjectPreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return e;
	}

	public virtual void OnDeleted(PSContextInfo contextInfo, ProjectPostEventArgs e)
	{
	}

	public virtual void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
	}

	public virtual void OnSaved(PSContextInfo contextInfo, ProjectPostEventArgs e)
	{
	}

	public virtual void OnSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
	}

	public virtual void OnCheckIn(PSContextInfo contextInfo, ProjectPostEventArgs e)
	{
	}

	public virtual void OnCheckInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
	}

	public virtual void OnSaveFailed(PSContextInfo contextInfo, ProjectPostEventArgs e)
	{
	}

	public virtual void OnSaveFailedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
	}

	public virtual void OnPublishing(PSContextInfo contextInfo, ProjectPrePublishEventArgs e)
	{
	}

	public virtual ProjectPrePublishEventArgs OnPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPrePublishEventArgs e)
	{
		return e;
	}

	public virtual void OnPublished(PSContextInfo contextInfo, ProjectPostPublishEventArgs e)
	{
	}

	public virtual void OnPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostPublishEventArgs e)
	{
	}

	public virtual void OnWssWorkspaceAddressUpdating(PSContextInfo contextInfo, WssWorkspaceAddressUpdatingEventArgs e)
	{
	}

	public virtual WssWorkspaceAddressUpdatingEventArgs OnWssWorkspaceAddressUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatingEventArgs e)
	{
		return e;
	}

	public virtual void OnWssWorkspaceAddressUpdated(PSContextInfo contextInfo, WssWorkspaceAddressUpdatedEventArgs e)
	{
	}

	public virtual void OnWssWorkspaceAddressUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatedEventArgs e)
	{
	}

	public virtual void OnWssWorkspaceAddressDeleting(PSContextInfo contextInfo, WssWorkspaceAddressDeletingEventArgs e)
	{
	}

	public virtual WssWorkspaceAddressDeletingEventArgs OnWssWorkspaceAddressDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletingEventArgs e)
	{
		return e;
	}

	public virtual void OnWssWorkspaceAddressDeleted(PSContextInfo contextInfo, WssWorkspaceAddressDeletedEventArgs e)
	{
	}

	public virtual void OnWssWorkspaceAddressDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletedEventArgs e)
	{
	}

	public virtual void OnActivityUpgrading(PSContextInfo contextInfo, ActivityUpgradingEventArgs e)
	{
	}

	public virtual ActivityUpgradingEventArgs OnActivityUpgradingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradingEventArgs e)
	{
		return e;
	}

	public virtual void OnActivityUpgraded(PSContextInfo contextInfo, ActivityUpgradedEventArgs e)
	{
	}

	public virtual void OnActivityUpgradedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradedEventArgs e)
	{
	}

	public virtual void OnUpdating(PSContextInfo contextInfo, ProjectPreEventArgs e)
	{
	}

	public virtual ProjectPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdated(PSContextInfo contextInfo, ProjectPostUpdatedEventArgs e)
	{
	}

	public virtual void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e)
	{
	}

	public virtual void OnAdding(PSContextInfo contextInfo, ProjectPreEventArgs e)
	{
	}

	public virtual ProjectPreEventArgs OnAddingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return e;
	}

	public virtual void OnAdded(PSContextInfo contextInfo, ProjectPostUpdatedEventArgs e)
	{
	}

	public virtual void OnAddedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e)
	{
	}

	public virtual void OnEntitiesDeleting(PSContextInfo contextInfo, ProjectPreEntitiesDeletingEventArgs e)
	{
	}

	public virtual ProjectPreEntitiesDeletingEventArgs OnEntitiesDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEntitiesDeletingEventArgs e)
	{
		return e;
	}

	public virtual void OnEntitiesDeleted(PSContextInfo contextInfo, ProjectPostEntitiesDeletedEventArgs e)
	{
	}

	public virtual void OnEntitiesDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEntitiesDeletedEventArgs e)
	{
	}

	public virtual void OnUpdatingScheduledProject(PSContextInfo contextInfo, UpdatingScheduledProjectEventArgs e)
	{
	}

	public virtual UpdatingScheduledProjectEventArgs OnUpdatingScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingScheduledProjectEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdatedScheduledProject(PSContextInfo contextInfo, UpdatedScheduledProjectEventArgs e)
	{
	}

	public virtual void OnUpdatedScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedScheduledProjectEventArgs e)
	{
	}

	public virtual void OnSummaryPublishing(PSContextInfo contextInfo, ProjectPreSummaryPublishEventArgs e)
	{
	}

	public virtual ProjectPreSummaryPublishEventArgs OnSummaryPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreSummaryPublishEventArgs e)
	{
		return e;
	}

	public virtual void OnSummaryPublished(PSContextInfo contextInfo, ProjectPostSummaryPublishEventArgs e)
	{
	}

	public virtual void OnSummaryPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostSummaryPublishEventArgs e)
	{
	}

	public virtual void OnSyncingProjectEnterpriseEntities(PSContextInfo contextInfo, SyncingProjectEnterpriseEntitiesEventArgs e)
	{
	}

	public virtual SyncingProjectEnterpriseEntitiesEventArgs OnSyncingProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncingProjectEnterpriseEntitiesEventArgs e)
	{
		return e;
	}

	public virtual void OnSyncedProjectEnterpriseEntities(PSContextInfo contextInfo, SyncedProjectEnterpriseEntitiesEventArgs e)
	{
	}

	public virtual void OnSyncedProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncedProjectEnterpriseEntitiesEventArgs e)
	{
	}

	public virtual void OnUpdatingPwaProject(PSContextInfo contextInfo, UpdatingPwaProjectEventArgs e)
	{
	}

	public virtual UpdatingPwaProjectEventArgs OnUpdatingPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingPwaProjectEventArgs e)
	{
		return e;
	}

	public virtual void OnUpdatedPwaProject(PSContextInfo contextInfo, UpdatedPwaProjectEventArgs e)
	{
	}

	public virtual void OnUpdatedPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedPwaProjectEventArgs e)
	{
	}
}
