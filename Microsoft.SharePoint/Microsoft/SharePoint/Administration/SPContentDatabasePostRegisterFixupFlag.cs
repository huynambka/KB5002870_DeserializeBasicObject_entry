using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007E7 RID: 2023
	[Flags]
	internal enum SPContentDatabasePostRegisterFixupFlag
	{
		// Token: 0x0400320F RID: 12815
		None = 0,
		// Token: 0x04003210 RID: 12816
		ContentDatabaseObjectGeneralUpdate = 1,
		// Token: 0x04003211 RID: 12817
		ProjectWebInstanceObjectGeneralUpdate = 2,
		// Token: 0x04003212 RID: 12818
		RemoteBlobStorageSettingsUpdate = 4,
		// Token: 0x04003213 RID: 12819
		DatabaseExtensionsPromote = 8
	}
}
