using System;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class SearchServiceHostFactory : SearchServiceHostFactoryBase<SearchServiceApplication>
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
			serviceHost = new ServiceHost(typeof(SearchServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		}
		return serviceHost;
	}
}
