using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000AC8 RID: 2760
	internal class CachedPartitioningBucketForBackEndServerAndDatabase
	{
		// Token: 0x060074D3 RID: 29907 RVA: 0x0035DB48 File Offset: 0x0035BD48
		internal CachedPartitioningBucketForBackEndServerAndDatabase()
		{
			try
			{
				this.m_PartitionBucketCacheMaxDuration = SPFarm.LocalOrThrow.TimerService.DatabaseAndTimerJobPartitioningCacheDurationInMins;
				this.m_mappinglockObject = new object();
				this.Refresh();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484803U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase::ctr] Failed to initialize constructor.  Exception Details [{0}]", new object[] { ex.ToString() });
			}
		}

		// Token: 0x170021DE RID: 8670
		// (get) Token: 0x060074D4 RID: 29908 RVA: 0x0035DBC8 File Offset: 0x0035BDC8
		internal List<SPServer> ListBackEndServersWithPartitionBucket
		{
			get
			{
				if (this.m_ListBackEndServersWithPartitionBucket == null || DateTime.UtcNow.Subtract(this.m_cacheDateUtc).TotalMinutes > (double)this.m_PartitionBucketCacheMaxDuration)
				{
					this.Refresh();
				}
				return this.m_ListBackEndServersWithPartitionBucket;
			}
		}

		// Token: 0x170021DF RID: 8671
		// (get) Token: 0x060074D5 RID: 29909 RVA: 0x0035DC10 File Offset: 0x0035BE10
		internal List<SPContentDatabase> ListDatabasesWithPartitionBucket
		{
			get
			{
				if (this.m_ListDatabasesWithPartitionBucket == null || DateTime.UtcNow.Subtract(this.m_cacheDateUtc).TotalMinutes > (double)this.m_PartitionBucketCacheMaxDuration)
				{
					this.Refresh();
				}
				return this.m_ListDatabasesWithPartitionBucket;
			}
		}

		// Token: 0x060074D6 RID: 29910 RVA: 0x0035DC58 File Offset: 0x0035BE58
		internal void Refresh()
		{
			try
			{
				SPTimerService timerService = SPFarm.LocalOrThrow.TimerService;
				List<SPServer> backEndServerListRunningOnFarm = timerService.GetBackEndServerListRunningOnFarm();
				List<SPContentDatabase> contentDatabaseListRunningOnFarm = timerService.GetContentDatabaseListRunningOnFarm();
				this.m_partitioningConstant = timerService.DatabaseAndTimerJobPartitioningConstant;
				if (backEndServerListRunningOnFarm != null && contentDatabaseListRunningOnFarm != null && this.m_partitioningConstant > 0)
				{
					try
					{
						lock (this.m_mappinglockObject)
						{
							this.m_ListBackEndServersWithPartitionBucket = this.MapBackEndServersToPartitionBuckets(backEndServerListRunningOnFarm, this.m_partitioningConstant);
							this.m_ListDatabasesWithPartitionBucket = this.MapDatabaseToPartitionBuckets(contentDatabaseListRunningOnFarm, this.m_partitioningConstant);
							this.m_cacheDateUtc = DateTime.UtcNow;
							ULS.SendTraceTag(35484804U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase] Refresh of Partitioning bucket completed! Update Cache Time to [{0}]", new object[] { DateTime.UtcNow });
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35484805U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.Refresh]: Reusing old mappings. Failed to acquire Lock prior to update BACKEND and DB SERVERS Partitioning Buckets! Exception: [{0}].", new object[] { ex.ToString() });
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(35484806U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.Refresh]: Exception Hit!: [{0}].", new object[] { ex2.ToString() });
			}
		}

		// Token: 0x060074D7 RID: 29911 RVA: 0x0035DDAC File Offset: 0x0035BFAC
		internal bool IsCacheExpired()
		{
			return this.m_ListBackEndServersWithPartitionBucket == null || this.m_ListDatabasesWithPartitionBucket == null || DateTime.UtcNow.Subtract(this.m_cacheDateUtc).TotalMinutes > (double)this.m_PartitionBucketCacheMaxDuration;
		}

		// Token: 0x060074D8 RID: 29912 RVA: 0x0035DDF0 File Offset: 0x0035BFF0
		private List<SPServer> MapBackEndServersToPartitionBuckets(List<SPServer> serverList, int partitioningConstant)
		{
			List<SPServer> list = new List<SPServer>();
			List<SPServer> list2 = this.SortBackEndServers(serverList);
			int num = 0;
			foreach (SPServer spserver in list2)
			{
				try
				{
					SPTimerServiceInstance value = SPServer.Local.ServiceInstances.GetValue<SPTimerServiceInstance>();
					if (value != null && value.Status == SPObjectStatus.Online && value.AllowContentDatabaseJobs)
					{
						spserver.PartitionBucketId = num + DateTime.UtcNow.Hour % 12;
						list.Add(spserver);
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
			ULS.SendTraceTag(35484807U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.MapDatabaseToPartitionBuckets]: Mapped a total of [{0}] BackEnd Servers into the partitioning bucket", new object[] { list.Count });
			return list;
		}

		// Token: 0x060074D9 RID: 29913 RVA: 0x0035DEE0 File Offset: 0x0035C0E0
		internal List<SPContentDatabase> MapDatabaseToPartitionBuckets(List<SPContentDatabase> databaseList, int partitioningConstant)
		{
			List<SPContentDatabase> list = new List<SPContentDatabase>();
			List<SPContentDatabase> list2 = this.SortDatabases(databaseList);
			int num = 0;
			foreach (SPContentDatabase spcontentDatabase in list2)
			{
				spcontentDatabase.PartitionBucketId = num;
				list.Add(spcontentDatabase);
				num++;
				if (num >= partitioningConstant)
				{
					num = 0;
				}
			}
			ULS.SendTraceTag(35484808U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.MapDatabaseToPartitionBuckets]: Mapped a total of [{0}] DATABASES into the partitioning bucket", new object[] { list.Count });
			return list;
		}

		// Token: 0x060074DA RID: 29914 RVA: 0x0035DF80 File Offset: 0x0035C180
		internal int GetPartitioningBucketId(int hashCode, CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode partitioningNode)
		{
			int num = -1;
			try
			{
				if (this.IsCacheExpired())
				{
					this.Refresh();
				}
				switch (partitioningNode)
				{
				case CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.BackEndServer:
					lock (this.m_ListBackEndServersWithPartitionBucket)
					{
						foreach (SPServer spserver in this.m_ListBackEndServersWithPartitionBucket)
						{
							int num2 = Math.Abs(spserver.Id.GetHashCode());
							if (num2 == Math.Abs(hashCode))
							{
								num = spserver.PartitionBucketId;
								ULS.SendTraceTag(35484809U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: FOUND *BACKEND SERVER* PartitiongingBucket=[{2}] for ServerId=[{0}]; ServerName=[{1}];", new object[] { spserver.Id, spserver.Name, spserver.PartitionBucketId });
								break;
							}
						}
						goto IL_01C0;
					}
					break;
				case CachedPartitioningBucketForBackEndServerAndDatabase.PartitioningNode.Database:
					break;
				default:
					goto IL_01C0;
				}
				lock (this.m_ListDatabasesWithPartitionBucket)
				{
					foreach (SPContentDatabase spcontentDatabase in this.m_ListDatabasesWithPartitionBucket)
					{
						int num3 = Math.Abs(spcontentDatabase.Id.GetHashCode());
						if (num3 == hashCode)
						{
							num = spcontentDatabase.PartitionBucketId;
							ULS.SendTraceTag(35484810U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: FOUND *DATABASE* PartitiongingBucket=[{2}]for DB Id=[{0}]; DBName=[{1}];", new object[] { spcontentDatabase.Id, spcontentDatabase.Name, spcontentDatabase.PartitionBucketId });
							break;
						}
					}
				}
				IL_01C0:;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484811U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]:Failed to acquire lock when reading PartitiongingBucket for Hascode=[{0}]; PartitioningNode [{1}]; Exception: [{2}]", new object[]
				{
					hashCode,
					partitioningNode,
					ex.ToString()
				});
			}
			if (num < 0)
			{
				ULS.SendTraceTag(35484812U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.GetPartitioningBucketId]: NOT FOUND Hascode=[{0}] from Partitioning Bucket!; PartitioningNode [{1}];", new object[] { hashCode, partitioningNode });
			}
			return num;
		}

		// Token: 0x060074DB RID: 29915 RVA: 0x0035E250 File Offset: 0x0035C450
		private List<SPServer> SortBackEndServers(List<SPServer> unSortedServerList)
		{
			List<SPServer> list2;
			try
			{
				ULS.SendTraceTag(35484813U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Sorting BACKEND SERVERs...");
				SPServer[] array = unSortedServerList.ToArray<SPServer>();
				IEnumerable<SPServer> enumerable = array.OrderBy<SPServer, Guid>((SPServer SPServer) => SPServer.Id);
				List<SPServer> list = enumerable.ToList<SPServer>();
				list2 = list;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484814U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Returning the UNSORTED BACKEND SERVER list.  Exception hit but SWALLOWING it! [{0}]", new object[] { ex.ToString() });
				list2 = unSortedServerList;
			}
			return list2;
		}

		// Token: 0x060074DC RID: 29916 RVA: 0x0035E2F4 File Offset: 0x0035C4F4
		private List<SPContentDatabase> SortDatabases(List<SPContentDatabase> unSortedDatabaseList)
		{
			ULS.SendTraceTag(35484815U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortBackEndServers]: Sorting DBs SERVERs...");
			List<SPContentDatabase> list2;
			try
			{
				SPContentDatabase[] array = unSortedDatabaseList.ToArray<SPContentDatabase>();
				IEnumerable<SPContentDatabase> enumerable = array.OrderBy<SPContentDatabase, Guid>((SPContentDatabase SPDatabase) => SPDatabase.Id);
				List<SPContentDatabase> list = enumerable.ToList<SPContentDatabase>();
				list2 = list;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(35484816U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[CachedPartitioningBucketForBackEndServerAndDatabase.SortDatabases]: Returning the UNSORTED DATABASE list.  Exception hit but SWALLOWING it! [{0}]", new object[] { ex.ToString() });
				list2 = unSortedDatabaseList;
			}
			return list2;
		}

		// Token: 0x04004371 RID: 17265
		private List<SPServer> m_ListBackEndServersWithPartitionBucket;

		// Token: 0x04004372 RID: 17266
		private List<SPContentDatabase> m_ListDatabasesWithPartitionBucket;

		// Token: 0x04004373 RID: 17267
		private int m_PartitionBucketCacheMaxDuration = 30;

		// Token: 0x04004374 RID: 17268
		private DateTime m_cacheDateUtc;

		// Token: 0x04004375 RID: 17269
		private int m_partitioningConstant;

		// Token: 0x04004376 RID: 17270
		private object m_mappinglockObject;

		// Token: 0x02000AC9 RID: 2761
		internal enum PartitioningNode
		{
			// Token: 0x0400437A RID: 17274
			BackEndServer,
			// Token: 0x0400437B RID: 17275
			Database
		}
	}
}
