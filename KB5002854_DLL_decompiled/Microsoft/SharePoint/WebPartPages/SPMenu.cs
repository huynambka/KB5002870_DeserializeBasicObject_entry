using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPMenu : HtcMenu
{
	private SPMenu()
	{
	}

	internal static void RenderNavigationBeginTag(HtmlTextWriter output)
	{
		output.AddAttribute(HtmlTextWriterAttribute.Class, "UserControlGroup", fEncode: false);
		output.RenderBeginTag(HtmlTextWriterTag.Div);
	}

	internal static void RenderNavigationEndTag(HtmlTextWriter output)
	{
		output.RenderEndTag();
	}
}
