using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingAction
{
	public enum ActionType
	{
		Same,
		All,
		Specified
	}

	internal ActionType TenantAction { get; set; }

	internal ActionType TierAction { get; set; }

	internal Guid TenantId { get; set; }

	internal QueryThrottlingTier Tier { get; set; }

	internal QueryThrottlingAction(Guid tenantId, QueryThrottlingTier tier)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		TenantAction = ActionType.Specified;
		TierAction = ActionType.Specified;
		TenantId = tenantId;
		Tier = tier;
	}

	internal QueryThrottlingAction(ActionType tenantAction, ActionType tierAction, Guid? tenantId = null, QueryThrottlingTier? tier = null)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		TenantAction = tenantAction;
		TierAction = tierAction;
		if (tenantId.HasValue)
		{
			TenantId = tenantId.Value;
		}
		else if (tenantAction == ActionType.Specified)
		{
			ULS.SendTraceTag(1439299u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Tenant action type is Specified, but no tenant was specified. Setting action type to All");
			TenantAction = ActionType.All;
		}
		if (tier.HasValue)
		{
			Tier = tier.Value;
		}
		else if (tierAction == ActionType.Specified)
		{
			ULS.SendTraceTag(1439300u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Unexpected, "Tier action type is Specified, but no tier was specified");
			TierAction = ActionType.All;
		}
	}

	public override string ToString()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		return $"{TenantAction.ToString()}-{TenantId.ToString()};{TierAction.ToString()}-{((object)Tier).ToString()}";
	}
}
