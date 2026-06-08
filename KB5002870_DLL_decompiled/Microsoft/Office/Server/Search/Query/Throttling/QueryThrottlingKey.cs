using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingKey
{
	internal Guid TenantId { get; set; }

	internal List<QueryThrottlingTier> TierKeys { get; set; }

	public QueryThrottlingKey()
	{
		TenantId = QueryThrottlingConstants.GenericTenantId;
		TierKeys = new List<QueryThrottlingTier>();
	}

	internal void SetTier(QueryThrottlingTier tier)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TierKeys.Add(tier);
	}

	internal void SetAllTiers()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		foreach (QueryThrottlingTier value in Enum.GetValues(typeof(QueryThrottlingTier)))
		{
			TierKeys.Add(value);
		}
	}

	internal void SetTenantId(Guid tenantId)
	{
		TenantId = tenantId;
	}

	public override string ToString()
	{
		StringBuilder sbTier = new StringBuilder();
		TierKeys.ForEach(delegate(QueryThrottlingTier tier)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			sbTier.Append(tier);
		});
		return $"{TenantId},{sbTier.ToString()}";
	}
}
