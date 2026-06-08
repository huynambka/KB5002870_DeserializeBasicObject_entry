using System;
using System.Data.Services;
using System.ServiceModel;

namespace Microsoft.SharePoint.Client.Services;

[ServiceFactoryUsingAuthSchemeInEndpointAddress(UsingAuthSchemeInEndpointAddress = true)]
public class MultipleBaseAddressDataServiceHostFactory : DataServiceHostFactory
{
	protected override ServiceHost CreateServiceHost(Type serviceType, Uri[] baseAddresses)
	{
		return new MultipleBaseAddressDataServiceHost(serviceType, baseAddresses);
	}
}
