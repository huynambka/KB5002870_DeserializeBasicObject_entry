using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338A RID: 13194
	internal enum ResyncNeededType
	{
		// Token: 0x040196E7 RID: 104167
		NotSet,
		// Token: 0x040196E8 RID: 104168
		Reupload,
		// Token: 0x040196E9 RID: 104169
		DifferentialUpload,
		// Token: 0x040196EA RID: 104170
		ResetReupload
	}
}
