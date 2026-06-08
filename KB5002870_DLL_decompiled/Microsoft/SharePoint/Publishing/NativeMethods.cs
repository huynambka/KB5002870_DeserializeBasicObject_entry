using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing;

internal class NativeMethods
{
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern bool FreeLibrary(IntPtr moduleHandle);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern IntPtr GetProcAddress(IntPtr moduleHandle, [MarshalAs(UnmanagedType.LPStr)] string procName);

	private NativeMethods()
	{
	}
}
