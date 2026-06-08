using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class FilterHelpLinkControl : Control
{
	private const string HelpKey = "MS_SPS_FiltersOverview";

	protected override void Render(HtmlTextWriter writer)
	{
		writer.AddStyleAttribute(HtmlTextWriterStyle.PaddingBottom, "5px");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		WCUtil.WriteHelpLinkIfValid(writer, StringResourceManager.GetString(LocStringId.SlicersToolPane_HelpLinkText), "H", "MS_SPS_FiltersOverview", null);
		writer.RenderEndTag();
	}
}
