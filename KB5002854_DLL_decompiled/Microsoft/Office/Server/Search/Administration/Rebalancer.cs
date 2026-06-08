using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class Rebalancer
{
	private SearchServiceApplication ssa;

	private RebalancerConfiguration config;

	public Rebalancer(SearchServiceApplication ssa, RebalancerConfiguration config)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ssa;
		if (config == null)
		{
			throw new ArgumentNullException("config");
		}
		this.config = config;
	}

	public bool CrawlStoresAreUnbalanced(List<CrawlDatabaseInfo> crawlDatabases)
	{
		double standardDeviation = GetStandardDeviation(crawlDatabases);
		if (standardDeviation > (double)config.StandardDeviationImbalanceThreshold)
		{
			return true;
		}
		return false;
	}

	public List<PartitionMove> Rebalance(List<CrawlDatabaseInfo> crawlDatabases)
	{
		VictimPartitionCursor victimPartitionCursor = new VictimPartitionCursor(crawlDatabases);
		DatabaseSizeComparer databaseSizeComparer = new DatabaseSizeComparer(DatabaseSizeComparer.SortOrder.Ascending);
		PriorityQueue<CrawlDatabaseInfo> val = new PriorityQueue<CrawlDatabaseInfo>((IComparer<CrawlDatabaseInfo>)databaseSizeComparer);
		foreach (CrawlDatabaseInfo crawlDatabase in crawlDatabases)
		{
			val.Add(crawlDatabase);
		}
		int num = 0;
		List<PartitionMove> list = new List<PartitionMove>();
		while (CrawlStoresAreUnbalanced(crawlDatabases) && victimPartitionCursor.HasNext())
		{
			CrawlDatabasePartitionInfo crawlDatabasePartitionInfo = victimPartitionCursor.Peek();
			CrawlDatabaseInfo crawlDatabaseInfo = val.Peek();
			if (config.MaxPartitionsToMoveOnRebalancing != RebalancerConfiguration.AllPartitionsToMoveOnRebalancing && num >= config.MaxPartitionsToMoveOnRebalancing)
			{
				ULS.SendTraceTag(1664907u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Rebalancer: Number of partitions to be moved {0} was reached.", config.MaxPartitionsToMoveOnRebalancing);
				break;
			}
			if (config.MaxNumberOfDocsInPartitionToRebalance != RebalancerConfiguration.NoLimitOnMaxNumberOfDocsInPartitionToRebalance && crawlDatabasePartitionInfo.DocumentCount > config.MaxNumberOfDocsInPartitionToRebalance)
			{
				ULS.SendTraceTag(9236504u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Rebalancer: Encountered partition with number of documents {0} > MaxNumberOfDocsInPartitionToRebalance {1} ", crawlDatabasePartitionInfo.DocumentCount, config.MaxNumberOfDocsInPartitionToRebalance);
				victimPartitionCursor.Skip();
				continue;
			}
			if (!ShouldMove(crawlDatabasePartitionInfo, crawlDatabaseInfo, crawlDatabases))
			{
				victimPartitionCursor.Skip();
				continue;
			}
			PartitionMove partitionMove = new PartitionMove(((SPPersistedObject)ssa).Id, crawlDatabasePartitionInfo.ID, crawlDatabasePartitionInfo.DocumentCount, crawlDatabasePartitionInfo.Parent.ID, crawlDatabaseInfo.ID);
			int seconds = (int)((double)crawlDatabasePartitionInfo.DocumentCount / (double)config.EstimatedDocumentMovesPerSecond);
			partitionMove.CurrentWorkItemStatus.TimeToCompletion = new TimeSpan(0, 0, seconds);
			list.Add(partitionMove);
			num++;
			ULS.SendTraceTag(9236505u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Rebalancer: Partition selected for rebalancing: partitionId {0}, document count {1}, databaseId {2}", crawlDatabasePartitionInfo.ID, crawlDatabasePartitionInfo.DocumentCount, crawlDatabaseInfo.ID);
			crawlDatabasePartitionInfo = victimPartitionCursor.Pop();
			crawlDatabaseInfo.AddPartition(crawlDatabasePartitionInfo);
			val.Update();
		}
		return list;
	}

	public List<PartitionMove> Delete(List<CrawlDatabaseInfo> crawlDatabases, List<Guid> deletedDatabaseIDs, bool rebalanceAfterDelete)
	{
		List<CrawlDatabaseInfo> list = new List<CrawlDatabaseInfo>();
		foreach (CrawlDatabaseInfo crawlDatabase in crawlDatabases)
		{
			foreach (Guid deletedDatabaseID in deletedDatabaseIDs)
			{
				if (crawlDatabase.ID == deletedDatabaseID)
				{
					list.Add(crawlDatabase);
				}
			}
		}
		foreach (CrawlDatabaseInfo item2 in list)
		{
			crawlDatabases.Remove(item2);
		}
		if (crawlDatabases.Count == 0)
		{
			ULS.SendTraceTag(9236506u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Rebalancer.Delete:  Tried to delete all crawl databases.  Returning an empty list of partition moves.");
			return new List<PartitionMove>();
		}
		VictimPartitionCursor victimPartitionCursor = new VictimPartitionCursor(list);
		DatabaseSizeComparer databaseSizeComparer = new DatabaseSizeComparer(DatabaseSizeComparer.SortOrder.Ascending);
		PriorityQueue<CrawlDatabaseInfo> val = new PriorityQueue<CrawlDatabaseInfo>((IComparer<CrawlDatabaseInfo>)databaseSizeComparer);
		foreach (CrawlDatabaseInfo crawlDatabase2 in crawlDatabases)
		{
			val.Add(crawlDatabase2);
		}
		List<PartitionMove> list2 = new List<PartitionMove>();
		while (victimPartitionCursor.HasNext())
		{
			CrawlDatabasePartitionInfo crawlDatabasePartitionInfo = victimPartitionCursor.Peek();
			CrawlDatabaseInfo crawlDatabaseInfo = val.Peek();
			PartitionMove item = new PartitionMove(((SPPersistedObject)ssa).Id, crawlDatabasePartitionInfo.ID, crawlDatabasePartitionInfo.DocumentCount, crawlDatabasePartitionInfo.Parent.ID, crawlDatabaseInfo.ID);
			list2.Add(item);
			crawlDatabasePartitionInfo = victimPartitionCursor.Pop();
			crawlDatabaseInfo.AddPartition(crawlDatabasePartitionInfo);
			val.Update();
		}
		if (!rebalanceAfterDelete)
		{
			return list2;
		}
		List<PartitionMove> second = Rebalance(crawlDatabases);
		return CollapseMoveLists(list2, second);
	}

	private bool ShouldMove(CrawlDatabasePartitionInfo partition, CrawlDatabaseInfo destination, List<CrawlDatabaseInfo> crawlDatabases)
	{
		if (partition.Parent.ID == destination.ID)
		{
			return false;
		}
		double standardDeviation = GetStandardDeviation(crawlDatabases);
		CrawlDatabaseInfo parent = partition.Parent;
		parent.RemovePartition(partition);
		destination.AddPartition(partition);
		double standardDeviation2 = GetStandardDeviation(crawlDatabases);
		destination.RemovePartition(partition);
		parent.AddPartition(partition);
		double num = standardDeviation - standardDeviation2;
		return num >= (double)config.MinimumDecreaseInStandardDeviation;
	}

	private double GetStandardDeviation(List<CrawlDatabaseInfo> crawlDatabases)
	{
		int num = 0;
		foreach (CrawlDatabaseInfo crawlDatabase in crawlDatabases)
		{
			num += crawlDatabase.DocumentCount;
		}
		double num2 = (double)num / (double)crawlDatabases.Count;
		double num3 = 0.0;
		foreach (CrawlDatabaseInfo crawlDatabase2 in crawlDatabases)
		{
			double x = (double)crawlDatabase2.DocumentCount - num2;
			num3 += Math.Pow(x, 2.0);
		}
		return Math.Sqrt(num3 / (double)crawlDatabases.Count);
	}

	private List<PartitionMove> CollapseMoveLists(List<PartitionMove> first, List<PartitionMove> second)
	{
		List<PartitionMove> list = new List<PartitionMove>();
		foreach (PartitionMove item2 in first)
		{
			list.Add(item2);
		}
		foreach (PartitionMove item3 in second)
		{
			bool flag = false;
			foreach (PartitionMove item4 in list)
			{
				if (item4.PartitionID == item3.PartitionID)
				{
					PartitionMove item = new PartitionMove(item4.SSAID, item4.PartitionID, item4.DocumentCount, item4.SourceDatabaseID, item3.DestinationDatabaseID);
					list.Remove(item4);
					list.Add(item);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(item3);
			}
		}
		return list;
	}
}
