using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E6F RID: 7791
	[Flags]
	internal enum SPShareRights : ulong
	{
		// Token: 0x0400C901 RID: 51457
		None = 0UL,
		// Token: 0x0400C902 RID: 51458
		GuestView = 1UL,
		// Token: 0x0400C903 RID: 51459
		GuestEdit = 2UL,
		// Token: 0x0400C904 RID: 51460
		AnonymousView = 4UL,
		// Token: 0x0400C905 RID: 51461
		AnonymousEdit = 8UL
	}
}
