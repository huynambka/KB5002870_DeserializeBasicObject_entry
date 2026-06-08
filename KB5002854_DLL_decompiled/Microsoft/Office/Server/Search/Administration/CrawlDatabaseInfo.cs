using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

public sealed class CrawlDatabaseInfo
{
	public readonly Guid ID;

	public readonly string Name;

	private int documentCount;

	private List<CrawlDatabasePartitionInfo> partitions;

	public int DocumentCount => documentCount;

	public List<CrawlDatabasePartitionInfo> Partitions => partitions;

	public static int CompareByRowCountDescending(CrawlDatabaseInfo x, CrawlDatabaseInfo y)
	{
		return y.DocumentCount - x.DocumentCount;
	}

	public CrawlDatabaseInfo(Guid crawlDatabaseID, string crawlDatabaseName)
	{
		ID = crawlDatabaseID;
		Name = crawlDatabaseName;
		documentCount = 0;
		partitions = new List<CrawlDatabasePartitionInfo>();
	}

	public CrawlDatabaseInfo Clone()
	{
		CrawlDatabaseInfo crawlDatabaseInfo = new CrawlDatabaseInfo(ID, Name);
		foreach (CrawlDatabasePartitionInfo partition2 in Partitions)
		{
			CrawlDatabasePartitionInfo partition = partition2.Clone();
			crawlDatabaseInfo.AddPartition(partition);
		}
		return crawlDatabaseInfo;
	}

	public void AddPartition(CrawlDatabasePartitionInfo partition)
	{
		if (partition.Parent != null)
		{
			partition.Parent.RemovePartition(partition);
		}
		partition.Parent = this;
		partitions.Add(partition);
		documentCount += partition.DocumentCount;
	}

	public void RemovePartition(CrawlDatabasePartitionInfo partition)
	{
		partition.Parent = null;
		partitions.Remove(partition);
		documentCount -= partition.DocumentCount;
	}

	public List<CrawlDatabasePartitionInfo> RemoveAllPartitions()
	{
		List<CrawlDatabasePartitionInfo> list = new List<CrawlDatabasePartitionInfo>();
		foreach (CrawlDatabasePartitionInfo partition in partitions)
		{
			list.Add(partition);
		}
		foreach (CrawlDatabasePartitionInfo item in list)
		{
			partitions.Remove(item);
		}
		return list;
	}
}
