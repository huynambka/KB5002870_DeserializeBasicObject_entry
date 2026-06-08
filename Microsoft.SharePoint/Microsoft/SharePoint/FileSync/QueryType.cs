using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003479 RID: 13433
	internal enum QueryType
	{
		// Token: 0x04019C29 RID: 105513
		NotSet,
		// Token: 0x04019C2A RID: 105514
		RecordQuery,
		// Token: 0x04019C2B RID: 105515
		ChangesQuery,
		// Token: 0x04019C2C RID: 105516
		FullEnumerationQuery,
		// Token: 0x04019C2D RID: 105517
		UnsupportedSyncTokenEnumerationQuery,
		// Token: 0x04019C2E RID: 105518
		FoldersOnly
	}
}
