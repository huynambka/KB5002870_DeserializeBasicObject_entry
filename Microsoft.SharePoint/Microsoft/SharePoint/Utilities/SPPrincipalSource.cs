using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002115 RID: 8469
	[ClientCallableType(Name = "PrincipalSource", ServerTypeId = "{fb45d8db-3caf-4062-b9e7-6b0b6c6c4d7d}")]
	[Flags]
	[SubsetCallableType]
	public enum SPPrincipalSource
	{
		// Token: 0x0400D83B RID: 55355
		None = 0,
		// Token: 0x0400D83C RID: 55356
		UserInfoList = 1,
		// Token: 0x0400D83D RID: 55357
		Windows = 2,
		// Token: 0x0400D83E RID: 55358
		MembershipProvider = 4,
		// Token: 0x0400D83F RID: 55359
		RoleProvider = 8,
		// Token: 0x0400D840 RID: 55360
		All = 15
	}
}
