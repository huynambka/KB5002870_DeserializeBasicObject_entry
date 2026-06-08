using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

public static class SPDistributedCachePerfCounterHelper
{
	public static void AddCounter(string category, string counter, bool addAllInstances)
	{
		try
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject"));
			}
			SPDiagnosticsPerformanceCounterProvider sPDiagnosticsPerformanceCounterProvider = null;
			sPDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			if (sPDiagnosticsPerformanceCounterProvider == null)
			{
				sPDiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
			}
			sPDiagnosticsPerformanceCounterProvider.AddCounter(category, counter, addAllInstances);
			sPDiagnosticsPerformanceCounterProvider.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909977u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::AddCounter . Error adding counter '{0}' category '{1}' Exception '{2}'", category, counter, ex.ToString());
		}
	}

	internal static void AddInstance(string category, string counter, string instance)
	{
		try
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject"));
			}
			SPDiagnosticsPerformanceCounterProvider sPDiagnosticsPerformanceCounterProvider = null;
			sPDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			if (sPDiagnosticsPerformanceCounterProvider == null)
			{
				sPDiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
			}
			sPDiagnosticsPerformanceCounterProvider.AddInstance(category, counter, instance);
			sPDiagnosticsPerformanceCounterProvider.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909978u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::AddInstance . Error adding counter '{0}' category '{1}' instance'{2}' Exception '{3}'", category, counter, instance, ex.ToString());
		}
	}

	internal static void RemoveInstance(string category, string instance)
	{
		try
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject"));
			}
			SPDiagnosticsPerformanceCounterProvider sPDiagnosticsPerformanceCounterProvider = null;
			sPDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			if (sPDiagnosticsPerformanceCounterProvider == null)
			{
				sPDiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
			}
			sPDiagnosticsPerformanceCounterProvider.RemoveInstance(category, instance);
			sPDiagnosticsPerformanceCounterProvider.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909979u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemoveInstance . Error removing category '{0}' instance'{1}' Exception '{2}'", category, instance, ex.ToString());
		}
	}

	internal static void RemoveCounter(string category, string counter)
	{
		try
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject"));
			}
			SPDiagnosticsPerformanceCounterProvider sPDiagnosticsPerformanceCounterProvider = null;
			sPDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			if (sPDiagnosticsPerformanceCounterProvider == null)
			{
				sPDiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
			}
			sPDiagnosticsPerformanceCounterProvider.RemoveCounter(counter, category);
			sPDiagnosticsPerformanceCounterProvider.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909980u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemoveCounter . Error removing category '{0}' counter '{1}' Exception '{2}'", category, counter, ex.ToString());
		}
	}

	internal static void RemovePerformanceCounterCategory(string category)
	{
		try
		{
			SPTimerService timerService = SPFarm.Local.TimerService;
			if (timerService == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject"));
			}
			SPDiagnosticsPerformanceCounterProvider sPDiagnosticsPerformanceCounterProvider = null;
			sPDiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
			if (sPDiagnosticsPerformanceCounterProvider == null)
			{
				sPDiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
			}
			sPDiagnosticsPerformanceCounterProvider.RemovePerformanceCounterCategory(category);
			sPDiagnosticsPerformanceCounterProvider.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(909981u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemovePerformanceCounterCategory . Error removing category '{0}' Exception '{1}'", category, ex.ToString());
		}
	}

	internal static void AddDistributedCachePerformanceCounters()
	{
		SPFarm local = SPFarm.Local;
		if (local == null || !local.Properties.ContainsKey("DoNotStorePerfCountersInUsageDB") || local.Properties["DoNotStorePerfCountersInUsageDB"].GetType() != typeof(bool) || !(bool)local.Properties["DoNotStorePerfCountersInUsageDB"])
		{
			AddInstance(".NET CLR Memory", "% Time in GC", "DistributedCacheService");
			AddInstance("Process", "Working Set", "DistributedCacheService");
			AddInstance("Processor", "% Time in GC", "DistributedCacheService");
			AddCounter("AppFabric Caching:Host", "Total Cache Misses", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Cache Miss Percentage", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Data Size Bytes", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Evicted Objects", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Eviction Runs", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Expired Objects", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Memory Evicted", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Object Count", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Objects Returned", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Read Requests", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Read Requests /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Write Operations", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Write Operations /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Retry Exception", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Retry Exception /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Failure Exceptions", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Failure Exceptions /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Get Misses", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Get Misses /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Get Requests", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Get Requests /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Client Requests", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Client Requests /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Requests Served", addAllInstances: false);
			AddCounter("AppFabric Caching:Host", "Total Requests Served /sec", addAllInstances: false);
			AddCounter("AppFabric Caching:Cache", "Total Cache Misses", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Cache Miss Percentage", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Data Size Bytes", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Object Count", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Objects Returned", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Read Requests", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Read Requests /sec", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Write Operations", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Write Operations /sec", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Cache Misses /sec", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Client Requests /sec", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Client Requests", addAllInstances: true);
			AddCounter("AppFabric Caching:Cache", "Total Eviction Runs", addAllInstances: true);
		}
	}

	internal static void RemoveDistributedCachePerformanceCounters()
	{
		RemoveInstance(".NET CLR Memory", "DistributedCacheService");
		RemoveInstance("Process", "DistributedCacheService");
		RemoveInstance("Processor", "DistributedCacheService");
		RemoveCounter("AppFabric Caching:Host", "Total Cache Misses");
		RemoveCounter("AppFabric Caching:Host", "Cache Miss Percentage");
		RemoveCounter("AppFabric Caching:Host", "Total Data Size Bytes");
		RemoveCounter("AppFabric Caching:Host", "Total Evicted Objects");
		RemoveCounter("AppFabric Caching:Host", "Total Eviction Runs");
		RemoveCounter("AppFabric Caching:Host", "Total Expired Objects");
		RemoveCounter("AppFabric Caching:Host", "Total Memory Evicted");
		RemoveCounter("AppFabric Caching:Host", "Total Object Count");
		RemoveCounter("AppFabric Caching:Host", "Total Objects Returned");
		RemoveCounter("AppFabric Caching:Host", "Total Read Requests");
		RemoveCounter("AppFabric Caching:Host", "Total Read Requests /sec");
		RemoveCounter("AppFabric Caching:Host", "Total Write Operations");
		RemoveCounter("AppFabric Caching:Host", "Total Write Operations /sec");
		RemoveCounter("AppFabric Caching:Cache", "Total Cache Misses");
		RemoveCounter("AppFabric Caching:Cache", "Cache Miss Percentage");
		RemoveCounter("AppFabric Caching:Cache", "Total Data Size Bytes");
		RemoveCounter("AppFabric Caching:Cache", "Total Object Count");
		RemoveCounter("AppFabric Caching:Cache", "Total Objects Returned");
		RemoveCounter("AppFabric Caching:Cache", "Total Read Requests");
		RemoveCounter("AppFabric Caching:Cache", "Total Read Requests /sec");
		RemoveCounter("AppFabric Caching:Cache", "Total Write Operations");
		RemoveCounter("AppFabric Caching:Cache", "Total Write Operations /sec");
	}

	public static bool IsDevdashEnabled()
	{
		return SPMonitoredScope.Current?.IsDeveloperDashboardEnabled ?? false;
	}

	public static void SetTelemetryData(string usage, string key, int objectSize, CacheOperation op, string methodName, SPDistributedCacheTelemetryData teleData)
	{
		SetTelemetryData(usage, key, objectSize, op, methodName, 1, (op == CacheOperation.Read) ? 1 : 0, teleData, string.Empty);
	}

	public static void SetTelemetryData(string usage, string key, int objectSize, CacheOperation op, string methodName, int numberOfObjectsRequested, int numberOfObjectsReturned, SPDistributedCacheTelemetryData teleData)
	{
		SetTelemetryData(usage, key, objectSize, op, methodName, numberOfObjectsRequested, numberOfObjectsReturned, teleData, string.Empty);
	}

	public static void SetTelemetryData(string usage, string key, int objectSize, CacheOperation op, string methodName, int numberOfObjectsRequested, int numberOfObjectsReturned, SPDistributedCacheTelemetryData teleData, string exceptionMessage)
	{
		try
		{
			teleData.UsageName = usage;
			teleData.Key = key;
			teleData.OpType = op;
			teleData.ObjectSize = objectSize;
			teleData.MethodName = methodName;
			teleData.NumberOfObjectsRequested = numberOfObjectsRequested;
			teleData.NumberOfObjectsReturned = numberOfObjectsReturned;
			teleData.FailedRequestEndPoint = GetDistributedCacheFailedRequestEndPoint(exceptionMessage);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6833024u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SetTelemetryData:: failed with Exception '{0}'", ex.ToString());
		}
	}

	private static string GetDistributedCacheFailedRequestEndPoint(string exceptionMessage)
	{
		string text = string.Empty;
		try
		{
			if (string.IsNullOrEmpty(exceptionMessage))
			{
				return text;
			}
			int num = exceptionMessage.IndexOf("net.tcp://");
			if (num == -1)
			{
				return text;
			}
			int num2 = exceptionMessage.IndexOf(":22233");
			if (num2 == -1)
			{
				return text;
			}
			int num3 = num + "net.tcp://".Length;
			int num4 = num2;
			text = exceptionMessage.Substring(num3, num4 - num3);
			int num5 = text.IndexOf(".");
			if (num5 > -1)
			{
				text = text.Substring(0, num5);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6833026u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "GetDistributedCacheFailedRequestEndPoint:: failed with Exception '{0}'", ex.ToString());
		}
		return text;
	}
}
