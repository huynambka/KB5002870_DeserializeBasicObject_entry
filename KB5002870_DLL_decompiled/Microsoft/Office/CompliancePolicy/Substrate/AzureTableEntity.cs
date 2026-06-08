using Microsoft.Azure.CosmosDB.Table;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public abstract class AzureTableEntity : TableEntity
{
	protected AzureTableEntity()
	{
	}

	protected AzureTableEntity(string partitionKey, string rowKey)
		: base(partitionKey, rowKey)
	{
	}

	public abstract string GetPartitionKey();

	public abstract string GetRowKey();
}
