using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E96 RID: 7830
	[Flags]
	internal enum SPShareFlags : ulong
	{
		// Token: 0x0400C9FA RID: 51706
		NoGroupLifecyleManagement = 1UL,
		// Token: 0x0400C9FB RID: 51707
		LinkGrantsShareMembership = 2UL,
		// Token: 0x0400C9FC RID: 51708
		AllowAnonymous = 4UL,
		// Token: 0x0400C9FD RID: 51709
		AllowExternalUsers = 8UL,
		// Token: 0x0400C9FE RID: 51710
		RestrictShareMembership = 16UL,
		// Token: 0x0400C9FF RID: 51711
		RedirectToModernPreviewer = 1024UL,
		// Token: 0x0400CA00 RID: 51712
		NoACLPropagation = 2048UL
	}
}
