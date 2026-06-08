using System;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000631 RID: 1585
	[ServiceContract(Namespace = "http://pinpoint.microsoft.com/ns/2011/05/ApplicationIdentityData/Service", Name = "IApplicationIdentityDataService")]
	internal interface ISPMarketplaceApplicationIdentityDataService
	{
		// Token: 0x06003EF7 RID: 16119
		[OperationContract]
		[WebGet(UriTemplate = "GetApplicationIdentityData/{id}")]
		SPMarketplaceApplicationIdentityData GetApplicationIdentityData(string id);
	}
}
