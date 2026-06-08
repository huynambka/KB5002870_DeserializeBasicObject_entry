using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236B RID: 9067
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MWSActionsMenu : ActionsMenu
	{
		// Token: 0x06016304 RID: 90884 RVA: 0x00880954 File Offset: 0x0087EB54
		protected override void SetMenuItemProperties()
		{
			base.SetMenuItemProperties();
			bool flag = this.List.BaseTemplate == SPListTemplateType.TextBox;
			bool flag2 = this.List.BaseTemplate == SPListTemplateType.MeetingUser && base.View.BaseViewID == "1";
			if (flag2)
			{
				MenuItemTemplate menuItemTemplate = base.GetMenuItem("ExportToSpreadsheet");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.Visible = false;
				}
				menuItemTemplate = base.GetMenuItem("ExportToDatabase");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.Visible = false;
				}
			}
			if (flag2 || flag)
			{
				MenuItemTemplate menuItem = base.GetMenuItem("EditInGridButton");
				if (menuItem != null)
				{
					menuItem.Visible = false;
				}
			}
		}
	}
}
