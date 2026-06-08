using System;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace Microsoft.SharePoint.Client.Services;

[ServiceFactoryUsingAuthSchemeInEndpointAddress]
public class MultipleBaseAddressBasicHttpBindingServiceHostFactory : ServiceHostFactory
{
	protected override ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses)
	{
		return new MultipleBaseAddressBasicHttpBindingServiceHost(serviceType, baseAddresses);
	}
}
