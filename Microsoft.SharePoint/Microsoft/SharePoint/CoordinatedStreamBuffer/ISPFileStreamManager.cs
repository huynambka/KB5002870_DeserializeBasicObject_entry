using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001123 RID: 4387
	[ComVisible(true)]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("87650EFB-3FD9-4E5F-8326-12B07E5868AB")]
	[ComImport]
	internal interface ISPFileStreamManager
	{
		// Token: 0x0600B032 RID: 45106
		void SetUserAgent(string userAgent);
	}
}
