using System;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B3F RID: 2879
	internal sealed class SPIisWebServiceBehaviorAttribute : Attribute, IServiceBehavior
	{
		// Token: 0x06007B40 RID: 31552 RVA: 0x0038B100 File Offset: 0x00389300
		public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
			foreach (ChannelDispatcherBase channelDispatcherBase in serviceHostBase.ChannelDispatchers)
			{
				ChannelDispatcher channelDispatcher = (ChannelDispatcher)channelDispatcherBase;
				if (channelDispatcher != null)
				{
					foreach (EndpointDispatcher endpointDispatcher in channelDispatcher.Endpoints)
					{
						endpointDispatcher.DispatchRuntime.InstanceProvider = new SPIisWebServiceInstanceProvider();
					}
				}
			}
		}

		// Token: 0x06007B41 RID: 31553 RVA: 0x0038B194 File Offset: 0x00389394
		public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
		{
		}

		// Token: 0x06007B42 RID: 31554 RVA: 0x0038B196 File Offset: 0x00389396
		public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
		{
		}
	}
}
