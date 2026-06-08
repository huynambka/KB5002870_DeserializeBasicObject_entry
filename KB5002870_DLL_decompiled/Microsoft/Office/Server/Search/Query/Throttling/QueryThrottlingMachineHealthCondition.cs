namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingMachineHealthCondition : QueryThrottlingCondition<QueryThrottlingInputMachineStateKey>
{
	internal QueryThrottlingMachineHealthCondition(long threshold)
		: base(new QueryThrottlingInputMachineStateKey(), threshold)
	{
	}
}
