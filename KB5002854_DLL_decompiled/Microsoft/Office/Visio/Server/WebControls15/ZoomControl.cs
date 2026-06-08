using System.Globalization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class ZoomControl : Panel, INamingContainer
{
	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public ZoomControl()
	{
		CssClass = "VwaZoomControl";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		Controls.Add(CreateZoomButton("ZoomOut"));
		Controls.Add(CreateSliderAndHandle());
		Controls.Add(CreateZoomButton("ZoomIn"));
		Controls.Add(CreateValueInputControl());
		Controls.Add(CreateZoomButton("ZoomFit"));
	}

	private HtmlGenericControl CreateZoomButton(string name)
	{
		string resourceName = string.Format(CultureInfo.InvariantCulture, "{0}ButtonTooltipText", new object[1] { name });
		string value = string.Format(CultureInfo.InvariantCulture, "VwaZoomButton Vwa{0}Button", new object[1] { name });
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = string.Format(CultureInfo.InvariantCulture, "{0}Button", new object[1] { name });
			htmlGenericControl.Attributes.Add("class", value);
			htmlGenericControl.Attributes.Add("name", name);
			htmlGenericControl.Attributes.Add("title", StringResourceManager.GetString(resourceName));
			htmlGenericControl.Attributes.Add("role", "button");
			htmlGenericControl.Attributes.Add("aria-label", name);
			htmlGenericControl.Style.Add("float", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Src = src;
			htmlImage.Attributes.Add("title", StringResourceManager.GetString(resourceName));
			htmlImage.Attributes.Add("unselectable", "on");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlGenericControl CreateSliderAndHandle()
	{
		string src = null;
		string src2 = null;
		if (Page != null && Page.ClientScript != null)
		{
			src2 = (src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png"));
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "ZoomSlider";
			htmlGenericControl.Attributes.Add("class", "VwaZoomSlider");
			htmlGenericControl.Style.Add("float", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlImage htmlImage = new HtmlImage();
			htmlGenericControl.Controls.Add(htmlImage);
			htmlImage.Attributes.Add("class", (Direction == ContentDirection.RightToLeft) ? " VwaZoomSliderRtl" : " VwaZoomSliderLtr");
			htmlImage.Attributes.Add("alt", "");
			htmlImage.Src = src;
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.ID = "ZoomHandle";
			htmlGenericControl2.Attributes.Add("class", "VwaZoomHandle");
			htmlGenericControl2.Style.Add("float", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			HtmlImage htmlImage2 = new HtmlImage();
			htmlGenericControl2.Controls.Add(htmlImage2);
			htmlImage2.Src = src2;
			htmlImage2.Attributes.Add("alt", "");
			htmlImage2.Attributes.Add("longdesc", StringResourceManager.GetString("ZoomHandleTooltipText"));
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}

	private HtmlInputText CreateValueInputControl()
	{
		HtmlInputText htmlInputText = new HtmlInputText();
		try
		{
			htmlInputText.ID = "ZoomValue";
			htmlInputText.Attributes.Add("class", "VwaZoomValue VwaZoomValueNormal");
			htmlInputText.Attributes.Add("title", StringResourceManager.GetString("ZoomValueTooltipText_15"));
			htmlInputText.Attributes.Add("aria-label", StringResourceManager.GetString("ZoomValueLabel"));
			htmlInputText.Style.Add("float", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
			htmlInputText.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "left" : "right");
			HtmlInputText result = htmlInputText;
			htmlInputText = null;
			return result;
		}
		finally
		{
			htmlInputText?.Dispose();
		}
	}
}
