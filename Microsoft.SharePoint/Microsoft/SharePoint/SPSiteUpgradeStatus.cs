using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001683 RID: 5763
	[ClientCallableType(Name = "UpgradeStatus")]
	public enum SPSiteUpgradeStatus
	{
		// Token: 0x040092F7 RID: 37623
		None,
		// Token: 0x040092F8 RID: 37624
		InProgress,
		// Token: 0x040092F9 RID: 37625
		Failed,
		// Token: 0x040092FA RID: 37626
		Completed
	}
}
