using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

public class WebPartError : WebControl
{
	private string m_title;

	private string m_description;

	private WebPartError()
	{
	}

	public WebPartError(string title, string description)
	{
		m_title = SPHttpUtility.HtmlEncode(title);
		m_description = SPHttpUtility.HtmlEncode(description);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-webpart-errorContainer");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-attractMode ms-webpart-errorTitle");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteLine(m_title);
		writer.RenderEndTag();
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.WriteLine(m_description);
		writer.RenderEndTag();
		writer.RenderEndTag();
	}
}
