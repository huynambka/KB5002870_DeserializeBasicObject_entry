namespace Microsoft.Office.Server.Search.Query.Throttling;

internal interface IQueryThrottlingCondition
{
	bool Matches(QueryThrottlingInputKey inputKey, long value, out bool exactMatch);
}
