using System;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public abstract class DataRetentionTableEntityBase : AzureTableEntity
{
	public Guid TenantId { get; set; }

	public Guid UnifiedPolicyId { get; set; }

	public string UnifiedPolicyIdVersion { get; set; }

	public Guid UnifiedRuleId { get; set; }

	public string UnifiedRuleIdVersion { get; set; }

	public DataRetentionTableEntityBase()
	{
	}

	protected DataRetentionTableEntityBase(string partitionKey, string rowKey)
		: base(partitionKey, rowKey)
	{
	}
}
