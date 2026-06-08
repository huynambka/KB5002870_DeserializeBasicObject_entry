using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PageError : Control
{
	public enum PageErrorImage
	{
		Error,
		Warning
	}

	private string m_strEncodedErrorText = string.Empty;

	private string m_strErrorText = string.Empty;

	private PageErrorImage m_Image;

	public string EncodedErrorText
	{
		get
		{
			return m_strEncodedErrorText;
		}
		set
		{
			m_strEncodedErrorText = value;
			m_strErrorText = string.Empty;
		}
	}

	public string ErrorText
	{
		get
		{
			return m_strErrorText;
		}
		set
		{
			if (value != null && value.Length > 0 && !m_strErrorText.Contains(value))
			{
				if (m_strErrorText == null)
				{
					m_strErrorText = string.Empty;
				}
				else if (m_strErrorText.Length > 0)
				{
					m_strErrorText += "<br><br>";
				}
				m_strErrorText += value;
				m_strEncodedErrorText = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(m_strErrorText);
			}
		}
	}

	public PageErrorImage Image
	{
		get
		{
			return m_Image;
		}
		set
		{
			m_Image = value;
		}
	}

	public new void Init()
	{
		m_strErrorText = string.Empty;
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (EncodedErrorText != null && EncodedErrorText.Length > 0)
		{
			output.Write("\n<!-- error description begins -->\n");
			output.Write("<div id=\"");
			output.Write(HttpEncodingUtility.HtmlAttributeEncode(ClientID));
			output.Write("\"><table border=0 cellpadding=0 class=ms-pgerr><tr><td>");
			output.Write("<img alt=\"");
			string urlAttributeToEncode = string.Empty;
			switch (Image)
			{
			case PageErrorImage.Error:
				output.Write(StringResourceManager.GetString("PageLevelErrorAltError") + "\"");
				urlAttributeToEncode = "/_Layouts/Images/crit_32.gif";
				break;
			case PageErrorImage.Warning:
				output.Write(StringResourceManager.GetString("PageLevelErrorAltWarning") + "\"");
				urlAttributeToEncode = "/_Layouts/Images/errlg.GIF";
				break;
			default:
				output.Write("\"");
				break;
			}
			HttpEncodingUtility.HtmlUrlAttributeEncode("src", urlAttributeToEncode, output);
			output.Write(" hspace=\"2\" /></td>");
			output.Write("<td class=\"ms-errorinl\">");
			output.Write(EncodedErrorText);
			output.Write("</td></tr></table></div>");
			output.Write("\n<!-- error description ends -->\n");
		}
	}
}
