using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.EmailIntegration
{
	// Token: 0x02001A72 RID: 6770
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct DS_NAME_RESULT_ITEM
	{
		// Token: 0x0400ADE3 RID: 44515
		public DS_NAME_ERROR Status;

		// Token: 0x0400ADE4 RID: 44516
		[MarshalAs(UnmanagedType.LPWStr)]
		public string Domain;

		// Token: 0x0400ADE5 RID: 44517
		[MarshalAs(UnmanagedType.LPWStr)]
		public string Name;
	}
}
