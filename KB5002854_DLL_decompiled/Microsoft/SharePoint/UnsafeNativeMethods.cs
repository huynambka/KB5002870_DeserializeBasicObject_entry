using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint;

internal class UnsafeNativeMethods
{
	[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
	public static extern IntPtr LocalAlloc(uint uFlags, IntPtr cb);

	[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
	public static extern IntPtr LocalFree(IntPtr hlocal);

	[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
	public static extern int GetLengthSid(IntPtr psid);

	[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
	public static extern bool ConvertSidToStringSid(IntPtr sid, out IntPtr stringSid);

	[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
	public static extern bool ConvertStringSidToSid(string stringSid, out IntPtr pSid);

	[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
	public static extern bool RevertToSelf();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	public static extern uint GetCurrentThreadId();
}
