using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.Collections;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class VictimPartitionCursor
{
	private PriorityQueue<CrawlDatabasePartitionInfo> partitionQueue;

	private List<CrawlDatabaseInfo> crawlDatabases;

	public VictimPartitionCursor(List<CrawlDatabaseInfo> crawlDatabases)
	{
		partitionQueue = new PriorityQueue<CrawlDatabasePartitionInfo>((IComparer<CrawlDatabasePartitionInfo>)new PartitionMoveOrderComparer());
		this.crawlDatabases = crawlDatabases;
		foreach (CrawlDatabaseInfo crawlDatabase in this.crawlDatabases)
		{
			foreach (CrawlDatabasePartitionInfo partition in crawlDatabase.Partitions)
			{
				partitionQueue.Add(partition);
			}
		}
	}

	public bool HasNext()
	{
		if (partitionQueue.Count == 0)
		{
			return false;
		}
		return true;
	}

	public CrawlDatabasePartitionInfo Peek()
	{
		return partitionQueue.Peek();
	}

	public CrawlDatabasePartitionInfo Pop()
	{
		CrawlDatabasePartitionInfo crawlDatabasePartitionInfo = partitionQueue.Pop();
		crawlDatabasePartitionInfo.Parent.RemovePartition(crawlDatabasePartitionInfo);
		partitionQueue.Update();
		return crawlDatabasePartitionInfo;
	}

	public void Skip()
	{
		partitionQueue.Pop();
	}
}
