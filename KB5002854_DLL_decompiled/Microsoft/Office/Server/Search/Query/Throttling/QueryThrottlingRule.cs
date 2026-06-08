namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingRule : IQueryThrottlingRule
{
	public IQueryThrottlingCondition Condition { get; protected set; }

	public QueryThrottlingAction Action { get; protected set; }

	public QueryThrottlingRule(IQueryThrottlingCondition condition, QueryThrottlingAction action)
	{
		Condition = condition;
		Action = action;
	}

	public QueryThrottlingKey ApplyRule(QueryThrottlingInputKey key, long value, out bool throttleDecision)
	{
		QueryThrottlingKey result = null;
		throttleDecision = Condition.Matches(key, value, out var exactMatch);
		if (throttleDecision || exactMatch)
		{
			result = key.GetThrottlingKey(Action);
		}
		return result;
	}
}
