using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32;

[SuppressUnmanagedCodeSecurity]
internal class SPKernel32
{
	internal enum FileSystemFlags : uint
	{
		FILE_CASE_SENSITIVE_SEARCH = 1u,
		FILE_CASE_PRESERVED_NAMES = 2u,
		FILE_UNICODE_ON_DISK = 4u,
		FILE_PERSISTENT_ACLS = 8u,
		FILE_FILE_COMPRESSION = 0x10u,
		FILE_VOLUME_QUOTAS = 0x20u,
		FILE_SUPPORTS_SPARSE_FILES = 0x40u,
		FILE_SUPPORTS_REPARSE_POINTS = 0x80u,
		FILE_SUPPORTS_REMOTE_STORAGE = 0x100u,
		FILE_VOLUME_IS_COMPRESSED = 0x8000u,
		FILE_SUPPORTS_OBJECT_IDS = 0x10000u,
		FILE_SUPPORTS_ENCRYPTION = 0x20000u,
		FILE_NAMED_STREAMS = 0x40000u,
		FILE_READ_ONLY_VOLUME = 0x80000u,
		FILE_SEQUENTIAL_WRITE_ONCE = 0x100000u,
		FILE_SUPPORTS_TRANSACTIONS = 0x200000u
	}

	[Flags]
	internal enum FileAccessFlags : uint
	{
		GENERIC_READ = 0x80000000u,
		GENERIC_WRITE = 0x40000000u
	}

	internal enum NLS_FUNCTION
	{
		COMPARE_STRING = 1
	}

	internal enum ProductType : uint
	{
		VER_NT_WORKSTATION = 1u,
		VER_NT_DOMAIN_CONTROLLER,
		VER_NT_SERVER
	}

	private struct OSVERSIONINFOEX
	{
		public uint OSVersionInfoSize;

		public uint MajorVersion;

		public uint MinorVersion;

		public uint BuildNumber;

		public uint PlatformId;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string CSDVersion;

		public short wServicePackMajor;

		public short wServicePackMinor;

		public short wSuiteMask;

		public byte wProductType;

		public byte wReserved;
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class OSVersionAndEditionInfo
	{
		private uint _majorVersion;

		private uint _minorVersion;

		private int _edition;

		public uint MajorVersion => _majorVersion;

		public uint MinorVersion => _minorVersion;

		public int Edition => _edition;

		public OSVersionAndEditionInfo(uint majorVersion, uint minorVersion, int edition)
		{
			_majorVersion = majorVersion;
			_minorVersion = minorVersion;
			_edition = edition;
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class MemoryStatusex
	{
		public uint Length;

		public uint MemoryLoad;

		public ulong TotalPhysical;

		public ulong AvailablePhysical;

		public ulong TotalPageFile;

		public ulong AvailablePageFile;

		public ulong TotalVirtual;

		public ulong AvailableVirtual;

		public ulong AvailExtendedVirtual;

		public MemoryStatusex()
		{
			Length = (uint)Marshal.SizeOf(typeof(MemoryStatusex));
		}
	}

	private const string Kernel32 = "kernel32.dll";

	internal const uint SECURITY_VALID_SQOS_FLAGS = 2031616u;

	internal const uint SECURITY_ANONYMOUS = 0u;

	internal const uint SECURITY_SQOS_PRESENT = 1048576u;

	internal const uint FILE_TYPE_DISK = 1u;

	internal const uint FILE_TYPE_CHAR = 2u;

	internal const uint FILE_TYPE_PIPE = 3u;

	internal const uint FILE_TYPE_REMOTE = 32768u;

	internal const uint FILE_TYPE_UNKNOWN = 0u;

	internal const uint PROCESS_DUP_HANDLE = 64u;

	internal const uint DUPLICATE_SAME_ACCESS = 2u;

	internal const uint FILE_MAP_READ = 4u;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern bool GetVolumeInformation(string lpRootPathName, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpVolumeNameBuffer, int nVolumeNameSize, ref uint lpVolumeSerialNumber, ref uint lpMaximumComponentLength, ref FileSystemFlags lpFileSystemFlags, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpFileSystemNameBuffer, int nFileSystemNameSize);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	public static extern IntPtr GetCurrentThread();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	public static extern int GetCurrentThreadId();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetCurrentProcessId();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern bool CloseHandle(IntPtr hObject);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern IntPtr GetCurrentProcess();

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
	private static extern bool GetVersionEx(ref OSVERSIONINFOEX lpVersionInfo);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool GetProductInfo(int osmajorversion, int osminorversion, int spmajorversion, int spminorversion, out int edition);

	[DllImport("kernel32.dll")]
	internal static extern void ZeroMemory(IntPtr handle, uint length);

	public static bool IsNLSDefinedString(string str)
	{
		if (str == null)
		{
			return false;
		}
		return IsNLSDefinedString(NLS_FUNCTION.COMPARE_STRING, 0u, IntPtr.Zero, str, str.Length);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern int SetFilePointerEx(SafeFileHandle handle, long offset, out long poffset, int origin);

	internal unsafe static int WriteFile(SafeFileHandle handle, byte* bytes, uint numBytesToWrite, out uint numBytesWritten)
	{
		int numBytesWritten2 = 0;
		int result = WriteFile(handle, bytes, (int)numBytesToWrite, out numBytesWritten2, IntPtr.Zero);
		numBytesWritten = (uint)numBytesWritten2;
		return result;
	}

	internal unsafe static int ReadFile(SafeFileHandle handle, byte* bytes, uint numBytesToRead, out uint numBytesRead)
	{
		int numBytesRead2 = 0;
		int result = ReadFile(handle, bytes, (int)numBytesToRead, out numBytesRead2, IntPtr.Zero);
		numBytesRead = (uint)numBytesRead2;
		return result;
	}

	internal static SafeFileHandle ReOpenFile(SafeFileHandle hOriginalFile, FileAccessFlags access, FileShare share, FileOptions options)
	{
		uint dwFlags;
		if (1 == GetFileType(hOriginalFile))
		{
			dwFlags = (uint)options;
		}
		else
		{
			dwFlags = (uint)(options & (FileOptions)(-2031617));
			dwFlags |= 0x100000;
		}
		return ReOpenFileUnsafe(hOriginalFile, (uint)access, (uint)share, dwFlags);
	}

	internal static ProductType GetWindowsProductType()
	{
		OSVERSIONINFOEX lpVersionInfo = new OSVERSIONINFOEX
		{
			OSVersionInfoSize = 156u
		};
		GetVersionEx(ref lpVersionInfo);
		return (ProductType)lpVersionInfo.wProductType;
	}

	internal static OSVersionAndEditionInfo GetOSEdition()
	{
		OSVERSIONINFOEX lpVersionInfo = new OSVERSIONINFOEX
		{
			OSVersionInfoSize = 156u
		};
		GetVersionEx(ref lpVersionInfo);
		int edition = -1;
		GetProductInfo((int)lpVersionInfo.MajorVersion, (int)lpVersionInfo.MinorVersion, lpVersionInfo.wServicePackMajor, lpVersionInfo.wServicePackMinor, out edition);
		return new OSVersionAndEditionInfo(lpVersionInfo.MajorVersion, lpVersionInfo.MinorVersion, edition);
	}

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

	internal static bool TotalPhysicalMemory(out ulong ram)
	{
		MemoryStatusex memoryStatusex = new MemoryStatusex();
		if (GlobalMemoryStatusEx(memoryStatusex))
		{
			ram = memoryStatusex.TotalPhysical;
			return true;
		}
		ram = 0uL;
		return false;
	}

	internal static bool CurrentMemoryLoad(out uint ramPercentage)
	{
		MemoryStatusex memoryStatusex = new MemoryStatusex();
		if (GlobalMemoryStatusEx(memoryStatusex))
		{
			ramPercentage = memoryStatusex.MemoryLoad;
			return true;
		}
		ramPercentage = 100u;
		return false;
	}

	internal static bool TotalAvailablePhysicalMemory(out ulong availableRam)
	{
		MemoryStatusex memoryStatusex = new MemoryStatusex();
		if (GlobalMemoryStatusEx(memoryStatusex))
		{
			availableRam = memoryStatusex.AvailablePhysical;
			return true;
		}
		availableRam = 0uL;
		return false;
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool DuplicateHandle(IntPtr hSourceProcessHandle, IntPtr hSourceHandle, IntPtr hTargetProcessHandle, out IntPtr targetHandle, uint dwDesiredAccess, bool bInheritHandle, uint dwOptions);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern SafeMemoryMappedViewHandle MapViewOfFile(SafeFileHandle hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, UIntPtr dwNumBytesToMap);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool GetNamedPipeClientProcessId(SafePipeHandle pipeHandle, out uint clientProcessId);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool QueryThreadCycleTime(IntPtr handle, out ulong ticks);

	[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GlobalMemoryStatusEx([In][Out] MemoryStatusex stat);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern bool IsNLSDefinedString(NLS_FUNCTION function, uint dwFlags, IntPtr lpVersionInfo, [MarshalAs(UnmanagedType.LPWStr)] string str, int cchStr);

	[DllImport("kernel32.dll", SetLastError = true)]
	private unsafe static extern int WriteFile(SafeFileHandle handle, byte* bytes, int numBytesToWrite, out int numBytesWritten, IntPtr mustBeZero);

	[DllImport("kernel32.dll", SetLastError = true)]
	private unsafe static extern int ReadFile(SafeFileHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero);

	[DllImport("kernel32.dll", EntryPoint = "ReOpenFile", SetLastError = true)]
	internal static extern SafeFileHandle ReOpenFileUnsafe(SafeFileHandle hOriginalFile, uint dwAccess, uint dwShare, uint dwFlags);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern uint GetFileType(SafeFileHandle hOriginalFile);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern int GetFinalPathNameByHandle(IntPtr hFile, [In][Out] StringBuilder lpszFilePath, int cchFilePath, int dwFlags);
}
