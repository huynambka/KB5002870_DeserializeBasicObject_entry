using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003496 RID: 13462
	[Flags]
	internal enum SyncRestrictedFeatureCheckType
	{
		// Token: 0x04019CBD RID: 105661
		None = 0,
		// Token: 0x04019CBE RID: 105662
		RealTime = 1,
		// Token: 0x04019CBF RID: 105663
		NonRealTime = 2,
		// Token: 0x04019CC0 RID: 105664
		All = -1
	}
}
