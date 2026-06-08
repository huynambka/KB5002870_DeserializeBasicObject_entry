namespace Microsoft.Office.Server.Search.Query.Throttling;

internal abstract class QueryThrottlingTrendGate : QueryThrottlingGate<QueryThrottlingInputTrendKey>
{
	public QueryThrottlingTrendGate(QueryThrottlingComponent throttlingComponent, ThrottlingGateType type)
		: base(throttlingComponent, type)
	{
	}
}
