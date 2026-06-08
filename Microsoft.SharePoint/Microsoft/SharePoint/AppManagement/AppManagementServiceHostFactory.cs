using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.AppManagement
{
	// Token: 0x020038A5 RID: 14501
	internal sealed class AppManagementServiceHostFactory : ServiceHostFactory
	{
		// Token: 0x060219A8 RID: 137640 RVA: 0x00BBA1E8 File Offset: 0x00BB83E8
		public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
		{
			ServiceHost serviceHost = new ServiceHost(typeof(AppManagementServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
			return serviceHost;
		}
	}
}
