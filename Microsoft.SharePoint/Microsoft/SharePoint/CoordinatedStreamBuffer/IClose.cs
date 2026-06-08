using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001128 RID: 4392
	[ComVisible(true)]
	[Guid("E2A42B0E-1130-4a6e-A161-EA58932CA578")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IClose
	{
		// Token: 0x0600B047 RID: 45127
		void Close();
	}
}
