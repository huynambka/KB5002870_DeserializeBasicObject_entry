using System;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA0 RID: 7072
	internal sealed class SPWindowsTokenCacheServiceHostFactory : ServiceHostFactory
	{
		// Token: 0x0601196A RID: 72042 RVA: 0x006D2A94 File Offset: 0x006D0C94
		public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
		{
			ServiceHost serviceHost = new ServiceHost(typeof(SPWindowsTokenCacheService), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
			return serviceHost;
		}
	}
}
