using System;

namespace Microsoft.SharePoint.Marketplace.OfficeProxy
{
	// Token: 0x02001CD8 RID: 7384
	internal enum TrustLevel
	{
		// Token: 0x0400BE3D RID: 48701
		None,
		// Token: 0x0400BE3E RID: 48702
		Minimum = 0,
		// Token: 0x0400BE3F RID: 48703
		MicrosoftManaged,
		// Token: 0x0400BE40 RID: 48704
		CommunityTrusted,
		// Token: 0x0400BE41 RID: 48705
		CommunityNew,
		// Token: 0x0400BE42 RID: 48706
		Maximum = 3
	}
}
