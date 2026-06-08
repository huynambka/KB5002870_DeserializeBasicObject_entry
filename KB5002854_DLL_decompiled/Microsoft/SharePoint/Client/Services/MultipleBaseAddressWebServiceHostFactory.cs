using System;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace Microsoft.SharePoint.Client.Services;

[ServiceFactoryUsingAuthSchemeInEndpointAddress]
public class MultipleBaseAddressWebServiceHostFactory : WebServiceHostFactory
{
	protected override ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses)
	{
		return new MultipleBaseAddressWebServiceHost(serviceType, baseAddresses);
	}
}
