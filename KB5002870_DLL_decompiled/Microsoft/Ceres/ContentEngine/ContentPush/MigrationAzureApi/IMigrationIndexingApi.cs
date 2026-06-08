using System.Collections.Generic;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal interface IMigrationIndexingApi
{
	void SendDocuments(string farm, IList<AzureFeedingItem> documents);
}
