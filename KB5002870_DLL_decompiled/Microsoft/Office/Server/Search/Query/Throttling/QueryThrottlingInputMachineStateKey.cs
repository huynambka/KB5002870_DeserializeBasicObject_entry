using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingInputMachineStateKey : QueryThrottlingInputKey
{
	internal ThrottlingSubKey<string> MachineName { get; set; }

	public QueryThrottlingInputMachineStateKey()
	{
		MachineName = new ThrottlingSubKey<string>();
	}

	public QueryThrottlingInputMachineStateKey(string machineName)
	{
		MachineName = new ThrottlingSubKey<string>(machineName ?? string.Empty);
	}

	public override bool Matches(QueryThrottlingInputKey other, out bool wildcardMatch)
	{
		wildcardMatch = true;
		if (!(other is QueryThrottlingInputMachineStateKey queryThrottlingInputMachineStateKey))
		{
			return false;
		}
		if (!MachineName.All && !queryThrottlingInputMachineStateKey.MachineName.All)
		{
			if (MachineName.Value != null && queryThrottlingInputMachineStateKey.MachineName.Value != null)
			{
				return MachineName.Value.Equals(queryThrottlingInputMachineStateKey.MachineName.Value, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	public override QueryThrottlingKey GetThrottlingKey(QueryThrottlingAction action)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		QueryThrottlingKey queryThrottlingKey = new QueryThrottlingKey();
		switch (action.TenantAction)
		{
		case QueryThrottlingAction.ActionType.All:
			queryThrottlingKey.SetTenantId(Guid.Empty);
			break;
		case QueryThrottlingAction.ActionType.Specified:
			queryThrottlingKey.SetTenantId(action.TenantId);
			break;
		default:
			ULS.SendTraceTag(1439374u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Invalid tenant action type {0} for QueryThrottlingInputMachineStateKey", action.TenantAction);
			break;
		}
		switch (action.TierAction)
		{
		case QueryThrottlingAction.ActionType.All:
			queryThrottlingKey.SetAllTiers();
			break;
		case QueryThrottlingAction.ActionType.Specified:
			queryThrottlingKey.SetTier(action.Tier);
			break;
		default:
			ULS.SendTraceTag(1439375u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.High, "Invalid client action type {0} for QueryThrottlingInputMachineStateKey", action.TierAction);
			break;
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439376u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Throttling key is [{0}]", queryThrottlingKey.ToString());
		}
		return queryThrottlingKey;
	}

	public override int GetHashCode()
	{
		return MachineName.GetHashCode();
	}

	public override bool Equals(QueryThrottlingInputKey other)
	{
		if (!(other is QueryThrottlingInputMachineStateKey queryThrottlingInputMachineStateKey))
		{
			return false;
		}
		if (MachineName.All != queryThrottlingInputMachineStateKey.MachineName.All)
		{
			if (MachineName.Value != null && queryThrottlingInputMachineStateKey.MachineName.Value != null)
			{
				return MachineName.Value.Equals(queryThrottlingInputMachineStateKey.MachineName.Value, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return $"All-{MachineName.All.ToString()};{MachineName.Value ?? string.Empty}";
	}

	public override QueryThrottlingInputKeyDiagnostics ToDiagnosticsCounter(ThrottlingGateType gateType)
	{
		QueryThrottlingInputKeyDiagnostics queryThrottlingInputKeyDiagnostics = new QueryThrottlingInputKeyDiagnostics();
		queryThrottlingInputKeyDiagnostics.TenantId = Guid.Empty;
		queryThrottlingInputKeyDiagnostics.KeyString = $"{gateType.ToString()}:{(MachineName.All ? string.Empty : MachineName.Value)}";
		return queryThrottlingInputKeyDiagnostics;
	}
}
