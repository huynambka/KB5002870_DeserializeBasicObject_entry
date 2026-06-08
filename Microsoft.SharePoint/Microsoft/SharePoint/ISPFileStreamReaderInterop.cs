using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.CoordinatedStreamBuffer;

namespace Microsoft.SharePoint
{
	// Token: 0x02001124 RID: 4388
	[ComVisible(true)]
	[Guid("D8BFF139-ADCE-44C1-8444-39A4CC9311C5")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISPFileStreamReaderInterop
	{
		// Token: 0x0600B033 RID: 45107
		ILockBytes GetStreamDataForRead();

		// Token: 0x0600B034 RID: 45108
		void GenerateStreamHashFromInput(IntPtr pbStreamHash, out int cbStreamHash);
	}
}
