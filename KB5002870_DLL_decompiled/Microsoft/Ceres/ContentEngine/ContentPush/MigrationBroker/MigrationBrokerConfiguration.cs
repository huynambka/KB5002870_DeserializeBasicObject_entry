using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.ContentEngine.ContentPush.MigrationAzureApi;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationBroker;

internal class MigrationBrokerConfiguration
{
	internal string SystemIdentifier { get; private set; }

	internal IAzureBackendApi BackendApi { get; private set; }

	internal IMigrationIndexingApi IndexingApi { get; private set; }

	internal int NumAzureReadingIoThreads { get; private set; }

	internal int NumAzureIndexingIoThreads { get; private set; }

	internal int StatusUpdateMaxBatchSize { get; private set; }

	internal int MaxWorkItemsToRead { get; private set; }

	internal int IndexingBatchSize { get; private set; }

	internal MigrationBrokerConfiguration(IAzureBackendApi backendApi, IMigrationIndexingApi indexingApi, string systemIdentifier, int numAzureReadingIOThreads, int numAzureIndexingIOThreads, int statusUpdateMaxBatchSize, int maxWorkItemsToRead = 300, int indexingBatchSize = 80)
	{
		SystemIdentifier = systemIdentifier;
		BackendApi = backendApi;
		IndexingApi = indexingApi;
		NumAzureReadingIoThreads = numAzureReadingIOThreads;
		NumAzureIndexingIoThreads = numAzureIndexingIOThreads;
		StatusUpdateMaxBatchSize = statusUpdateMaxBatchSize;
		MaxWorkItemsToRead = maxWorkItemsToRead;
		IndexingBatchSize = indexingBatchSize;
	}
}
