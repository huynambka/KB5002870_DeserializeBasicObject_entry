namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingLatencyTrendGate : QueryThrottlingTrendGate
{
	public QueryThrottlingLatencyTrendGate(QueryThrottlingComponent throttlingComponent, ThrottlingGateType type)
		: base(throttlingComponent, type)
	{
	}

	protected override void CreateAggregator()
	{
		m_aggregator = new QueryThrottlingLatencyTrendAggregator(this);
	}
}
