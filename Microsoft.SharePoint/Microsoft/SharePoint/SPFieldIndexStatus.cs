using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200148A RID: 5258
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	internal enum SPFieldIndexStatus
	{
		// Token: 0x040086B2 RID: 34482
		None,
		// Token: 0x040086B3 RID: 34483
		Indexed,
		// Token: 0x040086B4 RID: 34484
		Enabling,
		// Token: 0x040086B5 RID: 34485
		Disabling
	}
}
