using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002375 RID: 9077
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MWSViewSelectorMenu : ViewSelectorMenu
	{
		// Token: 0x0601632A RID: 90922 RVA: 0x00882198 File Offset: 0x00880398
		protected override void AddMenuItems()
		{
			base.AddMenuItems();
			if (this.List.BaseTemplate == SPListTemplateType.TextBox)
			{
				MenuItemTemplate menuItem = base.GetMenuItem("CreateView");
				if (menuItem != null)
				{
					menuItem.Visible = false;
				}
			}
		}
	}
}
