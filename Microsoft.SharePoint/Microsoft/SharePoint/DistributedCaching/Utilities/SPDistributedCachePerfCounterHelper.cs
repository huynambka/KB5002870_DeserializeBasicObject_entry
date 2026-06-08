using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A43 RID: 6723
	public static class SPDistributedCachePerfCounterHelper
	{
		// Token: 0x06010D75 RID: 68981 RVA: 0x0068258C File Offset: 0x0068078C
		public static void AddCounter(string category, string counter, bool addAllInstances)
		{
			try
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject", new object[0]));
				}
				SPDiagnosticsPerformanceCounterProvider spdiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				if (spdiagnosticsPerformanceCounterProvider == null)
				{
					spdiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
				}
				spdiagnosticsPerformanceCounterProvider.AddCounter(category, counter, addAllInstances);
				spdiagnosticsPerformanceCounterProvider.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909977U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::AddCounter . Error adding counter '{0}' category '{1}' Exception '{2}'", new object[]
				{
					category,
					counter,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010D76 RID: 68982 RVA: 0x0068263C File Offset: 0x0068083C
		internal static void AddInstance(string category, string counter, string instance)
		{
			try
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject", new object[0]));
				}
				SPDiagnosticsPerformanceCounterProvider spdiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				if (spdiagnosticsPerformanceCounterProvider == null)
				{
					spdiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
				}
				spdiagnosticsPerformanceCounterProvider.AddInstance(category, counter, instance);
				spdiagnosticsPerformanceCounterProvider.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909978U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::AddInstance . Error adding counter '{0}' category '{1}' instance'{2}' Exception '{3}'", new object[]
				{
					category,
					counter,
					instance,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010D77 RID: 68983 RVA: 0x006826F0 File Offset: 0x006808F0
		internal static void RemoveInstance(string category, string instance)
		{
			try
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject", new object[0]));
				}
				SPDiagnosticsPerformanceCounterProvider spdiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				if (spdiagnosticsPerformanceCounterProvider == null)
				{
					spdiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
				}
				spdiagnosticsPerformanceCounterProvider.RemoveInstance(category, instance);
				spdiagnosticsPerformanceCounterProvider.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909979U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemoveInstance . Error removing category '{0}' instance'{1}' Exception '{2}'", new object[]
				{
					category,
					instance,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010D78 RID: 68984 RVA: 0x0068279C File Offset: 0x0068099C
		internal static void RemoveCounter(string category, string counter)
		{
			try
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject", new object[0]));
				}
				SPDiagnosticsPerformanceCounterProvider spdiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				if (spdiagnosticsPerformanceCounterProvider == null)
				{
					spdiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
				}
				spdiagnosticsPerformanceCounterProvider.RemoveCounter(counter, category);
				spdiagnosticsPerformanceCounterProvider.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909980U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemoveCounter . Error removing category '{0}' counter '{1}' Exception '{2}'", new object[]
				{
					category,
					counter,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010D79 RID: 68985 RVA: 0x00682848 File Offset: 0x00680A48
		internal static void RemovePerformanceCounterCategory(string category)
		{
			try
			{
				SPTimerService timerService = SPFarm.Local.TimerService;
				if (timerService == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.InvariantCulture, "CannotFindTimerServiceObject", new object[0]));
				}
				SPDiagnosticsPerformanceCounterProvider spdiagnosticsPerformanceCounterProvider = timerService.GetChild<SPWebFrontEndDiagnosticsPerformanceCounterProvider>(SPWebFrontEndDiagnosticsPerformanceCounterProvider.ObjectName);
				if (spdiagnosticsPerformanceCounterProvider == null)
				{
					spdiagnosticsPerformanceCounterProvider = new SPWebFrontEndDiagnosticsPerformanceCounterProvider(timerService);
				}
				spdiagnosticsPerformanceCounterProvider.RemovePerformanceCounterCategory(category);
				spdiagnosticsPerformanceCounterProvider.Update();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(909981U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "SPDistriburtedCachePerfCounterHelper::RemovePerformanceCounterCategory . Error removing category '{0}' Exception '{1}'", new object[]
				{
					category,
					ex.ToString()
				});
			}
		}

		// Token: 0x06010D7A RID: 68986 RVA: 0x006828F0 File Offset: 0x00680AF0
		internal static void AddDistributedCachePerformanceCounters()
		{
			SPFarm local = SPFarm.Local;
			if (local == null || !local.Properties.ContainsKey("DoNotStorePerfCountersInUsageDB") || local.Properties["DoNotStorePerfCountersInUsageDB"].GetType() != typeof(bool) || !(bool)local.Properties["DoNotStorePerfCountersInUsageDB"])
			{
				SPDistributedCachePerfCounterHelper.AddInstance(".NET CLR Memory", "% Time in GC", "DistributedCacheService");
				SPDistributedCachePerfCounterHelper.AddInstance("Process", "Working Set", "DistributedCacheService");
				SPDistributedCachePerfCounterHelper.AddInstance("Processor", "% Time in GC", "DistributedCacheService");
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Cache Misses", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Cache Miss Percentage", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Data Size Bytes", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Evicted Objects", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Eviction Runs", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Expired Objects", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Memory Evicted", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Object Count", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Objects Returned", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Read Requests", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Read Requests /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Write Operations", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Write Operations /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Retry Exception", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Retry Exception /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Failure Exceptions", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Failure Exceptions /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Get Misses", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Get Misses /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Get Requests", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Get Requests /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Client Requests", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Client Requests /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Requests Served", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Host", "Total Requests Served /sec", false);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Cache Misses", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Cache Miss Percentage", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Data Size Bytes", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Object Count", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Objects Returned", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Read Requests", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Read Requests /sec", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Write Operations", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Write Operations /sec", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Cache Misses /sec", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Client Requests /sec", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Client Requests", true);
				SPDistributedCachePerfCounterHelper.AddCounter("AppFabric Caching:Cache", "Total Eviction Runs", true);
			}
		}

		// Token: 0x06010D7B RID: 68987 RVA: 0x00682BFC File Offset: 0x00680DFC
		internal static void RemoveDistributedCachePerformanceCounters()
		{
			SPDistributedCachePerfCounterHelper.RemoveInstance(".NET CLR Memory", "DistributedCacheService");
			SPDistributedCachePerfCounterHelper.RemoveInstance("Process", "DistributedCacheService");
			SPDistributedCachePerfCounterHelper.RemoveInstance("Processor", "DistributedCacheService");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Cache Misses");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Cache Miss Percentage");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Data Size Bytes");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Evicted Objects");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Eviction Runs");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Expired Objects");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Memory Evicted");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Object Count");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Objects Returned");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Read Requests");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Read Requests /sec");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Write Operations");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Host", "Total Write Operations /sec");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Cache Misses");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Cache Miss Percentage");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Data Size Bytes");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Object Count");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Objects Returned");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Read Requests");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Read Requests /sec");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Write Operations");
			SPDistributedCachePerfCounterHelper.RemoveCounter("AppFabric Caching:Cache", "Total Write Operations /sec");
		}

		// Token: 0x06010D7C RID: 68988 RVA: 0x00682D80 File Offset: 0x00680F80
		public static bool IsDevdashEnabled()
		{
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			return spmonitoredScope != null && spmonitoredScope.IsDeveloperDashboardEnabled;
		}

		// Token: 0x06010D7D RID: 68989 RVA: 0x00682DA0 File Offset: 0x00680FA0
		public static void SetTelemetryData(string usage, string key, int objectSize, CacheOperation op, string methodName, SPDistributedCacheTelemetryData teleData)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(usage, key, objectSize, op, methodName, 1, (op == CacheOperation.Read) ? 1 : 0, teleData, string.Empty);
		}

		// Token: 0x06010D7E RID: 68990 RVA: 0x00682DC8 File Offset: 0x00680FC8
		public static void SetTelemetryData(string usage, string key, int objectSize, CacheOperation op, string methodName, int numberOfObjectsRequested, int numberOfObjectsReturned, SPDistributedCacheTelemetryData teleData)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(usage, key, objectSize, op, methodName, numberOfObjectsRequested, numberOfObjectsReturned, teleData, string.Empty);
		}

		// Token: 0x06010D7F RID: 68991 RVA: 0x00682DEC File Offset: 0x00680FEC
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
				teleData.FailedRequestEndPoint = SPDistributedCachePerfCounterHelper.GetDistributedCacheFailedRequestEndPoint(exceptionMessage);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6833024U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SetTelemetryData:: failed with Exception '{0}'", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06010D80 RID: 68992 RVA: 0x00682E80 File Offset: 0x00681080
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
				ULS.SendTraceTag(6833026U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "GetDistributedCacheFailedRequestEndPoint:: failed with Exception '{0}'", new object[] { ex.ToString() });
			}
			return text;
		}
	}
}
