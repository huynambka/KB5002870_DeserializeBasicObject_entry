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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPGCHelper
{
	private static SPGCHelper m_Local = new SPGCHelper();

	private static readonly Guid s_LogGCCollectKillSwitch = new Guid("d99cf5ea-025a-458c-8519-f872482c31d9");

	private int m_GCCollectionCount = -1;

	private bool m_HasEverRunGCInThrottlingPeriod;

	public static SPGCHelper Local => m_Local;

	private bool CompactLOH
	{
		get
		{
			bool flag = true;
			try
			{
				flag = !SPFarm.CheckFlag((ServerDebugFlags)29);
				if (!SPKillSwitch.IsActivated(new Guid("994f75ed-d615-443c-813f-42a4a06ee6c0"), "08/10/2017", "SPEED_CompactLOH_KillSwitch") && flag && SPMemoryInspector.GetServerProperty("DisableLOHCompaction", defaultValue: false))
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5006785u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.High, "Encountered exception when trying to access SPFarm LOH compaction setting: {0}", ex);
			}
			return flag;
		}
	}

	private SPGCHelper()
	{
	}

	public static void GCCollect(uint tagID, ULSCat categoryID)
	{
		GC.Collect();
		if (!SPKillSwitch.IsActivated(s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
		{
			LogGCCollect(tagID, categoryID, null);
		}
	}

	public static void GCCollect(uint tagID, ULSCat categoryID, int generation)
	{
		GC.Collect(generation);
		if (!SPKillSwitch.IsActivated(s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
		{
			LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}]", new object[1] { generation }));
		}
	}

	public static void GCCollect(uint tagID, ULSCat categoryID, int generation, GCCollectionMode mode)
	{
		GC.Collect(generation, mode);
		if (!SPKillSwitch.IsActivated(s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
		{
			LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}, mode={1}]", new object[2] { generation, mode }));
		}
	}

	public static void GCCollect(uint tagID, ULSCat categoryID, int generation, GCCollectionMode mode, bool blocking)
	{
		GC.Collect(generation, mode, blocking);
		if (!SPKillSwitch.IsActivated(s_LogGCCollectKillSwitch, "08/10/2017", "SPEED_Log_GCCollect_KillSwitch"))
		{
			LogGCCollect(tagID, categoryID, string.Format(CultureInfo.InvariantCulture, "[generation={0}, mode={1}, blocking={2}]", new object[3] { generation, mode, blocking }));
		}
	}

	private static void LogGCCollect(uint tagID, ULSCat categoryID, string paramsString)
	{
		bool flag = SPSecurity.CurrentProcessIsWebServer();
		ULS.SendTraceTag(tagID, categoryID, flag ? ULSTraceLevel.High : ULSTraceLevel.Medium, "Forced a GC collect {0} in Process [{1}], Process Id [{2}], Thread Id [{3}], App Pool name [{4}]. Stack trace: {5}", paramsString, SPSecurity.ProcessName, SPSecurity.ProcessId, SPKernel32.GetCurrentThreadId(), flag ? SPUtility.GetApplicationPoolName() : "N/A", SPUtility.StackTraceString(categoryID, flag ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose));
	}

	public void TriggerLOHCompactionForNextFullGC()
	{
		try
		{
			Type type = Type.GetType("System.Runtime.GCSettings", throwOnError: false, ignoreCase: false);
			if (type != null)
			{
				PropertyInfo property = type.GetProperty("LargeObjectHeapCompactionMode", BindingFlags.Static | BindingFlags.Public);
				if (property != null)
				{
					MethodInfo setMethod = property.GetSetMethod();
					if (setMethod != null)
					{
						setMethod.Invoke(null, new object[1] { 2 });
						ULS.SendTraceTag(5006786u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "LargeObjectHeapCompactionMode set.  Next full GC will attempt to compact LOH heap.");
					}
					else
					{
						ULS.SendTraceTag(5006787u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find LargeObjectHeapCompactionMode setter.");
					}
				}
				else
				{
					ULS.SendTraceTag(5006788u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find LargeObjectHeapCompactionMode.");
				}
			}
			else
			{
				ULS.SendTraceTag(5006789u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Verbose, "SPGCHelper could not find GCSettings.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5006790u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Monitorable, "Encountered exception when trying to access GC LOH compaction setting: {0}", ex);
		}
	}

	internal bool TryToRunGCCollection()
	{
		bool flag = false;
		long processWorkingSet = GetProcessWorkingSet();
		if (processWorkingSet > 0)
		{
			ULS.SendTraceTag(1714777970u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Working Set before run GC {0} MB", (double)processWorkingSet / 1048576.0);
		}
		if (CompactLOH)
		{
			TriggerLOHCompactionForNextFullGC();
		}
		GCCollect(TaggingUtilities.ReserveTag(24381528u), ULSCat.msoulscat_WSS_Throttle, GC.MaxGeneration, GCCollectionMode.Forced);
		GC.WaitForPendingFinalizers();
		flag = true;
		long processWorkingSet2 = GetProcessWorkingSet();
		if (processWorkingSet2 > 0)
		{
			ULS.SendTraceTag(1714777971u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Working Set after run GC {0} MB", (double)processWorkingSet2 / 1048576.0);
		}
		return flag;
	}

	public void CheckAndRunGCIfRequired(SPPerformanceInspector inspector)
	{
		if (inspector == null)
		{
			throw new ArgumentNullException("inspector");
		}
		if (inspector.IsInThrottling() && IsUnderMemoryPressure(inspector) && !m_HasEverRunGCInThrottlingPeriod)
		{
			if (GC.CollectionCount(GC.MaxGeneration) > m_GCCollectionCount)
			{
				ULS.SendTraceTag(1701339449u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Skip a Full GC since it has been run already");
			}
			else
			{
				TryToRunGCCollection();
				m_HasEverRunGCInThrottlingPeriod = true;
			}
		}
		else if (!inspector.IsInThrottling())
		{
			m_HasEverRunGCInThrottlingPeriod = false;
		}
		if (m_GCCollectionCount < GC.CollectionCount(GC.MaxGeneration) && CompactLOH)
		{
			TriggerLOHCompactionForNextFullGC();
		}
		m_GCCollectionCount = GC.CollectionCount(GC.MaxGeneration);
	}

	private bool IsUnderMemoryPressure(SPPerformanceInspector inspector)
	{
		bool result = false;
		foreach (SPSystemPerformanceMonitor excessiveMonitor in inspector.ExcessiveMonitors)
		{
			if (excessiveMonitor is SPSystemPerformanceCounterMonitor sPSystemPerformanceCounterMonitor && sPSystemPerformanceCounterMonitor.Category.Equals("Memory", StringComparison.OrdinalIgnoreCase) && sPSystemPerformanceCounterMonitor.Counter.Equals("Available Mbytes", StringComparison.OrdinalIgnoreCase))
			{
				result = true;
			}
		}
		return result;
	}

	private static long GetProcessWorkingSet()
	{
		long result = 0L;
		try
		{
			result = Environment.WorkingSet;
		}
		catch
		{
			ULS.SendTraceTag(1714777972u, ULSCat.msoulscat_WSS_Throttle, ULSTraceLevel.Medium, "Fail to get Working Set");
		}
		return result;
	}
}
