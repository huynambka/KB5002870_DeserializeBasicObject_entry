using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities;

internal static class NativeMethods
{
	[DllImport("rpcrt4.dll", SetLastError = true)]
	public static extern int UuidCreateSequential(out Guid guid);
}
