using System;

namespace Microsoft.SharePoint.FederatedDirectory
{
	// Token: 0x02001A9C RID: 6812
	public enum GroupIdState
	{
		// Token: 0x0400AE97 RID: 44695
		SidTokenGroups,
		// Token: 0x0400AE98 RID: 44696
		WantToForwardMigrate,
		// Token: 0x0400AE99 RID: 44697
		ForwardMigrating,
		// Token: 0x0400AE9A RID: 44698
		WaitingForOidRecrawl,
		// Token: 0x0400AE9B RID: 44699
		OidTokenGroups,
		// Token: 0x0400AE9C RID: 44700
		WantToReverseMigrate,
		// Token: 0x0400AE9D RID: 44701
		ReverseMigrating,
		// Token: 0x0400AE9E RID: 44702
		WaitingForSidRecrawl
	}
}
