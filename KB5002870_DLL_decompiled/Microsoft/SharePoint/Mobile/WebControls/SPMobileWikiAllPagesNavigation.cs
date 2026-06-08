using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileWikiAllPagesNavigation : SPMobileLinkNavigation
{
	protected override bool DisplayNavigation
	{
		get
		{
			if (ListItem == null)
			{
				ListItem = TargetItem;
			}
			if (!AllowView(ListItem))
			{
				return false;
			}
			return ListItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary;
		}
	}

	private SPListItem TargetItem
	{
		get
		{
			if (!(Page is WebPartMobileWebPage webPartMobileWebPage))
			{
				return null;
			}
			return webPartMobileWebPage.TargetItem;
		}
	}

	protected override string GenerateUrl()
	{
		return SPMobileUtility.GetViewUrl(ListItem.ParentList);
	}
}
