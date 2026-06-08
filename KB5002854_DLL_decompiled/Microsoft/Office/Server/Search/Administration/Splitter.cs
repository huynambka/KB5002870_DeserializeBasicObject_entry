using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class Splitter
{
	public static readonly string SplitThresholdPropertyName = "CrawlPartitionSplitThreshold";

	public static readonly int DefaultSplitThreshold = 10000000;

	public static readonly int MaxNumberOfSubpartitions = 256;

	private SearchServiceApplication ssa;

	private int splitThreshold;

	public Splitter(SearchServiceApplication ssa, int splitThreshold)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		this.ssa = ssa;
		this.splitThreshold = splitThreshold;
	}

	public Dictionary<int, List<PartitionSplitState>> GetPartitionSplits(List<CrawlDatabaseInfo> crawlDatabases)
	{
		Dictionary<int, List<CrawlDatabasePartitionInfo>> dictionary = new Dictionary<int, List<CrawlDatabasePartitionInfo>>();
		foreach (CrawlDatabaseInfo crawlDatabase in crawlDatabases)
		{
			foreach (CrawlDatabasePartitionInfo partition in crawlDatabase.Partitions)
			{
				if (!dictionary.ContainsKey(partition.MasterPartitionID))
				{
					dictionary.Add(partition.MasterPartitionID, new List<CrawlDatabasePartitionInfo>());
				}
				dictionary[partition.MasterPartitionID].Add(partition);
			}
		}
		Dictionary<int, List<PartitionSplitState>> dictionary2 = new Dictionary<int, List<PartitionSplitState>>();
		foreach (KeyValuePair<int, List<CrawlDatabasePartitionInfo>> item2 in dictionary)
		{
			int key = item2.Key;
			List<CrawlDatabasePartitionInfo> value = item2.Value;
			bool flag = true;
			foreach (CrawlDatabasePartitionInfo item3 in value)
			{
				if (item3.DocumentCount > splitThreshold)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			int num = value.Count * 2;
			if (num > MaxNumberOfSubpartitions)
			{
				ULS.SendTraceTag(921751u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "PartitionSplitJobDefinition.Execute: Maximum number of partitions reached for master partition {0}.  Desired number of partitions:  {1}.  Not splitting this master partition.", key, num);
				continue;
			}
			dictionary2.Add(key, new List<PartitionSplitState>());
			int count = value.Count;
			foreach (CrawlDatabasePartitionInfo item4 in value)
			{
				int newPartitionID = item4.ID + MaxNumberOfSubpartitions / num;
				PartitionSplitState item = new PartitionSplitState(((SPPersistedObject)ssa).Id, item4.Parent.ID, key, item4.ID, newPartitionID, count, splitComplete: false);
				dictionary2[key].Add(item);
			}
		}
		return dictionary2;
	}
}
