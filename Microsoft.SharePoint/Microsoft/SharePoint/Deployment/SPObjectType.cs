using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200176B RID: 5995
	internal enum SPObjectType
	{
		// Token: 0x04009A15 RID: 39445
		Invalid = -1,
		// Token: 0x04009A16 RID: 39446
		Min,
		// Token: 0x04009A17 RID: 39447
		Site = 0,
		// Token: 0x04009A18 RID: 39448
		Web,
		// Token: 0x04009A19 RID: 39449
		Folder,
		// Token: 0x04009A1A RID: 39450
		List,
		// Token: 0x04009A1B RID: 39451
		ListItem,
		// Token: 0x04009A1C RID: 39452
		File,
		// Token: 0x04009A1D RID: 39453
		DocLibFolder,
		// Token: 0x04009A1E RID: 39454
		DocLibFile,
		// Token: 0x04009A1F RID: 39455
		ContentType,
		// Token: 0x04009A20 RID: 39456
		WebStructure,
		// Token: 0x04009A21 RID: 39457
		Field,
		// Token: 0x04009A22 RID: 39458
		Users,
		// Token: 0x04009A23 RID: 39459
		UserX,
		// Token: 0x04009A24 RID: 39460
		Groups,
		// Token: 0x04009A25 RID: 39461
		GroupX,
		// Token: 0x04009A26 RID: 39462
		Roles,
		// Token: 0x04009A27 RID: 39463
		RoleX,
		// Token: 0x04009A28 RID: 39464
		RoleAssignments,
		// Token: 0x04009A29 RID: 39465
		RoleAssignmentX,
		// Token: 0x04009A2A RID: 39466
		Feature,
		// Token: 0x04009A2B RID: 39467
		Alert,
		// Token: 0x04009A2C RID: 39468
		SharedWithObject,
		// Token: 0x04009A2D RID: 39469
		Max
	}
}
