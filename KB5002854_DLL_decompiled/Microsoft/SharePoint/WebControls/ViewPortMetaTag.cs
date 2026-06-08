using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ViewPortMetaTag : SPControl
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0, maximum-scale= 1.0, minimum-scale=1.0, user-scalable=no\"/>");
	}
}
