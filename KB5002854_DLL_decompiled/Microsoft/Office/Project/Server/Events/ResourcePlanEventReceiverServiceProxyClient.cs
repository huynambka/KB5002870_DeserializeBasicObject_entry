using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class ResourcePlanEventReceiverServiceProxyClient : ClientBase<IResourcePlanEventReceiverRemote>, IResourcePlanEventReceiverRemote
{
	public ResourcePlanEventReceiverServiceProxyClient()
	{
	}

	public ResourcePlanEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ResourcePlanEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ResourcePlanEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ResourcePlanEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ResourcePlanPublishingEventArgs OnResourcePlanPublishingRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishingEventArgs e)
	{
		return base.Channel.OnResourcePlanPublishingRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnResourcePlanPublishedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, ResourcePlanPublishedEventArgs e)
	{
		base.Channel.OnResourcePlanPublishedRemote(contextInfo, eventHandlerUid, e);
	}
}
