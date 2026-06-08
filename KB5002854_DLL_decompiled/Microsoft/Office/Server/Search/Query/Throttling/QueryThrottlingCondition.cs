using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingCondition<TInputKey> : IQueryThrottlingCondition where TInputKey : QueryThrottlingInputKey
{
	public TInputKey Key { get; protected set; }

	public long Threshold { get; protected set; }

	internal QueryThrottlingCondition(TInputKey key, long threshold)
	{
		Key = key;
		Threshold = threshold;
	}

	public bool Matches(QueryThrottlingInputKey inputKey, long value, out bool exactMatch)
	{
		exactMatch = false;
		TInputKey key = Key;
		if (key.Matches(inputKey, out var wildcardMatch))
		{
			if (!wildcardMatch)
			{
				exactMatch = true;
			}
			if (value >= Threshold)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1439327u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Condition key;threshold [{0}] matches key;threshold [{1};{2}]. ExactMatch={3}", ToString(), inputKey.ToString(), value, exactMatch);
				}
				return true;
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439328u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Condition key;threshold [{0}] does not match key;threshold [{1};{2}]. ExactMatch={3}", ToString(), inputKey.ToString(), value, wildcardMatch);
		}
		return false;
	}

	public override string ToString()
	{
		string arg;
		if (Key != null)
		{
			TInputKey key = Key;
			arg = key.ToString();
		}
		else
		{
			arg = string.Empty;
		}
		return $"{arg},{Threshold}";
	}
}
