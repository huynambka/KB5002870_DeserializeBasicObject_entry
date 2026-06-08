using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class NotificationsEventReceiverServiceProxyClient : ClientBase<INotificationsEventReceiverRemote>, INotificationsEventReceiverRemote
{
	public NotificationsEventReceiverServiceProxyClient()
	{
	}

	public NotificationsEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public NotificationsEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public NotificationsEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public NotificationsEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public NotificationsPreSendEventArgs OnSendingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPreSendEventArgs e)
	{
		return base.Channel.OnSendingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnSentRemote(PSContextInfo contextInfo, Guid eventHandlerUid, NotificationsPostSendEventArgs e)
	{
		base.Channel.OnSentRemote(contextInfo, eventHandlerUid, e);
	}
}
