using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ContactCardDetailsLink : WebControl
{
	private string m_strAboutMeId;

	private string m_strProfileDetailsId;

	private string m_strEllipsisIdId;

	public string AboutMeId
	{
		get
		{
			return m_strAboutMeId;
		}
		set
		{
			m_strAboutMeId = value;
		}
	}

	public string ProfileDetailsId
	{
		get
		{
			return m_strProfileDetailsId;
		}
		set
		{
			m_strProfileDetailsId = value;
		}
	}

	public string EllipsisId
	{
		get
		{
			return m_strEllipsisIdId;
		}
		set
		{
			m_strEllipsisIdId = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		string text = "ShowMoreDetailsLink('" + AboutMeId + "', '" + ProfileDetailsId + "', '" + EllipsisId + "', '" + ClientID + "');";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "ProfileDetailsShowHide" + ClientID, text);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string text = WCUtil.EcmaText(htmlEncode: true, (LocStringId)1926);
		string text2 = WCUtil.EcmaText(htmlEncode: true, (LocStringId)1927);
		string value = WCUtil.Text((LocStringId)1926);
		output.Write("<div>\n");
		output.Write("<a href=\"javascript:");
		output.Write("ShowHideDetails('" + AboutMeId + "', '" + ProfileDetailsId + "', '" + EllipsisId + "', '" + ClientID + "', '" + text + "', '" + text2 + "')\" id=\"");
		output.Write(ClientID);
		output.Write("_showHideLink\" ");
		output.Write(" style=\"display: none;\"");
		output.Write("><img align=\"absmiddle\" alt=\"\" id=\"" + ClientID + "_showImg\" src=\"/_layouts/images/downarrow.png\"/>");
		output.Write(value);
		output.Write("</a>\n</div>\n");
	}
}
