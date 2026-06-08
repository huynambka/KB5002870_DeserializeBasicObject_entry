using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SiteDocumentInfo : WebControl
{
	private bool m_fEditable;

	public SiteDocumentInfo(bool fEditable)
	{
		m_fEditable = fEditable;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		string text = (m_fEditable ? StringResourceManager.GetString((LocStringId)8029) : StringResourceManager.GetString((LocStringId)8030));
		writer.Write("<table class='ms-sitedocsinfo'");
		HttpEncodingUtility.HtmlAttributeEncode("id", ClientID + "_SiteDocInfo", writer);
		writer.Write("><tr><td width='100%' height='100%'>");
		writer.Write("<div>");
		writer.Write(SPHttpUtility.HtmlEncode(text));
		writer.Write("</div>");
		writer.Write("</td></tr></table>");
		base.Render(writer);
	}
}
