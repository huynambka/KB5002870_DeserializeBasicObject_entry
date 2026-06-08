using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200108B RID: 4235
	internal static class SPClientSideComponentMetricCollector
	{
		// Token: 0x0600AB27 RID: 43815 RVA: 0x0044D4C4 File Offset: 0x0044B6C4
		internal static SPRequestUsageEntry CollectPerformanceMonitorInfo()
		{
			SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
			if (local == null)
			{
				ULS.SendTraceTag(19435904U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideComponentMetricCollector.CollectPerfomanceMonitorInfo() cannot instantiate requestScope.");
				return null;
			}
			SPRequestUsageEntry sprequestUsageEntry = new SPRequestUsageEntry();
			sprequestUsageEntry.IisLatency = new long?(local.IisLatency);
			ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = local.GetMonitor<SPExecutionTimeCounter>();
			sprequestUsageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = local.GetMonitor<SPRequestUsageCounter>();
			sprequestUsageEntry.RequestCount = SPClientSideComponentMetricCollector.ConvertUsageEntryFieldToInt16(ispscopedPerformanceMonitor.Value);
			SPClientSideComponentMetricCollector.UpdateSqlQueryMetrics(local, sprequestUsageEntry);
			SPClientSideComponentMetricCollector.UpdateDistributedCacheMetrics(local, sprequestUsageEntry);
			SPClientSideComponentMetricCollector.UpdateRequestManagementMetrics(local, sprequestUsageEntry);
			ispscopedPerformanceMonitor = local.GetMonitor<SPCurrentOperationCounter>();
			sprequestUsageEntry.OperationCount = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = local.GetMonitor<SPServiceCallCounter>();
			sprequestUsageEntry.ServiceCallCount = SPClientSideComponentMetricCollector.ConvertUsageEntryFieldToInt16(ispscopedPerformanceMonitor.Value);
			sprequestUsageEntry.ServiceCallDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
			ispscopedPerformanceMonitor = local.GetMonitor<SPLockWaitCounter>();
			sprequestUsageEntry.LockWaitDuration = Convert.ToInt64((ispscopedPerformanceMonitor as SPLockWaitCounter).TotalDuration);
			SPCPUCycleCounter monitor = local.GetMonitor<SPCPUCycleCounter>();
			sprequestUsageEntry.CPUMCycles = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) >> 20;
			sprequestUsageEntry.CPUDuration = Convert.ToInt64(monitor.ValueInMS, CultureInfo.InvariantCulture);
			ispscopedPerformanceMonitor = local.GetMonitor<SPULSLargeGapCounter>();
			if (ispscopedPerformanceMonitor != null)
			{
				SPULSLargeGapCounter spulslargeGapCounter = ispscopedPerformanceMonitor as SPULSLargeGapCounter;
				spulslargeGapCounter.UpdateFromContext();
				sprequestUsageEntry.LargeGapStartTag = spulslargeGapCounter.LargestGapStartTag;
				sprequestUsageEntry.LargeGapEndTag = spulslargeGapCounter.LargestGapEndTag;
				sprequestUsageEntry.LargeGapTime = spulslargeGapCounter.LargestGapTime;
			}
			SPMemoryCounter monitor2 = local.GetMonitor<SPMemoryCounter>();
			if (monitor2 != null)
			{
				sprequestUsageEntry.ManagedMemoryBytes = new long?(Convert.ToInt64(monitor2.ManagedBytes, CultureInfo.InvariantCulture));
				sprequestUsageEntry.ManagedMemoryBytesLOH = new long?(Convert.ToInt64(monitor2.ManagedBytesLOH, CultureInfo.InvariantCulture));
			}
			SPClaimsCounter monitor3 = local.GetMonitor<SPClaimsCounter>();
			if (monitor3 == null)
			{
				ULS.SendTraceTag(19435905U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Missing SPClaimsCounter counter.");
			}
			else
			{
				sprequestUsageEntry.ClaimsAuthenticationTime = (long)Convert.ToInt32(monitor3.ClaimsAuthenticationTime, CultureInfo.InvariantCulture);
				sprequestUsageEntry.ClaimsAuthenticationTimeType = monitor3.ClaimsAuthenticationTimeTypeString;
			}
			SPQosFailureTagMonitor monitor4 = local.GetMonitor<SPQosFailureTagMonitor>();
			if (monitor4 != null && monitor4.QosFailureTags != null)
			{
				sprequestUsageEntry.QosFailureTags = monitor4.QosFailureTags.ToString();
			}
			SPOutboundCallCounter monitor5 = local.GetMonitor<SPOutboundCallCounter>();
			if (monitor5 != null && monitor5.Enabled)
			{
				sprequestUsageEntry.OutboundCallTotalCount = SPClientSideComponentMetricCollector.ConvertUsageEntryFieldToInt16(monitor5.Value);
				sprequestUsageEntry.OutboundCallTotalDuration = Convert.ToInt64(monitor5.TotalDuration);
				sprequestUsageEntry.OutboundCallSlowestName = monitor5.SlowestCallName;
				sprequestUsageEntry.OutboundCallSlowestDuration = Convert.ToInt64(monitor5.SlowestCallDuration);
			}
			SPUserAddressMonitor monitor6 = local.GetMonitor<SPUserAddressMonitor>();
			if (monitor6 != null)
			{
				sprequestUsageEntry.UserAddress = monitor6.Value.ToString();
				sprequestUsageEntry.UserPort = (int)monitor6.Port;
			}
			return sprequestUsageEntry;
		}

		// Token: 0x0600AB28 RID: 43816 RVA: 0x0044D77C File Offset: 0x0044B97C
		private static void UpdateSqlQueryMetrics(SPRequestUsageMonitoredScope scope, SPRequestUsageEntry entry)
		{
			SPSqlQueryCounter monitor = scope.GetMonitor<SPSqlQueryCounter>();
			entry.QueryCount = SPClientSideComponentMetricCollector.ConvertUsageEntryFieldToInt16(monitor.Value);
			entry.QueryDurationSum = Convert.ToInt64(monitor.TotalDuration);
			entry.SqlConnectionDurationSum = Convert.ToInt64(monitor.TotalConnectionDuration);
			entry.SqlConnectionExceptionSum = Convert.ToInt64(monitor.TotalConnectionExceptions);
			entry.SqlQueryExceptionSum = Convert.ToInt64(monitor.TotalQueryExceptions);
			entry.SqlExceptionNumber = Convert.ToInt64(monitor.LastExceptionNumber);
			entry.SqlRetries = Convert.ToInt64(monitor.TotalRetries);
			entry.SqlLogicalReads = 0L;
			entry.SlowestQueryDatabase = monitor.SlowestQueryDatabase;
			entry.SlowestQueryServer = monitor.SlowestQueryServer;
			entry.SlowestQueryDuration = monitor.SlowestQueryDuration;
			foreach (SqlQueryData sqlQueryData in monitor.SqlQueries)
			{
				entry.SqlLogicalReads += (long)sqlQueryData.NumLogicalReads;
			}
		}

		// Token: 0x0600AB29 RID: 43817 RVA: 0x0044D880 File Offset: 0x0044BA80
		private static void UpdateDistributedCacheMetrics(SPRequestUsageMonitoredScope scope, SPRequestUsageEntry entry)
		{
			SPDistributedCacheCounter monitor = scope.GetMonitor<SPDistributedCacheCounter>();
			if (monitor != null)
			{
				entry.DistributedCacheReads = Convert.ToInt64(monitor.TotalReads, CultureInfo.InvariantCulture);
				entry.DistributedCacheReadsDuration = Convert.ToInt64(monitor.TotalReadDuration, CultureInfo.InvariantCulture);
				entry.DistributedCacheWrites = Convert.ToInt64(monitor.TotalWrites, CultureInfo.InvariantCulture);
				entry.DistributedCacheWritesDuration = Convert.ToInt64(monitor.TotalWriteDuration, CultureInfo.InvariantCulture);
				entry.DistributedCacheReadsSize = Convert.ToInt64(monitor.TotalReadSize, CultureInfo.InvariantCulture);
				entry.DistributedCacheWritesSize = Convert.ToInt64(monitor.TotalWriteSize, CultureInfo.InvariantCulture);
				entry.DistributedCacheMisses = Convert.ToInt64(monitor.TotalMisses, CultureInfo.InvariantCulture);
				entry.DistributedCacheHits = Convert.ToInt64(monitor.TotalHits, CultureInfo.InvariantCulture);
				entry.DistributedCacheFailures = Convert.ToInt64(monitor.TotalFailures, CultureInfo.InvariantCulture);
				entry.DistributedCachedObjectsRequested = Convert.ToInt64(monitor.TotalObjectsRequested, CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x0600AB2A RID: 43818 RVA: 0x0044D9A8 File Offset: 0x0044BBA8
		private static void UpdateRequestManagementMetrics(SPRequestUsageMonitoredScope scope, SPRequestUsageEntry entry)
		{
			SPRequestManagementCounter monitor = scope.GetMonitor<SPRequestManagementCounter>();
			if (monitor != null)
			{
				entry.RequestManagementRoutedServerUrl = monitor.RequestManagementRoutedServerUrl;
				entry.RequestManagementThrottled = monitor.RequestManagementThrottled;
				entry.RequestManagementUploadDuration = monitor.RequestManagementUploadDuration;
				entry.RequestManagementResponseDuration = monitor.RequestManagementResponseDuration;
				entry.RequestManagementDownloadDuration = monitor.RequestManagementDownloadDuration;
			}
		}

		// Token: 0x0600AB2B RID: 43819 RVA: 0x0044D9FC File Offset: 0x0044BBFC
		private static short ConvertUsageEntryFieldToInt16(object value)
		{
			long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			if (num <= 32767L)
			{
				return (short)num;
			}
			return short.MaxValue;
		}
	}
}
