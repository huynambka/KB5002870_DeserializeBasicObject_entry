using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SocialDataFrameHeaderControl : WebControl
{
	private string m_title;

	private string m_url;

	private string m_displayurl;

	private string Title
	{
		get
		{
			return m_title;
		}
		set
		{
			m_title = value;
		}
	}

	private string Url
	{
		get
		{
			return m_url;
		}
		set
		{
			m_url = value;
		}
	}

	private string DisplayUrl
	{
		get
		{
			return m_displayurl;
		}
		set
		{
			m_displayurl = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		Title = SPRequestParameterUtility.GetValue<string>(Page.Request, "Title");
		Url = SPRequestParameterUtility.GetValue<string>(Page.Request, "Url");
		DisplayUrl = SPRequestParameterUtility.GetValue<string>(Page.Request, "DisplayUrl");
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "Src");
		Visible = !string.IsNullOrEmpty(value) && value.Equals("bm", StringComparison.OrdinalIgnoreCase);
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter htw)
	{
		htw.Write("<div id=\"bookmarkletHeader" + ClientID + "\" class=\"ms-WPBody\">");
		htw.Write("<span id=\"pageTitle" + ClientID + "\" style=\"font-size:150%;\">" + SPHttpUtility.HtmlEncode(Title) + "</span><br/>");
		htw.Write("<a id=\"pageUrl" + ClientID + "\" href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(Url)) + "\" target=\"_blank\">" + SPHttpUtility.HtmlEncode(DisplayUrl) + "</a><br/>");
		htw.Write("<br/>");
		htw.Write("</div>");
	}
}
