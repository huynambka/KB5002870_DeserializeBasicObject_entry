using System;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace Microsoft.SharePoint.IdentityModel;

internal sealed class SPApplicationSecurityTokenServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		SPApplicationSecurityTokenServiceConfiguration configuration = new SPApplicationSecurityTokenServiceConfiguration();
		SPApplicationSecurityTokenService singletonInstance = new SPApplicationSecurityTokenService(configuration);
		ServiceHostBase serviceHostBase = new ServiceHost(singletonInstance, baseAddresses);
		SPServiceContextBehavior.Attach(serviceHostBase);
		return serviceHostBase;
	}
}
