using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MWSViewSelectorMenu : ViewSelectorMenu
{
	protected override void AddMenuItems()
	{
		base.AddMenuItems();
		if (List.BaseTemplate == SPListTemplateType.TextBox)
		{
			MenuItemTemplate menuItem = GetMenuItem("CreateView");
			if (menuItem != null)
			{
				menuItem.Visible = false;
			}
		}
	}
}
