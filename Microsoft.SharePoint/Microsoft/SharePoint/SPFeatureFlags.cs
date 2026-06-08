using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020013C4 RID: 5060
	[Flags]
	[SubsetCallableType]
	internal enum SPFeatureFlags
	{
		// Token: 0x04008265 RID: 33381
		None = 0,
		// Token: 0x04008266 RID: 33382
		SiteDeployedSolution = 1,
		// Token: 0x04008267 RID: 33383
		WebDeployedSolution = 2
	}
}
