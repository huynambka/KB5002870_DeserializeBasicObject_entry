using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Visio.Server.WebControls15;

internal sealed class HyperlinkPane : Panel, INamingContainer
{
	public HyperlinkPane()
	{
		CssClass = "VwaFrame VwaHyperlinkPane";
	}

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		Controls.Add(CreateHyperlinksList());
	}

	private static HtmlControl CreateHyperlinksList()
	{
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		try
		{
			htmlGenericControl.ID = "HyperlinkContainer";
			htmlGenericControl.Attributes.Add("class", "VwaHyperlinkContainer");
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("ul");
			htmlGenericControl.Controls.Add(htmlGenericControl2);
			htmlGenericControl2.ID = "HyperlinkList";
			htmlGenericControl2.Attributes.Add("class", "VwaHyperlinkList");
			HtmlGenericControl result = htmlGenericControl;
			htmlGenericControl = null;
			return result;
		}
		finally
		{
			htmlGenericControl?.Dispose();
		}
	}
}
