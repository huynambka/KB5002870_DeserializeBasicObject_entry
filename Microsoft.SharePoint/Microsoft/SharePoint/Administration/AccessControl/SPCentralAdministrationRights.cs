using System;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200078B RID: 1931
	[Flags]
	public enum SPCentralAdministrationRights : ulong
	{
		// Token: 0x04002E93 RID: 11923
		FullControl = 18446744073709551615UL,
		// Token: 0x04002E94 RID: 11924
		ChangePermissions = 9223372036854775808UL,
		// Token: 0x04002E95 RID: 11925
		Write = 144115188075855872UL,
		// Token: 0x04002E96 RID: 11926
		Read = 72057594037927936UL,
		// Token: 0x04002E97 RID: 11927
		None = 0UL
	}
}
