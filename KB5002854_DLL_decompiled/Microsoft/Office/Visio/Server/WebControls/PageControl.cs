using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Visio.Server.Internal.Resources;

namespace Microsoft.Office.Visio.Server.WebControls;

internal sealed class PageControl : Panel
{
	protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;

	public PageControl()
	{
		CssClass = "VwaToolbarPageControl";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		EnsureID();
		HtmlSelect htmlSelect = new HtmlSelect();
		Controls.Add(htmlSelect);
		htmlSelect.Attributes.Add("title", StringResourceManager.GetString("PageControlTooltipText"));
		htmlSelect.Attributes.Add("dir", (Direction == ContentDirection.RightToLeft) ? "rtl" : "ltr");
	}
}
