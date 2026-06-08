using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002369 RID: 9065
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GlobalGalleryActionsMenu : ActionsMenu
	{
		// Token: 0x060162FF RID: 90879 RVA: 0x008808DC File Offset: 0x0087EADC
		protected override void SetMenuItemProperties()
		{
			base.SetMenuItemProperties();
			MenuItemTemplate menuItemTemplate = base.GetMenuItem("EditInGridButton");
			if (menuItemTemplate != null)
			{
				menuItemTemplate.Visible = false;
			}
			menuItemTemplate = base.GetMenuItem("ExportToDatabase");
			if (menuItemTemplate != null)
			{
				menuItemTemplate.Visible = false;
			}
			menuItemTemplate = base.GetMenuItem("ViewRSS");
			if (menuItemTemplate != null)
			{
				menuItemTemplate.Visible = false;
			}
		}
	}
}
