using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B38 RID: 6968
	[Flags]
	public enum SPIdentifierTypes
	{
		// Token: 0x0400B727 RID: 46887
		WindowsSamAccountName = 1,
		// Token: 0x0400B728 RID: 46888
		WindowsSecurityGroupName = 2,
		// Token: 0x0400B729 RID: 46889
		WindowsSecurityGroupSid = 3,
		// Token: 0x0400B72A RID: 46890
		FormsUser = 4,
		// Token: 0x0400B72B RID: 46891
		FormsRole = 5,
		// Token: 0x0400B72C RID: 46892
		EncodedClaim = 6
	}
}
