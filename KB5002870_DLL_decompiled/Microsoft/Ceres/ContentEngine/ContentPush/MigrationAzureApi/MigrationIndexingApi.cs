using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal class MigrationIndexingApi : IMigrationIndexingApi
{
	private readonly IMigrationIndexingApiClient migrationIndexingApi;

	internal MigrationIndexingApi(IMigrationIndexingApiClient migrationIndexingApi)
	{
		this.migrationIndexingApi = migrationIndexingApi;
	}

	public void SendDocuments(string farm, IList<AzureFeedingItem> documents)
	{
		IList<MigrationDocument> documents2 = documents.Select((AzureFeedingItem c) => new MigrationDocument(c)).ToList();
		migrationIndexingApi.SendDocuments(farm, documents2);
	}
}
