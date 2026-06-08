using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HierarchyIntrinsicFields
{
	public string ParentID { get; set; }

	public string Order { get; private set; }

	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static HierarchyIntrinsicFields GetIntrinsicFieldsFromView(SPView view)
	{
		if (view.ParentList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
		{
			HierarchyIntrinsicFields hierarchyIntrinsicFields = new HierarchyIntrinsicFields();
			hierarchyIntrinsicFields.ParentID = "ParentID";
			hierarchyIntrinsicFields.Order = "Order";
			return hierarchyIntrinsicFields;
		}
		return new HierarchyIntrinsicFields();
	}
}
