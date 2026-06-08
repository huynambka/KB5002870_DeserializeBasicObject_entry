using System;
using System.Runtime.InteropServices;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint;

internal class ThreadResourceCounterImpl : ThreadResourceCounter
{
	public override ulong CpuTimeInNanosec
	{
		get
		{
			IntPtr currentThread = SPKernel32.GetCurrentThread();
			if (!SPKernel32.QueryThreadCycleTime(currentThread, out var ticks))
			{
				ULS.SendTraceTag(19138502u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.High, "Fail to retrieve cycles on the thread, error code is {0}", Marshal.GetLastWin32Error());
				return 0uL;
			}
			return (ulong)CpuFrequency.NanosecondsFromCycles((long)ticks);
		}
	}

	public override ulong ManagedBytes => ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: false);

	public override ulong ManagedLohBytes => ManagedMemoryCounting.GetCountOfManagedBytesAllocatedOnCurrentThread(onlyLOH: true);

	public override ulong NativeBytes => 0uL;
}
