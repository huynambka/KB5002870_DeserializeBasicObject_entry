using System;
using System.Collections.Generic;

namespace Microsoft.Office.CompliancePolicy.Substrate;

public class SPODataRetentionTableEntity : DataRetentionTableEntityBase
{
	public const int SPODataTablePartition = 200;

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public Guid ListId { get; set; }

	public Guid ItemUniqueId { get; set; }

	public int FolderNature { get; set; }

	public string ComplianceAction { get; set; }

	public string TagName { get; set; }

	public Guid EventId { get; set; }

	public SPODataRetentionTableEntity()
	{
	}

	public SPODataRetentionTableEntity(Guid tenantId)
	{
		base.TenantId = tenantId;
		FolderNature = 0;
	}

	public static string GetPartitionKeyPrefix(Guid tenantId)
	{
		return $"{tenantId.ToString()}_";
	}

	public static string GetPartitionKey(Guid tenantId, int partitionKeyHash)
	{
		if (partitionKeyHash < 0 || partitionKeyHash > 200)
		{
			throw new ArgumentOutOfRangeException(string.Format("SPODataRetentionTableEntity:partitionKeyHash is out of range between 0 and %d", 200));
		}
		return $"{GetPartitionKeyPrefix(tenantId)}{partitionKeyHash}";
	}

	public static List<string> GetAllPartitionKeys(Guid tenantId)
	{
		List<string> list = new List<string>(200);
		for (int i = 0; i < 200; i++)
		{
			list.Add(GetPartitionKey(tenantId, i));
		}
		return list;
	}

	public int GetPartitionKeyHash()
	{
		string strKey = $"{SiteId}_{WebId}";
		return WstHash.GetHash(strKey, 200);
	}

	public override string GetPartitionKey()
	{
		return GetPartitionKey(base.TenantId, GetPartitionKeyHash());
	}

	public override string GetRowKey()
	{
		return $"{SiteId.ToString()}_{WebId.ToString()}_{base.UnifiedRuleId.ToString()}_{ComplianceAction}_{TagName}_{ItemUniqueId.ToString()}";
	}
}
