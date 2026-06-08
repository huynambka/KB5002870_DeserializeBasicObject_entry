using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class StatusingEventReceiverServiceProxyClient : ClientBase<IStatusingEventReceiverRemote>, IStatusingEventReceiverRemote
{
	public StatusingEventReceiverServiceProxyClient()
	{
	}

	public StatusingEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public StatusingEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public StatusingEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public StatusingEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public StatusingPreApplyEventArgs OnApplyingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPreApplyEventArgs e)
	{
		return base.Channel.OnApplyingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAppliedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusingPostApplyEventArgs e)
	{
		base.Channel.OnAppliedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusDeleteHistoryPreEventArgs OnHistoryDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPreEventArgs e)
	{
		return base.Channel.OnHistoryDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnHistoryDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteHistoryPostEventArgs e)
	{
		base.Channel.OnHistoryDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusUpdatePreEventArgs OnStatusUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePreEventArgs e)
	{
		return base.Channel.OnStatusUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnStatusUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdatePostEventArgs e)
	{
		base.Channel.OnStatusUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusSubmitPreEventArgs OnStatusSubmitingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPreEventArgs e)
	{
		return base.Channel.OnStatusSubmitingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnStatusSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusSubmitPostEventArgs e)
	{
		base.Channel.OnStatusSubmittedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusDeleteTaskPreEventArgs OnAssignmentDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPreEventArgs e)
	{
		return base.Channel.OnAssignmentDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAssignmentDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDeleteTaskPostEventArgs e)
	{
		base.Channel.OnAssignmentDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusDelegateTaskPreEventArgs OnAssignmentDelegatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPreEventArgs e)
	{
		return base.Channel.OnAssignmentDelegatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAssignmentDelegatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusDelegateTaskPostEventArgs e)
	{
		base.Channel.OnAssignmentDelegatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusCreateTaskPreEventArgs OnTaskCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPreEventArgs e)
	{
		return base.Channel.OnTaskCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnTaskCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusCreateTaskPostEventArgs e)
	{
		base.Channel.OnTaskCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public AssignmentWorkDataSetPreEventArgs OnAssignmentWorkDataSettingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPreEventArgs e)
	{
		return base.Channel.OnAssignmentWorkDataSettingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnAssignmentWorkDataSetRemote(PSContextInfo contextInfo, Guid eventHandlerUid, AssignmentWorkDataSetPostEventArgs e)
	{
		base.Channel.OnAssignmentWorkDataSetRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusUpdateApprovalsPreEventArgs OnApprovalsUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPreEventArgs e)
	{
		return base.Channel.OnApprovalsUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnApprovalsUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusUpdateApprovalsPostEventArgs e)
	{
		base.Channel.OnApprovalsUpdatedRemote(contextInfo, eventHandlerUid, e);
	}
}
