namespace Microsoft.Office.Server.Search.Monitoring;

internal class AggregatedFeedRateDataBuffer : DataBuffer
{
	public string FlowName;

	public long Upserts;

	public long FailedUpserts;

	public long Deletes;

	public long FailedDeletes;

	public long PartialUpdates;

	public long FailedPartialUpdates;
}
