using System;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPWindowsTokenCacheServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(typeof(SPWindowsTokenCacheService), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
		return serviceHost;
	}
}
