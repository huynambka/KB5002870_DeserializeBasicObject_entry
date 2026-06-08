using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class PageControl : Panel, INamingContainer
{
	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public PageControl()
	{
		CssClass = "VwaPageControlNormal";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
		Controls.Add(htmlGenericControl);
		htmlGenericControl.ID = "Text";
		htmlGenericControl.Style.Add("text-align", (Direction == ContentDirection.RightToLeft) ? "right" : "left");
		HtmlImage htmlImage = new HtmlImage();
		Controls.Add(htmlImage);
		htmlImage.ID = "Arrow";
		htmlImage.Attributes.Add("alt", "");
		string src = null;
		if (Page != null && Page.ClientScript != null)
		{
			src = Page.ClientScript.GetWebResourceUrl(GetType(), "Microsoft.Office.Visio.Server.WebControls15.Images.AllImages.png");
		}
		htmlImage.Src = src;
		HtmlSelect htmlSelect = new HtmlSelect();
		Controls.Add(htmlSelect);
		htmlSelect.ID = "Select";
		htmlSelect.Attributes.Add("title", StringResourceManager.GetString("PageControlTooltipText"));
		htmlSelect.Attributes.Add("dir", (Direction == ContentDirection.RightToLeft) ? "rtl" : "ltr");
		htmlSelect.Attributes.Add("aria-label", StringResourceManager.GetString("SelectPageLabel"));
		htmlSelect.Attributes.Add("role", "combobox");
		htmlSelect.Attributes.Add("aria-readonly", "true");
	}
}
