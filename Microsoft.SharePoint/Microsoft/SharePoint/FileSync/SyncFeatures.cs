using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003387 RID: 13191
	[Flags]
	internal enum SyncFeatures
	{
		// Token: 0x040196D5 RID: 104149
		None = 0,
		// Token: 0x040196D6 RID: 104150
		SharingLevelOld = 1,
		// Token: 0x040196D7 RID: 104151
		SpecialFolders = 2,
		// Token: 0x040196D8 RID: 104152
		ParsableFileEnumeration = 4,
		// Token: 0x040196D9 RID: 104153
		SharingLevel = 8,
		// Token: 0x040196DA RID: 104154
		EncodeUrls = 16
	}
}
