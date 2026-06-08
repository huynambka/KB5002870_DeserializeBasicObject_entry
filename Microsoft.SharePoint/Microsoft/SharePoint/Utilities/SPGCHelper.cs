using System;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200204C RID: 8268
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPGCHelper
	{
		// Token: 0x06014577 RID: 83319 RVA: 0x007DF278 File Offset: 0x007DD478
		private SPGCHelper()
		{
		}

		// Token: 0x1700619F RID: 24991
		// (get) Token: 0x06014578 RID: 83320 RVA: 0x007DF287 File Offset: 0x007DD487
		public static SPGCHelper Local
		{
			get
			{
				return SPGCHelper.m_Local;
			}
		}

		// Token: 0x170061A0 RID: 24992
		// (get) Token: 0x06014579 RID: 83321 RVA: 0x007DF290 File Offset: 0x007DD490
		private bool CompactLOH
		{
			get
			{
				bool flag = true;
				try
				{
					flag = !SPFarm.CheckFlag(ServerDebugFlags.DisableForceLOHCompaction);
					if (!SPKillSwitch.IsActivated(new Guid("994f75ed-d615-443c-813f-42a4a06ee6c0"), "08/10/2017", "SPEED_CompactLOH_KillSwitch") && flag && SPMemoryInspector.GetServerProperty<bool>("DisableLOHCompaction", false))
					{
						flag = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5006785U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Encountered exception when trying to access SPFarm LOH compaction setting: {0}", new object[] { ex });
				}
				return flag;
			}
		}

		// Token: 0x0601457A RID: 83322 RVA: 0x007DF310 File Offset: 0x007DD510
		public static void GCCollect(uint tagID, ULSCat categoryID)
		{
			GC.Collect();
			if (!SPKillSwitch.IsActivated(SPGCHelper.s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
			{
				SPGCHelper.LogGCCollect(tagID, categoryID, null);
			}
		}

		// Token: 0x0601457B RID: 83323 RVA: 0x007DF338 File Offset: 0x007DD538
		public static void GCCollect(uint tagID, ULSCat categoryID, int generation)
		{
			GC.Collect(generation);
			if (!SPKillSwitch.IsActivated(SPGCHelper.s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
			{
				SPGCHelper.LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}]", new object[] { generation }));
			}
		}

		// Token: 0x0601457C RID: 83324 RVA: 0x007DF388 File Offset: 0x007DD588
		public static void GCCollect(uint tagID, ULSCat categoryID, int generation, GCCollectionMode mode)
		{
			GC.Collect(generation, mode);
			if (!SPKillSwitch.IsActivated(SPGCHelper.s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
			{
				SPGCHelper.LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}, mode={1}]", new object[] { generation, mode }));
			}
		}

		// Token: 0x0601457D RID: 83325 RVA: 0x007DF3E4 File Offset: 0x007DD5E4
		public static void GCCollect(uint tagID, ULSCat categoryID, int generation, GCCollectionMode mode, bool blocking)
		{
			GC.Collect(generation, mode, blocking);
			if (!SPKillSwitch.IsActivated(SPGCHelper.s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
			{
				SPGCHelper.LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}, mode={1}, blocking={2}]", new object[] { generation, mode, blocking }));
			}
		}

		// Token: 0x0601457E RID: 83326 RVA: 0x007DF44C File Offset: 0x007DD64C
		private static void LogGCCollect(uint tagID, ULSCat categoryID, string paramsString)
		{
			bool flag = SPSecurity.CurrentProcessIsWebServer();
			ULS.SendTraceTag(tagID, categoryID, flag ? ULSTraceLevel.High : ULSTraceLevel.Medium, "Forced a GC collect {0} in Process [{1}], Process Id [{2}], Thread Id [{3}], App Pool name [{4}]. Stack trace: {5}", new object[]
			{
				paramsString,
				SPSecurity.ProcessName,
				SPSecurity.ProcessId,
				SPKernel32.GetCurrentThreadId(),
				flag ? SPUtility.GetApplicationPoolName() : "N/A",
				SPUtility.StackTraceString(categoryID, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose)
			});
		}

		// Token: 0x0601457F RID: 83327 RVA: 0x007DF4C8 File Offset: 0x007DD6C8
		public void TriggerLOHCompactionForNextFullGC()
		{
			try
			{
				Type type = Type.GetType("System.Runtime.GCSettings", false, false);
				if (type != null)
				{
					PropertyInfo property = type.GetProperty("LargeObjectHeapCompactionMode", BindingFlags.Static | BindingFlags.Public);
					if (property != null)
					{
						MethodInfo setMethod = property.GetSetMethod();
						if (setMethod != null)
						{
							setMethod.Invoke(null, new object[] { 2 });
							ULS.SendTraceTag(5006786U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "LargeObjectHeapCompactionMode set.  Next full GC will attempt to compact LOH heap.");
						}
						else
						{
							ULS.SendTraceTag(5006787U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find LargeObjectHeapCompactionMode setter.");
						}
					}
					else
					{
						ULS.SendTraceTag(5006788U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find LargeObjectHeapCompactionMode.");
					}
				}
				else
				{
					ULS.SendTraceTag(5006789U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find GCSettings.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5006790U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Monitorable, "Encountered exception when trying to access GC LOH compaction setting: {0}", new object[] { ex });
			}
		}

		// Token: 0x06014580 RID: 83328 RVA: 0x007DF5CC File Offset: 0x007DD7CC
		internal bool TryToRunGCCollection()
		{
			long processWorkingSet = SPGCHelper.GetProcessWorkingSet();
			if (processWorkingSet > 0L)
			{
				ULS.SendTraceTag(1714777970U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Working Set before run GC {0} MB", new object[] { (double)processWorkingSet / 1048576.0 });
			}
			if (this.CompactLOH)
			{
				this.TriggerLOHCompactionForNextFullGC();
			}
			SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381528U), ULSCat.msoulscat_WSS_Throttle, GC.MaxGeneration, GCCollectionMode.Forced);
			GC.WaitForPendingFinalizers();
			bool flag = true;
			long processWorkingSet2 = SPGCHelper.GetProcessWorkingSet();
			if (processWorkingSet2 > 0L)
			{
				ULS.SendTraceTag(1714777971U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Working Set after run GC {0} MB", new object[] { (double)processWorkingSet2 / 1048576.0 });
			}
			return flag;
		}

		// Token: 0x06014581 RID: 83329 RVA: 0x007DF688 File Offset: 0x007DD888
		public void CheckAndRunGCIfRequired(SPPerformanceInspector inspector)
		{
			if (inspector == null)
			{
				throw new ArgumentNullException("inspector");
			}
			if (inspector.IsInThrottling() && this.IsUnderMemoryPressure(inspector) && !this.m_HasEverRunGCInThrottlingPeriod)
			{
				if (GC.CollectionCount(GC.MaxGeneration) > this.m_GCCollectionCount)
				{
					ULS.SendTraceTag(1701339449U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Skip a Full GC since it has been run already");
				}
				else
				{
					this.TryToRunGCCollection();
					this.m_HasEverRunGCInThrottlingPeriod = true;
				}
			}
			else if (!inspector.IsInThrottling())
			{
				this.m_HasEverRunGCInThrottlingPeriod = false;
			}
			if (this.m_GCCollectionCount < GC.CollectionCount(GC.MaxGeneration) && this.CompactLOH)
			{
				this.TriggerLOHCompactionForNextFullGC();
			}
			this.m_GCCollectionCount = GC.CollectionCount(GC.MaxGeneration);
		}

		// Token: 0x06014582 RID: 83330 RVA: 0x007DF738 File Offset: 0x007DD938
		private bool IsUnderMemoryPressure(SPPerformanceInspector inspector)
		{
			bool flag = false;
			foreach (SPSystemPerformanceMonitor spsystemPerformanceMonitor in inspector.ExcessiveMonitors)
			{
				SPSystemPerformanceCounterMonitor spsystemPerformanceCounterMonitor = spsystemPerformanceMonitor as SPSystemPerformanceCounterMonitor;
				if (spsystemPerformanceCounterMonitor != null && spsystemPerformanceCounterMonitor.Category.Equals("Memory", StringComparison.OrdinalIgnoreCase) && spsystemPerformanceCounterMonitor.Counter.Equals("Available Mbytes", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06014583 RID: 83331 RVA: 0x007DF7B4 File Offset: 0x007DD9B4
		private static long GetProcessWorkingSet()
		{
			long num = 0L;
			try
			{
				num = Environment.WorkingSet;
			}
			catch
			{
				ULS.SendTraceTag(1714777972U, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Fail to get Working Set");
			}
			return num;
		}

		// Token: 0x0400D500 RID: 54528
		private static SPGCHelper m_Local = new SPGCHelper();

		// Token: 0x0400D501 RID: 54529
		private static readonly Guid s_LogGCCollectKillSwitch = new Guid("d99cf5ea-025a-458c-8519-f872482c31d9");

		// Token: 0x0400D502 RID: 54530
		private int m_GCCollectionCount = -1;

		// Token: 0x0400D503 RID: 54531
		private bool m_HasEverRunGCInThrottlingPeriod;
	}
}
