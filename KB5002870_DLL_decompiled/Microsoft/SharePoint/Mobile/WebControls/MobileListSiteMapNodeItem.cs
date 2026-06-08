using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MobileListSiteMapNodeItem : SiteMapNodeItem
{
	public MobileListSiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
		: base(itemIndex, itemType)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		RenderContents(writer);
	}
}
