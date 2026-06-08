using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class CachedPartitioningBucketForBackEndServerAndDatabase
{
	internal enum PartitioningNode
	{
		BackEndServer,
		Database
	}

	private List<SPServer> m_ListBackEndServersWithPartitionBucket;

	private List<SPContentDatabase> m_ListDatabasesWithPartitionBucket;

	private int m_PartitionBucketCacheMaxDuration = 30;

	private DateTime m_cacheDateUtc;

	private int m_partitioningConstant;

	private object m_mappinglockObject;

	internal List<SPServer> ListBackEndServersWithPartitionBucket
	{
		get
		{
			if (m_ListBackEndServersWithPartitionBucket == null || DateTime.UtcNow.Subtract(m_cacheDateUtc).TotalMinutes > (double)m_PartitionBucketCacheMaxDuration)
			{
				Refresh();
			}
			return m_ListBackEndServersWithPartitionBucket;
		}
	}

	internal List<SPContentDatabase> ListDatabasesWithPartitionBucket
	{
		get
		{
			if (m_ListDatabasesWithPartitionBucket == null || DateTime.UtcNow.Subtract(m_cacheDateUtc).TotalMinutes > (double)m_PartitionBucketCacheMaxDuration)
			{
				Refresh();
			}
			return m_ListDatabasesWithPartitionBucket;
		}
	}

	internal CachedPartitioningBucketForBackEndServerAndDatabase()
	{
		try
		{
			m_PartitionBucketCacheMaxDuration = SPFarm.LocalOrThrow.TimerService.DatabaseAndTimerJobPartitioningCacheDurationInMins;
			m_mappinglockObject = new object();
			Refresh();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484803u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase::ctr] Failed to initialize constructor.  Exception Details [{0}]", ex.ToString());
		}
	}

	internal void Refresh()
	{
		try
		{
			SPTimerService timerService = SPFarm.LocalOrThrow.TimerService;
			List<SPServer> backEndServerListRunningOnFarm = timerService.GetBackEndServerListRunningOnFarm();
			List<SPContentDatabase> contentDatabaseListRunningOnFarm = timerService.GetContentDatabaseListRunningOnFarm();
			m_partitioningConstant = timerService.DatabaseAndTimerJobPartitioningConstant;
			if (backEndServerListRunningOnFarm == null || contentDatabaseListRunningOnFarm == null || m_partitioningConstant <= 0)
			{
				return;
			}
			try
			{
				lock (m_mappinglockObject)
				{
					m_ListBackEndServersWithPartitionBucket = MapBackEndServersToPartitionBuckets(backEndServerListRunningOnFarm, m_partitioningConstant);
					m_ListDatabasesWithPartitionBucket = MapDatabaseToPartitionBuckets(contentDatabaseListRunningOnFarm, m_partitioningConstant);
					m_cacheDateUtc = DateTime.UtcNow;
					ULS.SendTraceTag(35484804u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase] Refresh of Partitioning bucket completed! Update Cache Time to [{0}]", DateTime.UtcNow);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484805u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.Refresh]: Reusing old mappings. Failed to acquire Lock prior to update BACKEND and DB SERVERS Partitioning Buckets! Exception: [{0}].", ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(35484806u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.Refresh]: Exception Hit!: [{0}].", ex2.ToString());
		}
	}

	internal bool IsCacheExpired()
	{
		if (m_ListBackEndServersWithPartitionBucket == null || m_ListDatabasesWithPartitionBucket == null || DateTime.UtcNow.Subtract(m_cacheDateUtc).TotalMinutes > (double)m_PartitionBucketCacheMaxDuration)
		{
			return true;
		}
		return false;
	}

	private List<SPServer> MapBackEndServersToPartitionBuckets(List<SPServer> serverList, int partitioningConstant)
	{
		List<SPServer> list = new List<SPServer>();
		List<SPServer> list2 = SortBackEndServers(serverList);
		int num = 0;
		foreach (SPServer item in list2)
		{
			try
			{
				SPTimerServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPTimerServiceInstance>();
				if (value != null && value.Status == SPObjectStatus.Online && value.AllowContentDatabaseJobs)
				{
					item.PartitionBucketId = num + DateTime.UtcNow.Hour % 12;
					list.Add(item);
					num++;
					if (num >= partitioningConstant)
					{
						num = 0;
					}
				}
			}
			catch
			{
			}
		}
		ULS.SendTraceTag(35484807u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.MapDatabaseToPartitionBuckets]: Mapped a total of [{0}] BackEnd Servers into the partitioning bucket", list.Count);
		return list;
	}

	internal List<SPContentDatabase> MapDatabaseToPartitionBuckets(List<SPContentDatabase> databaseList, int partitioningConstant)
	{
		List<SPContentDatabase> list = new List<SPContentDatabase>();
		List<SPContentDatabase> list2 = SortDatabases(databaseList);
		int num = 0;
		foreach (SPContentDatabase item in list2)
		{
			item.PartitionBucketId = num;
			list.Add(item);
			num++;
			if (num >= partitioningConstant)
			{
				num = 0;
			}
		}
		ULS.SendTraceTag(35484808u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.MapDatabaseToPartitionBuckets]: Mapped a total of [{0}] DATABASES into the partitioning bucket", list.Count);
		return list;
	}

	internal int GetPartitioningBucketId(int hashCode, PartitioningNode partitioningNode)
	{
		int num = -1;
		try
		{
			if (IsCacheExpired())
			{
				Refresh();
			}
			switch (partitioningNode)
			{
			case PartitioningNode.BackEndServer:
				lock (m_ListBackEndServersWithPartitionBucket)
				{
					foreach (SPServer item in m_ListBackEndServersWithPartitionBucket)
					{
						int num3 = Math.Abs(item.Id.GetHashCode());
						if (num3 == Math.Abs(hashCode))
						{
							num = item.PartitionBucketId;
							ULS.SendTraceTag(35484809u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: FOUND *BACKEND SERVER* PartitiongingBucket=[{2}] for ServerId=[{0}]; ServerName=[{1}];", item.Id, item.Name, item.PartitionBucketId);
							break;
						}
					}
				}
				break;
			case PartitioningNode.Database:
				lock (m_ListDatabasesWithPartitionBucket)
				{
					foreach (SPContentDatabase item2 in m_ListDatabasesWithPartitionBucket)
					{
						int num2 = Math.Abs(item2.Id.GetHashCode());
						if (num2 == hashCode)
						{
							num = item2.PartitionBucketId;
							ULS.SendTraceTag(35484810u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: FOUND *DATABASE* PartitiongingBucket=[{2}]for DB Id=[{0}]; DBName=[{1}];", item2.Id, item2.Name, item2.PartitionBucketId);
							break;
						}
					}
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484811u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]:Failed to acquire lock when reading PartitiongingBucket for Hascode=[{0}]; PartitioningNode [{1}]; Exception: [{2}]", hashCode, partitioningNode, ex.ToString());
		}
		if (num < 0)
		{
			ULS.SendTraceTag(35484812u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: NOT FOUND Hascode=[{0}] from Partitioning Bucket!; PartitioningNode [{1}];", hashCode, partitioningNode);
		}
		return num;
	}

	private List<SPServer> SortBackEndServers(List<SPServer> unSortedServerList)
	{
		try
		{
			ULS.SendTraceTag(35484813u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Sorting BACKEND SERVERs...");
			SPServer[] source = Enumerable.ToArray(unSortedServerList);
			IEnumerable<SPServer> source2 = source.OrderBy((SPServer SPServer) => SPServer.Id);
			return source2.ToList();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484814u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Returning the UNSORTED BACKEND SERVER list.  Exception hit but SWALLOWING it! [{0}]", ex.ToString());
			return unSortedServerList;
		}
	}

	private List<SPContentDatabase> SortDatabases(List<SPContentDatabase> unSortedDatabaseList)
	{
		ULS.SendTraceTag(35484815u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Sorting DBs SERVERs...");
		try
		{
			SPContentDatabase[] source = Enumerable.ToArray(unSortedDatabaseList);
			IEnumerable<SPContentDatabase> source2 = source.OrderBy((SPContentDatabase SPDatabase) => SPDatabase.Id);
			return source2.ToList();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(35484816u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortDatabases]: Returning the UNSORTED DATABASE list.  Exception hit but SWALLOWING it! [{0}]", ex.ToString());
			return unSortedDatabaseList;
		}
	}
}
