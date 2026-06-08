using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class OneDrivePage : LayoutsPageBase
{
	protected override bool AllowNullWeb
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect))
			{
				return true;
			}
			return ((UnsecuredLayoutsPageBase)this).AllowNullWeb;
		}
	}

	protected override bool RequireDefaultLayoutsRights => false;

	protected override SPBasePermissions RightsRequired
	{
		get
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (SPContext.Current != null)
			{
				return SPContext.Current.Web.RoleDefinitions.GetByType((SPRoleType)1).BasePermissions;
			}
			return ((LayoutsPageBase)this).RightsRequired;
		}
	}

	protected override bool ClientAllowsFraming
	{
		get
		{
			if (DeltaPage.IsModernScenarioAndSupportsFraming())
			{
				return true;
			}
			return ((DeltaPage)this).ClientAllowsFraming;
		}
	}

	private string MySiteHostUrl { get; set; }

	private string MysiteRedirectorUrl { get; set; }

	private string OneDriveRedirectUrl { get; set; }

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if ((SPContext.Current == null || SPContext.Current.Site == null) && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.OneDriveAspxRedirect))
		{
			FallBackToMySiteRedirector();
		}
		else
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect))
			{
				return;
			}
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Generate mysite redirector URL for OneDrive.aspx redirect", TaggingUtilities.ReserveTag(17334546u), TaggingUtilities.ReserveTag(17334547u), TaggingUtilities.ReserveTag(17334548u), (SPLogType)0);
			GenerateMySiteRedirectorUrl(sPReliabilityMonitor);
			string oneDriveRedirectUrl = CreatePersonalSpace.GetOneDriveRedirectUrl(MySiteHostUrl, SPContext.Current.Site.RootWeb, MySiteFirstRunStatus.ExperiencedUser);
			if (MySiteDocumentLibraryUtil.IsOneDriveNextUrl(oneDriveRedirectUrl))
			{
				oneDriveRedirectUrl = string.Empty;
			}
			sPReliabilityMonitor.Success();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		SPPageContextInfo current = SPPageContextInfo.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			current.IncludeOneDriveForBusinessSettings = true;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDriveAspxRedirect))
		{
			string clientSideRedirectScriptBlock = GetClientSideRedirectScriptBlock();
			RenderScriptBlock(writer, clientSideRedirectScriptBlock);
		}
	}

	private void GenerateMySiteRedirectorUrl(SPReliabilityMonitor monitor)
	{
		MySiteHostUrl = FindLowestMySiteHost(monitor);
		if (string.IsNullOrEmpty(MySiteHostUrl))
		{
			monitor.UnexpectedFailure("Derived mysite host URL is empty");
		}
		else
		{
			MysiteRedirectorUrl = MySiteUtil.GetGlobalMySiteUrlForPage(MySiteHostUrl, "AllDocuments");
		}
	}

	private void FallBackToMySiteRedirector()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Fall back to mySite redirector", TaggingUtilities.ReserveTag(17334549u), TaggingUtilities.ReserveTag(17334550u), TaggingUtilities.ReserveTag(17334551u), (SPLogType)0);
		GenerateMySiteRedirectorUrl(sPReliabilityMonitor);
		if (string.IsNullOrEmpty(MysiteRedirectorUrl))
		{
			sPReliabilityMonitor.UnexpectedFailure("Error getting mysite.aspx URL, so skip redirect.");
			return;
		}
		sPReliabilityMonitor.Success();
		SPUtility.Redirect(MysiteRedirectorUrl, (SPRedirectFlags)1538, HttpContext.Current);
	}

	private string FindLowestMySiteHost(SPReliabilityMonitor monitor)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		if (HttpContext.Current == null || HttpContext.Current.Request == null || HttpContext.Current.Request.Url == null || HttpContext.Current.Request.Url.AbsoluteUri == null)
		{
			monitor.UnexpectedFailure("HttpContext, request, or URL are empty.");
			return string.Empty;
		}
		string text = HttpContext.Current.Request.Url.Scheme + "://" + HttpContext.Current.Request.Url.Authority + HttpContext.Current.Request.RawUrl;
		int num = text.Length;
		string value = null;
		while (num > 0 && string.IsNullOrEmpty(value))
		{
			string text2 = text.Substring(0, num);
			SPSite val = null;
			try
			{
				val = new SPSite(text2);
				if (val != null && val.RootWeb != null && val.RootWeb.WebTemplate != null && val.RootWeb.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase))
				{
					return val.Url.ToString();
				}
				if (num < 2)
				{
					monitor.UnexpectedFailure("Didn't find the mysite host URL inside the loop");
					return string.Empty;
				}
				num = text.LastIndexOf('/', checked(num - 2));
			}
			catch (Exception)
			{
				val = null;
			}
			finally
			{
				if (val != null)
				{
					val.Dispose();
				}
			}
		}
		monitor.UnexpectedFailure("Didn't find the mysite host URL");
		return string.Empty;
	}

	private static void RenderScriptBlock(HtmlTextWriter writer, string scriptBlockWithoutTag)
	{
		writer.AddAttribute("type", "text/javascript");
		writer.RenderBeginTag("script");
		writer.Write(scriptBlockWithoutTag);
		writer.RenderEndTag();
	}

	private string GetClientSideRedirectScriptBlock()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "(function() {{\r\n    var mysiteRedirectorUrl = '{0}';\r\n    var oneDriveRedirectUrl = '{1}';\r\n    var appCache = window.applicationCache;", new object[2] { MysiteRedirectorUrl, OneDriveRedirectUrl }));
		stringBuilder.Append("\r\n    if (Boolean(appCache)) {\r\n        appCache.addEventListener('updateready', handleCachedEvent, false);\r\n        appCache.addEventListener('noupdate', handleCachedEvent, false);\r\n        appCache.addEventListener('cached', handleCachedEvent, false);\r\n    }\r\n    var manifestCheckCompleted = false;\r\n    var redirectIfNeeded = function redirectIfNeeded() { };\r\n    function handleCachedEvent(e) {\r\n        console.log('Finished manifest check.');\r\n        manifestCheckCompleted = true;\r\n        if (appCache.status == appCache.UPDATEREADY) {\r\n            window.location.reload();\r\n        }\r\n        if (typeof redirectIfNeeded == 'function') {\r\n            redirectIfNeeded();\r\n        }\r\n    }\r\n    function getODRedirectStart() {\r\n        if (Boolean(window.sessionStorage)) { return window.sessionStorage.getItem('OneDriveRedirectStart'); } \r\n    }\r\n    function setODRedirectStart(time) {\r\n        if (Boolean(window.sessionStorage)) { window.sessionStorage.setItem('OneDriveRedirectStart', time); } \r\n    }\r\n    function getODRedirectEnd() {\r\n        if (Boolean(window.sessionStorage)) { return window.sessionStorage.getItem('OneDriveRedirectEnd'); } \r\n    }\r\n    function setODRedirectEnd(time) {\r\n        if (Boolean(window.sessionStorage)) { window.sessionStorage.setItem('OneDriveRedirectEnd', time); } \r\n    }\r\n    function handShakeSucceeded() {\r\n        var redirectStart = Number(getODRedirectStart());\r\n        if (isNaN(redirectStart) || !Boolean(redirectStart) || (redirectStart <= 0)) { return true; }\r\n        var redirectEnd = Number(getODRedirectEnd());\r\n        return (!isNaN(redirectEnd) && Boolean(redirectEnd) && redirectEnd >= redirectStart);\r\n    }");
		stringBuilder.Append("\r\n    var needRedirect = '#redirect';\r\n    var hashStr = window.location.hash;\r\n    if (hashStr.indexOf(needRedirect) >= 0) {\r\n        if (_spPageContextInfo != null && !_spPageContextInfo.isSiteAdmin) {\r\n            console.log('Page refresh due to _spPageContextInfo null or _spPageContextInfo.isSiteAdmin false');\r\n            window.location.href = mysiteRedirectorUrl;\r\n        } else {\r\n            window.location.hash = hashStr.replace(needRedirect, '');\r\n        }\r\n    }\r\n\r\n    if (!handShakeSucceeded()) {\r\n        console.log('Page refresh due to OD redirect handshake failure');\r\n        setODRedirectStart(0);\r\n        window.location.reload();\r\n    }\r\n");
		if (!string.IsNullOrEmpty(OneDriveRedirectUrl))
		{
			stringBuilder.Append("\r\n    redirectIfNeeded = function redirectForAdminOptOut() {\r\n        setODRedirectStart(new Date().getTime());\r\n        window.location.href = oneDriveRedirectUrl;\r\n    };\r\n    if (manifestCheckCompleted) {\r\n        redirectIfNeeded();\r\n    }\r\n");
		}
		stringBuilder.Append("})();");
		return stringBuilder.ToString();
	}
}
