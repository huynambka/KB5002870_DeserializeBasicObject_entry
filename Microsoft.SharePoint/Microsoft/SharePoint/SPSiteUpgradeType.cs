using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200164F RID: 5711
	[SubsetCallableType]
	[ClientCallableType(Name = "UpgradeType")]
	public enum SPSiteUpgradeType
	{
		// Token: 0x0400921B RID: 37403
		BuildUpgrade,
		// Token: 0x0400921C RID: 37404
		VersionUpgrade
	}
}
