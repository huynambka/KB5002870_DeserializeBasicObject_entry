using System;
using System.ServiceModel;
using System.ServiceModel.Activation;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02000B86 RID: 2950
	internal sealed class SPTopologyWebServiceHostFactory : ServiceHostFactory
	{
		// Token: 0x06007D4F RID: 32079 RVA: 0x003956C4 File Offset: 0x003938C4
		public override ServiceHostBase CreateServiceHost(string constructorString, Uri[] baseAddresses)
		{
			ServiceHost serviceHost = new ServiceHost(typeof(SPTopologyWebServiceApplication), baseAddresses);
			SPIisWebServiceApplication.ConfigureServiceHost(serviceHost, SPServiceAuthenticationMode.Claims);
			return serviceHost;
		}
	}
}
