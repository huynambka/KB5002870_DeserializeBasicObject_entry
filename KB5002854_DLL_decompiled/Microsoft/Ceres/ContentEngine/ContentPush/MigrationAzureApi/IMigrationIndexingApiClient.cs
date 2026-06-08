using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

internal interface IMigrationIndexingApiClient
{
	void SendDocuments(string farm, IList<MigrationDocument> documents);
}
