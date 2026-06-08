namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedQueryTagDataBuffer : DataBuffer
{
	public QueryTags Tags = new QueryTags();

	public int NumQueries;
}
