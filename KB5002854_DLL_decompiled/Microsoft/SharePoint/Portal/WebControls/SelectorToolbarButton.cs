using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class SelectorToolbarButton : Control
{
	private string mylclSelectorClientID;

	private bool mylclShowButtonTextInline;

	private string mylclActionUrl = "#";

	private string mylclButtonText = "[-]";

	private string mylclAlternateButtonText = string.Empty;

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

	public bool ShowButtonTextInline
	{
		set
		{
			mylclShowButtonTextInline = value;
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

	public string AlternateButtonText
	{
		get
		{
			return mylclAlternateButtonText;
		}
		set
		{
			mylclAlternateButtonText = value;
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
		string text = string.Empty;
		if (mylclShowButtonTextInline)
		{
			text = "&nbsp;" + SPHttpUtility.HtmlEncode(ButtonText);
		}
		writer.Write("\r\n            <TD class=\"ms-toolbar\" bordercolor=LightGrey>\r\n                <TABLE cellSpacing=\"0\" cellPadding=\"1\" border=\"0\">\r\n                    <TR>\r\n                        <TD class=\"ms-toolbar ms-rtetoolbarunsel\" noWrap vAlign=\"top\">");
		writer.Write("<IMG alt=\"" + HttpEncodingUtility.HtmlAttributeEncode(ButtonText) + "\" src=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ImageUrl) + "\" border=\"0\" align=\"top\"/>");
		writer.Write("<A href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(ActionUrl) + "\" style=\"padding-left: 2px; padding-right: 2px;\" Id=\"" + HttpEncodingUtility.HtmlAttributeEncode(SelectorClientID + "____" + ID) + "\" AlternateButtonText=\"" + HttpEncodingUtility.HtmlAttributeEncode(AlternateButtonText) + "\" SelectorID=\"" + HttpEncodingUtility.HtmlAttributeEncode(SelectorClientID) + "\">" + text + "</A>");
		writer.Write("\r\n                        </TD>\r\n                    </TR>\r\n                </TABLE>\r\n            </TD>");
	}
}
