using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Access.Services;

[SuppressUnmanagedCodeSecurity]
internal static class SafeNativeMethods
{
	internal struct MEMORYSTATUSEX
	{
		internal int m_length;

		internal int m_memoryLoad;

		internal long m_totalPhysical;

		internal long m_availablePhysical;

		internal long m_totalPageFile;

		internal long m_availablePageFile;

		internal long m_totalVirtual;

		internal long m_availableVirtual;

		internal long m_availableExtendedVirtual;

		internal MEMORYSTATUSEX(int memoryLoad, long totalPhysical, long availablePhysical, long totalPageFile, long availablePageFile, long totalVirtual, long availableVirtual, long availableExtendedVirtual)
		{
			m_length = 0;
			m_memoryLoad = memoryLoad;
			m_totalPhysical = totalPhysical;
			m_availablePhysical = availablePhysical;
			m_totalPageFile = totalPageFile;
			m_availablePageFile = availablePageFile;
			m_totalVirtual = totalVirtual;
			m_availableVirtual = availableVirtual;
			m_availableExtendedVirtual = availableExtendedVirtual;
			m_length = Marshal.SizeOf((object)this);
		}
	}

	private struct PROCESS_MEMORY_COUNTERS_EX
	{
		public uint cb;

		public uint PageFaultCount;

		public UIntPtr PeakWorkingSetSize;

		public UIntPtr WorkingSetSize;

		public UIntPtr QuotaPeakPagedPoolUsage;

		public UIntPtr QuotaPagedPoolUsage;

		public UIntPtr QuotaPeakNonPagedPoolUsage;

		public UIntPtr QuotaNonPagedPoolUsage;

		public UIntPtr PagefileUsage;

		public UIntPtr PeakPagefileUsage;

		public UIntPtr PrivateUsage;
	}

	internal const int DiskFullHResult = -2147024784;

	internal const int FileExistsHResult = -2146232800;

	internal const int FileLockedHResult = -2147024864;

	internal const int NetworkPathNotFound = -2147024843;

	internal const int NetworkNameNotFound = -2147024829;

	internal const int NetworkLocationCannotBeReached = -2147023665;

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetThreadTimes(IntPtr hThread, out long lpCreationTime, out long lpExitTime, out long lpKernelTime, out long lpUserTime);

	[DllImport("kernel32.dll")]
	internal static extern IntPtr GetCurrentThread();

	[DllImport("kernel32.dll")]
	internal static extern int GetCurrentThreadId();

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int CloseHandle(IntPtr hDevice);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool RevertToSelf();

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool SetThreadLocale(uint Locale);

	[DllImport("kernel32.dll")]
	internal static extern uint GetThreadLocale();

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX buffer);

	[DllImport("kernel32.dll")]
	internal static extern IntPtr GetCurrentProcess();

	[DllImport("psapi.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetProcessMemoryInfo(IntPtr hProcess, out PROCESS_MEMORY_COUNTERS_EX ppsmemCounters, uint cb);

	internal static long GetCurrentProcessPrivateMemorySize(IntPtr hProcess)
	{
		if (!GetProcessMemoryInfo(hProcess, out var ppsmemCounters, (uint)Marshal.SizeOf(typeof(PROCESS_MEMORY_COUNTERS_EX))))
		{
			return long.MaxValue;
		}
		return (long)(ulong)ppsmemCounters.PrivateUsage;
	}
}
