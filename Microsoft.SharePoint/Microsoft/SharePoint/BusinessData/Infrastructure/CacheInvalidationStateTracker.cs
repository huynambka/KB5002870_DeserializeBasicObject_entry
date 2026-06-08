using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x020037FD RID: 14333
	internal class CacheInvalidationStateTracker
	{
		// Token: 0x060211BB RID: 135611 RVA: 0x00B7D548 File Offset: 0x00B7B748
		internal CacheInvalidationStateTracker(BdcServiceApplicationProxy bdcServiceApplicationProxy)
		{
			this.bdcServiceApplicationProxy = bdcServiceApplicationProxy;
			this.cacheInvalidationTimer = new Timer(new TimerCallback(this.CheckStatus), null, 60000, -1);
		}

		// Token: 0x060211BC RID: 135612 RVA: 0x00B7D5A1 File Offset: 0x00B7B7A1
		internal void Stop()
		{
			ULS.SendTraceTag(964192106U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Disposing the cacheInvalidationTimer.");
			this.cacheInvalidationTimer.Dispose();
		}

		// Token: 0x060211BD RID: 135613 RVA: 0x00B7D5C4 File Offset: 0x00B7B7C4
		~CacheInvalidationStateTracker()
		{
			this.cacheInvalidationTimer.Dispose();
		}

		// Token: 0x060211BE RID: 135614 RVA: 0x00B7D5F8 File Offset: 0x00B7B7F8
		public void CheckStatus(object stateInfo)
		{
			try
			{
				SPObjectStatus status = SPFarm.Local.Status;
				if (status == SPObjectStatus.Online || status == SPObjectStatus.Upgrading)
				{
					lock (this)
					{
						this.pendingInvalidations.Clear();
						CacheInvalidationRecordStruct[] array = null;
						try
						{
							array = this.bdcServiceApplicationProxy.GetCacheInvalidationRecordsSince();
						}
						catch (SqlException ex)
						{
							if (ex.Number == 3906)
							{
								ULS.SendTraceTag(2446099U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", new object[] { this.bdcServiceApplicationProxy.Id });
								ULS.SendTraceTag(2446100U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception : {0}", new object[] { ex });
							}
							else
							{
								ULS.SendTraceTag(2446101U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", new object[] { this.bdcServiceApplicationProxy.Id });
								ULS.SendTraceTag(2446102U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception : {0}", new object[] { ex });
							}
							return;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(964192107U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", new object[] { this.bdcServiceApplicationProxy.Id });
							ULS.SendTraceTag(964192108U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception : {0}", new object[] { ex2 });
							return;
						}
						foreach (CacheInvalidationRecordStruct cacheInvalidationRecordStruct in array)
						{
							ULS.SendTraceTag(962998638U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Found invalidation record for line {0} in partition {1} for timestamp {2}.", new object[]
							{
								cacheInvalidationRecordStruct.CacheLine,
								cacheInvalidationRecordStruct.PartitionId.ToString(),
								cacheInvalidationRecordStruct.Timestamp
							});
							CacheInvalidationRecordStruct cacheInvalidationRecordStruct2 = null;
							this.invalidationRecordsByTimestamp.TryGetValue(cacheInvalidationRecordStruct.Timestamp.Ticks, out cacheInvalidationRecordStruct2);
							if (cacheInvalidationRecordStruct2 == null || cacheInvalidationRecordStruct2.CacheLine != cacheInvalidationRecordStruct.CacheLine)
							{
								this.invalidationRecordsByTimestamp[cacheInvalidationRecordStruct.Timestamp.Ticks] = cacheInvalidationRecordStruct;
								if (this.ShouldInvalidate(cacheInvalidationRecordStruct))
								{
									long num = 0L;
									this.pendingInvalidations.TryGetValue(cacheInvalidationRecordStruct.PartitionId, out num);
									num |= cacheInvalidationRecordStruct.CacheLine;
									ULS.SendTraceTag(962998639U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Peforming invalidation for line {0} in partition {1}. Current line selector value for this partition is {2}", new object[]
									{
										cacheInvalidationRecordStruct.CacheLine,
										cacheInvalidationRecordStruct.PartitionId.ToString(),
										num
									});
									this.pendingInvalidations[cacheInvalidationRecordStruct.PartitionId] = num;
								}
							}
						}
						IList<long> list = new List<long>(5);
						foreach (KeyValuePair<long, CacheInvalidationRecordStruct> keyValuePair in this.invalidationRecordsByTimestamp)
						{
							if (DateTime.Now.Ticks - keyValuePair.Key > (long)((ulong)(-94967296)))
							{
								list.Add(keyValuePair.Key);
							}
						}
						foreach (long num2 in list)
						{
							this.invalidationRecordsByTimestamp.Remove(num2);
							ULS.SendTraceTag(962998640U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Purging invalidation record for timestamp {0}.", new object[] { num2 });
						}
						using (new SPMonitoredScope(true, "CacheInvalidationTracker.CheckStatus - Peforming cache invalidation for : {0}" + this.bdcServiceApplicationProxy.Id.ToString(), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
						{
							new SPExecutionTimeCounter(1000U)
						}))
						{
							foreach (KeyValuePair<Guid, long> keyValuePair2 in this.pendingInvalidations)
							{
								long num3 = 65536L;
								if ((keyValuePair2.Value & num3) == num3)
								{
									this.bdcServiceApplicationProxy.RemoveCatalogPairForPartition(keyValuePair2.Key);
									ULS.SendTraceTag(1667315827U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cleared partition '{0}' and all cached metadata", new object[] { keyValuePair2.Key });
								}
								else
								{
									ULS.SendTraceTag(962998641U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalidating cache lines {0} for PartitionId {1}.", new object[]
									{
										keyValuePair2.Value,
										keyValuePair2.Key.ToString()
									});
									if (this.bdcServiceApplicationProxy.DoesCatalogPairForPartitionExist(keyValuePair2.Key))
									{
										AbstractMaterializer.LocalCacheInvalidate(keyValuePair2.Value, this.bdcServiceApplicationProxy.GetCatalogPairForPartition(keyValuePair2.Key).First);
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(1647666041U, ULSCat.msoulscat_SPS_BusinessData, ex3, "CacheInvalidationStateTracker::CheckStatus failed: " + ex3.ToString(), new object[0]);
			}
			finally
			{
				this.RestartTimer();
			}
		}

		// Token: 0x060211BF RID: 135615 RVA: 0x00B7DC30 File Offset: 0x00B7BE30
		private void RestartTimer()
		{
			if (this.cacheInvalidationTimer == null)
			{
				return;
			}
			this.cacheInvalidationTimer.Change(60000, -1);
		}

		// Token: 0x060211C0 RID: 135616 RVA: 0x00B7DC50 File Offset: 0x00B7BE50
		private bool ShouldInvalidate(CacheInvalidationRecordStruct record)
		{
			int[] array = null;
			this.invalidationCounters.TryGetValue(record.PartitionId, out array);
			if (array == null)
			{
				array = new int[62];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = 0;
				}
				this.invalidationCounters[record.PartitionId] = array;
				return true;
			}
			int num = (int)Math.Log((double)record.CacheLine, 2.0);
			if (array[num] != record.Counter)
			{
				array[num] = record.Counter;
				return true;
			}
			return false;
		}

		// Token: 0x0401AE07 RID: 110087
		private const int cacheInvalidationIntervalMilliseconds = 60000;

		// Token: 0x0401AE08 RID: 110088
		private Timer cacheInvalidationTimer;

		// Token: 0x0401AE09 RID: 110089
		private IDictionary<Guid, int[]> invalidationCounters = new Dictionary<Guid, int[]>();

		// Token: 0x0401AE0A RID: 110090
		private IDictionary<long, CacheInvalidationRecordStruct> invalidationRecordsByTimestamp = new Dictionary<long, CacheInvalidationRecordStruct>();

		// Token: 0x0401AE0B RID: 110091
		private IDictionary<Guid, long> pendingInvalidations = new Dictionary<Guid, long>();

		// Token: 0x0401AE0C RID: 110092
		private BdcServiceApplicationProxy bdcServiceApplicationProxy;
	}
}
