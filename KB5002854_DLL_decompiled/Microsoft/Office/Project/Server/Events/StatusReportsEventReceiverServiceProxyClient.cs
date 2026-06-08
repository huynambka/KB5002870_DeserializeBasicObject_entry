using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class StatusReportsEventReceiverServiceProxyClient : ClientBase<IStatusReportsEventReceiverRemote>, IStatusReportsEventReceiverRemote
{
	public StatusReportsEventReceiverServiceProxyClient()
	{
	}

	public StatusReportsEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public StatusReportsEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public StatusReportsEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public StatusReportsEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public StatusReportsPreRequestCreateEventArgs OnRequestCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestCreateEventArgs e)
	{
		return base.Channel.OnRequestCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnRequestCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestCreateEventArgs e)
	{
		base.Channel.OnRequestCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusReportsPreRequestUpdateEventArgs OnRequestUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreRequestUpdateEventArgs e)
	{
		return base.Channel.OnRequestUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnRequestUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostRequestUpdateEventArgs e)
	{
		base.Channel.OnRequestUpdatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusReportsPreResponseCreateEventArgs OnResponseCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseCreateEventArgs e)
	{
		return base.Channel.OnResponseCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResponseCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseCreateEventArgs e)
	{
		base.Channel.OnResponseCreatedRemote(contextInfo, eventHandlerUid, e);
	}

	public StatusReportsPreResponseUpdateEventArgs OnResponseUpdatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPreResponseUpdateEventArgs e)
	{
		return base.Channel.OnResponseUpdatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResponseUpdatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, StatusReportsPostResponseUpdateEventArgs e)
	{
		base.Channel.OnResponseUpdatedRemote(contextInfo, eventHandlerUid, e);
	}
}
