namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingLoadTrendGate : QueryThrottlingTrendGate
{
	public QueryThrottlingLoadTrendGate(QueryThrottlingComponent throttlingComponent, ThrottlingGateType type)
		: base(throttlingComponent, type)
	{
	}

	protected override void CreateAggregator()
	{
		m_aggregator = new QueryThrottlingLoadTrendAggregator(this);
	}
}
