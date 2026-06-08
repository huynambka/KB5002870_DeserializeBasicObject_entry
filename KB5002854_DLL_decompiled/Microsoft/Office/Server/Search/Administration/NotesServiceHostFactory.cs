using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class NotesServiceHostFactory : ServiceHostFactoryBase
{
	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		ServiceHost serviceHost = new ServiceHost(typeof(NotesWebServiceApplication), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost((ServiceHostBase)serviceHost, (SPServiceAuthenticationMode)0);
		return serviceHost;
	}
}
