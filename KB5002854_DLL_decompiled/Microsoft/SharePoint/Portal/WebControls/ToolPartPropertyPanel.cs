using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ToolPartPropertyPanel : Panel
{
	protected override void RenderContents(HtmlTextWriter writer)
	{
		for (int i = 0; i < Controls.Count; i = checked(i + 1))
		{
			if (i != 0)
			{
				writer.Write("<div class=\"UserDottedLine\"></div>");
			}
			writer.Write("<div style=\"padding-left:4px\">");
			Controls[i].RenderControl(writer);
			writer.Write("</div>");
		}
	}
}
