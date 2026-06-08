using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.EmailIntegration;

[SuppressUnmanagedCodeSecurity]
internal static class NativeMethods
{
	private const string NtDsApi = "ntdsapi.dll";

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	internal static extern int DsCrackNames(SafeDirectoryServiceHandle hDS, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rpNames, out IntPtr ppResult);

	[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
	internal static extern void DsFreeNameResult(IntPtr pResult);
}
