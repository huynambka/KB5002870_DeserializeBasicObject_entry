using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A1E RID: 6686
	[Flags]
	public enum SPDistributedCachedBlobAttributes
	{
		// Token: 0x0400AC59 RID: 44121
		Default = 0,
		// Token: 0x0400AC5A RID: 44122
		EncryptData = 1,
		// Token: 0x0400AC5B RID: 44123
		EncryptKey = 2
	}
}
