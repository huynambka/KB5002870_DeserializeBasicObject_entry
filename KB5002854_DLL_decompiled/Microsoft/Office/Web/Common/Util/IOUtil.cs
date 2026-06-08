using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Web.Common.Util;

public static class IOUtil
{
	[SuppressUnmanagedCodeSecurity]
	private static class NativeMethods
	{
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern bool GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailableToCaller, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);
	}

	public static ulong? GetFreeBytesAvailableToCaller(string path)
	{
		if (!NativeMethods.GetDiskFreeSpaceEx(path, out var freeBytesAvailableToCaller, out var _, out var _))
		{
			Log.ShipAssertTag(2885440u, (LogCategory)670, false, "Could not retrieve available bytes. [Path: {0}] [LastWin32Error: {1}]", path, Marshal.GetLastWin32Error());
			return null;
		}
		return freeBytesAvailableToCaller;
	}
}
