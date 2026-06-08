using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200387B RID: 14459
	internal sealed class BdcServiceHostFactory : ServiceHostFactory
	{
		// Token: 0x060216F9 RID: 136953 RVA: 0x00BA2140 File Offset: 0x00BA0340
		public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
		{
			ServiceHost serviceHost = new ServiceHost(typeof(BdcServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
			return serviceHost;
		}
	}
}
