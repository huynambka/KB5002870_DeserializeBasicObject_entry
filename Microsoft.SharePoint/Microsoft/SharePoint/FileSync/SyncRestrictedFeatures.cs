using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003495 RID: 13461
	[Flags]
	internal enum SyncRestrictedFeatures
	{
		// Token: 0x04019CB2 RID: 105650
		None = 0,
		// Token: 0x04019CB3 RID: 105651
		ForceCheckOut = 1,
		// Token: 0x04019CB4 RID: 105652
		RequiredColumn = 2,
		// Token: 0x04019CB5 RID: 105653
		ContentApproval = 4,
		// Token: 0x04019CB6 RID: 105654
		Irm = 8,
		// Token: 0x04019CB7 RID: 105655
		ExcludeFromOfflineClient = 16,
		// Token: 0x04019CB8 RID: 105656
		DraftItemSecurity = 32,
		// Token: 0x04019CB9 RID: 105657
		ItemLevelPermissions = 64,
		// Token: 0x04019CBA RID: 105658
		Permissions = 128,
		// Token: 0x04019CBB RID: 105659
		All = -1
	}
}
