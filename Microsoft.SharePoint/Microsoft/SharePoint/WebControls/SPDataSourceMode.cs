using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002396 RID: 9110
	[SubsetCallableType]
	public enum SPDataSourceMode
	{
		// Token: 0x0400E410 RID: 58384
		List,
		// Token: 0x0400E411 RID: 58385
		ListOfLists,
		// Token: 0x0400E412 RID: 58386
		CrossList,
		// Token: 0x0400E413 RID: 58387
		Webs,
		// Token: 0x0400E414 RID: 58388
		ListItem
	}
}
