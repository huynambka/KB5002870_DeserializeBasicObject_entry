using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Publishing;

internal static class UnsafeNativeMethods
{
	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool CloseHandle(IntPtr handle);
}
