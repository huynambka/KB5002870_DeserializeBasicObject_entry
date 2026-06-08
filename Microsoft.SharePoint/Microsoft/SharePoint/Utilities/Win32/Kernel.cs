using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037E3 RID: 14307
	[SuppressUnmanagedCodeSecurity]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal sealed class Kernel
	{
		// Token: 0x06021110 RID: 135440 RVA: 0x00B7B75D File Offset: 0x00B7995D
		private Kernel()
		{
		}

		// Token: 0x06021111 RID: 135441 RVA: 0x00B7B768 File Offset: 0x00B79968
		internal static IntPtr GetCurrentProcess()
		{
			IntPtr currentProcess = Kernel.NativeMethods.GetCurrentProcess();
			if (currentProcess == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return currentProcess;
		}

		// Token: 0x06021112 RID: 135442 RVA: 0x00B7B794 File Offset: 0x00B79994
		internal static IntPtr GetCurrentThread()
		{
			IntPtr currentThread = Kernel.NativeMethods.GetCurrentThread();
			if (currentThread == IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return currentThread;
		}

		// Token: 0x06021113 RID: 135443 RVA: 0x00B7B7C0 File Offset: 0x00B799C0
		internal static int GetCurrentThreadId()
		{
			int currentThreadId = Kernel.NativeMethods.GetCurrentThreadId();
			if (currentThreadId == 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return currentThreadId;
		}

		// Token: 0x06021114 RID: 135444 RVA: 0x00B7B7E2 File Offset: 0x00B799E2
		internal static bool CloseHandle(IntPtr hObject)
		{
			if (!Kernel.NativeMethods.CloseHandle(hObject))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021115 RID: 135445 RVA: 0x00B7B7F8 File Offset: 0x00B799F8
		internal static bool FreeLibrary(IntPtr hModule)
		{
			if (!Kernel.NativeMethods.FreeLibrary(hModule))
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return true;
		}

		// Token: 0x06021116 RID: 135446 RVA: 0x00B7B810 File Offset: 0x00B79A10
		internal static IntPtr LocalFree(IntPtr hMem)
		{
			IntPtr intPtr = Kernel.NativeMethods.LocalFree(hMem);
			if (intPtr != IntPtr.Zero)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			return intPtr;
		}

		// Token: 0x020037E4 RID: 14308
		internal static class NativeMethods
		{
			// Token: 0x06021117 RID: 135447
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr GetCurrentProcess();

			// Token: 0x06021118 RID: 135448
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr GetCurrentThread();

			// Token: 0x06021119 RID: 135449
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern int GetCurrentThreadId();

			// Token: 0x0602111A RID: 135450
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool CloseHandle(IntPtr hObject);

			// Token: 0x0602111B RID: 135451
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern bool FreeLibrary(IntPtr hModule);

			// Token: 0x0602111C RID: 135452
			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			internal static extern IntPtr LocalFree(IntPtr hMem);
		}
	}
}
