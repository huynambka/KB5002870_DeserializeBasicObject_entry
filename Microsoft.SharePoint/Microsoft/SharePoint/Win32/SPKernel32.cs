using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002479 RID: 9337
	[SuppressUnmanagedCodeSecurity]
	internal class SPKernel32
	{
		// Token: 0x06016E7D RID: 93821
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern bool GetVolumeInformation(string lpRootPathName, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpVolumeNameBuffer, int nVolumeNameSize, ref uint lpVolumeSerialNumber, ref uint lpMaximumComponentLength, ref SPKernel32.FileSystemFlags lpFileSystemFlags, [MarshalAs(UnmanagedType.LPTStr)] StringBuilder lpFileSystemNameBuffer, int nFileSystemNameSize);

		// Token: 0x06016E7E RID: 93822
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetCurrentThread();

		// Token: 0x06016E7F RID: 93823
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern int GetCurrentThreadId();

		// Token: 0x06016E80 RID: 93824
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern int GetCurrentProcessId();

		// Token: 0x06016E81 RID: 93825
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern bool CloseHandle(IntPtr hObject);

		// Token: 0x06016E82 RID: 93826
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetCurrentProcess();

		// Token: 0x06016E83 RID: 93827
		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		private static extern bool GetVersionEx(ref SPKernel32.OSVERSIONINFOEX lpVersionInfo);

		// Token: 0x06016E84 RID: 93828
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern bool GetProductInfo(int osmajorversion, int osminorversion, int spmajorversion, int spminorversion, out int edition);

		// Token: 0x06016E85 RID: 93829
		[DllImport("kernel32.dll")]
		internal static extern void ZeroMemory(IntPtr handle, uint length);

		// Token: 0x06016E86 RID: 93830 RVA: 0x008BE324 File Offset: 0x008BC524
		public static bool IsNLSDefinedString(string str)
		{
			return str != null && SPKernel32.IsNLSDefinedString(SPKernel32.NLS_FUNCTION.COMPARE_STRING, 0U, IntPtr.Zero, str, str.Length);
		}

		// Token: 0x06016E87 RID: 93831
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int SetFilePointerEx(SafeFileHandle handle, long offset, out long poffset, int origin);

		// Token: 0x06016E88 RID: 93832 RVA: 0x008BE34C File Offset: 0x008BC54C
		internal unsafe static int WriteFile(SafeFileHandle handle, byte* bytes, uint numBytesToWrite, out uint numBytesWritten)
		{
			int num = 0;
			int num2 = SPKernel32.WriteFile(handle, bytes, (int)numBytesToWrite, out num, IntPtr.Zero);
			numBytesWritten = (uint)num;
			return num2;
		}

		// Token: 0x06016E89 RID: 93833 RVA: 0x008BE370 File Offset: 0x008BC570
		internal unsafe static int ReadFile(SafeFileHandle handle, byte* bytes, uint numBytesToRead, out uint numBytesRead)
		{
			int num = 0;
			int num2 = SPKernel32.ReadFile(handle, bytes, (int)numBytesToRead, out num, IntPtr.Zero);
			numBytesRead = (uint)num;
			return num2;
		}

		// Token: 0x06016E8A RID: 93834 RVA: 0x008BE394 File Offset: 0x008BC594
		internal static SafeFileHandle ReOpenFile(SafeFileHandle hOriginalFile, SPKernel32.FileAccessFlags access, FileShare share, FileOptions options)
		{
			uint num;
			if (1U == SPKernel32.GetFileType(hOriginalFile))
			{
				num = (uint)options;
			}
			else
			{
				num = (uint)(options & (FileOptions)(-2031617));
				num |= 1048576U;
			}
			return SPKernel32.ReOpenFileUnsafe(hOriginalFile, (uint)access, (uint)share, num);
		}

		// Token: 0x06016E8B RID: 93835 RVA: 0x008BE3C8 File Offset: 0x008BC5C8
		internal static SPKernel32.ProductType GetWindowsProductType()
		{
			SPKernel32.OSVERSIONINFOEX osversioninfoex = default(SPKernel32.OSVERSIONINFOEX);
			osversioninfoex.OSVersionInfoSize = 156U;
			SPKernel32.GetVersionEx(ref osversioninfoex);
			return (SPKernel32.ProductType)osversioninfoex.wProductType;
		}

		// Token: 0x06016E8C RID: 93836 RVA: 0x008BE3F8 File Offset: 0x008BC5F8
		internal static SPKernel32.OSVersionAndEditionInfo GetOSEdition()
		{
			SPKernel32.OSVERSIONINFOEX osversioninfoex = default(SPKernel32.OSVERSIONINFOEX);
			osversioninfoex.OSVersionInfoSize = 156U;
			SPKernel32.GetVersionEx(ref osversioninfoex);
			int num = -1;
			SPKernel32.GetProductInfo((int)osversioninfoex.MajorVersion, (int)osversioninfoex.MinorVersion, (int)osversioninfoex.wServicePackMajor, (int)osversioninfoex.wServicePackMinor, out num);
			return new SPKernel32.OSVersionAndEditionInfo(osversioninfoex.MajorVersion, osversioninfoex.MinorVersion, num);
		}

		// Token: 0x06016E8D RID: 93837
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);

		// Token: 0x06016E8E RID: 93838 RVA: 0x008BE460 File Offset: 0x008BC660
		internal static bool TotalPhysicalMemory(out ulong ram)
		{
			SPKernel32.MemoryStatusex memoryStatusex = new SPKernel32.MemoryStatusex();
			if (SPKernel32.GlobalMemoryStatusEx(memoryStatusex))
			{
				ram = memoryStatusex.TotalPhysical;
				return true;
			}
			ram = 0UL;
			return false;
		}

		// Token: 0x06016E8F RID: 93839 RVA: 0x008BE48C File Offset: 0x008BC68C
		internal static bool CurrentMemoryLoad(out uint ramPercentage)
		{
			SPKernel32.MemoryStatusex memoryStatusex = new SPKernel32.MemoryStatusex();
			if (SPKernel32.GlobalMemoryStatusEx(memoryStatusex))
			{
				ramPercentage = memoryStatusex.MemoryLoad;
				return true;
			}
			ramPercentage = 100U;
			return false;
		}

		// Token: 0x06016E90 RID: 93840 RVA: 0x008BE4B8 File Offset: 0x008BC6B8
		internal static bool TotalAvailablePhysicalMemory(out ulong availableRam)
		{
			SPKernel32.MemoryStatusex memoryStatusex = new SPKernel32.MemoryStatusex();
			if (SPKernel32.GlobalMemoryStatusEx(memoryStatusex))
			{
				availableRam = memoryStatusex.AvailablePhysical;
				return true;
			}
			availableRam = 0UL;
			return false;
		}

		// Token: 0x06016E91 RID: 93841
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool DuplicateHandle(IntPtr hSourceProcessHandle, IntPtr hSourceHandle, IntPtr hTargetProcessHandle, out IntPtr targetHandle, uint dwDesiredAccess, bool bInheritHandle, uint dwOptions);

		// Token: 0x06016E92 RID: 93842
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, uint dwProcessId);

		// Token: 0x06016E93 RID: 93843
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern SafeMemoryMappedViewHandle MapViewOfFile(SafeFileHandle hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh, uint dwFileOffsetLow, UIntPtr dwNumBytesToMap);

		// Token: 0x06016E94 RID: 93844
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool GetNamedPipeClientProcessId(SafePipeHandle pipeHandle, out uint clientProcessId);

		// Token: 0x06016E95 RID: 93845
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool QueryThreadCycleTime(IntPtr handle, out ulong ticks);

		// Token: 0x06016E96 RID: 93846
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GlobalMemoryStatusEx([In] [Out] SPKernel32.MemoryStatusex stat);

		// Token: 0x06016E97 RID: 93847
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern bool IsNLSDefinedString(SPKernel32.NLS_FUNCTION function, uint dwFlags, IntPtr lpVersionInfo, [MarshalAs(UnmanagedType.LPWStr)] string str, int cchStr);

		// Token: 0x06016E98 RID: 93848
		[DllImport("kernel32.dll", SetLastError = true)]
		private unsafe static extern int WriteFile(SafeFileHandle handle, byte* bytes, int numBytesToWrite, out int numBytesWritten, IntPtr mustBeZero);

		// Token: 0x06016E99 RID: 93849
		[DllImport("kernel32.dll", SetLastError = true)]
		private unsafe static extern int ReadFile(SafeFileHandle handle, byte* bytes, int numBytesToRead, out int numBytesRead, IntPtr mustBeZero);

		// Token: 0x06016E9A RID: 93850
		[DllImport("kernel32.dll", EntryPoint = "ReOpenFile", SetLastError = true)]
		internal static extern SafeFileHandle ReOpenFileUnsafe(SafeFileHandle hOriginalFile, uint dwAccess, uint dwShare, uint dwFlags);

		// Token: 0x06016E9B RID: 93851
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern uint GetFileType(SafeFileHandle hOriginalFile);

		// Token: 0x06016E9C RID: 93852
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int GetFinalPathNameByHandle(IntPtr hFile, [In] [Out] StringBuilder lpszFilePath, int cchFilePath, int dwFlags);

		// Token: 0x0400EB26 RID: 60198
		private const string Kernel32 = "kernel32.dll";

		// Token: 0x0400EB27 RID: 60199
		internal const uint SECURITY_VALID_SQOS_FLAGS = 2031616U;

		// Token: 0x0400EB28 RID: 60200
		internal const uint SECURITY_ANONYMOUS = 0U;

		// Token: 0x0400EB29 RID: 60201
		internal const uint SECURITY_SQOS_PRESENT = 1048576U;

		// Token: 0x0400EB2A RID: 60202
		internal const uint FILE_TYPE_DISK = 1U;

		// Token: 0x0400EB2B RID: 60203
		internal const uint FILE_TYPE_CHAR = 2U;

		// Token: 0x0400EB2C RID: 60204
		internal const uint FILE_TYPE_PIPE = 3U;

		// Token: 0x0400EB2D RID: 60205
		internal const uint FILE_TYPE_REMOTE = 32768U;

		// Token: 0x0400EB2E RID: 60206
		internal const uint FILE_TYPE_UNKNOWN = 0U;

		// Token: 0x0400EB2F RID: 60207
		internal const uint PROCESS_DUP_HANDLE = 64U;

		// Token: 0x0400EB30 RID: 60208
		internal const uint DUPLICATE_SAME_ACCESS = 2U;

		// Token: 0x0400EB31 RID: 60209
		internal const uint FILE_MAP_READ = 4U;

		// Token: 0x0200247A RID: 9338
		internal enum FileSystemFlags : uint
		{
			// Token: 0x0400EB33 RID: 60211
			FILE_CASE_SENSITIVE_SEARCH = 1U,
			// Token: 0x0400EB34 RID: 60212
			FILE_CASE_PRESERVED_NAMES,
			// Token: 0x0400EB35 RID: 60213
			FILE_UNICODE_ON_DISK = 4U,
			// Token: 0x0400EB36 RID: 60214
			FILE_PERSISTENT_ACLS = 8U,
			// Token: 0x0400EB37 RID: 60215
			FILE_FILE_COMPRESSION = 16U,
			// Token: 0x0400EB38 RID: 60216
			FILE_VOLUME_QUOTAS = 32U,
			// Token: 0x0400EB39 RID: 60217
			FILE_SUPPORTS_SPARSE_FILES = 64U,
			// Token: 0x0400EB3A RID: 60218
			FILE_SUPPORTS_REPARSE_POINTS = 128U,
			// Token: 0x0400EB3B RID: 60219
			FILE_SUPPORTS_REMOTE_STORAGE = 256U,
			// Token: 0x0400EB3C RID: 60220
			FILE_VOLUME_IS_COMPRESSED = 32768U,
			// Token: 0x0400EB3D RID: 60221
			FILE_SUPPORTS_OBJECT_IDS = 65536U,
			// Token: 0x0400EB3E RID: 60222
			FILE_SUPPORTS_ENCRYPTION = 131072U,
			// Token: 0x0400EB3F RID: 60223
			FILE_NAMED_STREAMS = 262144U,
			// Token: 0x0400EB40 RID: 60224
			FILE_READ_ONLY_VOLUME = 524288U,
			// Token: 0x0400EB41 RID: 60225
			FILE_SEQUENTIAL_WRITE_ONCE = 1048576U,
			// Token: 0x0400EB42 RID: 60226
			FILE_SUPPORTS_TRANSACTIONS = 2097152U
		}

		// Token: 0x0200247B RID: 9339
		[Flags]
		internal enum FileAccessFlags : uint
		{
			// Token: 0x0400EB44 RID: 60228
			GENERIC_READ = 2147483648U,
			// Token: 0x0400EB45 RID: 60229
			GENERIC_WRITE = 1073741824U
		}

		// Token: 0x0200247C RID: 9340
		internal enum NLS_FUNCTION
		{
			// Token: 0x0400EB47 RID: 60231
			COMPARE_STRING = 1
		}

		// Token: 0x0200247D RID: 9341
		internal enum ProductType : uint
		{
			// Token: 0x0400EB49 RID: 60233
			VER_NT_WORKSTATION = 1U,
			// Token: 0x0400EB4A RID: 60234
			VER_NT_DOMAIN_CONTROLLER,
			// Token: 0x0400EB4B RID: 60235
			VER_NT_SERVER
		}

		// Token: 0x0200247E RID: 9342
		private struct OSVERSIONINFOEX
		{
			// Token: 0x0400EB4C RID: 60236
			public uint OSVersionInfoSize;

			// Token: 0x0400EB4D RID: 60237
			public uint MajorVersion;

			// Token: 0x0400EB4E RID: 60238
			public uint MinorVersion;

			// Token: 0x0400EB4F RID: 60239
			public uint BuildNumber;

			// Token: 0x0400EB50 RID: 60240
			public uint PlatformId;

			// Token: 0x0400EB51 RID: 60241
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
			public string CSDVersion;

			// Token: 0x0400EB52 RID: 60242
			public short wServicePackMajor;

			// Token: 0x0400EB53 RID: 60243
			public short wServicePackMinor;

			// Token: 0x0400EB54 RID: 60244
			public short wSuiteMask;

			// Token: 0x0400EB55 RID: 60245
			public byte wProductType;

			// Token: 0x0400EB56 RID: 60246
			public byte wReserved;
		}

		// Token: 0x0200247F RID: 9343
		[StructLayout(LayoutKind.Sequential)]
		internal class OSVersionAndEditionInfo
		{
			// Token: 0x06016E9E RID: 93854 RVA: 0x008BE4EA File Offset: 0x008BC6EA
			public OSVersionAndEditionInfo(uint majorVersion, uint minorVersion, int edition)
			{
				this._majorVersion = majorVersion;
				this._minorVersion = minorVersion;
				this._edition = edition;
			}

			// Token: 0x17006DBA RID: 28090
			// (get) Token: 0x06016E9F RID: 93855 RVA: 0x008BE507 File Offset: 0x008BC707
			public uint MajorVersion
			{
				get
				{
					return this._majorVersion;
				}
			}

			// Token: 0x17006DBB RID: 28091
			// (get) Token: 0x06016EA0 RID: 93856 RVA: 0x008BE50F File Offset: 0x008BC70F
			public uint MinorVersion
			{
				get
				{
					return this._minorVersion;
				}
			}

			// Token: 0x17006DBC RID: 28092
			// (get) Token: 0x06016EA1 RID: 93857 RVA: 0x008BE517 File Offset: 0x008BC717
			public int Edition
			{
				get
				{
					return this._edition;
				}
			}

			// Token: 0x0400EB57 RID: 60247
			private uint _majorVersion;

			// Token: 0x0400EB58 RID: 60248
			private uint _minorVersion;

			// Token: 0x0400EB59 RID: 60249
			private int _edition;
		}

		// Token: 0x02002480 RID: 9344
		[StructLayout(LayoutKind.Sequential)]
		internal class MemoryStatusex
		{
			// Token: 0x06016EA2 RID: 93858 RVA: 0x008BE51F File Offset: 0x008BC71F
			public MemoryStatusex()
			{
				this.Length = (uint)Marshal.SizeOf(typeof(SPKernel32.MemoryStatusex));
			}

			// Token: 0x0400EB5A RID: 60250
			public uint Length;

			// Token: 0x0400EB5B RID: 60251
			public uint MemoryLoad;

			// Token: 0x0400EB5C RID: 60252
			public ulong TotalPhysical;

			// Token: 0x0400EB5D RID: 60253
			public ulong AvailablePhysical;

			// Token: 0x0400EB5E RID: 60254
			public ulong TotalPageFile;

			// Token: 0x0400EB5F RID: 60255
			public ulong AvailablePageFile;

			// Token: 0x0400EB60 RID: 60256
			public ulong TotalVirtual;

			// Token: 0x0400EB61 RID: 60257
			public ulong AvailableVirtual;

			// Token: 0x0400EB62 RID: 60258
			public ulong AvailExtendedVirtual;
		}
	}
}
