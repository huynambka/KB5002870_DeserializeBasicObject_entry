using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200348A RID: 13450
	internal enum BitsOperation
	{
		// Token: 0x04019C54 RID: 105556
		NotSet,
		// Token: 0x04019C55 RID: 105557
		CreateSession,
		// Token: 0x04019C56 RID: 105558
		CloseSession,
		// Token: 0x04019C57 RID: 105559
		CancelSession,
		// Token: 0x04019C58 RID: 105560
		Ack,
		// Token: 0x04019C59 RID: 105561
		Fragment,
		// Token: 0x04019C5A RID: 105562
		Ping,
		// Token: 0x04019C5B RID: 105563
		EnsureSession,
		// Token: 0x04019C5C RID: 105564
		QuerySession
	}
}
