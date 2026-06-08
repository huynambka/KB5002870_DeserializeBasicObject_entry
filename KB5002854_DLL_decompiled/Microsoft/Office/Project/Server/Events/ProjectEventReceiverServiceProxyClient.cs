using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class ProjectEventReceiverServiceProxyClient : ClientBase<IProjectEventReceiverRemote>, IProjectEventReceiverRemote
{
	public ProjectEventReceiverServiceProxyClient()
	{
	}

	public ProjectEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ProjectEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ProjectEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ProjectEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ProjectPreEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPreEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSavedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
		base.Channel.OnSavedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCheckInRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
		base.Channel.OnCheckInRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSaveFailedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEventArgs e)
	{
		base.Channel.OnSaveFailedRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPrePublishEventArgs OnPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPrePublishEventArgs e)
	{
		return base.Channel.OnPublishingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostPublishEventArgs e)
	{
		base.Channel.OnPublishedRemote(contextInfo, eventHandlerUid, e);
	}

	public WssWorkspaceAddressUpdatingEventArgs OnWssWorkspaceAddressUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatingEventArgs e)
	{
		return base.Channel.OnWssWorkspaceAddressUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWssWorkspaceAddressUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressUpdatedEventArgs e)
	{
		base.Channel.OnWssWorkspaceAddressUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public WssWorkspaceAddressDeletingEventArgs OnWssWorkspaceAddressDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletingEventArgs e)
	{
		return base.Channel.OnWssWorkspaceAddressDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWssWorkspaceAddressDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceAddressDeletedEventArgs e)
	{
		base.Channel.OnWssWorkspaceAddressDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public ActivityUpgradingEventArgs OnActivityUpgradingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradingEventArgs e)
	{
		return base.Channel.OnActivityUpgradingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnActivityUpgradedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ActivityUpgradedEventArgs e)
	{
		base.Channel.OnActivityUpgradedRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPreEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return base.Channel.OnUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e)
	{
		base.Channel.OnUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPreEventArgs OnAddingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEventArgs e)
	{
		return base.Channel.OnAddingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAddedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostUpdatedEventArgs e)
	{
		base.Channel.OnAddedRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPreEntitiesDeletingEventArgs OnEntitiesDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreEntitiesDeletingEventArgs e)
	{
		return base.Channel.OnEntitiesDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnEntitiesDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostEntitiesDeletedEventArgs e)
	{
		base.Channel.OnEntitiesDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public UpdatingScheduledProjectEventArgs OnUpdatingScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingScheduledProjectEventArgs e)
	{
		return base.Channel.OnUpdatingScheduledProjectRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedScheduledProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedScheduledProjectEventArgs e)
	{
		base.Channel.OnUpdatedScheduledProjectRemote(contextInfo, eventHandlerUid, e);
	}

	public ProjectPreSummaryPublishEventArgs OnSummaryPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPreSummaryPublishEventArgs e)
	{
		return base.Channel.OnSummaryPublishingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSummaryPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ProjectPostSummaryPublishEventArgs e)
	{
		base.Channel.OnSummaryPublishedRemote(contextInfo, eventHandlerUid, e);
	}

	public SyncingProjectEnterpriseEntitiesEventArgs OnSyncingProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncingProjectEnterpriseEntitiesEventArgs e)
	{
		return base.Channel.OnSyncingProjectEnterpriseEntitiesRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSyncedProjectEnterpriseEntitiesRemote(PSContextInfo contextInfo, Guid eventHandlerUid, SyncedProjectEnterpriseEntitiesEventArgs e)
	{
		base.Channel.OnSyncedProjectEnterpriseEntitiesRemote(contextInfo, eventHandlerUid, e);
	}

	public UpdatingPwaProjectEventArgs OnUpdatingPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatingPwaProjectEventArgs e)
	{
		return base.Channel.OnUpdatingPwaProjectRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedPwaProjectRemote(PSContextInfo contextInfo, Guid eventHandlerUid, UpdatedPwaProjectEventArgs e)
	{
		base.Channel.OnUpdatedPwaProjectRemote(contextInfo, eventHandlerUid, e);
	}
}
