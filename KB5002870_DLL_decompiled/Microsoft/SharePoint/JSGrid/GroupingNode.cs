using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GroupingNode : HierarchyNode
{
	public object DataVal { get; set; }

	public IList<GroupBy> Criteria { get; set; }

	public GroupingNode Parent { get; set; }

	public GroupingNode(DataRow row, object dataVal, IList<GroupBy> criteria, GroupingNode parent)
		: base(row)
	{
		DataVal = dataVal;
		Criteria = criteria;
		Parent = parent;
		parent?.AddChild(this);
	}
}
