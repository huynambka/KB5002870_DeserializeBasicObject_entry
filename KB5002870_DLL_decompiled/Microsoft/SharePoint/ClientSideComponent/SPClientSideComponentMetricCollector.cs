using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class SPClientSideComponentMetricCollector
{
	internal static SPRequestUsageEntry CollectPerformanceMonitorInfo()
	{
		SPRequestUsageMonitoredScope local = SPRequestUsageMonitoredScope.Local;
		if (local == null)
		{
			ULS.SendTraceTag(19435904u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSideComponentMetricCollector.CollectPerfomanceMonitorInfo() cannot instantiate requestScope.");
			return null;
		}
		ISPScopedPerformanceMonitor iSPScopedPerformanceMonitor = null;
		SPRequestUsageEntry sPRequestUsageEntry = new SPRequestUsageEntry();
		sPRequestUsageEntry.IisLatency = local.IisLatency;
		iSPScopedPerformanceMonitor = local.GetMonitor<SPExecutionTimeCounter>();
		sPRequestUsageEntry.Duration = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = local.GetMonitor<SPRequestUsageCounter>();
		sPRequestUsageEntry.RequestCount = ConvertUsageEntryFieldToInt16(iSPScopedPerformanceMonitor.Value);
		UpdateSqlQueryMetrics(local, sPRequestUsageEntry);
		UpdateDistributedCacheMetrics(local, sPRequestUsageEntry);
		UpdateRequestManagementMetrics(local, sPRequestUsageEntry);
		iSPScopedPerformanceMonitor = local.GetMonitor<SPCurrentOperationCounter>();
		sPRequestUsageEntry.OperationCount = Convert.ToInt64(iSPScopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = local.GetMonitor<SPServiceCallCounter>();
		sPRequestUsageEntry.ServiceCallCount = ConvertUsageEntryFieldToInt16(iSPScopedPerformanceMonitor.Value);
		sPRequestUsageEntry.ServiceCallDurationSum = Convert.ToInt64((iSPScopedPerformanceMonitor as SPServiceCallCounter).TotalDuration);
		iSPScopedPerformanceMonitor = local.GetMonitor<SPLockWaitCounter>();
		sPRequestUsageEntry.LockWaitDuration = Convert.ToInt64((iSPScopedPerformanceMonitor as SPLockWaitCounter).TotalDuration);
		SPCPUCycleCounter monitor = local.GetMonitor<SPCPUCycleCounter>();
		sPRequestUsageEntry.CPUMCycles = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture) >> 20;
		sPRequestUsageEntry.CPUDuration = Convert.ToInt64(monitor.ValueInMS, CultureInfo.InvariantCulture);
		iSPScopedPerformanceMonitor = local.GetMonitor<SPULSLargeGapCounter>();
		if (iSPScopedPerformanceMonitor != null)
		{
			SPULSLargeGapCounter sPULSLargeGapCounter = iSPScopedPerformanceMonitor as SPULSLargeGapCounter;
			sPULSLargeGapCounter.UpdateFromContext();
			sPRequestUsageEntry.LargeGapStartTag = sPULSLargeGapCounter.LargestGapStartTag;
			sPRequestUsageEntry.LargeGapEndTag = sPULSLargeGapCounter.LargestGapEndTag;
			sPRequestUsageEntry.LargeGapTime = sPULSLargeGapCounter.LargestGapTime;
		}
		SPMemoryCounter monitor2 = local.GetMonitor<SPMemoryCounter>();
		if (monitor2 != null)
		{
			sPRequestUsageEntry.ManagedMemoryBytes = Convert.ToInt64(monitor2.ManagedBytes, CultureInfo.InvariantCulture);
			sPRequestUsageEntry.ManagedMemoryBytesLOH = Convert.ToInt64(monitor2.ManagedBytesLOH, CultureInfo.InvariantCulture);
		}
		SPClaimsCounter monitor3 = local.GetMonitor<SPClaimsCounter>();
		if (monitor3 == null)
		{
			ULS.SendTraceTag(19435905u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Missing SPClaimsCounter counter.");
		}
		else
		{
			sPRequestUsageEntry.ClaimsAuthenticationTime = Convert.ToInt32(monitor3.ClaimsAuthenticationTime, CultureInfo.InvariantCulture);
			sPRequestUsageEntry.ClaimsAuthenticationTimeType = monitor3.ClaimsAuthenticationTimeTypeString;
		}
		SPQosFailureTagMonitor monitor4 = local.GetMonitor<SPQosFailureTagMonitor>();
		if (monitor4 != null && monitor4.QosFailureTags != null)
		{
			sPRequestUsageEntry.QosFailureTags = monitor4.QosFailureTags.ToString();
		}
		SPOutboundCallCounter monitor5 = local.GetMonitor<SPOutboundCallCounter>();
		if (monitor5 != null && monitor5.Enabled)
		{
			sPRequestUsageEntry.OutboundCallTotalCount = ConvertUsageEntryFieldToInt16(monitor5.Value);
			sPRequestUsageEntry.OutboundCallTotalDuration = Convert.ToInt64(monitor5.TotalDuration);
			sPRequestUsageEntry.OutboundCallSlowestName = monitor5.SlowestCallName;
			sPRequestUsageEntry.OutboundCallSlowestDuration = Convert.ToInt64(monitor5.SlowestCallDuration);
		}
		SPUserAddressMonitor monitor6 = local.GetMonitor<SPUserAddressMonitor>();
		if (monitor6 != null)
		{
			sPRequestUsageEntry.UserAddress = monitor6.Value.ToString();
			sPRequestUsageEntry.UserPort = monitor6.Port;
		}
		return sPRequestUsageEntry;
	}

	private static void UpdateSqlQueryMetrics(SPRequestUsageMonitoredScope scope, SPRequestUsageEntry entry)
	{
		SPSqlQueryCounter monitor = scope.GetMonitor<SPSqlQueryCounter>();
		entry.QueryCount = ConvertUsageEntryFieldToInt16(monitor.Value);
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
		foreach (SqlQueryData sqlQuery in monitor.SqlQueries)
		{
			entry.SqlLogicalReads += sqlQuery.NumLogicalReads;
		}
	}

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

	private static short ConvertUsageEntryFieldToInt16(object value)
	{
		long num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
		if (num <= 32767)
		{
			return (short)num;
		}
		return short.MaxValue;
	}
}
