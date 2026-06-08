using System;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A3C RID: 6716
	public enum CacheOperation
	{
		// Token: 0x0400ACED RID: 44269
		Read,
		// Token: 0x0400ACEE RID: 44270
		Write,
		// Token: 0x0400ACEF RID: 44271
		Miss,
		// Token: 0x0400ACF0 RID: 44272
		ReadFailure,
		// Token: 0x0400ACF1 RID: 44273
		WriteFailure
	}
}
