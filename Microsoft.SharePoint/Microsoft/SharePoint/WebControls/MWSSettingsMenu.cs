using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200236D RID: 9069
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MWSSettingsMenu : SettingsMenu
	{
		// Token: 0x0601630C RID: 90892 RVA: 0x00880CEC File Offset: 0x0087EEEC
		protected override void SetMenuItemProperties()
		{
			base.SetMenuItemProperties();
			bool flag = this.List.BaseTemplate == SPListTemplateType.TextBox;
			if (flag)
			{
				MenuItemTemplate menuItemTemplate = base.GetMenuItem("AddColumn");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.Visible = false;
				}
				menuItemTemplate = base.GetMenuItem("AddView");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.Visible = false;
				}
				menuItemTemplate = base.GetMenuItem("AddColumnFromSiteColumn");
				if (menuItemTemplate != null)
				{
					menuItemTemplate.Visible = false;
				}
			}
		}
	}
}
