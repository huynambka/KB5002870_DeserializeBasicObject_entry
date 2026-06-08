namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlProgressDataBuffer : DataBuffer
{
	public string DBComponent;

	public int DocCount;

	public int DocCountIncludingPendingDeletes;

	public int LinksToBeProcessed;

	public int TransactionsQueued;

	public int ContinuousCrawl1DocsInQueue;

	public int ContinuousCrawl2DocsInQueue;
}
