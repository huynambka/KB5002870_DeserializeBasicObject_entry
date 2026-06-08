using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002114 RID: 8468
	[SubsetCallableType]
	[Flags]
	[ClientCallableType(Name = "PrincipalType", ServerTypeId = "{c74ae150-6b15-4584-8d21-190f8560e84c}")]
	public enum SPPrincipalType
	{
		// Token: 0x0400D834 RID: 55348
		None = 0,
		// Token: 0x0400D835 RID: 55349
		User = 1,
		// Token: 0x0400D836 RID: 55350
		DistributionList = 2,
		// Token: 0x0400D837 RID: 55351
		SecurityGroup = 4,
		// Token: 0x0400D838 RID: 55352
		SharePointGroup = 8,
		// Token: 0x0400D839 RID: 55353
		All = 15
	}
}
