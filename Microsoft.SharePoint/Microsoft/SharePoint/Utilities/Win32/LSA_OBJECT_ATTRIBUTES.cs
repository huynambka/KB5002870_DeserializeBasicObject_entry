using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037D1 RID: 14289
	[StructLayout(LayoutKind.Sequential)]
	internal class LSA_OBJECT_ATTRIBUTES
	{
		// Token: 0x0401ACDB RID: 109787
		public ulong Length;

		// Token: 0x0401ACDC RID: 109788
		public IntPtr RootDirectory = IntPtr.Zero;

		// Token: 0x0401ACDD RID: 109789
		public IntPtr ObjectName = IntPtr.Zero;

		// Token: 0x0401ACDE RID: 109790
		public ulong Attributes;

		// Token: 0x0401ACDF RID: 109791
		public IntPtr SecurityDescriptor = IntPtr.Zero;

		// Token: 0x0401ACE0 RID: 109792
		public IntPtr SecurityQualityOfService = IntPtr.Zero;
	}
}
