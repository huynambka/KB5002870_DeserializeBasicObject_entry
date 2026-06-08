using System;

namespace Microsoft.SharePoint;

internal class IngestionTaskSession
{
	private const int OperationBatchSize = 100;

	private const int QueryBatchSize = 1000;

	private const string AzureTableNamePrefix = "IngestionTask";

	internal IngestionTaskSession(string tenantId, string connectionString)
	{
		throw new InvalidOperationException();
	}

	internal IngestionTaskSession(string tenantId, string storageAccountName, string accessKey)
	{
		throw new InvalidOperationException();
	}

	internal IngestionTaskSession(string tenantId, string storageAccountName, string accessKey, string jobId)
	{
		throw new InvalidOperationException();
	}
}
