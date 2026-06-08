using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal interface IAzureBackendApi
{
	List<AzureFeedingItem> GetWork(int maxItems);

	List<AzureFeedingItem> GetWork(int maxItems, IDictionary<string, object> parameters);

	void UpdateStatus(IList<AzureFeedingItem> feedingItems);
}
