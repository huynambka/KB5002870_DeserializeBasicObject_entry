using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal.CodeBehind;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

public class DesignNavigationControl : WebControl
{
	protected override void Render(HtmlTextWriter writer)
	{
		if (!(Page is DesignPage designPage))
		{
			ULS.SendTraceTag(1435392u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "DesignNavigationControl: failed to retrieve page object: '{0}'", CommonUtilities.CurrentUri);
			return;
		}
		int num = 0;
		writer.Write("<div class=\"ms_designnavigationmenu\"><ol>");
		foreach (DesignNavigationLink link in designPage.Navigation.Links)
		{
			writer.RenderBeginTag("li");
			writer.AddAttribute("href", link.Url);
			if (!string.IsNullOrWhiteSpace(link.AltText))
			{
				writer.AddAttribute("title", link.AltText);
			}
			if (checked(num++) == designPage.Navigation.CurrentPageLinkIndex)
			{
				writer.AddAttribute("class", "ms-accentText");
			}
			else
			{
				writer.AddAttribute("class", "static menu-item ms-core-listMenu-item ms-displayInline");
				writer.AddAttribute("style", "cursor: pointer;");
			}
			writer.RenderBeginTag("a");
			writer.Write(SPHttpUtility.HtmlEncode(link.Name));
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.WriteLine();
		}
		writer.Write("</ol></div>");
	}
}
