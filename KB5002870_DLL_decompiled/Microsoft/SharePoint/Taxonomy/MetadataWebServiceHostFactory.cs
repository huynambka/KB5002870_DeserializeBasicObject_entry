using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class MetadataWebServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(typeof(MetadataWebServiceApplication), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		serviceHost.Authorization.ServiceAuthorizationManager = null;
		return serviceHost;
	}
}
