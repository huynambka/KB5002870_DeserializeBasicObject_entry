using System.Collections.Generic;

namespace Microsoft.SharePoint.JSGrid;

internal interface IHierarchyQueryable
{
	IEnumerable<IHierarchyQueryNode> GetPagedHierachyRows(int first, int count);
}
