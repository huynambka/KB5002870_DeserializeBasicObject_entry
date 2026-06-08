using System;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02000FFC RID: 4092
	internal enum SPIncomingOAuthIdentityType
	{
		// Token: 0x04005FCF RID: 24527
		NotSet,
		// Token: 0x04005FD0 RID: 24528
		UserOnly,
		// Token: 0x04005FD1 RID: 24529
		ApplicationOnly,
		// Token: 0x04005FD2 RID: 24530
		UserAndApplication,
		// Token: 0x04005FD3 RID: 24531
		AnonymousUser,
		// Token: 0x04005FD4 RID: 24532
		AnonymousUserAndApplication
	}
}
