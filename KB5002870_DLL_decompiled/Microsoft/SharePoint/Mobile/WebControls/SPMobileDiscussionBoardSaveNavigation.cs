using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileDiscussionBoardSaveNavigation : SPMobileSaveNavigation
{
	public override bool TrySaveItem()
	{
		if (ListItem == null)
		{
			return false;
		}
		ListItem["ThreadIndex"] = SPUtility.CreateThreadIndex(null, Web.ServerNow);
		if (PageType == PAGETYPE.PAGE_NEWFORM)
		{
			ListItem.SetAsDiscussionRoot();
		}
		return base.TrySaveItem();
	}
}
