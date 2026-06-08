using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020012F9 RID: 4857
	[Flags]
	internal enum SPCollaborationTypes
	{
		// Token: 0x04007132 RID: 28978
		None = 0,
		// Token: 0x04007133 RID: 28979
		Intranet = 1,
		// Token: 0x04007134 RID: 28980
		Extranet = 2,
		// Token: 0x04007135 RID: 28981
		Lite = 4,
		// Token: 0x04007136 RID: 28982
		PublicForSTenant = 8,
		// Token: 0x04007137 RID: 28983
		ExtranetWithShareByLink = 16,
		// Token: 0x04007138 RID: 28984
		ExtranetWithExistingShareByEmailUserOnly = 32
	}
}
