using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020012C1 RID: 4801
	[ClientCallableType(IsBeta = true)]
	internal enum SPChangeActivityType
	{
		// Token: 0x04006FE6 RID: 28646
		NoActivity,
		// Token: 0x04006FE7 RID: 28647
		Hashtag,
		// Token: 0x04006FE8 RID: 28648
		Spotlight,
		// Token: 0x04006FE9 RID: 28649
		Comment
	}
}
