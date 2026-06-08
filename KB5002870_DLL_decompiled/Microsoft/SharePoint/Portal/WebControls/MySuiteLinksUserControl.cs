using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(DesignTimeHtmlProviderDesigner))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MySuiteLinksUserControl : UserControl, IDesignTimeHtmlProvider
{
	private enum SuiteLinkType
	{
		Documents,
		Newsfeed,
		Sites,
		Yammer,
		Empty
	}

	private const string allDocumentsLinkControlIdPart = "ShellDocuments";

	private const string allSitesLinkControlIdPart = "ShellSites";

	private const string newsfeedLinkControlIdPart = "ShellNewsfeed";

	private const string yammerLinkControlIdPart = "ShellYammer";

	private string MySiteHostURL { get; set; }

	private string AllDocumentsLinkControlId { get; set; }

	private string AllSitesLinkControlId { get; set; }

	private string NewsfeedLinkControlId { get; set; }

	private string YammerLinkControlId { get; set; }

	private string NewsfeedText { get; set; }

	private string YammerText { get; set; }

	private string DocumentsText { get; set; }

	private string SitesText { get; set; }

	private string NewsfeedUrl { get; set; }

	private string YammerUrl { get; set; }

	private string DocumentsUrl { get; set; }

	private string SitesUrl { get; set; }

	private string GetWorkloadSuiteNavScript(string[] scriptsToLoad)
	{
		string format = "(function(){{window.CommonSuiteNavData = {{Scripts: [\"{0}\"], WorkloadLinks: [{1}, {2}, {3}], AppsImage:{{AltText:\"{4}\"}}}};}})();";
		string format2 = "{{Id : \"{0}\", Text : \"{1}\", Url : \"{2}\"}}";
		string text = string.Format(CultureInfo.InvariantCulture, format2, new object[3] { "ShellNewsfeed", NewsfeedText, NewsfeedUrl });
		string text2 = string.Format(CultureInfo.InvariantCulture, format2, new object[3] { "ShellDocuments", DocumentsText, DocumentsUrl });
		string text3 = string.Format(CultureInfo.InvariantCulture, format2, new object[3] { "ShellSites", SitesText, SitesUrl });
		string text4 = string.Empty;
		if (scriptsToLoad != null && scriptsToLoad.Length > 0)
		{
			string[] array = new string[scriptsToLoad.Length];
			for (int i = 0; i < scriptsToLoad.Length; i = checked(i + 1))
			{
				array[i] = ScriptLink.GetScriptUrl(Page, scriptsToLoad[i], false);
			}
			text4 = string.Join(",", array);
		}
		return string.Format(CultureInfo.InvariantCulture, format, text4, text, text2, text3, StringResourceManager.GetString((LocStringId)7100));
	}

	private static SuiteLinkType GetActiveLink(int webTemplateId, int listTemplateId)
	{
		string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
		switch (webTemplateId)
		{
		case 54:
			if (absolutePath.EndsWith("/MyBraryFirstRun.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return SuiteLinkType.Documents;
			}
			if (!YammerSwitch.IsEnabled)
			{
				return SuiteLinkType.Newsfeed;
			}
			return SuiteLinkType.Yammer;
		case 21:
			if (listTemplateId == 700)
			{
				return SuiteLinkType.Documents;
			}
			if (absolutePath.EndsWith("/Social/FollowedContent.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return SuiteLinkType.Documents;
			}
			if (absolutePath.EndsWith("/Social/Sites.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return SuiteLinkType.Sites;
			}
			if (absolutePath.EndsWith("/Social/SitesDocuments.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return SuiteLinkType.Documents;
			}
			if (absolutePath.EndsWith("/MyBraryFirstRun.aspx", StringComparison.OrdinalIgnoreCase))
			{
				return SuiteLinkType.Documents;
			}
			if (!YammerSwitch.IsEnabled)
			{
				return SuiteLinkType.Newsfeed;
			}
			return SuiteLinkType.Yammer;
		case 64:
			return SuiteLinkType.Empty;
		default:
			return SuiteLinkType.Sites;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SocialControlHelper.CheckUserAccess)
		{
			SocialControlHelper.EnsureProfileUrlsCached();
			MySiteHostURL = SocialControlHelper.MySiteHostURL;
			AllDocumentsLinkControlId = GetSuiteLinkControlId("ShellDocuments");
			AllSitesLinkControlId = GetSuiteLinkControlId("ShellSites");
			NewsfeedLinkControlId = GetSuiteLinkControlId("ShellNewsfeed");
			YammerLinkControlId = GetSuiteLinkControlId("ShellYammer");
			SocialLinksData socialLinks = SocialLinksData.GetSocialLinks(MySiteHostURL);
			NewsfeedText = socialLinks.NewsfeedText;
			DocumentsText = socialLinks.DocumentsText;
			SitesText = socialLinks.SitesText;
			NewsfeedUrl = socialLinks.NewsfeedUrl;
			DocumentsUrl = socialLinks.DocumentsUrl;
			SitesUrl = socialLinks.SitesUrl;
			YammerText = socialLinks.YammerText;
			YammerUrl = socialLinks.YammerUrl;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		SetControl();
		base.OnPreRender(e);
		if (!string.IsNullOrEmpty(MySiteHostURL) && (HttpContext.Current == null || !SPMobileUtility.ShouldRenderInMobileContext(HttpContext.Current, (HttpCapabilitiesBase)HttpContext.Current.Request.Browser, SPContext.Current.Web)))
		{
			SPPageContentManager.RegisterStartupScript((Control)this, GetType(), "DefineCommonSuiteNavData", GetWorkloadSuiteNavScript(null));
			ScriptLink.RegisterOnDemand((Control)this, Page, "MyLinks.js", false);
			string text = string.Format(CultureInfo.InvariantCulture, "_spBodyOnLoadFunctions.push(function() {{ EnsureScriptParams('{0}', 'RenderMySiteLinksFromServer', '{1}', '{2}'); }});", new object[3]
			{
				"MyLinks.js",
				SPHttpUtility.EcmaScriptStringLiteralEncode(AllDocumentsLinkControlId),
				SPHttpUtility.EcmaScriptStringLiteralEncode(AllSitesLinkControlId)
			});
			SPPageContentManager.RegisterStartupScript((Control)this, GetType(), "RenderMySiteLinksFromServer", text);
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected I4, but got Unknown
		if (string.IsNullOrEmpty(MySiteHostURL))
		{
			return;
		}
		SPServiceContext current = SPServiceContext.Current;
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
		if (HttpContext.Current != null && SPMobileUtility.ShouldRenderInMobileContext(HttpContext.Current, (HttpCapabilitiesBase)HttpContext.Current.Request.Browser, SPContext.Current.Web))
		{
			writer.Write("<script type=\"text/javascript\">" + GetWorkloadSuiteNavScript(new string[1] { "MyLinks.js" }) + "</script>");
			return;
		}
		string text = null;
		string text2 = null;
		if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null && !ServerApplication.IsSPO)
		{
			GlobalHybridPersonalSiteSyncedListLoader globalHybridPersonalSiteSyncedListLoader = proxy.GetGlobalHybridPersonalSiteSyncedListLoader(proxy.GetRawPartitionID(SPSiteSubscriptionIdentifier.op_Implicit(current.SiteSubscriptionId)));
			if (globalHybridPersonalSiteSyncedListLoader != null)
			{
				string text3 = string.Empty;
				if (globalHybridPersonalSiteSyncedListLoader.IsEveryPersonalSiteHybrid())
				{
					text3 = ((globalHybridPersonalSiteSyncedListLoader.HybridPersonalSiteUrl() != null) ? globalHybridPersonalSiteSyncedListLoader.HybridPersonalSiteUrl().ToString() : string.Empty);
					text = SPUrlUtility.CombineUrl(text3, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { "AllDocuments" })));
				}
				if (!string.IsNullOrEmpty(text) && (proxy.RemotePersonalSitePages & UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage) == UserProfileApplication.PersonalSitePagesRemoteStatus.SitesPage)
				{
					text2 = SPUrlUtility.CombineUrl(text3, SPUrlUtility.CombineUrl(SPUtility.RELATIVE_LAYOUTS_LATESTVERSION, string.Format(CultureInfo.InvariantCulture, "/MySite.aspx?MySiteRedirect={0}&Source=SP", new object[1] { "AllSites" })));
				}
			}
		}
		int webTemplateId = -1;
		int listTemplateId = -1;
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			SPWeb web = SPContext.Current.Web;
			if (web != null)
			{
				webTemplateId = web.WebTemplateId;
				SPList list = SPContext.Current.List;
				if (list != null)
				{
					listTemplateId = (int)list.BaseTemplate;
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SuiteLinkType activeLink = GetActiveLink(webTemplateId, listTemplateId);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-core-suiteLinkList");
		writer.RenderBeginTag(HtmlTextWriterTag.Ul);
		if (YammerSwitch.IsEnabled)
		{
			RenderSuiteLink(writer, YammerUrl, YammerText, YammerLinkControlId, activeLink == SuiteLinkType.Yammer, "_blank");
		}
		else
		{
			RenderSuiteLink(writer, NewsfeedUrl, NewsfeedText, NewsfeedLinkControlId, activeLink == SuiteLinkType.Newsfeed);
		}
		RenderSuiteLink(writer, (!string.IsNullOrEmpty(text)) ? text : DocumentsUrl, DocumentsText, AllDocumentsLinkControlId, activeLink == SuiteLinkType.Documents);
		RenderSuiteLink(writer, (!string.IsNullOrEmpty(text2)) ? text2 : SitesUrl, SitesText, AllSitesLinkControlId, activeLink == SuiteLinkType.Sites);
		writer.RenderEndTag();
	}

	protected static void RenderSuiteLink(HtmlTextWriter writer, string url, string name, string linkId, bool isActiveLink)
	{
		RenderSuiteLink(writer, url, name, linkId, isActiveLink, null);
	}

	protected static void RenderSuiteLink(HtmlTextWriter writer, string url, string name, string linkId, bool isActiveLink, string targetWindow)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-core-suiteLink");
		writer.RenderBeginTag(HtmlTextWriterTag.Li);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-core-suiteLink-a");
		writer.AddAttribute(HtmlTextWriterAttribute.Href, url);
		if (!string.IsNullOrEmpty(targetWindow))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Target, targetWindow);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Id, linkId);
		writer.AddAttribute(HtmlTextWriterAttribute.Title, name);
		writer.RenderBeginTag(HtmlTextWriterTag.A);
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(name);
		if (isActiveLink)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "Suite_ActiveLinkIndicator_Clip");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-suitenav-caratBox");
			writer.RenderBeginTag(HtmlTextWriterTag.Span);
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "Suite_ActiveLinkIndicator");
			writer.AddAttribute(HtmlTextWriterAttribute.Class, "ms-suitenav-caratIcon");
			writer.AddAttribute(HtmlTextWriterAttribute.Src, SPUtility.GetThemedImageUrl(SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "spcommon.png"), "spcommon"));
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "-1");
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	protected void SetControl()
	{
		if (!Page.IsCallback)
		{
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				Visible = false;
			}
			else if (string.IsNullOrEmpty(MySiteHostURL))
			{
				Visible = false;
			}
		}
	}

	public string GetDesignTimeHtml()
	{
		SetControl();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		Render(htmlTextWriter);
		htmlTextWriter.Close();
		return stringWriter.ToString();
	}

	private string GetSuiteLinkControlId(string linkId)
	{
		return ClientID + "_" + linkId;
	}
}
