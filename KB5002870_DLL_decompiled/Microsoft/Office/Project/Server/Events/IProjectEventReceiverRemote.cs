using System;
using System.ServiceModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

[ServiceContract]
public interface IProjectEventReceiverRemote
{
	[OperationContract]
	ProjectPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e);

	[OperationContract]
	void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);

	[OperationContract]
	ProjectPreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e);

	[OperationContract]
	void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);

	[OperationContract]
	void OnSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);

	[OperationContract]
	void OnCheckInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);

	[OperationContract]
	void OnSaveFailedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e);

	[OperationContract]
	ProjectPrePublishEventArgs OnPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPrePublishEventArgs e);

	[OperationContract]
	void OnPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostPublishEventArgs e);

	[OperationContract]
	WssWorkspaceAddressUpdatingEventArgs OnWssWorkspaceAddressUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatingEventArgs e);

	[OperationContract]
	void OnWssWorkspaceAddressUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatedEventArgs e);

	[OperationContract]
	WssWorkspaceAddressDeletingEventArgs OnWssWorkspaceAddressDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletingEventArgs e);

	[OperationContract]
	void OnWssWorkspaceAddressDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletedEventArgs e);

	[OperationContract]
	ActivityUpgradingEventArgs OnActivityUpgradingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradingEventArgs e);

	[OperationContract]
	void OnActivityUpgradedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradedEventArgs e);

	[OperationContract]
	ProjectPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e);

	[OperationContract]
	void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e);

	[OperationContract]
	ProjectPreEventArgs OnAddingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e);

	[OperationContract]
	void OnAddedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e);

	[OperationContract]
	ProjectPreEntitiesDeletingEventArgs OnEntitiesDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEntitiesDeletingEventArgs e);

	[OperationContract]
	void OnEntitiesDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEntitiesDeletedEventArgs e);

	[OperationContract]
	UpdatingScheduledProjectEventArgs OnUpdatingScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingScheduledProjectEventArgs e);

	[OperationContract]
	void OnUpdatedScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedScheduledProjectEventArgs e);

	[OperationContract]
	ProjectPreSummaryPublishEventArgs OnSummaryPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreSummaryPublishEventArgs e);

	[OperationContract]
	void OnSummaryPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostSummaryPublishEventArgs e);

	[OperationContract]
	SyncingProjectEnterpriseEntitiesEventArgs OnSyncingProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncingProjectEnterpriseEntitiesEventArgs e);

	[OperationContract]
	void OnSyncedProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncedProjectEnterpriseEntitiesEventArgs e);

	[OperationContract]
	UpdatingPwaProjectEventArgs OnUpdatingPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingPwaProjectEventArgs e);

	[OperationContract]
	void OnUpdatedPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedPwaProjectEventArgs e);
}
