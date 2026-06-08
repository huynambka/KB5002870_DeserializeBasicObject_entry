using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A74 RID: 6772
	[SuppressUnmanagedCodeSecurity]
	internal static class NativeMethods
	{
		// Token: 0x06010F39 RID: 69433
		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		internal static extern int DsCrackNames(SafeDirectoryServiceHandle hDS, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] rpNames, out IntPtr ppResult);

		// Token: 0x06010F3A RID: 69434
		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		internal static extern void DsFreeNameResult(IntPtr pResult);

		// Token: 0x0400ADE6 RID: 44518
		private const string NtDsApi = "ntdsapi.dll";
	}
}
