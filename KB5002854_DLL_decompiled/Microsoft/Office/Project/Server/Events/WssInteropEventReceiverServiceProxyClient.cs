using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class WssInteropEventReceiverServiceProxyClient : ClientBase<IWssInteropEventReceiverRemote>, IWssInteropEventReceiverRemote
{
	public WssInteropEventReceiverServiceProxyClient()
	{
	}

	public WssInteropEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public WssInteropEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public WssInteropEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public WssInteropEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public WssWorkspaceCreatingEventArgs OnWssWorkspaceCreatingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatingEventArgs e)
	{
		return base.Channel.OnWssWorkspaceCreatingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnWssWorkspaceCreatedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, WssWorkspaceCreatedEventArgs e)
	{
		base.Channel.OnWssWorkspaceCreatedRemote(contextInfo, eventHandlerUid, e);
	}
}
