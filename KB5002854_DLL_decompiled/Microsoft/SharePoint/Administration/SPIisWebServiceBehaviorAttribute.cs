using System;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPIisWebServiceBehaviorAttribute : Attribute, IServiceBehavior
{
	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		foreach (ChannelDispatcher channelDispatcher in serviceHostBase.ChannelDispatchers)
		{
			if (channelDispatcher == null)
			{
				continue;
			}
			foreach (EndpointDispatcher endpoint in channelDispatcher.Endpoints)
			{
				endpoint.DispatchRuntime.InstanceProvider = new SPIisWebServiceInstanceProvider();
			}
		}
	}

	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}
}
