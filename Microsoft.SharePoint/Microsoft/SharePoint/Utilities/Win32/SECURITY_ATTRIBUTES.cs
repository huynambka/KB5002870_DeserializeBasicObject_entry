using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Utilities.Win32
{
	// Token: 0x020037DC RID: 14300
	[StructLayout(LayoutKind.Sequential)]
	internal class SECURITY_ATTRIBUTES
	{
		// Token: 0x0401AD3D RID: 109885
		internal int nLength;

		// Token: 0x0401AD3E RID: 109886
		internal IntPtr lpSecurityDescriptor = IntPtr.Zero;

		// Token: 0x0401AD3F RID: 109887
		internal int bInheritHandle;
	}
}
