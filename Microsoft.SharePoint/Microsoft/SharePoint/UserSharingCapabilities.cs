using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E81 RID: 7809
	[Flags]
	[ClientCallableType]
	public enum UserSharingCapabilities
	{
		// Token: 0x0400C963 RID: 51555
		None = 0,
		// Token: 0x0400C964 RID: 51556
		CanShareInternally = 1,
		// Token: 0x0400C965 RID: 51557
		CanShareExternally = 2,
		// Token: 0x0400C966 RID: 51558
		CanUseReadonlyLink = 4,
		// Token: 0x0400C967 RID: 51559
		CanManageReadonlyLink = 8,
		// Token: 0x0400C968 RID: 51560
		CanUseReadWriteLink = 16,
		// Token: 0x0400C969 RID: 51561
		CanManageReadWriteLink = 32,
		// Token: 0x0400C96A RID: 51562
		CanUseOrganizationReadonlyLink = 64,
		// Token: 0x0400C96B RID: 51563
		CanManageOrganizationReadonlyLink = 128,
		// Token: 0x0400C96C RID: 51564
		CanUseOrganizationReadWriteLink = 256,
		// Token: 0x0400C96D RID: 51565
		CanManageOrganizationReadWriteLink = 512,
		// Token: 0x0400C96E RID: 51566
		CanUsePeopleSharingReadonlyLink = 1024,
		// Token: 0x0400C96F RID: 51567
		CanManagePeopleSharingReadonlyLink = 2048,
		// Token: 0x0400C970 RID: 51568
		CanUsePeopleSharingReadWriteLink = 4096,
		// Token: 0x0400C971 RID: 51569
		CanManagePeopleSharingReadWriteLink = 8192
	}
}
