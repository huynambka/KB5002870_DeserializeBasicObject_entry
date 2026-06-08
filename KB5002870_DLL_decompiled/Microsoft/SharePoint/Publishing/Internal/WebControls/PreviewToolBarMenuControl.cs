using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

public class PreviewToolBarMenuControl : ToolBarMenuButton
{
	protected override void CreateChildControls()
	{
		((ToolBarMenuButton)this).CreateChildControls();
		((ToolBarMenuButton)this).MenuControl.MenuFormat = (MenuFormat)2;
		((ToolBarMenuButton)this).MenuControl.HoverCellActiveCssClass = string.Empty;
		((ToolBarMenuButton)this).MenuControl.HoverCellInActiveCssClass = "ms-siteactions-normal";
		((ToolBarMenuButton)this).MenuControl.ImageSpanCssClass = "ms-siteactions-imgspan";
		((ToolBarMenuButton)this).MenuControl.ArrowImageUrl = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(((TemplateBasedControl)this).Web), "images/menuligt.gif");
		((ToolBarMenuButton)this).MenuControl.UseShortId = true;
	}
}
