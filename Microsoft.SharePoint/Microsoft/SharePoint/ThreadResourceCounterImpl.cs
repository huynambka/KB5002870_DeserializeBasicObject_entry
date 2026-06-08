using System;
using System.Runtime.InteropServices;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint
{
	// Token: 0x020010E3 RID: 4323
	internal class ThreadResourceCounterImpl : ThreadResourceCounter
	{
		// Token: 0x17003492 RID: 13458
		// (get) Token: 0x0600ADEA RID: 44522 RVA: 0x0045E574 File Offset: 0x0045C774
		public override ulong CpuTimeInNanosec
		{
			get
			{
				IntPtr currentThread = SPKernel32.GetCurrentThread();
				ulong num;
				if (!SPKernel32.QueryThreadCycleTime(currentThread, out num))
				{
					ULS.SendTraceTag(19138502U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", new object[] { Marshal.GetLastWin32Error() });
					return 0UL;
				}
				return (ulong)CpuFrequency.NanosecondsFromCycles((long)num);
			}
		}

		// Token: 0x17003493 RID: 13459
		// (get) Token: 0x0600ADEB RID: 44523 RVA: 0x0045E5C5 File Offset: 0x0045C7C5
		public override ulong ManagedBytes
		{
			get
			{
				return ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(false);
			}
		}

		// Token: 0x17003494 RID: 13460
		// (get) Token: 0x0600ADEC RID: 44524 RVA: 0x0045E5CD File Offset: 0x0045C7CD
		public override ulong ManagedLohBytes
		{
			get
			{
				return ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(true);
			}
		}

		// Token: 0x17003495 RID: 13461
		// (get) Token: 0x0600ADED RID: 44525 RVA: 0x0045E5D5 File Offset: 0x0045C7D5
		public override ulong NativeBytes
		{
			get
			{
				return 0UL;
			}
		}
	}
}
