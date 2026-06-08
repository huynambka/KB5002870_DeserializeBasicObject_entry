using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPCPUCycleData : IDisposable
{
	[ThreadStatic]
	internal static SPCPUCycleData s_ActiveCPUCycleData;

	private SPCPUCycleData m_PreviousCPUCycleData;

	private ulong m_StartTicks;

	private ulong m_EndTicks;

	private int m_threadId;

	private bool m_IsDisposed;

	private SPCPUCycleCounter m_CPUCounter;

	private SPCPUCycleCounter OwnerCPUCounter => m_CPUCounter;

	private string OwnerMonitoredScopeLogging
	{
		get
		{
			SPMonitoredScope sPMonitoredScope = null;
			if (OwnerCPUCounter != null && OwnerCPUCounter.OwnerScope != null)
			{
				sPMonitoredScope = OwnerCPUCounter.OwnerScope;
			}
			if (sPMonitoredScope != null)
			{
				return $"(Name={sPMonitoredScope.Name}, ScopeId={sPMonitoredScope.ScopeId}, ThreadId={sPMonitoredScope.ThreadId}, CorrelationId={sPMonitoredScope.Id})";
			}
			return "(NULL)";
		}
	}

	public int ThreadId => m_threadId;

	private SPMonitoredScope OwnerScope
	{
		get
		{
			SPMonitoredScope sPMonitoredScope = null;
			if (OwnerCPUCounter != null)
			{
				sPMonitoredScope = OwnerCPUCounter.OwnerScope;
			}
			if (sPMonitoredScope == null)
			{
				ULS.SendTraceWithCallStackTag(6695044u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, string.Format("CPUCycleData does not have {0} set.", (OwnerCPUCounter == null) ? "Owner Counter" : "Owner Scope"));
			}
			return sPMonitoredScope;
		}
	}

	public SPCPUCycleData()
		: this(null)
	{
	}

	internal SPCPUCycleData(SPCPUCycleCounter cpuCounter)
	{
		m_CPUCounter = cpuCounter;
		Activate();
	}

	private void Deactivate()
	{
		if (this != s_ActiveCPUCycleData)
		{
			int currentThreadId = SPKernel32.GetCurrentThreadId();
			if (m_threadId != currentThreadId)
			{
				ULS.SendTraceWithCallStackTag(6695005u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Being disposed SPCPUCycleData of MonitoredScope {0} is not active on this thread because thread switched: [Constructing Thread: {1}] [Disposing Thread: {2}]", OwnerMonitoredScopeLogging, m_threadId, currentThreadId);
			}
			else
			{
				ULS.SendTraceWithCallStackTag(6695006u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Being disposed SPCPUCycleData of MonitoredScope {0} is not active on this thread (threadId:{1}) because monitored scope or CPUCycleDate is disposed out of order.", OwnerMonitoredScopeLogging, currentThreadId);
			}
			return;
		}
		s_ActiveCPUCycleData.StopMeasurement();
		SPCPUCycleData previousCPUCycleData = s_ActiveCPUCycleData.m_PreviousCPUCycleData;
		int num = 1000;
		while (previousCPUCycleData != null && previousCPUCycleData.m_IsDisposed && num-- > 0)
		{
			previousCPUCycleData = previousCPUCycleData.m_PreviousCPUCycleData;
		}
		if (num < 0)
		{
			ULS.SendTraceTag(6695007u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "We can not find previous CPUCycleData that is not disposed in the stack after 1000 iterations. We might have a leak of CPUCycleData objects or there is an infinite loop.");
			if (previousCPUCycleData != null)
			{
				previousCPUCycleData.m_PreviousCPUCycleData = null;
			}
		}
		s_ActiveCPUCycleData.m_PreviousCPUCycleData = null;
		s_ActiveCPUCycleData = previousCPUCycleData;
		if (s_ActiveCPUCycleData != null && !s_ActiveCPUCycleData.m_IsDisposed)
		{
			s_ActiveCPUCycleData.StartMeasurement();
		}
	}

	private void Activate()
	{
		if (this == s_ActiveCPUCycleData)
		{
			ULS.SendTraceWithCallStackTag(6695011u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, $"SPCPUCycleData of Monitored Scope {OwnerMonitoredScopeLogging} is currently active, should not be activated again, something is wrong");
			return;
		}
		if (s_ActiveCPUCycleData != null && !s_ActiveCPUCycleData.m_IsDisposed)
		{
			s_ActiveCPUCycleData.StopMeasurement();
		}
		m_PreviousCPUCycleData = s_ActiveCPUCycleData;
		s_ActiveCPUCycleData = this;
		s_ActiveCPUCycleData.StartMeasurement();
	}

	private void StartMeasurement()
	{
		if (this != s_ActiveCPUCycleData || m_IsDisposed)
		{
			ULS.SendTraceTag(6695041u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPCPUCycleData of Monitored Scope {0} is not active on current thread {1}, can not start measure CPU", OwnerMonitoredScopeLogging, SPKernel32.GetCurrentThreadId());
		}
		m_threadId = SPKernel32.GetCurrentThreadId();
		IntPtr currentThread = SPKernel32.GetCurrentThread();
		if (!SPKernel32.QueryThreadCycleTime(currentThread, out m_StartTicks))
		{
			ULS.SendTraceTag(816074u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", Marshal.GetLastWin32Error());
		}
	}

	private void StopMeasurement()
	{
		int currentThreadId = SPKernel32.GetCurrentThreadId();
		if (currentThreadId != m_threadId)
		{
			ULS.SendTraceWithCallStackTag(6695042u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "SPCPUCycleCounter of MonitoredScope {0} started and stopped on different threads. Started on Thread {1}, stopped on Thread {2}", OwnerMonitoredScopeLogging, m_threadId, currentThreadId);
			return;
		}
		IntPtr currentThread = SPKernel32.GetCurrentThread();
		if (!SPKernel32.QueryThreadCycleTime(currentThread, out m_EndTicks))
		{
			ULS.SendTraceTag(6695043u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", Marshal.GetLastWin32Error());
		}
		long num = (long)((m_EndTicks > m_StartTicks) ? (m_EndTicks - m_StartTicks) : 0);
		if (num > 0)
		{
			AddDataToScope(num, OwnerScope);
		}
	}

	public void Dispose()
	{
		Dispose(checkThreadId: true);
	}

	internal void Dispose(bool checkThreadId)
	{
		if (!m_IsDisposed)
		{
			Deactivate();
			m_IsDisposed = true;
		}
	}

	internal static void AddDataToScope(long cycles, SPMonitoredScope scope)
	{
		while (scope != null)
		{
			scope.GetMonitor<SPCPUCycleCounter>()?.IncrementCycles(cycles);
			scope = scope.Parent;
		}
	}
}
