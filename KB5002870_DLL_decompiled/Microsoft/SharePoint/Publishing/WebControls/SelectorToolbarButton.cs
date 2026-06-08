using System.Web.UI;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal class SelectorToolbarButton : Control
{
	private const string MyConstSelectorToolbarButtonHtmlFormat = "<DIV class=\"ms-toolbarItem ms-selectorlink\"><A href=\"#\" onclick=\"{2}\" tabIndex=\"-1\" ID=\"{0}____{4}\" SelectorID=\"{0}\"><IMG alt=\"{3}\" src=\"{1}\" border=\"0\"></A><A href=\"#\" onclick=\"{2}\" title=\"{3}\" ID=\"{0}____{4}_LINK\" SelectorID=\"{0}\" class=\"ms-toolbarItemLink\">{5}</A></DIV>";

	private string mylclSelectorClientID;

	private string mylclActionUrl = "#";

	private string mylclButtonText = "[-]";

	private string toolTip = string.Empty;

	private string mylclImageUrl;

	public string SelectorClientID
	{
		get
		{
			return mylclSelectorClientID;
		}
		set
		{
			mylclSelectorClientID = value;
		}
	}

	public string ActionUrl
	{
		get
		{
			return mylclActionUrl;
		}
		set
		{
			mylclActionUrl = value;
		}
	}

	public string ButtonText
	{
		get
		{
			return mylclButtonText;
		}
		set
		{
			mylclButtonText = value;
		}
	}

	public string ToolTip
	{
		get
		{
			return toolTip;
		}
		set
		{
			toolTip = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return mylclImageUrl;
		}
		set
		{
			mylclImageUrl = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<DIV class=\"ms-toolbarItem ms-selectorlink\"><A href=\"#\" onclick=\"{2}\" tabIndex=\"-1\" ID=\"{0}____{4}\" SelectorID=\"{0}\"><IMG alt=\"{3}\" src=\"{1}\" border=\"0\"></A><A href=\"#\" onclick=\"{2}\" title=\"{3}\" ID=\"{0}____{4}_LINK\" SelectorID=\"{0}\" class=\"ms-toolbarItemLink\">{5}</A></DIV>", SelectorClientID, ImageUrl, ActionUrl, ToolTip, ID, ButtonText);
	}
}
