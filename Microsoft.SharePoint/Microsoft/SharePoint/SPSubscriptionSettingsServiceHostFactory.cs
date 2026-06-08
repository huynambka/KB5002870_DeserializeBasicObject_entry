using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F19 RID: 7961
	internal sealed class SPSubscriptionSettingsServiceHostFactory : ServiceHostFactory
	{
		// Token: 0x06013BB9 RID: 80825 RVA: 0x007A752C File Offset: 0x007A572C
		public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
		{
			ServiceHost serviceHost = new ServiceHost(typeof(SPSubscriptionSettingsServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
			return serviceHost;
		}
	}
}
