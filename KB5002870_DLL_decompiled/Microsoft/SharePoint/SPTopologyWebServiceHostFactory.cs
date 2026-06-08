using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint;

internal sealed class SPTopologyWebServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(typeof(SPTopologyWebServiceApplication), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
		return serviceHost;
	}
}
