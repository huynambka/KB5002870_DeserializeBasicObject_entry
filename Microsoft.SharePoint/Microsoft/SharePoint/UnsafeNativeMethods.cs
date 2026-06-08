using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint
{
	// Token: 0x0200119B RID: 4507
	internal class UnsafeNativeMethods
	{
		// Token: 0x0600B548 RID: 46408
		[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
		public static extern IntPtr LocalAlloc(uint uFlags, IntPtr cb);

		// Token: 0x0600B549 RID: 46409
		[DllImport("Kernel32.DLL", CharSet = CharSet.Unicode)]
		public static extern IntPtr LocalFree(IntPtr hlocal);

		// Token: 0x0600B54A RID: 46410
		[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
		public static extern int GetLengthSid(IntPtr psid);

		// Token: 0x0600B54B RID: 46411
		[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
		public static extern bool ConvertSidToStringSid(IntPtr sid, out IntPtr stringSid);

		// Token: 0x0600B54C RID: 46412
		[DllImport("Advapi32.DLL", CharSet = CharSet.Unicode)]
		public static extern bool ConvertStringSidToSid(string stringSid, out IntPtr pSid);

		// Token: 0x0600B54D RID: 46413
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern bool RevertToSelf();

		// Token: 0x0600B54E RID: 46414
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern uint GetCurrentThreadId();
	}
}
