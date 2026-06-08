using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346F RID: 13423
	[Flags]
	internal enum SyncKnowledgeFlags
	{
		// Token: 0x04019BFC RID: 105468
		None = 0,
		// Token: 0x04019BFD RID: 105469
		SiteReadOnlyMode = 1,
		// Token: 0x04019BFE RID: 105470
		HasRequiredColumn = 2,
		// Token: 0x04019BFF RID: 105471
		RequiredColumnIsSet = 4,
		// Token: 0x04019C00 RID: 105472
		HasListSchemaChange = 8,
		// Token: 0x04019C01 RID: 105473
		ParsableFileEnumeration = 16,
		// Token: 0x04019C02 RID: 105474
		TombstoneEnumeration = 32
	}
}
