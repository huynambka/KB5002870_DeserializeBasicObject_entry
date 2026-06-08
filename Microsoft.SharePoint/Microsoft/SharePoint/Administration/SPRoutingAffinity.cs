using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B02 RID: 2818
	internal static class SPRoutingAffinity
	{
		// Token: 0x06007962 RID: 31074
		[DllImport("spnativerequestmodule.dll", CallingConvention = CallingConvention.StdCall)]
		private static extern void RegisterRemoveConnectionDelegate(SPRoutingAffinity.RemoveConnectionAffinityDelegate call);

		// Token: 0x06007963 RID: 31075 RVA: 0x00381CBC File Offset: 0x0037FEBC
		internal static void EnsureUpdateTimer()
		{
			if (!SPRoutingAffinity.s_Initialized)
			{
				lock (SPRoutingAffinity.s_InitializeLock)
				{
					if (!SPRoutingAffinity.s_Initialized)
					{
						SPRoutingAffinity.CreateUpdateTimer();
						SPRoutingAffinity.s_Initialized = true;
					}
				}
			}
		}

		// Token: 0x06007964 RID: 31076 RVA: 0x00381D10 File Offset: 0x0037FF10
		internal static bool IsAffinityMachineRequired(HttpResponse response)
		{
			bool flag = false;
			if (response.StatusCode == 401 && !string.IsNullOrEmpty(response.Headers["WWW-Authenticate"]))
			{
				flag = true;
				ULS.SendTraceTag(532616U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Machine affinity required for this request");
			}
			return flag;
		}

		// Token: 0x06007965 RID: 31077 RVA: 0x00381D60 File Offset: 0x0037FF60
		internal static string GetAffinityIdentifier(HttpRequest request)
		{
			string text = null;
			if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextConnectionId"]))
			{
				text = request.ServerVariables["SPModuleContextConnectionId"];
				ULS.SendTraceTag(532617U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found affinity identifier '{0}'", new object[] { text });
			}
			return text;
		}

		// Token: 0x06007966 RID: 31078 RVA: 0x00381DC0 File Offset: 0x0037FFC0
		internal static string GetRequiredAuthAffinityMachine(HttpRequest request)
		{
			string text = null;
			if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextAuthMachine"]))
			{
				text = request.ServerVariables["SPModuleContextAuthMachine"];
				ULS.SendTraceTag(2176156U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found required auth affinity machine with name '{0}'", new object[] { text });
			}
			return text;
		}

		// Token: 0x06007967 RID: 31079 RVA: 0x00381E20 File Offset: 0x00380020
		internal static void EnsureRequiredAuthAffinityMachine(HttpRequest request, SPRoutingMachineInfo machine)
		{
			string text = string.Empty;
			if (machine != null)
			{
				text = machine.Name;
			}
			request.ServerVariables.Set("SPModuleContextAuthMachine", text);
		}

		// Token: 0x06007968 RID: 31080 RVA: 0x00381E54 File Offset: 0x00380054
		internal static List<string> GetAffinityMachines(HttpRequest request)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextMachine"]))
			{
				string text = request.ServerVariables["SPModuleContextMachine"];
				ULS.SendTraceTag(532618U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found affinity machines with names '{0}'", new object[] { text });
				list.AddRange(text.Split(new string[] { ", " }, StringSplitOptions.RemoveEmptyEntries));
			}
			return list;
		}

		// Token: 0x06007969 RID: 31081 RVA: 0x00381ED4 File Offset: 0x003800D4
		internal static void EnsureAffinityIdentifier(HttpRequest request, string id)
		{
			string text = string.Empty;
			if (id != null)
			{
				text = id;
			}
			request.ServerVariables.Set("SPModuleContextConnectionId", text);
		}

		// Token: 0x0600796A RID: 31082 RVA: 0x00381F00 File Offset: 0x00380100
		internal static void EnsureAffinityMachineName(HttpRequest request, SPRoutingMachineInfo machine)
		{
			List<string> affinityMachines = SPRoutingAffinity.GetAffinityMachines(request);
			if (machine != null && !affinityMachines.Contains(machine.Name))
			{
				affinityMachines.Add(machine.Name);
			}
			string text = string.Join(", ", affinityMachines);
			if (string.IsNullOrEmpty(text))
			{
				text = string.Empty;
			}
			request.ServerVariables.Set("SPModuleContextMachine", text);
		}

		// Token: 0x0600796B RID: 31083 RVA: 0x00381F64 File Offset: 0x00380164
		internal static bool TrySetAffinityTimeout(string affinityId, DateTime timeoutStart)
		{
			bool flag = false;
			if (SPRoutingAffinity.s_AffinityConnectionIdleTime.ContainsKey(affinityId))
			{
				flag = true;
				SPRoutingAffinity.s_AffinityConnectionIdleTime[affinityId] = timeoutStart;
			}
			return flag;
		}

		// Token: 0x0600796C RID: 31084 RVA: 0x00381F90 File Offset: 0x00380190
		internal static void EnsureConnectionAffinity(string affinityId, ServicePoint servicePoint)
		{
			SPRoutingAffinity.EnsureUpdateTimer();
			if (!string.IsNullOrEmpty(affinityId) && servicePoint != null)
			{
				bool flag = false;
				foreach (WeakReference weakReference in SPRoutingAffinity.s_AffinityConnections.Keys)
				{
					if (weakReference != null && weakReference.IsAlive && weakReference.Target as ServicePoint == servicePoint)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					if (SPRoutingAffinity.s_AffinityConnections.TryAdd(new WeakReference(servicePoint), servicePoint.Address))
					{
						SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionEndpointsCurrent, 1L);
					}
				}
				else
				{
					SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsReusedPerSec, 1L);
				}
				if (SPRoutingAffinity.s_AffinityConnectionIdleTime.TryAdd(affinityId, DateTime.Now))
				{
					SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsCurrent, 1L);
				}
				SPRoutingAffinity.TrySetAffinityTimeout(affinityId, DateTime.Now);
				if (SPRoutingAffinity.s_RemoveConnectionDelegate != null)
				{
					SPRoutingAffinity.RegisterRemoveConnectionDelegate(SPRoutingAffinity.s_RemoveConnectionDelegate);
				}
			}
		}

		// Token: 0x0600796D RID: 31085 RVA: 0x0038209C File Offset: 0x0038029C
		internal static void RemoveConnectionAffinity(string affinityId)
		{
			try
			{
				bool flag = false;
				foreach (WeakReference weakReference in SPRoutingAffinity.s_AffinityConnections.Keys)
				{
					ServicePoint servicePoint;
					Uri uri;
					if (weakReference != null && weakReference.IsAlive && (servicePoint = weakReference.Target as ServicePoint) != null)
					{
						if (servicePoint.CloseConnectionGroup(affinityId))
						{
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(1120161U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Failed to close connection group with id '{0}', may not exist for endpoint '{1}'", new object[] { affinityId, servicePoint.Address });
						}
					}
					else if (SPRoutingAffinity.s_AffinityConnections.TryRemove(weakReference, out uri))
					{
						SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionEndpointsCurrent, -1L);
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(1323860U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Affinity Id not found in available connections: '{0}'", new object[] { affinityId });
				}
				DateTime dateTime;
				if (SPRoutingAffinity.s_AffinityConnectionIdleTime.TryRemove(affinityId, out dateTime))
				{
					SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsCurrent, -1L);
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600796E RID: 31086 RVA: 0x003821EC File Offset: 0x003803EC
		private static void CreateUpdateTimer()
		{
			if (SPRoutingAffinity.s_UpdateTimer != null)
			{
				SPRoutingAffinity.s_UpdateTimer.Dispose();
			}
			SPRoutingAffinity.s_UpdateTimer = new Timer(new TimerCallback(SPRoutingAffinity.UpdateDataTimerCallBack), null, (long)(SPRoutingAffinity.s_MaxIdleTime.TotalMilliseconds / 2.0), -1L);
		}

		// Token: 0x0600796F RID: 31087 RVA: 0x00382238 File Offset: 0x00380438
		private static void UpdateDataTimerCallBack(object state)
		{
			try
			{
				using (new SPMonitoredScope(true, "SPRequestManagementConnectionCleanup Callback", TraceSeverity.VerboseEx, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(1000U)
				}))
				{
					lock (SPRoutingAffinity.s_UpdateLock)
					{
						ULS.SendTraceTag(1323861U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Removing idle connections, current connection count is '{0}'", new object[] { SPRoutingAffinity.s_AffinityConnectionIdleTime.Count });
						ULS.SendTraceTag(1323862U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Removing stale and removed connection endpoints, current connection endpoint count is '{0}'", new object[] { SPRoutingAffinity.s_AffinityConnections.Count });
						foreach (KeyValuePair<string, DateTime> keyValuePair in SPRoutingAffinity.s_AffinityConnectionIdleTime)
						{
							if (DateTime.Now - keyValuePair.Value > SPRoutingAffinity.s_MaxIdleTime)
							{
								SPRoutingAffinity.RemoveConnectionAffinity(keyValuePair.Key);
							}
						}
						ULS.SendTraceTag(1323863U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Done removing idle connections, current connection count is '{0}'", new object[] { SPRoutingAffinity.s_AffinityConnectionIdleTime.Count });
						ULS.SendTraceTag(1323864U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Done removing stale and removed connection endpoints, current connection endpoint count is '{0}'", new object[] { SPRoutingAffinity.s_AffinityConnections.Count });
						SPRoutingAffinity.CreateUpdateTimer();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x040044F0 RID: 17648
		private const string c_SPModuleContextConnectionId = "SPModuleContextConnectionId";

		// Token: 0x040044F1 RID: 17649
		private const string c_SPModuleContextMachine = "SPModuleContextMachine";

		// Token: 0x040044F2 RID: 17650
		private const string c_SPModuleContextAuthMachine = "SPModuleContextAuthMachine";

		// Token: 0x040044F3 RID: 17651
		private const string c_SPModuleContextMachineSeperator = ", ";

		// Token: 0x040044F4 RID: 17652
		private static TimeSpan s_MaxIdleTime = TimeSpan.FromSeconds(30.0);

		// Token: 0x040044F5 RID: 17653
		private static Timer s_UpdateTimer;

		// Token: 0x040044F6 RID: 17654
		private static bool s_Initialized = false;

		// Token: 0x040044F7 RID: 17655
		private static object s_InitializeLock = new object();

		// Token: 0x040044F8 RID: 17656
		private static object s_UpdateLock = new object();

		// Token: 0x040044F9 RID: 17657
		private static ConcurrentDictionary<string, DateTime> s_AffinityConnectionIdleTime = new ConcurrentDictionary<string, DateTime>();

		// Token: 0x040044FA RID: 17658
		private static ConcurrentDictionary<WeakReference, Uri> s_AffinityConnections = new ConcurrentDictionary<WeakReference, Uri>();

		// Token: 0x040044FB RID: 17659
		private static SPRoutingAffinity.RemoveConnectionAffinityDelegate s_RemoveConnectionDelegate = new SPRoutingAffinity.RemoveConnectionAffinityDelegate(SPRoutingAffinity.RemoveConnectionAffinity);

		// Token: 0x02000B03 RID: 2819
		// (Invoke) Token: 0x06007972 RID: 31090
		private delegate void RemoveConnectionAffinityDelegate([MarshalAs(UnmanagedType.LPWStr)] [In] string affinityId);
	}
}
