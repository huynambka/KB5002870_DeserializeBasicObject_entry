using System;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.SecureStoreService.Server;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SecureStoreServiceHostFactory : ServiceHostFactory
{
	private static bool isCreateServiceHostInvoked;

	internal static bool IsCreateServiceHostInvoked => isCreateServiceHostInvoked;

	public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
	{
		if (Licensing.HasExpired)
		{
			ULS.SendTraceTag(1731227191u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The trial period for this product has expired or this feature is not supported in this SKU.");
			throw new ProductExpiredException(Resources.ResourceManager.GetString("Sss_InvalidSku"));
		}
		ArgumentValidator.Validate(baseAddresses, "baseAddresses");
		isCreateServiceHostInvoked = true;
		ServiceHostBase serviceHostBase = new ServiceHost(typeof(SecureStoreServiceApplication), baseAddresses);
		SPIisWebServiceApplication.ConfigureServiceHost(serviceHostBase, (SPServiceAuthenticationMode)0);
		BackgroundTasks.Instance.Start();
		SecureStoreServiceApplication.Current.StartKeyFreshnessTracker();
		return serviceHostBase;
	}
}
