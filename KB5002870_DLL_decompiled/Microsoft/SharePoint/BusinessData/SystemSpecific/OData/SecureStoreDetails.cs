using Microsoft.BusinessData.Infrastructure.SecureStore;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal class SecureStoreDetails : ISecureStoreDetails
{
	public string TargetApplicationId { get; set; }

	public ISecureStoreProvider SecureStoreProvider { get; set; }

	public void Reset()
	{
		TargetApplicationId = string.Empty;
		SecureStoreProvider = null;
	}
}
