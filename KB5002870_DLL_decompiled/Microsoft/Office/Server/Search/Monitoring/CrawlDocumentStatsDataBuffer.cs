namespace Microsoft.Office.Server.Search.Monitoring;

internal class CrawlDocumentStatsDataBuffer : DataBuffer
{
	public int CrawlComponentId;

	public int CrawlId;

	public int ContentSourceId;

	public int IsHighPriority;

	public long NumDocuments;

	public long RepositoryTime;

	public long ProtocolHandlerTime;

	public long Filtering;

	public long CTSTime;

	public long SQLTime;

	public long GathererTime;

	public long TimeSpentInLinksTable;

	public long TimeSpentInQueue;

	public int ActionAddModify;

	public int ActionDelete;

	public int ActionSecurityOnly;

	public int ActionNoIndex;

	public int ActionNotModified;

	public int ActionSingleThreadedFD;

	public int ActionError;

	public int ActionRetry;

	public int ActionAnchor;

	public string ApplicationName;

	public string ContentSourceName;

	public long ThreadWaitingTime;

	public long DiscoveryTime;

	public long DiscoveryTimesCount;

	public long NumGetRequests;

	public long NumPostRequests;

	public long CTSTimeFromContentPipeline;

	public long IndexerTimeFromContentPipeline;

	public long SPOTime;

	public long HybridParserTime;

	public long TimeWaitingForRobotThread;

	public long TimeInCompletedQueue;

	public int[] FreshnessBucketValues;

	public CrawlDocumentStatsDataBuffer()
	{
		FreshnessBucketValues = new int[17];
	}
}
