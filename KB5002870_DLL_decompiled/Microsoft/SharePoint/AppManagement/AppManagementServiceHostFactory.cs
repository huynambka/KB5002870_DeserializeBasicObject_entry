using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.AppManagement;

internal sealed class AppManagementServiceHostFactory : ServiceHostFactory
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(typeof(AppManagementServiceApplication), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
		return serviceHost;
	}
}
