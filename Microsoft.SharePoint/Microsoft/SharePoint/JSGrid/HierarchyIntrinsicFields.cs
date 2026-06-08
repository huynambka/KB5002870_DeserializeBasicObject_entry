using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C67 RID: 7271
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class HierarchyIntrinsicFields
	{
		// Token: 0x170057B2 RID: 22450
		// (get) Token: 0x06011FED RID: 73709 RVA: 0x006ED7BC File Offset: 0x006EB9BC
		// (set) Token: 0x06011FEE RID: 73710 RVA: 0x006ED7C4 File Offset: 0x006EB9C4
		public string ParentID { get; set; }

		// Token: 0x170057B3 RID: 22451
		// (get) Token: 0x06011FEF RID: 73711 RVA: 0x006ED7CD File Offset: 0x006EB9CD
		// (set) Token: 0x06011FF0 RID: 73712 RVA: 0x006ED7D5 File Offset: 0x006EB9D5
		public string Order { get; private set; }

		// Token: 0x06011FF1 RID: 73713 RVA: 0x006ED7E0 File Offset: 0x006EB9E0
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		public static HierarchyIntrinsicFields GetIntrinsicFieldsFromView(SPView view)
		{
			if (view.ParentList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				return new HierarchyIntrinsicFields
				{
					ParentID = "ParentID",
					Order = "Order"
				};
			}
			return new HierarchyIntrinsicFields();
		}
	}
}
