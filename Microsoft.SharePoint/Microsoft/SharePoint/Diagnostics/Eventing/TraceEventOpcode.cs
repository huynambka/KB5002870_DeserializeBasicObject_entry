using System;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x0200199F RID: 6559
	internal enum TraceEventOpcode : byte
	{
		// Token: 0x0400A957 RID: 43351
		Info,
		// Token: 0x0400A958 RID: 43352
		Start,
		// Token: 0x0400A959 RID: 43353
		Stop,
		// Token: 0x0400A95A RID: 43354
		DataCollectionStart,
		// Token: 0x0400A95B RID: 43355
		DataCollectionStop,
		// Token: 0x0400A95C RID: 43356
		Extension,
		// Token: 0x0400A95D RID: 43357
		Reply,
		// Token: 0x0400A95E RID: 43358
		Resume,
		// Token: 0x0400A95F RID: 43359
		Suspend,
		// Token: 0x0400A960 RID: 43360
		Transfer
	}
}
