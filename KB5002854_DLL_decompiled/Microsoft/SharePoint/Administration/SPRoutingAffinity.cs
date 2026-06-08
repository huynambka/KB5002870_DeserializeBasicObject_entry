using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal static class SPRoutingAffinity
{
	private delegate void RemoveConnectionAffinityDelegate([In][MarshalAs(UnmanagedType.LPWStr)] string affinityId);

	private const string c_SPModuleContextConnectionId = "SPModuleContextConnectionId";

	private const string c_SPModuleContextMachine = "SPModuleContextMachine";

	private const string c_SPModuleContextAuthMachine = "SPModuleContextAuthMachine";

	private const string c_SPModuleContextMachineSeperator = ", ";

	private static TimeSpan s_MaxIdleTime = TimeSpan.FromSeconds(30.0);

	private static Timer s_UpdateTimer;

	private static bool s_Initialized = false;

	private static object s_InitializeLock = new object();

	private static object s_UpdateLock = new object();

	private static ConcurrentDictionary<string, DateTime> s_AffinityConnectionIdleTime = new ConcurrentDictionary<string, DateTime>();

	private static ConcurrentDictionary<WeakReference, Uri> s_AffinityConnections = new ConcurrentDictionary<WeakReference, Uri>();

	private static RemoveConnectionAffinityDelegate s_RemoveConnectionDelegate = RemoveConnectionAffinity;

	[DllImport("spnativerequestmodule.dll", CallingConvention = CallingConvention.StdCall)]
	private static extern void RegisterRemoveConnectionDelegate(RemoveConnectionAffinityDelegate call);

	internal static void EnsureUpdateTimer()
	{
		if (s_Initialized)
		{
			return;
		}
		lock (s_InitializeLock)
		{
			if (!s_Initialized)
			{
				CreateUpdateTimer();
				s_Initialized = true;
			}
		}
	}

	internal static bool IsAffinityMachineRequired(HttpResponse response)
	{
		bool result = false;
		if (response.StatusCode == 401 && !string.IsNullOrEmpty(response.Headers["WWW-Authenticate"]))
		{
			result = true;
			ULS.SendTraceTag(532616u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Machine affinity required for this request");
		}
		return result;
	}

	internal static string GetAffinityIdentifier(HttpRequest request)
	{
		string text = null;
		if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextConnectionId"]))
		{
			text = request.ServerVariables["SPModuleContextConnectionId"];
			ULS.SendTraceTag(532617u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found affinity identifier '{0}'", text);
		}
		return text;
	}

	internal static string GetRequiredAuthAffinityMachine(HttpRequest request)
	{
		string text = null;
		if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextAuthMachine"]))
		{
			text = request.ServerVariables["SPModuleContextAuthMachine"];
			ULS.SendTraceTag(2176156u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found required auth affinity machine with name '{0}'", text);
		}
		return text;
	}

	internal static void EnsureRequiredAuthAffinityMachine(HttpRequest request, SPRoutingMachineInfo machine)
	{
		string value = string.Empty;
		if (machine != null)
		{
			value = machine.Name;
		}
		request.ServerVariables.Set("SPModuleContextAuthMachine", value);
	}

	internal static List<string> GetAffinityMachines(HttpRequest request)
	{
		List<string> list = new List<string>();
		if (!string.IsNullOrEmpty(request.ServerVariables["SPModuleContextMachine"]))
		{
			string text = request.ServerVariables["SPModuleContextMachine"];
			ULS.SendTraceTag(532618u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Found affinity machines with names '{0}'", text);
			list.AddRange(text.Split(new string[1] { ", " }, StringSplitOptions.RemoveEmptyEntries));
		}
		return list;
	}

	internal static void EnsureAffinityIdentifier(HttpRequest request, string id)
	{
		string value = string.Empty;
		if (id != null)
		{
			value = id;
		}
		request.ServerVariables.Set("SPModuleContextConnectionId", value);
	}

	internal static void EnsureAffinityMachineName(HttpRequest request, SPRoutingMachineInfo machine)
	{
		List<string> affinityMachines = GetAffinityMachines(request);
		if (machine != null && !affinityMachines.Contains(machine.Name))
		{
			affinityMachines.Add(machine.Name);
		}
		string value = string.Join(", ", affinityMachines);
		if (string.IsNullOrEmpty(value))
		{
			value = string.Empty;
		}
		request.ServerVariables.Set("SPModuleContextMachine", value);
	}

	internal static bool TrySetAffinityTimeout(string affinityId, DateTime timeoutStart)
	{
		bool result = false;
		if (s_AffinityConnectionIdleTime.ContainsKey(affinityId))
		{
			result = true;
			s_AffinityConnectionIdleTime[affinityId] = timeoutStart;
		}
		return result;
	}

	internal static void EnsureConnectionAffinity(string affinityId, ServicePoint servicePoint)
	{
		EnsureUpdateTimer();
		if (string.IsNullOrEmpty(affinityId) || servicePoint == null)
		{
			return;
		}
		bool flag = false;
		foreach (WeakReference key in s_AffinityConnections.Keys)
		{
			if (key != null && key.IsAlive && key.Target as ServicePoint == servicePoint)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (s_AffinityConnections.TryAdd(new WeakReference(servicePoint), servicePoint.Address))
			{
				SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionEndpointsCurrent, 1L);
			}
		}
		else
		{
			SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsReusedPerSec, 1L);
		}
		if (s_AffinityConnectionIdleTime.TryAdd(affinityId, DateTime.Now))
		{
			SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsCurrent, 1L);
		}
		TrySetAffinityTimeout(affinityId, DateTime.Now);
		if (s_RemoveConnectionDelegate != null)
		{
			RegisterRemoveConnectionDelegate(s_RemoveConnectionDelegate);
		}
	}

	internal static void RemoveConnectionAffinity(string affinityId)
	{
		try
		{
			bool flag = false;
			foreach (WeakReference key in s_AffinityConnections.Keys)
			{
				ServicePoint servicePoint = null;
				Uri value;
				if (key != null && key.IsAlive && key.Target is ServicePoint servicePoint2)
				{
					if (servicePoint2.CloseConnectionGroup(affinityId))
					{
						flag = true;
						continue;
					}
					ULS.SendTraceTag(1120161u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.VerboseEx, "Failed to close connection group with id '{0}', may not exist for endpoint '{1}'", affinityId, servicePoint2.Address);
				}
				else if (s_AffinityConnections.TryRemove(key, out value))
				{
					SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionEndpointsCurrent, -1L);
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(1323860u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Affinity Id not found in available connections: '{0}'", affinityId);
			}
			if (s_AffinityConnectionIdleTime.TryRemove(affinityId, out var _))
			{
				SPRequestManagementPerformanceCounters.GetInstance(string.Empty).PerfmonIncrement(PCID.ConnectionsCurrent, -1L);
			}
		}
		catch
		{
		}
	}

	private static void CreateUpdateTimer()
	{
		if (s_UpdateTimer != null)
		{
			s_UpdateTimer.Dispose();
		}
		s_UpdateTimer = new Timer(UpdateDataTimerCallBack, null, (long)(s_MaxIdleTime.TotalMilliseconds / 2.0), -1L);
	}

	private static void UpdateDataTimerCallBack(object state)
	{
		try
		{
			using (new SPMonitoredScope(true, "SPRequestManagementConnectionCleanup Callback", TraceSeverity.VerboseEx, new SPExecutionTimeCounter(1000u)))
			{
				lock (s_UpdateLock)
				{
					ULS.SendTraceTag(1323861u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Removing idle connections, current connection count is '{0}'", s_AffinityConnectionIdleTime.Count);
					ULS.SendTraceTag(1323862u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Removing stale and removed connection endpoints, current connection endpoint count is '{0}'", s_AffinityConnections.Count);
					foreach (KeyValuePair<string, DateTime> item in s_AffinityConnectionIdleTime)
					{
						if (DateTime.Now - item.Value > s_MaxIdleTime)
						{
							RemoveConnectionAffinity(item.Key);
						}
					}
					ULS.SendTraceTag(1323863u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Done removing idle connections, current connection count is '{0}'", s_AffinityConnectionIdleTime.Count);
					ULS.SendTraceTag(1323864u, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "Done removing stale and removed connection endpoints, current connection endpoint count is '{0}'", s_AffinityConnections.Count);
					CreateUpdateTimer();
				}
			}
		}
		catch
		{
		}
	}
}
