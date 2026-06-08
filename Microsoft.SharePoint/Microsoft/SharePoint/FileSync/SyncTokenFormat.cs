using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346E RID: 13422
	internal enum SyncTokenFormat
	{
		// Token: 0x04019BF6 RID: 105462
		Unknown,
		// Token: 0x04019BF7 RID: 105463
		NoToken,
		// Token: 0x04019BF8 RID: 105464
		ChangeTokenOnly,
		// Token: 0x04019BF9 RID: 105465
		SPQuery,
		// Token: 0x04019BFA RID: 105466
		SPChangeQuery
	}
}
