using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

[SuppressUnmanagedCodeSecurity]
internal sealed class SafeNativeMethods
{
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int CloseHandle(IntPtr hDevice);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool RevertToSelf();
}
