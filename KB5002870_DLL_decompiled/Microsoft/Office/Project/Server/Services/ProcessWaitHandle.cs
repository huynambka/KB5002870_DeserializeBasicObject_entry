using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.Office.Project.Server.Services;

internal class ProcessWaitHandle : WaitHandle
{
	public ProcessWaitHandle(int pid)
		: this(OpenProcessHandleForWait(pid))
	{
	}

	public ProcessWaitHandle(Process ProcessToWaitFor)
		: this(ProcessToWaitFor.Handle)
	{
	}

	public ProcessWaitHandle(IntPtr Handle)
	{
		base.SafeWaitHandle = new SafeWaitHandle(Handle, ownsHandle: false);
	}

	internal static IntPtr OpenProcessHandleForWait(int pid)
	{
		IntPtr intPtr = NativeMethods.OpenProcess(1048576u, inherit: false, (uint)pid);
		if (intPtr == IntPtr.Zero)
		{
			Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
		}
		return intPtr;
	}
}
