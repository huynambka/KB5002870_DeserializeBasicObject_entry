using System;

namespace Microsoft.SharePoint.CoordinatedStreamBuffer
{
	// Token: 0x02001A7C RID: 6780
	[Flags]
	internal enum LOCKTYPE
	{
		// Token: 0x0400AE05 RID: 44549
		NONE = 0,
		// Token: 0x0400AE06 RID: 44550
		WRITE = 1,
		// Token: 0x0400AE07 RID: 44551
		EXCLUSIVE = 2,
		// Token: 0x0400AE08 RID: 44552
		ONLYONCE = 4
	}
}
