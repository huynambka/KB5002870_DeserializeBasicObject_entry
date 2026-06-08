using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200306A RID: 12394
	[Flags]
	public enum SPContentDatabaseIntegrityCheckOptions
	{
		// Token: 0x04019134 RID: 102708
		None = 0,
		// Token: 0x04019135 RID: 102709
		CalledFromHealthRule = 1,
		// Token: 0x04019136 RID: 102710
		ExtendedAdminCheck = 2,
		// Token: 0x04019137 RID: 102711
		ShowLocation = 4,
		// Token: 0x04019138 RID: 102712
		CalledFromBackend = 8
	}
}
