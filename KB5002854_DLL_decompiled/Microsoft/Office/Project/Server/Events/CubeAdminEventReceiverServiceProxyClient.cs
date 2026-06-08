using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class CubeAdminEventReceiverServiceProxyClient : ClientBase<ICubeAdminEventReceiverRemote>, ICubeAdminEventReceiverRemote
{
	public CubeAdminEventReceiverServiceProxyClient()
	{
	}

	public CubeAdminEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public CubeAdminEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CubeAdminEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public CubeAdminEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public CubeAdminPreCubeBuildEventArgs OnCubeBuildingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPreCubeBuildEventArgs e)
	{
		return base.Channel.OnCubeBuildingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCubeBuiltRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeBuildEventArgs e)
	{
		base.Channel.OnCubeBuiltRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnCubeProcessedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, CubeAdminPostCubeProcessEventArgs e)
	{
		base.Channel.OnCubeProcessedRemote(contextInfo, eventHandlerUid, e);
	}
}
