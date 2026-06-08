namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class FillInRoutingRecord : QueryRoutingRecord
{
	internal string SubstrateQueryId { get; set; }

	internal FillInRoutingRecord(string queryId, QueryType queryType)
		: base(queryId, queryType)
	{
	}
}
