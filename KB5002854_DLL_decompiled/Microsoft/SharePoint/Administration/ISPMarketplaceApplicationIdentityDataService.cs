using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.SharePoint.Administration;

[ServiceContract(Namespace = "http://pinpoint.microsoft.com/ns/2011/05/ApplicationIdentityData/Service", Name = "IApplicationIdentityDataService")]
internal interface ISPMarketplaceApplicationIdentityDataService
{
	[OperationContract]
	[WebGet(UriTemplate = "GetApplicationIdentityData/{id}")]
	SPMarketplaceApplicationIdentityData GetApplicationIdentityData(string id);
}
