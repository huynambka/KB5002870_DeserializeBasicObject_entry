using System;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D36 RID: 7478
	internal enum SPSiteMapNodeType
	{
		// Token: 0x0400C348 RID: 49992
		Invalid = -1,
		// Token: 0x0400C349 RID: 49993
		NavNode,
		// Token: 0x0400C34A RID: 49994
		WebAncestor,
		// Token: 0x0400C34B RID: 49995
		Web,
		// Token: 0x0400C34C RID: 49996
		List,
		// Token: 0x0400C34D RID: 49997
		Item,
		// Token: 0x0400C34E RID: 49998
		ItemForm,
		// Token: 0x0400C34F RID: 49999
		Max = 5
	}
}
