using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Access.Services;

[SuppressUnmanagedCodeSecurity]
internal static class UnsafeNativeMethods
{
	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern int LogonUser(string userName, string domain, IntPtr password, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);
}
