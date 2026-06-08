using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200345B RID: 13403
	[Flags]
	internal enum Permissions
	{
		// Token: 0x04019B85 RID: 105349
		None = 0,
		// Token: 0x04019B86 RID: 105350
		Read = 1,
		// Token: 0x04019B87 RID: 105351
		Edit = 2,
		// Token: 0x04019B88 RID: 105352
		Add = 4,
		// Token: 0x04019B89 RID: 105353
		Delete = 8,
		// Token: 0x04019B8A RID: 105354
		View = 16
	}
}
