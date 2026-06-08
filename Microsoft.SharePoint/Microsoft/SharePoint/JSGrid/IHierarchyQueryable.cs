using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C3A RID: 7226
	internal interface IHierarchyQueryable
	{
		// Token: 0x06011E55 RID: 73301
		IEnumerable<IHierarchyQueryNode> GetPagedHierachyRows(int first, int count);
	}
}
