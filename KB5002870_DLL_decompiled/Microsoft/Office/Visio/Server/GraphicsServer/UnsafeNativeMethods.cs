using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[SuppressUnmanagedCodeSecurity]
internal sealed class UnsafeNativeMethods
{
	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern bool LogonUser(string lpszUsername, string lpszDomain, IntPtr lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);
}
