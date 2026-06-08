using System;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164E RID: 5710
	[Flags]
	internal enum SPSiteDeleteFlags
	{
		// Token: 0x04009214 RID: 37396
		None = 0,
		// Token: 0x04009215 RID: 37397
		DeleteADAccounts = 1,
		// Token: 0x04009216 RID: 37398
		ImmediateDelete = 2,
		// Token: 0x04009217 RID: 37399
		ExpireInRecycleBin = 4,
		// Token: 0x04009218 RID: 37400
		DeleteIsForMigration = 8,
		// Token: 0x04009219 RID: 37401
		CheckComplianceFlags = 16
	}
}
