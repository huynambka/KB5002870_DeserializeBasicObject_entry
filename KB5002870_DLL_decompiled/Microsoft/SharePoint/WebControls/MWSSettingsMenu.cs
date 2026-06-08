using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MWSSettingsMenu : SettingsMenu
{
	protected override void SetMenuItemProperties()
	{
		base.SetMenuItemProperties();
		if (List.BaseTemplate == SPListTemplateType.TextBox)
		{
			MenuItemTemplate menuItem = GetMenuItem("AddColumn");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
			menuItem = GetMenuItem("AddView");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
			menuItem = GetMenuItem("AddColumnFromSiteColumn");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
		}
	}
}
