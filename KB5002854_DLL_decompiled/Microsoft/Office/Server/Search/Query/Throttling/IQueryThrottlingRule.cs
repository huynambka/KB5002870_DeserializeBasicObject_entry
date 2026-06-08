namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingRule
{
	IQueryThrottlingCondition Condition { get; }

	QueryThrottlingAction Action { get; }

	QueryThrottlingKey ApplyRule(QueryThrottlingInputKey key, long value, out bool throttleDecision);
}
