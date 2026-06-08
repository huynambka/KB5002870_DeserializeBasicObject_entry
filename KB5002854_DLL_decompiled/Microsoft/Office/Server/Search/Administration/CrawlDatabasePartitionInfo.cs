namespace Microsoft.Office.Server.Search.Administration;

public sealed class CrawlDatabasePartitionInfo
{
	public CrawlDatabaseInfo Parent;

	public readonly int MasterPartitionID;

	public readonly int ID;

	public readonly string Name;

	public readonly string HostName;

	public readonly int DocumentCount;

	public static int CompareByRowCountDescending(CrawlDatabasePartitionInfo x, CrawlDatabasePartitionInfo y)
	{
		return y.DocumentCount - x.DocumentCount;
	}

	public CrawlDatabasePartitionInfo(int masterPartitionID, int partitionID, string partitionName, string hostName, int documentCount)
	{
		MasterPartitionID = masterPartitionID;
		ID = partitionID;
		Name = partitionName;
		HostName = hostName;
		DocumentCount = documentCount;
	}

	public CrawlDatabasePartitionInfo Clone()
	{
		return new CrawlDatabasePartitionInfo(MasterPartitionID, ID, Name, HostName, DocumentCount);
	}
}
