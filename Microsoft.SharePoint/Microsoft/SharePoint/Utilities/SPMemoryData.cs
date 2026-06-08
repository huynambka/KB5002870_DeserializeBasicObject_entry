using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002071 RID: 8305
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPMemoryData : IDisposable
	{
		// Token: 0x170061F4 RID: 25076
		// (get) Token: 0x060146E6 RID: 83686 RVA: 0x007E924F File Offset: 0x007E744F
		private SPMemoryCounter OwnerMemoryCounter
		{
			get
			{
				return this.m_MemoryCounter;
			}
		}

		// Token: 0x170061F5 RID: 25077
		// (get) Token: 0x060146E7 RID: 83687 RVA: 0x007E9258 File Offset: 0x007E7458
		private bool IsPaused
		{
			get
			{
				SPMemoryData lastActiveData = SPMemoryData.s_ActiveData;
				while (lastActiveData != null)
				{
					lastActiveData = lastActiveData.m_LastActiveData;
					if (lastActiveData == this)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060146E8 RID: 83688 RVA: 0x007E9280 File Offset: 0x007E7480
		public SPMemoryData(SPMemoryCounter counter)
		{
			ULS.SendTraceWithCallStackTag(1860492U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Constructing SPMemoryData [{0}]...", new object[] { this.m_Guid });
			if (SPMemoryData.s_ActiveData != null)
			{
				SPMemoryData.s_ActiveData.Stop();
			}
			this.m_LastActiveData = SPMemoryData.s_ActiveData;
			SPMemoryData.s_ActiveData = this;
			SPMemoryData.s_ActiveData.Start();
			this.m_MemoryCounter = counter;
		}

		// Token: 0x060146E9 RID: 83689 RVA: 0x007E9300 File Offset: 0x007E7500
		public void Dispose()
		{
			ULS.SendTraceWithCallStackTag(1860493U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Disposing SPMemoryData [{0}]...", new object[] { this.m_Guid });
			if (SPMemoryData.s_ActiveData == this)
			{
				SPMemoryData.s_ActiveData.Stop();
				SPMemoryData spmemoryData = this.m_LastActiveData;
				while (spmemoryData != null && spmemoryData.m_IsDisposed)
				{
					spmemoryData = spmemoryData.m_LastActiveData;
				}
				SPMemoryData.s_ActiveData = spmemoryData;
				this.m_LastActiveData = null;
				if (SPMemoryData.s_ActiveData != null)
				{
					SPMemoryData.s_ActiveData.Start();
				}
			}
			else if (this.IsPaused)
			{
				ULS.SendTraceWithCallStackTag(1860494U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Disposing SPMemoryData [{0}] is paused on this thread, corresponding SPMonitoredScope objects probably disposed out of order", new object[] { this.m_Guid });
			}
			else if (this.m_ThreadId != SPKernel32.GetCurrentThreadId())
			{
				ULS.SendTraceWithCallStackTag(1860495U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Disposing SPMemoryData [{0}] is not active on this thread, because we have switched threads [Constructing Thread: 0x{1:X4}] [Disposing Thread: 0x{2:X4}]", new object[]
				{
					this.m_Guid,
					this.m_ThreadId,
					SPKernel32.GetCurrentThreadId()
				});
			}
			else
			{
				ULS.SendTraceWithCallStackTag(1311554U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Disposing SPMemoryData [{0}] is not active on this thread [Active: {1}] [LastActive: {2}]", new object[]
				{
					this.m_Guid,
					(SPMemoryData.s_ActiveData != null) ? SPMemoryData.s_ActiveData.m_Guid : Guid.Empty,
					(this.m_LastActiveData != null) ? this.m_LastActiveData.m_Guid : Guid.Empty
				});
			}
			this.m_IsDisposed = true;
			GC.SuppressFinalize(this);
		}

		// Token: 0x060146EA RID: 83690 RVA: 0x007E94A0 File Offset: 0x007E76A0
		private void Start()
		{
			ULS.SendTraceWithCallStackTag(1860496U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Starting SPMemoryData [{0}] gathering...", new object[] { this.m_Guid });
			if (SPMemoryData.s_ActiveData != this)
			{
				ULS.SendTraceTag(1311555U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData is not active on this thread, cannot start data collection");
				return;
			}
			if (this.m_IsStarted)
			{
				ULS.SendTraceTag(1311556U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData has already started data collection, cannot restart at this time");
				return;
			}
			this.m_IsStarted = true;
			this.m_ThreadId = SPKernel32.GetCurrentThreadId();
			this.m_ManagedBytes = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(false);
			this.m_ManagedBytesLOH = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(true);
			this.m_NativeBytes = 0UL;
		}

		// Token: 0x060146EB RID: 83691 RVA: 0x007E954C File Offset: 0x007E774C
		private void Stop()
		{
			ULS.SendTraceWithCallStackTag(1860497U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.VerboseEx, "Stopping SPMemoryData [{0}] gathering...", new object[] { this.m_Guid });
			if (SPMemoryData.s_ActiveData != this)
			{
				ULS.SendTraceTag(1311557U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData is not active on this thread, cannot stop data collection");
				return;
			}
			if (!this.m_IsStarted)
			{
				ULS.SendTraceTag(1311558U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "This SPMemoryData has not yet started data collection, cannot stop at this time");
				return;
			}
			this.m_IsStarted = false;
			int currentThreadId = SPKernel32.GetCurrentThreadId();
			if (currentThreadId != this.m_ThreadId)
			{
				ULS.SendTraceWithCallStackTag(1311559U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "The SPMemoryData [{0}] counter starts and stops on different threads. [Start Thread: 0x{1:X4}] [Stop Thread: 0x{2:X4}]", new object[] { this.m_Guid, this.m_ThreadId, currentThreadId });
				return;
			}
			ulong countOfManagedBytesAllocatedOnCurrentThread = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(false);
			this.m_ManagedBytes = ((countOfManagedBytesAllocatedOnCurrentThread > this.m_ManagedBytes) ? (countOfManagedBytesAllocatedOnCurrentThread - this.m_ManagedBytes) : 0UL);
			ulong countOfManagedBytesAllocatedOnCurrentThread2 = ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(true);
			this.m_ManagedBytesLOH = ((countOfManagedBytesAllocatedOnCurrentThread2 > this.m_ManagedBytesLOH) ? (countOfManagedBytesAllocatedOnCurrentThread2 - this.m_ManagedBytesLOH) : 0UL);
			if (this.OwnerMemoryCounter != null && this.OwnerMemoryCounter.OwnerScope != null)
			{
				SPMemoryData.AddDataToScope(this.OwnerMemoryCounter.OwnerScope, new long?((long)this.m_ManagedBytes), new long?((long)this.m_ManagedBytesLOH), new long?((long)this.m_NativeBytes));
				return;
			}
			ULS.SendTraceWithCallStackTag(6695048U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, string.Format("SPMemoryData has {0} is null.", (this.OwnerMemoryCounter == null) ? "Owner Counter" : "Owner Scope"));
		}

		// Token: 0x060146EC RID: 83692 RVA: 0x007E96E0 File Offset: 0x007E78E0
		internal static void AddDataToScope(SPMonitoredScope scope, long? managedBytes, long? managedBytesLOH, long? nativeBytes = null)
		{
			while (scope != null)
			{
				SPMemoryCounter monitor = scope.GetMonitor<SPMemoryCounter>();
				if (monitor != null)
				{
					monitor.IncrementManagedBytes(managedBytes ?? 0L);
					monitor.IncrementManagedBytesLOH(managedBytesLOH ?? 0L);
					monitor.IncrementNativeBytes(nativeBytes ?? 0L);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x0400D5A6 RID: 54694
		[ThreadStatic]
		private static SPMemoryData s_ActiveData;

		// Token: 0x0400D5A7 RID: 54695
		private SPMemoryData m_LastActiveData;

		// Token: 0x0400D5A8 RID: 54696
		private bool m_IsStarted;

		// Token: 0x0400D5A9 RID: 54697
		private bool m_IsDisposed;

		// Token: 0x0400D5AA RID: 54698
		private int m_ThreadId;

		// Token: 0x0400D5AB RID: 54699
		private ulong m_ManagedBytes;

		// Token: 0x0400D5AC RID: 54700
		private ulong m_ManagedBytesLOH;

		// Token: 0x0400D5AD RID: 54701
		private ulong m_NativeBytes;

		// Token: 0x0400D5AE RID: 54702
		private Guid m_Guid = Guid.NewGuid();

		// Token: 0x0400D5AF RID: 54703
		private SPMemoryCounter m_MemoryCounter;
	}
}
