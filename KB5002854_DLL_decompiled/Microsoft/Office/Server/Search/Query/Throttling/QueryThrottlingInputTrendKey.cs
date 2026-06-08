using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingInputTrendKey : QueryThrottlingInputKey
{
	internal ThrottlingSubKey<Guid> TenantKey { get; set; }

	internal ThrottlingSubKey<QueryThrottlingTier> TierKey { get; set; }

	public QueryThrottlingInputTrendKey()
	{
		TenantKey = new ThrottlingSubKey<Guid>();
		TierKey = new ThrottlingSubKey<QueryThrottlingTier>();
	}

	public QueryThrottlingInputTrendKey(Guid tenantId)
	{
		TenantKey = new ThrottlingSubKey<Guid>(tenantId);
		TierKey = new ThrottlingSubKey<QueryThrottlingTier>();
	}

	public QueryThrottlingInputTrendKey(QueryThrottlingTier tier)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TenantKey = new ThrottlingSubKey<Guid>();
		TierKey = new ThrottlingSubKey<QueryThrottlingTier>(tier);
	}

	public QueryThrottlingInputTrendKey(Guid tenantId, QueryThrottlingTier tier)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TenantKey = new ThrottlingSubKey<Guid>(tenantId);
		TierKey = new ThrottlingSubKey<QueryThrottlingTier>(tier);
	}

	public override bool Matches(QueryThrottlingInputKey other, out bool wildcardMatch)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		wildcardMatch = true;
		if (!(other is QueryThrottlingInputTrendKey queryThrottlingInputTrendKey))
		{
			return false;
		}
		wildcardMatch = TenantKey.All || TierKey.All || queryThrottlingInputTrendKey.TenantKey.All || queryThrottlingInputTrendKey.TierKey.All;
		if (TenantKey.All || queryThrottlingInputTrendKey.TenantKey.All || TenantKey.Value.Equals(queryThrottlingInputTrendKey.TenantKey.Value))
		{
			if (!TierKey.All && !queryThrottlingInputTrendKey.TierKey.All)
			{
				return ((object)TierKey.Value).Equals((object)queryThrottlingInputTrendKey.TierKey.Value);
			}
			return true;
		}
		return false;
	}

	public override QueryThrottlingKey GetThrottlingKey(QueryThrottlingAction action)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		QueryThrottlingKey queryThrottlingKey = new QueryThrottlingKey();
		switch (action.TenantAction)
		{
		case QueryThrottlingAction.ActionType.Same:
			queryThrottlingKey.SetTenantId(TenantKey.Value);
			break;
		case QueryThrottlingAction.ActionType.All:
			queryThrottlingKey.SetTenantId(QueryThrottlingConstants.GenericTenantId);
			break;
		case QueryThrottlingAction.ActionType.Specified:
			queryThrottlingKey.SetTenantId(action.TenantId);
			break;
		default:
			ULS.SendTraceTag(1439371u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Invalid tenant action type {0}", action.TenantAction);
			break;
		}
		switch (action.TierAction)
		{
		case QueryThrottlingAction.ActionType.Same:
			queryThrottlingKey.SetTier(TierKey.Value);
			break;
		case QueryThrottlingAction.ActionType.All:
			queryThrottlingKey.SetAllTiers();
			break;
		case QueryThrottlingAction.ActionType.Specified:
			queryThrottlingKey.SetTier(action.Tier);
			break;
		default:
			ULS.SendTraceTag(1439372u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Invalid client action type {0}", action.TierAction);
			break;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1439373u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.Verbose, "Throttling key is [{0}]", queryThrottlingKey.ToString());
		}
		return queryThrottlingKey;
	}

	public override int GetHashCode()
	{
		return TenantKey.GetHashCode() ^ TierKey.GetHashCode();
	}

	public override bool Equals(QueryThrottlingInputKey other)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!(other is QueryThrottlingInputTrendKey queryThrottlingInputTrendKey))
		{
			return false;
		}
		if (TenantKey.All == queryThrottlingInputTrendKey.TenantKey.All && TenantKey.Value.Equals(queryThrottlingInputTrendKey.TenantKey.Value) && TierKey.All == queryThrottlingInputTrendKey.TierKey.All)
		{
			return ((object)TierKey.Value).Equals((object)queryThrottlingInputTrendKey.TierKey.Value);
		}
		return false;
	}

	public override string ToString()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		return $"All-{TenantKey.All}:{TenantKey.Value.ToString()},All-{TierKey.All}:{((object)TierKey.Value).ToString()}";
	}

	public override QueryThrottlingInputKeyDiagnostics ToDiagnosticsCounter(ThrottlingGateType gateType)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		QueryThrottlingInputKeyDiagnostics queryThrottlingInputKeyDiagnostics = new QueryThrottlingInputKeyDiagnostics();
		queryThrottlingInputKeyDiagnostics.TenantId = (TenantKey.All ? Guid.Empty : TenantKey.Value);
		queryThrottlingInputKeyDiagnostics.KeyString = $"{gateType.ToString()}:{(TierKey.All ? string.Empty : ((object)TierKey.Value).ToString())}";
		return queryThrottlingInputKeyDiagnostics;
	}
}
