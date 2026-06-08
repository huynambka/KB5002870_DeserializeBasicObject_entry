using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A7D RID: 6781
	[ComVisible(true)]
	[Guid("f2ccce70-7310-4797-9893-7d0ae507f33f")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISPCoordinatedStreamBufferFactory
	{
		// Token: 0x06010F57 RID: 69463
		unsafe ISPCoordinatedStreamBuffer CreateFromStatic(byte* pb, uint cb);

		// Token: 0x06010F58 RID: 69464
		ISPCoordinatedStreamBuffer CreateEmpty(long cbHint);
	}
}
