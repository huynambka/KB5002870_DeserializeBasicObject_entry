using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A5 RID: 4517
	[Flags]
	internal enum SPObsoletePermissions : ulong
	{
		// Token: 0x040069F9 RID: 27129
		ManageListPermissions = 1024UL,
		// Token: 0x040069FA RID: 27130
		CreatePersonalGroups = 16777216UL,
		// Token: 0x040069FB RID: 27131
		ViewAuditLog = 4294967296UL
	}
}
