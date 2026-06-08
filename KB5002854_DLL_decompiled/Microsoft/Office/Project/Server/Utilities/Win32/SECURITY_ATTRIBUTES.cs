using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Utilities.Win32;

[StructLayout(LayoutKind.Sequential)]
internal class SECURITY_ATTRIBUTES
{
	internal int nLength;

	internal IntPtr lpSecurityDescriptor = IntPtr.Zero;

	internal int bInheritHandle;
}
