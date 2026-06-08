using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201E RID: 8222
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCPUCycleData : IDisposable
	{
		// Token: 0x1700616D RID: 24941
		// (get) Token: 0x06014439 RID: 83001 RVA: 0x007D5851 File Offset: 0x007D3A51
		private SPCPUCycleCounter OwnerCPUCounter
		{
			get
			{
				return this.m_CPUCounter;
			}
		}

		// Token: 0x1700616E RID: 24942
		// (get) Token: 0x0601443A RID: 83002 RVA: 0x007D585C File Offset: 0x007D3A5C
		private string OwnerMonitoredScopeLogging
		{
			get
			{
				SPMonitoredScope spmonitoredScope = null;
				if (this.OwnerCPUCounter != null && this.OwnerCPUCounter.OwnerScope != null)
				{
					spmonitoredScope = this.OwnerCPUCounter.OwnerScope;
				}
				if (spmonitoredScope != null)
				{
					return string.Format("(Name={0}, ScopeId={1}, ThreadId={2}, CorrelationId={3})", new object[] { spmonitoredScope.Name, spmonitoredScope.ScopeId, spmonitoredScope.ThreadId, spmonitoredScope.Id });
				}
				return "(NULL)";
			}
		}

		// Token: 0x1700616F RID: 24943
		// (get) Token: 0x0601443B RID: 83003 RVA: 0x007D58DA File Offset: 0x007D3ADA
		public int ThreadId
		{
			get
			{
				return this.m_threadId;
			}
		}

		// Token: 0x17006170 RID: 24944
		// (get) Token: 0x0601443C RID: 83004 RVA: 0x007D58E4 File Offset: 0x007D3AE4
		private SPMonitoredScope OwnerScope
		{
			get
			{
				SPMonitoredScope spmonitoredScope = null;
				if (this.OwnerCPUCounter != null)
				{
					spmonitoredScope = this.OwnerCPUCounter.OwnerScope;
				}
				if (spmonitoredScope == null)
				{
					ULS.SendTraceWithCallStackTag(6695044U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, string.Format("CPUCycleData does not have {0} set.", (this.OwnerCPUCounter == null) ? "Owner Counter" : "Owner Scope"));
				}
				return spmonitoredScope;
			}
		}

		// Token: 0x0601443D RID: 83005 RVA: 0x007D593A File Offset: 0x007D3B3A
		public SPCPUCycleData()
			: this(null)
		{
		}

		// Token: 0x0601443E RID: 83006 RVA: 0x007D5943 File Offset: 0x007D3B43
		internal SPCPUCycleData(SPCPUCycleCounter cpuCounter)
		{
			this.m_CPUCounter = cpuCounter;
			this.Activate();
		}

		// Token: 0x0601443F RID: 83007 RVA: 0x007D5958 File Offset: 0x007D3B58
		private void Deactivate()
		{
			if (this == SPCPUCycleData.s_ActiveCPUCycleData)
			{
				SPCPUCycleData.s_ActiveCPUCycleData.StopMeasurement();
				SPCPUCycleData spcpucycleData = SPCPUCycleData.s_ActiveCPUCycleData.m_PreviousCPUCycleData;
				int num = 1000;
				while (spcpucycleData != null && spcpucycleData.m_IsDisposed && num-- > 0)
				{
					spcpucycleData = spcpucycleData.m_PreviousCPUCycleData;
				}
				if (num < 0)
				{
					ULS.SendTraceTag(6695007U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "We can not find previous CPUCycleData that is not disposed in the stack after 1000 iterations. We might have a leak of CPUCycleData objects or there is an infinite loop.");
					if (spcpucycleData != null)
					{
						spcpucycleData.m_PreviousCPUCycleData = null;
					}
				}
				SPCPUCycleData.s_ActiveCPUCycleData.m_PreviousCPUCycleData = null;
				SPCPUCycleData.s_ActiveCPUCycleData = spcpucycleData;
				if (SPCPUCycleData.s_ActiveCPUCycleData != null && !SPCPUCycleData.s_ActiveCPUCycleData.m_IsDisposed)
				{
					SPCPUCycleData.s_ActiveCPUCycleData.StartMeasurement();
				}
				return;
			}
			int currentThreadId = SPKernel32.GetCurrentThreadId();
			if (this.m_threadId != currentThreadId)
			{
				ULS.SendTraceWithCallStackTag(6695005U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Being disposed SPCPUCycleData of MonitoredScope {0} is not active on this thread because thread switched: [Constructing Thread: {1}] [Disposing Thread: {2}]", new object[] { this.OwnerMonitoredScopeLogging, this.m_threadId, currentThreadId });
				return;
			}
			ULS.SendTraceWithCallStackTag(6695006U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Being disposed SPCPUCycleData of MonitoredScope {0} is not active on this thread (threadId:{1}) because monitored scope or CPUCycleDate is disposed out of order.", new object[] { this.OwnerMonitoredScopeLogging, currentThreadId });
		}

		// Token: 0x06014440 RID: 83008 RVA: 0x007D5A7C File Offset: 0x007D3C7C
		private void Activate()
		{
			if (this == SPCPUCycleData.s_ActiveCPUCycleData)
			{
				ULS.SendTraceWithCallStackTag(6695011U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, string.Format("SPCPUCycleData of Monitored Scope {0} is currently active, should not be activated again, something is wrong", this.OwnerMonitoredScopeLogging));
				return;
			}
			if (SPCPUCycleData.s_ActiveCPUCycleData != null && !SPCPUCycleData.s_ActiveCPUCycleData.m_IsDisposed)
			{
				SPCPUCycleData.s_ActiveCPUCycleData.StopMeasurement();
			}
			this.m_PreviousCPUCycleData = SPCPUCycleData.s_ActiveCPUCycleData;
			SPCPUCycleData.s_ActiveCPUCycleData = this;
			SPCPUCycleData.s_ActiveCPUCycleData.StartMeasurement();
		}

		// Token: 0x06014441 RID: 83009 RVA: 0x007D5AEC File Offset: 0x007D3CEC
		private void StartMeasurement()
		{
			if (this != SPCPUCycleData.s_ActiveCPUCycleData || this.m_IsDisposed)
			{
				ULS.SendTraceTag(6695041U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPCPUCycleData of Monitored Scope {0} is not active on current thread {1}, can not start measure CPU", new object[]
				{
					this.OwnerMonitoredScopeLogging,
					SPKernel32.GetCurrentThreadId()
				});
			}
			this.m_threadId = SPKernel32.GetCurrentThreadId();
			IntPtr currentThread = SPKernel32.GetCurrentThread();
			if (!SPKernel32.QueryThreadCycleTime(currentThread, out this.m_StartTicks))
			{
				ULS.SendTraceTag(816074U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", new object[] { Marshal.GetLastWin32Error() });
			}
		}

		// Token: 0x06014442 RID: 83010 RVA: 0x007D5B88 File Offset: 0x007D3D88
		private void StopMeasurement()
		{
			int currentThreadId = SPKernel32.GetCurrentThreadId();
			if (currentThreadId != this.m_threadId)
			{
				ULS.SendTraceWithCallStackTag(6695042U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "SPCPUCycleCounter of MonitoredScope {0} started and stopped on different threads. Started on Thread {1}, stopped on Thread {2}", new object[] { this.OwnerMonitoredScopeLogging, this.m_threadId, currentThreadId });
				return;
			}
			IntPtr currentThread = SPKernel32.GetCurrentThread();
			if (!SPKernel32.QueryThreadCycleTime(currentThread, out this.m_EndTicks))
			{
				ULS.SendTraceTag(6695043U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", new object[] { Marshal.GetLastWin32Error() });
			}
			long num = (long)((this.m_EndTicks > this.m_StartTicks) ? (this.m_EndTicks - this.m_StartTicks) : 0UL);
			if (num > 0L)
			{
				SPCPUCycleData.AddDataToScope(num, this.OwnerScope);
			}
		}

		// Token: 0x06014443 RID: 83011 RVA: 0x007D5C56 File Offset: 0x007D3E56
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014444 RID: 83012 RVA: 0x007D5C5F File Offset: 0x007D3E5F
		internal void Dispose(bool checkThreadId)
		{
			if (this.m_IsDisposed)
			{
				return;
			}
			this.Deactivate();
			this.m_IsDisposed = true;
		}

		// Token: 0x06014445 RID: 83013 RVA: 0x007D5C78 File Offset: 0x007D3E78
		internal static void AddDataToScope(long cycles, SPMonitoredScope scope)
		{
			while (scope != null)
			{
				SPCPUCycleCounter monitor = scope.GetMonitor<SPCPUCycleCounter>();
				if (monitor != null)
				{
					monitor.IncrementCycles(cycles);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x0400D41D RID: 54301
		[ThreadStatic]
		internal static SPCPUCycleData s_ActiveCPUCycleData;

		// Token: 0x0400D41E RID: 54302
		private SPCPUCycleData m_PreviousCPUCycleData;

		// Token: 0x0400D41F RID: 54303
		private ulong m_StartTicks;

		// Token: 0x0400D420 RID: 54304
		private ulong m_EndTicks;

		// Token: 0x0400D421 RID: 54305
		private int m_threadId;

		// Token: 0x0400D422 RID: 54306
		private bool m_IsDisposed;

		// Token: 0x0400D423 RID: 54307
		private SPCPUCycleCounter m_CPUCounter;
	}
}
