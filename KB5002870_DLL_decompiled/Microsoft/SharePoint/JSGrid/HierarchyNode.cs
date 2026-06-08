using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HierarchyNode
{
	public List<HierarchyNode> Children { get; set; }

	public DataRow Row { get; set; }

	public HierarchyNode(DataRow row)
	{
		Row = row;
	}

	public void AddChild(HierarchyNode child)
	{
		if (Children == null)
		{
			Children = new List<HierarchyNode>();
		}
		Children.Add(child);
	}
}
