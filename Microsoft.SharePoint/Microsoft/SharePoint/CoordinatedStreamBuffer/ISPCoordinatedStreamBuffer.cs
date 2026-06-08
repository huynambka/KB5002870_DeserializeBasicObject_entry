using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A7E RID: 6782
	[Guid("00ae266b-6af5-44ea-83c2-99b0a3b7e23d")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComVisible(true)]
	[ComImport]
	internal interface ISPCoordinatedStreamBuffer
	{
		// Token: 0x06010F59 RID: 69465
		[PreserveSig]
		unsafe int FillAtOffsetFromIntPtr(long offset, byte* pb, uint cb);

		// Token: 0x06010F5A RID: 69466
		void WaitForFullFile();

		// Token: 0x06010F5B RID: 69467
		void SetFullFileFilled();

		// Token: 0x06010F5C RID: 69468
		ILockBytes GetLockBytes();
	}
}
