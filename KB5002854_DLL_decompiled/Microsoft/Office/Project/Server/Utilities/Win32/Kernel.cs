using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
[SuppressUnmanagedCodeSecurity]
internal sealed class Kernel
{
	internal static class NativeMethods
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr GetCurrentProcess();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr GetCurrentThread();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int GetCurrentThreadId();

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool CloseHandle(IntPtr hObject);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr LoadLibrary(string wzPath);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool FreeLibrary(IntPtr hModule);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr LocalFree(IntPtr hMem);
	}

	private Kernel()
	{
	}

	internal static IntPtr GetCurrentProcess()
	{
		IntPtr currentProcess = NativeMethods.GetCurrentProcess();
		if (currentProcess == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return currentProcess;
	}

	internal static IntPtr GetCurrentThread()
	{
		IntPtr currentThread = NativeMethods.GetCurrentThread();
		if (currentThread == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return currentThread;
	}

	internal static int GetCurrentThreadId()
	{
		int currentThreadId = NativeMethods.GetCurrentThreadId();
		if (currentThreadId == 0)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return currentThreadId;
	}

	internal static bool CloseHandle(IntPtr hObject)
	{
		if (!NativeMethods.CloseHandle(hObject))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static IntPtr LoadLibrary(string wzPath)
	{
		IntPtr intPtr = NativeMethods.LoadLibrary(wzPath);
		if (intPtr == IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return intPtr;
	}

	internal static bool FreeLibrary(IntPtr hModule)
	{
		if (!NativeMethods.FreeLibrary(hModule))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return true;
	}

	internal static IntPtr LocalFree(IntPtr hMem)
	{
		IntPtr intPtr = NativeMethods.LocalFree(hMem);
		if (intPtr != IntPtr.Zero)
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		return intPtr;
	}
}
