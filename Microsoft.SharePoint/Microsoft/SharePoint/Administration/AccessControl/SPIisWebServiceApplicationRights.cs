using System;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x02000B3B RID: 2875
	[Flags]
	public enum SPIisWebServiceApplicationRights : ulong
	{
		// Token: 0x0400458C RID: 17804
		FullControl = 18446744073709551615UL,
		// Token: 0x0400458D RID: 17805
		ChangePermissions = 9223372036854775808UL,
		// Token: 0x0400458E RID: 17806
		Write = 144115188075855872UL,
		// Token: 0x0400458F RID: 17807
		Read = 72057594037927936UL,
		// Token: 0x04004590 RID: 17808
		None = 0UL
	}
}
