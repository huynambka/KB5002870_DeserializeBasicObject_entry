using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GlobalGalleryActionsMenu : ActionsMenu
{
	protected override void SetMenuItemProperties()
	{
		base.SetMenuItemProperties();
		MenuItemTemplate menuItem = GetMenuItem("EditInGridButton");
		if (menuItem != null)
		{
			menuItem.Visible = false;
		}
		menuItem = GetMenuItem("ExportToDatabase");
		if (menuItem != null)
		{
			menuItem.Visible = false;
		}
		menuItem = GetMenuItem("ViewRSS");
		if (menuItem != null)
		{
			menuItem.Visible = false;
		}
	}
}
