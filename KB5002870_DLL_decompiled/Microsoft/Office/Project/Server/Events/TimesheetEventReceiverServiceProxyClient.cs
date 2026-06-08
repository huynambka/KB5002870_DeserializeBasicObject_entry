using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class TimesheetEventReceiverServiceProxyClient : ClientBase<ITimesheetEventReceiverRemote>, ITimesheetEventReceiverRemote
{
	public TimesheetEventReceiverServiceProxyClient()
	{
	}

	public TimesheetEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public TimesheetEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public TimesheetEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public TimesheetEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public TimesheetPreCreateEventArgs OnCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreCreateEventArgs e)
	{
		return base.Channel.OnCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetPreDeleteEventArgs OnDeletingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreDeleteEventArgs e)
	{
		return base.Channel.OnDeletingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnDeletedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnDeletedRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetPreUpdateEventArgs OnUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreUpdateEventArgs e)
	{
		return base.Channel.OnUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetPreSubmitEventArgs OnSubmittingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreSubmitEventArgs e)
	{
		return base.Channel.OnSubmittingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSubmittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnSubmittedRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetPreRecallEventArgs OnRecallingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreRecallEventArgs e)
	{
		return base.Channel.OnRecallingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnRecalledRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnRecalledRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetPreReviewEventArgs OnReviewingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPreReviewEventArgs e)
	{
		return base.Channel.OnReviewingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnReviewedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetPostEventArgs e)
	{
		base.Channel.OnReviewedRemote(contextInfo, eventHandlerUid, e);
	}

	public TimesheetLinePreApproveEventArgs OnLineApprovingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePreApproveEventArgs e)
	{
		return base.Channel.OnLineApprovingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnLineApprovedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, TimesheetLinePostApproveEventArgs e)
	{
		base.Channel.OnLineApprovedRemote(contextInfo, eventHandlerUid, e);
	}
}
