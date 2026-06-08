using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MWSActionsMenu : ActionsMenu
{
	protected override void SetMenuItemProperties()
	{
		base.SetMenuItemProperties();
		bool flag = List.BaseTemplate == SPListTemplateType.TextBox;
		bool flag2 = List.BaseTemplate == SPListTemplateType.MeetingUser && base.View.BaseViewID == "1";
		if (flag2)
		{
			MenuItemTemplate menuItem = GetMenuItem("ExportToSpreadsheet");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
			menuItem = GetMenuItem("ExportToDatabase");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
		}
		if (flag2 || flag)
		{
			MenuItemTemplate menuItem2 = GetMenuItem("EditInGridButton");
			if (menuItem2 != null)
			{
				menuItem2.Visible = false;
			}
		}
	}
}
