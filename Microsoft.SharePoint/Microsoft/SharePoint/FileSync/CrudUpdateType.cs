using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003383 RID: 13187
	[Flags]
	internal enum CrudUpdateType
	{
		// Token: 0x04019697 RID: 104087
		None = 0,
		// Token: 0x04019698 RID: 104088
		UpdateMove = 1,
		// Token: 0x04019699 RID: 104089
		UpdateRename = 2,
		// Token: 0x0401969A RID: 104090
		UpdateBitsCommit = 4,
		// Token: 0x0401969B RID: 104091
		UpdateLastModifiedTime = 8
	}
}
