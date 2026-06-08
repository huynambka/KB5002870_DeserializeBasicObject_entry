using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class VGSNativeMethods
{
	internal enum Error : uint
	{
		SUCCESS = 0u,
		FILE_NOT_FOUND = 2u,
		PATH_NOT_FOUND = 3u,
		ACCESS_DENIED = 5u,
		INVALID_HANDLE = 6u,
		INVALID_DATA = 13u,
		INVALID_PARAMETER = 87u,
		OPEN_FAILED = 110u,
		DISK_FULL = 112u,
		CALL_NOT_IMPLEMENTED = 120u,
		BAD_PATHNAME = 161u,
		NO_DATA = 232u,
		MORE_DATA = 234u,
		NO_MORE_ITEMS = 259u,
		DIRECTORY = 267u,
		INSTALL_USEREXIT = 1602u,
		INSTALL_FAILURE = 1603u,
		FILE_INVALID = 1006u,
		UNKNOWN_PRODUCT = 1605u,
		UNKNOWN_FEATURE = 1606u,
		UNKNOWN_COMPONENT = 1607u,
		UNKNOWN_PROPERTY = 1608u,
		INSTALL_SOURCE_ABSENT = 1612u,
		BAD_QUERY_SYNTAX = 1615u,
		INSTALL_PACKAGE_INVALID = 1620u,
		FUNCTION_FAILED = 1627u,
		INVALID_TABLE = 1628u,
		DATATYPE_MISMATCH = 1629u,
		CREATE_FAILED = 1631u,
		SUCCESS_REBOOT_INITIATED = 1641u,
		SUCCESS_REBOOT_REQUIRED = 3010u
	}

	[Flags]
	internal enum STGM : uint
	{
		DIRECT = 0u,
		TRANSACTED = 0x10000u,
		SIMPLE = 0x8000000u,
		READ = 0u,
		WRITE = 1u,
		READWRITE = 2u,
		SHARE_DENY_NONE = 0x40u,
		SHARE_DENY_READ = 0x30u,
		SHARE_DENY_WRITE = 0x20u,
		SHARE_EXCLUSIVE = 0x10u,
		PRIORITY = 0x40000u,
		DELETEONRELEASE = 0x4000000u,
		NOSCRATCH = 0x100000u,
		CREATE = 0x1000u,
		CONVERT = 0x20000u,
		FAILIFTHERE = 0u,
		NOSNAPSHOT = 0x200000u,
		DIRECT_SWMR = 0x400000u
	}

	internal enum STGC : uint
	{
		STGC_DEFAULT = 0u,
		STGC_OVERWRITE = 1u,
		STGC_ONLYIFCURRENT = 2u,
		STGC_DANGEROUSLYCOMMITMERELYTODISKCACHE = 4u,
		STGC_CONSOLIDATE = 8u
	}

	internal enum STREAM_SEEK
	{
		STREAM_SEEK_SET,
		STREAM_SEEK_CUR,
		STREAM_SEEK_END
	}

	[DllImport("ole32.dll")]
	internal static extern int StgOpenStorage([MarshalAs(UnmanagedType.LPWStr)] string wcsName, IntPtr stgPriority, uint grfMode, IntPtr snbExclude, uint reserved, [MarshalAs(UnmanagedType.Interface)] out IStorage stgOpen);

	[DllImport("ole32.dll")]
	internal static extern int StgCreateDocfile([MarshalAs(UnmanagedType.LPWStr)] string wcsName, uint grfMode, uint reserved, [MarshalAs(UnmanagedType.Interface)] out IStorage stgOpen);

	[DllImport("OLE32.DLL")]
	internal static extern int CreateILockBytesOnHGlobal(IntPtr hGlobal, bool fDeleteOnRelease, out ILockBytes plkbyt);

	[DllImport("OLE32.DLL")]
	internal static extern int StgOpenStorageOnILockBytes(ILockBytes plkbyt, IStorage pStgPriority, uint grfMode, IntPtr snbExclude, uint reserved, out IStorage pstorage);
}
