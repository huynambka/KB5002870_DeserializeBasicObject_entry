using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class CssLinkControl : WebControl
{
	private Uri _cssUrl;

	public CssLinkControl(Uri cssUrl)
		: base(HtmlTextWriterTag.Link)
	{
		_cssUrl = cssUrl;
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		writer.AddAttribute(HtmlTextWriterAttribute.Rel, "stylesheet");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
		writer.AddAttribute(HtmlTextWriterAttribute.Href, _cssUrl.OriginalString);
	}
}
