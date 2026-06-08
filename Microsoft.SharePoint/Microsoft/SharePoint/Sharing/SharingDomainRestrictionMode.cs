using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E72 RID: 7794
	[ClientCallableType(ServerTypeId = "D9A4EE1F-AEDD-4F8C-8A9E-EE421E32C162")]
	internal enum SharingDomainRestrictionMode
	{
		// Token: 0x0400C90A RID: 51466
		None,
		// Token: 0x0400C90B RID: 51467
		AllowList,
		// Token: 0x0400C90C RID: 51468
		BlockList
	}
}
