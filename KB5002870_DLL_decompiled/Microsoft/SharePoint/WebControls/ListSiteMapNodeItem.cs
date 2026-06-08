using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebControls;

public class ListSiteMapNodeItem : SiteMapNodeItem
{
	public ListSiteMapNodeItem(int itemIndex, SiteMapNodeItemType itemType)
		: base(itemIndex, itemType)
	{
	}

	protected override void Render(HtmlTextWriter writer)
	{
		RenderContents(writer);
	}
}
