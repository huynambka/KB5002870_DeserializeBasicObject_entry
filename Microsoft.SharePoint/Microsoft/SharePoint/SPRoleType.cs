using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A3 RID: 4515
	[SubsetCallableTreatAsExternalType]
	[ClientCallableType(Name = "RoleType")]
	public enum SPRoleType
	{
		// Token: 0x040069C6 RID: 27078
		None,
		// Token: 0x040069C7 RID: 27079
		Guest,
		// Token: 0x040069C8 RID: 27080
		Reader,
		// Token: 0x040069C9 RID: 27081
		Contributor,
		// Token: 0x040069CA RID: 27082
		WebDesigner,
		// Token: 0x040069CB RID: 27083
		Administrator,
		// Token: 0x040069CC RID: 27084
		Editor,
		// Token: 0x040069CD RID: 27085
		Reviewer,
		// Token: 0x040069CE RID: 27086
		RestrictedReader,
		// Token: 0x040069CF RID: 27087
		System = 255
	}
}
