using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000C79 RID: 3193
	[Flags]
	[Serializable]
	internal enum SPAclGroupAccessLevel
	{
		// Token: 0x04004CD3 RID: 19667
		None = 0,
		// Token: 0x04004CD4 RID: 19668
		WSSWPG_ReadExecute = 1,
		// Token: 0x04004CD5 RID: 19669
		WSSWPG_Full = 2,
		// Token: 0x04004CD6 RID: 19670
		WSSWPG_GroupMask = 3,
		// Token: 0x04004CD7 RID: 19671
		LocalUsers_ReadExecute = 4,
		// Token: 0x04004CD8 RID: 19672
		ValidFlagsMask = 7,
		// Token: 0x04004CD9 RID: 19673
		SecureAdminAccess = 0,
		// Token: 0x04004CDA RID: 19674
		ApplicationFolder = 1,
		// Token: 0x04004CDB RID: 19675
		UserCodeAssemblyCache = 2,
		// Token: 0x04004CDC RID: 19676
		AppBinFolder = 5,
		// Token: 0x04004CDD RID: 19677
		SiteMapCacheFolder = 2
	}
}
