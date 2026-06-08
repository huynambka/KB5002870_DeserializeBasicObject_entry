using System;
using System.ServiceModel;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchAdminWebServiceHostFactory : SearchServiceHostFactoryBase<SearchAdminWebServiceApplication>
{
	private static readonly Guid RetryConfigureServiceHostKillSwitch = new Guid("b2bf3c25-3719-43eb-9e49-4066c33ad9c0");

	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = null;
		if (!SPKillSwitch.IsActivated(RetryConfigureServiceHostKillSwitch, "8/19/2016", "FASTSAGSearch_RetryConfigureServiceHost"))
		{
			serviceHost = DoCreateServiceHost(constructorString, baseAddresses);
		}
		else
		{
			serviceHost = new ServiceHost(typeof(SearchAdminWebServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		}
		return serviceHost;
	}
}
