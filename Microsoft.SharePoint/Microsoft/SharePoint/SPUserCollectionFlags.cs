using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011B0 RID: 4528
	[Flags]
	internal enum SPUserCollectionFlags
	{
		// Token: 0x04006A61 RID: 27233
		UCF_Nil = 0,
		// Token: 0x04006A62 RID: 27234
		UCF_FetchExtToken = 1,
		// Token: 0x04006A63 RID: 27235
		UCF_FetchSTSToken = 2,
		// Token: 0x04006A64 RID: 27236
		UCF_IgnoreNonNormalizedUser = 4
	}
}
