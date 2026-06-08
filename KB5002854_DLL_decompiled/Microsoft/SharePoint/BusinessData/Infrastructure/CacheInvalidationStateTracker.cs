using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal class CacheInvalidationStateTracker
{
	private const int cacheInvalidationIntervalMilliseconds = 60000;

	private Timer cacheInvalidationTimer;

	private IDictionary<Guid, int[]> invalidationCounters = new Dictionary<Guid, int[]>();

	private IDictionary<long, CacheInvalidationRecordStruct> invalidationRecordsByTimestamp = new Dictionary<long, CacheInvalidationRecordStruct>();

	private IDictionary<Guid, long> pendingInvalidations = new Dictionary<Guid, long>();

	private BdcServiceApplicationProxy bdcServiceApplicationProxy;

	internal CacheInvalidationStateTracker(BdcServiceApplicationProxy bdcServiceApplicationProxy)
	{
		this.bdcServiceApplicationProxy = bdcServiceApplicationProxy;
		cacheInvalidationTimer = new Timer(CheckStatus, null, 60000, -1);
	}

	internal void Stop()
	{
		ULS.SendTraceTag(964192106u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Disposing the cacheInvalidationTimer.");
		cacheInvalidationTimer.Dispose();
	}

	~CacheInvalidationStateTracker()
	{
		cacheInvalidationTimer.Dispose();
	}

	public void CheckStatus(object stateInfo)
	{
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPObjectStatus status = SPFarm.Local.Status;
			if (status != SPObjectStatus.Online && status != SPObjectStatus.Upgrading)
			{
				return;
			}
			lock (this)
			{
				pendingInvalidations.Clear();
				CacheInvalidationRecordStruct[] array = null;
				try
				{
					array = bdcServiceApplicationProxy.GetCacheInvalidationRecordsSince();
				}
				catch (SqlException ex)
				{
					if (ex.Number == 3906)
					{
						ULS.SendTraceTag(2446099u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", bdcServiceApplicationProxy.Id);
						ULS.SendTraceTag(2446100u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Exception : {0}", ex);
					}
					else
					{
						ULS.SendTraceTag(2446101u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", bdcServiceApplicationProxy.Id);
						ULS.SendTraceTag(2446102u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception : {0}", ex);
					}
					return;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(964192107u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "CacheInvalidationStateTracker -> Unable to connect through bdcServiceApplicationProxy : {0}", bdcServiceApplicationProxy.Id);
					ULS.SendTraceTag(964192108u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Exception : {0}", ex2);
					return;
				}
				CacheInvalidationRecordStruct[] array2 = array;
				foreach (CacheInvalidationRecordStruct cacheInvalidationRecordStruct in array2)
				{
					ULS.SendTraceTag(962998638u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Found invalidation record for line {0} in partition {1} for timestamp {2}.", cacheInvalidationRecordStruct.CacheLine, cacheInvalidationRecordStruct.PartitionId.ToString(), cacheInvalidationRecordStruct.Timestamp);
					CacheInvalidationRecordStruct value = null;
					invalidationRecordsByTimestamp.TryGetValue(cacheInvalidationRecordStruct.Timestamp.Ticks, out value);
					if (value == null || value.CacheLine != cacheInvalidationRecordStruct.CacheLine)
					{
						invalidationRecordsByTimestamp[cacheInvalidationRecordStruct.Timestamp.Ticks] = cacheInvalidationRecordStruct;
						if (ShouldInvalidate(cacheInvalidationRecordStruct))
						{
							long value2 = 0L;
							pendingInvalidations.TryGetValue(cacheInvalidationRecordStruct.PartitionId, out value2);
							value2 |= cacheInvalidationRecordStruct.CacheLine;
							ULS.SendTraceTag(962998639u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Peforming invalidation for line {0} in partition {1}. Current line selector value for this partition is {2}", cacheInvalidationRecordStruct.CacheLine, cacheInvalidationRecordStruct.PartitionId.ToString(), value2);
							pendingInvalidations[cacheInvalidationRecordStruct.PartitionId] = value2;
						}
					}
				}
				IList<long> list = new List<long>(5);
				foreach (KeyValuePair<long, CacheInvalidationRecordStruct> item in invalidationRecordsByTimestamp)
				{
					if (DateTime.Now.Ticks - item.Key > 4200000000u)
					{
						list.Add(item.Key);
					}
				}
				foreach (long item2 in list)
				{
					invalidationRecordsByTimestamp.Remove(item2);
					ULS.SendTraceTag(962998640u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Purging invalidation record for timestamp {0}.", item2);
				}
				using (new SPMonitoredScope(true, "CacheInvalidationTracker.CheckStatus - Peforming cache invalidation for : {0}" + bdcServiceApplicationProxy.Id.ToString(), TraceSeverity.Verbose, new SPExecutionTimeCounter(1000u)))
				{
					foreach (KeyValuePair<Guid, long> pendingInvalidation in pendingInvalidations)
					{
						long num = 65536L;
						if ((pendingInvalidation.Value & num) == num)
						{
							bdcServiceApplicationProxy.RemoveCatalogPairForPartition(pendingInvalidation.Key);
							ULS.SendTraceTag(1667315827u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Cleared partition '{0}' and all cached metadata", pendingInvalidation.Key);
							continue;
						}
						ULS.SendTraceTag(962998641u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Invalidating cache lines {0} for PartitionId {1}.", pendingInvalidation.Value, pendingInvalidation.Key.ToString());
						if (bdcServiceApplicationProxy.DoesCatalogPairForPartitionExist(pendingInvalidation.Key))
						{
							AbstractMaterializer.LocalCacheInvalidate(pendingInvalidation.Value, bdcServiceApplicationProxy.GetCatalogPairForPartition(pendingInvalidation.Key).First);
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(1647666041u, ULSCat.msoulscat_SPS_BusinessData, ex3, "CacheInvalidationStateTracker::CheckStatus failed: " + ex3.ToString());
		}
		finally
		{
			RestartTimer();
		}
	}

	private void RestartTimer()
	{
		if (cacheInvalidationTimer != null)
		{
			cacheInvalidationTimer.Change(60000, -1);
		}
	}

	private bool ShouldInvalidate(CacheInvalidationRecordStruct record)
	{
		int[] value = null;
		invalidationCounters.TryGetValue(record.PartitionId, out value);
		if (value == null)
		{
			value = new int[62];
			for (int i = 0; i < value.Length; i++)
			{
				value[i] = 0;
			}
			invalidationCounters[record.PartitionId] = value;
			return true;
		}
		int num = (int)Math.Log(record.CacheLine, 2.0);
		if (value[num] != record.Counter)
		{
			value[num] = record.Counter;
			return true;
		}
		return false;
	}
}
