using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E95 RID: 7829
	[ClientCallableType(Name = "SharedObjectType", IsBeta = true)]
	public enum SPSharedObjectType
	{
		// Token: 0x0400C9F2 RID: 51698
		Unknown,
		// Token: 0x0400C9F3 RID: 51699
		File,
		// Token: 0x0400C9F4 RID: 51700
		Folder,
		// Token: 0x0400C9F5 RID: 51701
		Item,
		// Token: 0x0400C9F6 RID: 51702
		List,
		// Token: 0x0400C9F7 RID: 51703
		Web,
		// Token: 0x0400C9F8 RID: 51704
		Max
	}
}
