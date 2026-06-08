using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1D RID: 6941
	[Flags]
	public enum SPClaimIdentityTests
	{
		// Token: 0x0400B6E9 RID: 46825
		None = 0,
		// Token: 0x0400B6EA RID: 46826
		ClaimsIdentity = 1,
		// Token: 0x0400B6EB RID: 46827
		ClaimsCount = 3,
		// Token: 0x0400B6EC RID: 46828
		BootstrapToken = 5,
		// Token: 0x0400B6ED RID: 46829
		LocallyIssued = 11
	}
}
