using System;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class RenderingArea : Panel, INamingContainer
{
	private const string ScriptWebResourceName = "Microsoft.Office.Visio.Server.WebControls15.RenderingArea.RenderingArea.js";

	private const string ScriptControlType = "VisioWebAccess.RenderingArea";

	private const string StylesheetWebResourceName = "Microsoft.Office.Visio.Server.WebControls15.RenderingArea.RenderingArea.css";

	private HtmlGenericControl htmlData;

	private bool showBackground = true;

	private HtmlGenericControl htmlXaml;

	private HtmlGenericControl htmlHost;

	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public bool ShowBackground
	{
		get
		{
			return showBackground;
		}
		set
		{
			showBackground = value;
		}
	}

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
		CreatePageControl("ForePage");
		CreatePageControl("BackPage");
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

	private void CreatePageControl(string identifier)
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		Controls.Add(htmlGenericControl);
		htmlGenericControl.ID = identifier;
		if (ShowBackground)
		{
			htmlGenericControl.Attributes.Add("class", "VwaRenderingPageHost");
		}
		else
		{
			htmlGenericControl.Attributes.Add("class", "VwaRenderingPageHostHideBorder");
		}
		HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(htmlGenericControl2);
		htmlGenericControl2.ID = identifier + "_BackDiv";
		htmlGenericControl2.Attributes.Add("class", "VwaRenderingPage");
		HtmlImage htmlImage = new HtmlImage();
		htmlGenericControl2.Controls.Add(htmlImage);
		htmlImage.ID = identifier + "_BackImg";
		htmlImage.Attributes.Add("class", "VwaRenderingBackImage");
		htmlImage.Attributes.Add("alt", "");
		htmlImage.Style.Add("display", "none");
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
		htmlGenericControl.Controls.Add(htmlGenericControl3);
		htmlGenericControl3.ID = identifier + "_ForeDiv";
		htmlGenericControl3.Attributes.Add("class", "VwaRenderingPage");
		HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("map");
		htmlGenericControl3.Controls.Add(htmlGenericControl4);
		htmlGenericControl4.ID = identifier + "_Map";
		htmlGenericControl4.Attributes.Add("name", htmlGenericControl4.ClientID);
		HtmlImage htmlImage2 = new HtmlImage();
		htmlGenericControl3.Controls.Add(htmlImage2);
		htmlImage2.ID = identifier + "_ForeImg";
		htmlImage2.Attributes.Add("class", "VwaRenderingForeImage");
		htmlImage2.Attributes.Add("usemap", string.Format(CultureInfo.InvariantCulture, "#{0}", new object[1] { htmlGenericControl4.ClientID }));
		htmlImage2.Attributes.Add("alt", "");
		HtmlGenericControl htmlGenericControl5 = new HtmlGenericControl("div");
		htmlGenericControl3.Controls.Add(htmlGenericControl5);
		htmlGenericControl5.ID = identifier + "_Container";
		htmlGenericControl5.Attributes.Add("class", "VwaRenderingContainer");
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
