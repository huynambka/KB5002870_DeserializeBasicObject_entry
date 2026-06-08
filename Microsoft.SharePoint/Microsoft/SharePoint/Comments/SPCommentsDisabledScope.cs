using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200117D RID: 4477
	[ClientCallableType(IsBeta = true, Name = "CommentsDisabledScope")]
	internal enum SPCommentsDisabledScope
	{
		// Token: 0x0400669D RID: 26269
		None,
		// Token: 0x0400669E RID: 26270
		Item,
		// Token: 0x0400669F RID: 26271
		Web,
		// Token: 0x040066A0 RID: 26272
		Tenant,
		// Token: 0x040066A1 RID: 26273
		Site
	}
}
