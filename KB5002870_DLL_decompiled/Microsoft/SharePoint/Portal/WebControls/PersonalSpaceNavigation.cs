using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PersonalSpaceNavigation : WebControl, IDesignTimeHtmlProvider
{
	private string m_strHelpID;

	private string m_strHelpUrl;

	public string HelpID
	{
		get
		{
			return m_strHelpID;
		}
		set
		{
			m_strHelpID = value;
		}
	}

	public string HelpUrl
	{
		get
		{
			return m_strHelpUrl;
		}
		set
		{
			m_strHelpUrl = value;
		}
	}

	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		string empty = string.Empty;
		CultureInfo currentCulture;
		CultureInfo currentUICulture;
		if (PortalContext.Current != null)
		{
			SiteInfo siteInfo = SiteInfo.GetSiteInfo();
			empty = siteInfo.SiteTitle;
			currentCulture = siteInfo.SiteCulture;
			currentUICulture = siteInfo.SiteUICulture;
		}
		else
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			empty = SPControl.GetContextSite(HttpContext.Current).PortalName;
			currentCulture = contextWeb.Locale;
			currentUICulture = new CultureInfo(checked((int)contextWeb.Language));
		}
		CultureInfo currentCulture2 = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture2 = Thread.CurrentThread.CurrentUICulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
			string text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)50));
			string text2 = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4485), new object[1] { empty }));
			string text3 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4426));
			string text4 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1746));
			string text5 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1734));
			return "\r\n                    <table class=\"ms-bannerframe\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\"><tr><td nowrap valign=\"middle\" align=\"left\"><img ID=onetidHeadbnnr0 height=21 width=19 alt=\"\" src=\"/_layouts/images/perssite.gif\"></td><td class=ms-banner nowrap ID=\"HBN100\" valign=\"middle\" align=\"left\"><a href=\"\">" + text + "</a>&nbsp;&nbsp;&nbsp;<a href=\"\">" + text3 + "</a>&nbsp;&nbsp;&nbsp;<a href=\"\">" + text4 + "</a>&nbsp;&nbsp;&nbsp;<a href=\"\">" + text5 + "</a></td>\r\n                    <td class=ms-banner width=100%>&nbsp;&nbsp;</td>\r\n                    <td class=ms-banner><a id=\"hrefPortal\" href=\"\"><nobr>" + text2 + "</nobr></a></td></tr></table>\r\n            ";
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture2;
			Thread.CurrentThread.CurrentUICulture = currentUICulture2;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		string text;
		string text2;
		string text3;
		CultureInfo currentCulture;
		CultureInfo currentUICulture;
		string text4;
		try
		{
			if (Page is IPersonalPage personalPage)
			{
				if (personalPage.IsPersonal)
				{
					text = SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl;
				}
				else
				{
					UserProfile profile = personalPage.Profile;
					text = ((profile == null || profile.IsSelf) ? SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl : UserProfileGlobal.GetUserProfileURL("?accountname=", (string)profile["AccountName"].Value));
				}
				SPSite personalSite = personalPage.PersonalSite;
				SPWeb personalWeb = personalPage.PersonalWeb;
				text2 = personalPage.PersonalSiteLayoutsUrl;
				SiteInfo siteInfo = SiteInfo.GetSiteInfo();
				text3 = siteInfo.SiteUrlRelativeToServer;
				text4 = siteInfo.SiteTitle;
				currentCulture = siteInfo.SiteCulture;
				currentUICulture = siteInfo.SiteUICulture;
			}
			else
			{
				SPSite personalSite = SPControl.GetContextSite(HttpContext.Current);
				SPWeb personalWeb = SPControl.GetContextWeb(HttpContext.Current);
				text3 = personalSite.PortalUrl;
				text4 = personalSite.PortalName;
				text = PersonalSpaceGlobal.EnsureTrailingSlash(personalWeb.ServerRelativeUrl);
				text2 = text + "_layouts/";
				currentCulture = personalWeb.Locale;
				currentUICulture = new CultureInfo(checked((int)personalWeb.Language));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593908u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSpaceNavigation unexpected exception while initializing variables ({0}): {1}.", SPAlternateUrl.ContextUri.ToString(), ex);
			throw;
		}
		CultureInfo currentCulture2 = Thread.CurrentThread.CurrentCulture;
		CultureInfo currentUICulture2 = Thread.CurrentThread.CurrentUICulture;
		try
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
			Thread.CurrentThread.CurrentUICulture = currentUICulture;
			text4 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)4485), new object[1] { text4 });
			output.Write("<table class=\"ms-bannerframe\" border=\"0\" cellspacing=\"0\" cellpadding=\"0\" width=\"100%\">");
			output.Write("<tr>");
			output.Write("<td nowrap valign=\"middle\" align=\"left\"><img ID=onetidHeadbnnr0 height=21 width=19 alt=\"");
			output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1454)));
			output.Write("\" src=\"/_layouts/images/perssite.gif\"></td><td class=ms-banner nowrap ID=\"HBN100\" valign=\"middle\" align=\"left\">&nbsp;<a href=\"");
			SPHttpUtility.HtmlUrlAttributeEncode(text, (TextWriter)output);
			output.Write("\">");
			output.Write(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)50)));
			output.Write("</a>");
			if (!string.IsNullOrEmpty(text2))
			{
				string urlAttributeToEncode = text2 + "viewlsts.aspx";
				string urlAttributeToEncode2 = text2 + "settings.aspx";
				output.Write("&nbsp;&nbsp;&nbsp;<a ");
				HttpEncodingUtility.HtmlUrlAttributeEncode("href", urlAttributeToEncode, output);
				output.Write(">");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)4426), (TextWriter)output);
				output.Write("</a>");
				output.Write("&nbsp;&nbsp;&nbsp;<a ");
				HttpEncodingUtility.HtmlUrlAttributeEncode("href", urlAttributeToEncode2, output);
				output.Write(">");
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1746), (TextWriter)output);
				output.Write("</a>");
			}
			output.Write("&nbsp;&nbsp;&nbsp;");
			if (m_strHelpID == null && m_strHelpUrl == null)
			{
				output.Write("<a ");
				HttpEncodingUtility.HtmlAttributeEncode("accesskey", StringResourceManager.GetString((LocStringId)1733), output);
				output.Write(' ');
				output.Write("href");
				output.Write("=\"");
				HttpEncodingUtility.HtmlAttributeEncode("javascript:HelpWindowKey('NavBarHelpHome');", output);
				output.Write('"');
				output.Write('>');
				SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)1734), (TextWriter)output);
				output.Write("</a>");
			}
			else
			{
				Microsoft.Office.Server.WebControls.WCUtil.WriteHelpLinkIfValid(output, StringResourceManager.GetString((LocStringId)1734), StringResourceManager.GetString((LocStringId)1733), HelpID, HelpUrl);
			}
			output.Write("</td>\r\n                    <td class=ms-banner width=100%>&nbsp;&nbsp;</td>\r\n                    <td class=ms-banner><a id=\"hrefPortal\" href=\"");
			SPHttpUtility.HtmlUrlAttributeEncode(text3, (TextWriter)output);
			output.Write("\"><nobr>");
			SPHttpUtility.HtmlEncode(text4, (TextWriter)output);
			output.WriteLine("</nobr></a></td></tr></table>");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(929593909u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "PersonalSpaceNavigation unexpected exception while rendering ({0}): {1}.", SPAlternateUrl.ContextUri.ToString(), ex2);
			throw;
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture2;
			Thread.CurrentThread.CurrentUICulture = currentUICulture2;
		}
	}
}
