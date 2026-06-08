using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PageHeader : Control, IDesignTimeHtmlProvider
{
	public bool ShowTitle = true;

	public PageContext PageContext;

	public string LinkTarget = "_self";

	public string ReturnToSiteUrl;

	public string HelpID;

	private PageInfo m_piThisPage;

	private PageContext m_pgctxThisPage;

	private bool m_fIsOnReqAccOrErrorPage;

	public string Title
	{
		get
		{
			object obj = ViewState["Title"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["Title"] = value;
		}
	}

	public LocStringId TitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["TitleLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["TitleLocId"] = value;
			Title = StringResourceManager.GetString(value);
		}
	}

	public int TitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)TitleLocId;
		}
		set
		{
			TitleLocId = (LocStringId)value;
		}
	}

	public string SubTitle
	{
		get
		{
			object obj = ViewState["SubTitle"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["SubTitle"] = value;
		}
	}

	public LocStringId SubTitleLocId
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			object obj = ViewState["SubTitleLocId"];
			if (obj != null)
			{
				return (LocStringId)obj;
			}
			return (LocStringId)0;
		}
		set
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ViewState["SubTitleLocId"] = value;
			SubTitle = StringResourceManager.GetString(value);
		}
	}

	public int SubTitleLocIdNum
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected I4, but got Unknown
			return (int)SubTitleLocId;
		}
		set
		{
			SubTitleLocId = (LocStringId)value;
		}
	}

	public string ImageUrl
	{
		get
		{
			object obj = ViewState["ImageUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				if (PortalLog.ShouldLog(PortalLogLevel.Critical))
				{
					PortalLog.LogString(string.Format(CultureInfo.InvariantCulture, "Throwing exception while trying to Validate URL: {0}: " + ex.ToString(), new object[1] { value }));
				}
			}
			else
			{
				ViewState["ImageUrl"] = value;
			}
		}
	}

	public string ImageUrlFileName
	{
		get
		{
			object obj = ViewState["ImageUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["ImageUrlFileName"] = value;
			ImageUrlFileContext = ImageUrlFileContext;
		}
	}

	public ResourceFileContext ImageUrlFileContext
	{
		get
		{
			object obj = ViewState["ImageUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["ImageUrlFileContext"] = value;
			if (ImageUrlFileName != null && ImageUrlFileName.Length > 0)
			{
				ImageUrl = ResourceFilePath.GetResourceFileUrl(value, ImageUrlFileName);
			}
			else
			{
				ImageUrl = string.Empty;
			}
		}
	}

	public string HelpUrl
	{
		get
		{
			object obj = ViewState["HelpUrl"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			if (!SPUrlUtility.IsProtocolAllowed(value))
			{
				UriFormatException ex = new UriFormatException("Invalid URI: URI does not have valid protocol.");
				if (PortalLog.ShouldLog(PortalLogLevel.Critical))
				{
					PortalLog.LogString(string.Format(CultureInfo.InvariantCulture, "Throwing exception while trying to Validate URL: {0}: " + ex.ToString(), new object[1] { value }));
				}
			}
			else
			{
				ViewState["HelpUrl"] = value;
			}
		}
	}

	public string HelpUrlFileName
	{
		get
		{
			object obj = ViewState["HelpUrlFileName"];
			if (obj != null)
			{
				return (string)obj;
			}
			return null;
		}
		set
		{
			ViewState["HelpUrlFileName"] = value;
			HelpUrlFileContext = HelpUrlFileContext;
		}
	}

	public ResourceFileContext HelpUrlFileContext
	{
		get
		{
			object obj = ViewState["HelpUrlFileContext"];
			if (obj != null)
			{
				return (ResourceFileContext)obj;
			}
			return ResourceFileContext.Null;
		}
		set
		{
			ViewState["HelpUrlFileContext"] = value;
			if (HelpUrlFileName != null && HelpUrlFileName.Length > 0)
			{
				HelpUrl = ResourceFilePath.GetResourceFileUrl(value, HelpUrlFileName);
			}
			else
			{
				HelpUrl = string.Empty;
			}
		}
	}

	public PageHeaderMode Mode
	{
		get
		{
			object obj = ViewState["Mode"];
			if (obj == null)
			{
				return PageHeaderMode.Both;
			}
			return (PageHeaderMode)obj;
		}
		set
		{
			ViewState["Mode"] = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		m_piThisPage = PageInfo.GetPageInfo();
		m_pgctxThisPage = m_piThisPage.PageContext;
		if (Page != null && !Page.IsPostBack && m_pgctxThisPage == PageContext.SitePage)
		{
			string strUrl = HttpUtility.UrlEncode(SPAlternateUrl.ContextUri.PathAndQuery);
			CategoryUtil.WriteLastVisitedCookies(strUrl, m_piThisPage.CategoryId.ToString(), Page);
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		EventArgs e = new EventArgs();
		OnInit(e);
		OnLoad(e);
		OnPreRender(e);
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
		Render(writer);
		return stringWriter.ToString();
	}

	private void RenderSiteLogo(HtmlTextWriter output)
	{
		SiteInfo siteInfo = null;
		if (ImageUrlFileName == null)
		{
			if (m_pgctxThisPage == PageContext.ServerAdminPage)
			{
				ImageUrlFileContext = ResourceFileContext.StsGlobalAdminImage;
				ImageUrlFileName = "splogo.gif";
			}
			else
			{
				siteInfo = SiteInfo.GetSiteInfo();
				if (siteInfo != null && siteInfo.PortalLogoImageUrl != null && siteInfo.PortalLogoImageUrl.Length > 0)
				{
					ImageUrl = siteInfo.PortalLogoImageUrl;
				}
				else
				{
					ImageUrlFileContext = ResourceFileContext.SharedImage;
					ImageUrlFileName = "sitelogo.gif";
				}
			}
		}
		if (siteInfo != null)
		{
			output.Write("<a ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", siteInfo.SiteUrlRelativeToServer, output);
			HttpEncodingUtility.HtmlAttributeEncode("target", LinkTarget, output);
			HttpEncodingUtility.HtmlAttributeEncode("title", StringResourceManager.GetString((LocStringId)5764), output);
			output.Write(">");
		}
		output.Write("<img border='0' ");
		HttpEncodingUtility.HtmlAttributeEncode("alt", StringResourceManager.GetString((LocStringId)5764), output);
		HttpEncodingUtility.HtmlUrlAttributeEncode("src", ImageUrl.ToString(), output);
		output.Write("/>");
		if (siteInfo != null)
		{
			output.Write("</a>");
		}
	}

	private void RenderLinks(HtmlTextWriter output)
	{
		string strUrl = string.Empty;
		string text = string.Empty;
		if (m_pgctxThisPage == PageContext.SitePage)
		{
			SPServiceContext current = SPServiceContext.Current;
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
			if (current != (SPServiceContext)null && proxy.CheckUserAccess(current, UserProfileApplicationUserRights.UsePersonalFeatures | UserProfileApplicationUserRights.CreatePersonalSite))
			{
				string mySitePortalUrl = proxy.GetMySitePortalUrl((SPUrlZone)0, current);
				if (!string.IsNullOrEmpty(mySitePortalUrl))
				{
					mySitePortalUrl = PersonalSpaceGlobal.EnsureNoTrailingSlash(mySitePortalUrl) + "/_layouts/MySite.aspx";
					output.Write("<a target=\"" + LinkTarget + "\"");
					HttpEncodingUtility.HtmlAttributeEncode("id", "hlMySite", output);
					HttpEncodingUtility.HtmlUrlAttributeEncode("href", mySitePortalUrl, output);
					HttpEncodingUtility.HtmlAttributeEncode("title", StringResourceManager.GetString((LocStringId)1735), output);
					output.Write(">");
					SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1735), (TextWriter)output);
					output.Write("</a>");
				}
			}
			if (!DesignTimeHtmlProviderHelper.IsRenderingDesignTime && !SiteInfo.HasPermissions((SPRights)1073741824) && !SiteInfo.HasPermissions((SPRights)16777216) && !SiteInfo.HasPermissions((SPRights)33554432))
			{
				strUrl = string.Empty;
				text = string.Empty;
			}
			else
			{
				strUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("settings.aspx");
				text = StringResourceManager.GetString((LocStringId)1746);
			}
		}
		else if (m_pgctxThisPage == PageContext.SiteAdminPage)
		{
			if (ReturnToSiteUrl != null && ReturnToSiteUrl.Length > 0)
			{
				strUrl = ReturnToSiteUrl;
			}
			else
			{
				strUrl = "/";
				string strID = null;
				string value = SPRequestParameterUtility.GetValue<string>(Page.Request, "ReturnToHome");
				if (value == null)
				{
					CategoryUtil.ReadLastVisitedCookies(ref strUrl, ref strID, Page);
					string value2 = SPRequestParameterUtility.GetValue<string>(Page.Request, "ReCalcReturnToSiteUrl");
					if (value2 != null)
					{
						strUrl = "/";
					}
				}
			}
			text = StringResourceManager.GetString((LocStringId)1747);
		}
		if (strUrl != null && strUrl.Length > 0 && text != null && text.Length > 0)
		{
			output.Write("&nbsp;&nbsp;&nbsp;<a id=SettingsOrReturnURL target=\"" + LinkTarget + "\" ");
			HttpEncodingUtility.HtmlUrlAttributeEncode("href", strUrl, output);
			HttpEncodingUtility.HtmlAttributeEncode("title", text, output);
			output.Write(">");
			SPHttpUtility.HtmlEncode(text, (TextWriter)output);
			output.Write("</a>");
		}
		output.Write("&nbsp;&nbsp;&nbsp;");
		Microsoft.Office.Server.WebControls.WCUtil.WriteHelpLinkIfValid(output, StringResourceManager.GetString((LocStringId)1734), null, HelpID, HelpUrl);
	}

	protected override void Render(HtmlTextWriter output)
	{
		if (AppInfo.GetWebConfigEntry("EnableWFENameCommentInPages") != null && Page != null && Page.Server != null && Page.Server.MachineName != null)
		{
			output.Write("<!-- WFE Name: " + SPHttpUtility.HtmlEncode(Page.Server.MachineName) + " -->");
		}
		if (Mode == PageHeaderMode.Both)
		{
			output.Write("<table class='ms-bannerframe' width=\"100%\" border='0' cellpadding='0' cellspacing='0'><tr><td width='0' valign='center'");
			HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetLeftAlignValue(), output);
			output.Write(" nowrap>");
			if (m_fIsOnReqAccOrErrorPage)
			{
				output.Write("&nbsp;&nbsp;&nbsp;");
				output.Write("</td></tr></table>");
				return;
			}
		}
		if (Mode != PageHeaderMode.LinksOnly)
		{
			RenderSiteLogo(output);
		}
		if (Mode == PageHeaderMode.Both)
		{
			output.Write("</td><td class='ms-banner' width=\"99%\" nowrap valign='middle'");
			HttpEncodingUtility.HtmlAttributeEncode("align", SiteInfo.GetRightAlignValue(), output);
			output.Write(">");
		}
		if (Mode != PageHeaderMode.SiteLogoOnly)
		{
			RenderLinks(output);
		}
		if (Mode == PageHeaderMode.Both)
		{
			output.Write("</td></tr></table>");
		}
	}
}
