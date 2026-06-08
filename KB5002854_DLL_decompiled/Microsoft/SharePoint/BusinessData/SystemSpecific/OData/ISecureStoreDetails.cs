using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal interface ISecureStoreDetails
{
	string TargetApplicationId { get; set; }

	ISecureStoreProvider SecureStoreProvider { get; set; }

	void Reset();
}
