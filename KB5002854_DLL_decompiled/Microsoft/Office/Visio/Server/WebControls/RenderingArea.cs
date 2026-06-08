using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class RenderingArea : Panel
{
	private const string ScriptWebResourceName = "Microsoft.Office.Visio.Server.WebControls.RenderingArea.RenderingArea.js";

	private const string ScriptControlType = "VisioWebAccess.RenderingArea";

	private const string StylesheetWebResourceName = "Microsoft.Office.Visio.Server.WebControls.RenderingArea.RenderingArea.css";

	private HtmlGenericControl htmlData;

	private HtmlGenericControl htmlMap;

	private HtmlImage htmlImg;

	private HtmlGenericControl htmlXaml;

	private HtmlGenericControl htmlHost;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public RenderingArea()
	{
		CssClass = "VwaRenderingArea";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		htmlData = new HtmlGenericControl("script");
		Controls.Add(htmlData);
		htmlData.Attributes.Add("language", "xml");
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Controls.Add(htmlGenericControl);
		htmlGenericControl.Attributes.Add("class", "VwaRenderingPageHost");
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		htmlGenericControl2.Attributes.Add("class", "VwaRenderingPage");
		htmlMap = new HtmlGenericControl("map");
		htmlGenericControl2.Controls.Add(htmlMap);
		htmlMap.Attributes.Add("name", htmlMap.ClientID);
		htmlImg = new HtmlImage();
		htmlGenericControl2.Controls.Add(htmlImg);
		htmlImg.Attributes.Add("class", "VwaRenderingImage");
		htmlImg.Attributes.Add("usemap", string.Format(CultureInfo.InvariantCulture, "#{0}", new object[1] { htmlMap.ClientID }));
		htmlImg.Style.Add("display", "none");
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
		htmlGenericControl2.Controls.Add(htmlGenericControl3);
		htmlGenericControl3.Attributes.Add("class", "VwaRenderingContainer");
		htmlXaml = new HtmlGenericControl("script");
		Controls.Add(htmlXaml);
		htmlXaml.ID = Guid.NewGuid().ToString("N");
		htmlXaml.Attributes.Add("type", "text/xaml");
		htmlXaml.InnerHtml = "<Canvas xmlns=\"http://schemas.microsoft.com/client/2007\" Name=\"rootCanvas\" />";
		htmlHost = new HtmlGenericControl("div");
		Controls.Add(htmlHost);
		htmlHost.ID = Guid.NewGuid().ToString("N");
		htmlHost.Attributes.Add("class", "VwaRenderingSilverlight");
		Controls.Add(CreateAriaNotifierNode());
	}

	private HtmlGenericControl CreateAriaNotifierNode()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		htmlGenericControl.ID = "AriaNotifierDiv";
		htmlGenericControl.Attributes.Add("class", "VwaAriaLiveRegion");
		htmlGenericControl.Attributes.Add("aria-label", "");
		htmlGenericControl.Attributes.Add("aria-live", "assertive");
		htmlGenericControl.Attributes.Add("aria-atomic", "true");
		return htmlGenericControl;
	}
}
