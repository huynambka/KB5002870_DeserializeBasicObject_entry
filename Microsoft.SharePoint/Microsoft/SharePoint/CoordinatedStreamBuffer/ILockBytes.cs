using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001136 RID: 4406
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000000A-0000-0000-C000-000000000046")]
	[ComImport]
	internal interface ILockBytes
	{
		// Token: 0x0600B0AE RID: 45230
		[PreserveSig]
		unsafe int ReadAt(long offset, byte* pv, uint cb, out uint pcbRead);

		// Token: 0x0600B0AF RID: 45231
		[PreserveSig]
		unsafe int WriteAt(long offset, byte* pv, uint cb, out uint pcbWritten);

		// Token: 0x0600B0B0 RID: 45232
		void Flush();

		// Token: 0x0600B0B1 RID: 45233
		void SetSize(long cb);

		// Token: 0x0600B0B2 RID: 45234
		[PreserveSig]
		int LockRegion(long offset, ulong cb, LOCKTYPE lockType);

		// Token: 0x0600B0B3 RID: 45235
		[PreserveSig]
		int UnlockRegion(long offset, ulong cb, LOCKTYPE lockType);

		// Token: 0x0600B0B4 RID: 45236
		void Stat(out global::System.Runtime.InteropServices.ComTypes.STATSTG pstatstg, STATFLAG statFlag);
	}
}
