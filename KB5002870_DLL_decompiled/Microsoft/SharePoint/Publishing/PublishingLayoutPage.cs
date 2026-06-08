using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.WebControls;
using Microsoft.SharePoint.Publishing.Mobile;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingLayoutPage : PublishingCachablePage
{
	private const string WritePublishingPageRumOneEndEvent = "\r\n            var _publishingPageLoadControlId = 'PublishingPageLoadEvent';\r\n            var _publishingLayoutControlId = 'PublishingLayoutOnLoad';\r\n\r\n            function WritePublishingPageRumOneEndEvent(controlId) {\r\n                var endTime = new Date().getTime();\r\n                var startTime = 0;\r\n                var listTemplateType = 850;\r\n\r\n                if(controlId && controlId.type && controlId.type === 'load') {\r\n                    controlId = _publishingPageLoadControlId;\r\n                }\r\n\r\n                EnsureScriptFunc('sp.core.js', 'SP.SlapiInternal', function()\r\n                {\r\n                    var perfLogger = IsNullOrUndefined(PerformanceLogger) ? null : PerformanceLogger.GetLogger();\r\n                    if(! IsNullOrUndefined(perfLogger))\r\n                    {\r\n                        perfLogger.WriteScenarioId('PublishingPage', true);\r\n                        perfLogger.WriteAppCache(/*usingAppCache*/ false);\r\n                        perfLogger.WriteFolderNav(/*folderNav*/ false);\r\n                        if (typeof PerformanceLogger.ControlPerformanceData == 'function')\r\n                        {\r\n                            var controlPerformanceData = new PerformanceLogger.ControlPerformanceData(controlId, startTime, Number(endTime), perfLogger.ComputeControlRenderTime, perfLogger.CheckControlTimeRequiredDataAvailable);\r\n                            perfLogger.WriteControlPerformanceData(controlPerformanceData);\r\n                        }\r\n                    }\r\n                });\r\n                if (SP.Performance.UploadNonMDSPageLoadTime) {\r\n                    SP.Performance.UploadNonMDSPageLoadTime(listTemplateType, endTime);\r\n                }\r\n\r\n            // start uploading monitoring logs\r\n            if (SP.ReadyToUploadLogs) {\r\n              SP.ReadyToUploadLogs();\r\n            }\r\n\r\n        }\r\n\r\n        EnsureScriptFunc('sp.core.js', 'SP.SlapiInternal', function()\r\n        {\r\n            var perfLogger = IsNullOrUndefined(PerformanceLogger) ? null : PerformanceLogger.GetLogger();\r\n            if(! IsNullOrUndefined(perfLogger))\r\n            {\r\n                perfLogger.AddExpectedControl(_publishingPageLoadControlId);\r\n                perfLogger.AddExpectedControl(_publishingLayoutControlId);\r\n                WritePublishingPageRumOneEndEvent(_publishingLayoutControlId);\r\n            }\r\n        });\r\n\r\n        if (window.addEventListener) {\r\n            window.addEventListener('load', WritePublishingPageRumOneEndEvent, false);\r\n        }";

	protected override void OnPreInit(EventArgs e)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PublishingTemplateRedirectionPage", TaggingUtilities.ReserveTag(7222662u), TaggingUtilities.ReserveTag(7222663u), TaggingUtilities.ReserveTag(7222664u), (SPLogType)0);
		base.OnPreInit(e);
		SPContext current = SPContext.Current;
		if (current == null)
		{
			SPException ex = new SPException(Resources.GetString("ErrorInvalidSPContextCurrent"));
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7222665u), (Exception)(object)ex);
			ULS.SendTraceTag(930046515u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "PublishingLayoutPage.OnPreInit(): Exception: SPContext.Current is null");
			throw ex;
		}
		UpdateHttpContextHandler();
		string text = HttpContext.Current.Request.QueryString["OverrideMasterPageUrl"];
		if (text == null)
		{
			SPMonitoredScope val = new SPMonitoredScope("PublishingMobile: Set Master Page", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(0) });
			try
			{
				SPWeb web = current.Web;
				try
				{
					if (Microsoft.SharePoint.Publishing.Mobile.Utilities.IsPublishingMobileFeatureEnabled(current.Site))
					{
						string effectiveMobileChannelSafelyToSetMasterPage = DeviceChannel.GetEffectiveMobileChannelSafelyToSetMasterPage();
						if (!Microsoft.SharePoint.Publishing.Mobile.Utilities.IsDefaultChannel(effectiveMobileChannelSafelyToSetMasterPage))
						{
							ICacheManager managerForContextSite = CacheManagerFactory.GetManagerForContextSite();
							Dictionary<string, CachedMappingTargetMasterPage> masterPageMapping = managerForContextSite.MobileCache.GetMasterPageMapping(web);
							CachedMappingTargetMasterPage value = null;
							if (masterPageMapping != null && masterPageMapping.TryGetValue(effectiveMobileChannelSafelyToSetMasterPage, out value) && !string.IsNullOrEmpty(value.MasterPageUrl))
							{
								SPUserEngagement.WriteLog("DeviceChannels_TemplateRedirectionPage", (Dictionary<string, object>)null);
								text = value.MasterPageUrl;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(7222666u), ex2);
					ULS.SendExceptionTag(1857159u, ULSCat.msoulscat_CMS_Publishing, ex2);
				}
				if (text == null)
				{
					text = AssignMasterPageOfDefaultChannel(web);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		HttpContext.Current.Items["MasterPageUrl"] = text;
		((Page)(object)this).MasterPageFile = text;
		string text2 = HttpContext.Current.Request.QueryString["InDesignPreview"];
		if (text2 != null)
		{
			current.SetDesignTimeOnContext();
		}
		sPReliabilityMonitor.Success();
	}

	internal void UpdateHttpContextHandler()
	{
		if (((Control)(object)this).Page != null && HttpContext.Current != null)
		{
			HttpContext.Current.Handler = ((Control)(object)this).Page;
		}
	}

	private static string AssignMasterPageOfDefaultChannel(SPWeb web)
	{
		string masterPageOverride = SPUtility.GetMasterPageOverride(HttpContext.Current);
		if (string.IsNullOrEmpty(masterPageOverride))
		{
			return web.CustomMasterUrl;
		}
		return masterPageOverride;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Invalid comparison between Unknown and I4
		((Control)(object)this).OnLoad(e);
		SPRibbon current = SPRibbon.GetCurrent(((Control)(object)this).Page);
		if (current != null && HttpContext.Current.User.Identity.IsAuthenticated && PublishingWeb.IsPublishingWeb(SPContext.Current.Web))
		{
			((Control)(object)this).Page.Controls.Add((Control)(object)new PublishingPageStateControl());
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.WikiPageTab", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.PublishTab", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).EnableVisibilityContext("WSSPageStateVisibilityContext");
			((Ribbon)(object)current).TrimById("Ribbon.WebPartPage", "WSSWebPartPage");
			((Ribbon)(object)current).TrimById("Ribbon.WikiPageTab.Manage.RenamePage", "WSSPageStateVisibilityContext");
			((Ribbon)(object)current).TrimById("Ribbon.EditingTools.CPEditTab.Layout.PageLayout", "WSSPageStateVisibilityContext");
		}
		if (ConsoleVisibleUtilities.InPreviewMode && (ConsoleUtilities.ContextualListItemCached == null || !ConsoleUtilities.ContextualListItemCached.IsPublishingPage))
		{
			SiteActions current2 = SiteActions.GetCurrent(((Control)(object)this).Page);
			if (current2 != null)
			{
				((Control)(object)current2).Visible = false;
			}
			((Ribbon)(object)current).TrimById("Ribbon.Read");
			((Ribbon)(object)current).DisableVisibilityContext("WSSPageStateVisibilityContext");
		}
		if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingTelemetry) && (int)SPContext.Current.FileLevel == 1 && !DeltaPage.IsRenderingDelta(((Control)(object)this).Page))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "WritePublishingPageRumOneEndEvent", "\r\n            var _publishingPageLoadControlId = 'PublishingPageLoadEvent';\r\n            var _publishingLayoutControlId = 'PublishingLayoutOnLoad';\r\n\r\n            function WritePublishingPageRumOneEndEvent(controlId) {\r\n                var endTime = new Date().getTime();\r\n                var startTime = 0;\r\n                var listTemplateType = 850;\r\n\r\n                if(controlId && controlId.type && controlId.type === 'load') {\r\n                    controlId = _publishingPageLoadControlId;\r\n                }\r\n\r\n                EnsureScriptFunc('sp.core.js', 'SP.SlapiInternal', function()\r\n                {\r\n                    var perfLogger = IsNullOrUndefined(PerformanceLogger) ? null : PerformanceLogger.GetLogger();\r\n                    if(! IsNullOrUndefined(perfLogger))\r\n                    {\r\n                        perfLogger.WriteScenarioId('PublishingPage', true);\r\n                        perfLogger.WriteAppCache(/*usingAppCache*/ false);\r\n                        perfLogger.WriteFolderNav(/*folderNav*/ false);\r\n                        if (typeof PerformanceLogger.ControlPerformanceData == 'function')\r\n                        {\r\n                            var controlPerformanceData = new PerformanceLogger.ControlPerformanceData(controlId, startTime, Number(endTime), perfLogger.ComputeControlRenderTime, perfLogger.CheckControlTimeRequiredDataAvailable);\r\n                            perfLogger.WriteControlPerformanceData(controlPerformanceData);\r\n                        }\r\n                    }\r\n                });\r\n                if (SP.Performance.UploadNonMDSPageLoadTime) {\r\n                    SP.Performance.UploadNonMDSPageLoadTime(listTemplateType, endTime);\r\n                }\r\n\r\n            // start uploading monitoring logs\r\n            if (SP.ReadyToUploadLogs) {\r\n              SP.ReadyToUploadLogs();\r\n            }\r\n\r\n        }\r\n\r\n        EnsureScriptFunc('sp.core.js', 'SP.SlapiInternal', function()\r\n        {\r\n            var perfLogger = IsNullOrUndefined(PerformanceLogger) ? null : PerformanceLogger.GetLogger();\r\n            if(! IsNullOrUndefined(perfLogger))\r\n            {\r\n                perfLogger.AddExpectedControl(_publishingPageLoadControlId);\r\n                perfLogger.AddExpectedControl(_publishingLayoutControlId);\r\n                WritePublishingPageRumOneEndEvent(_publishingLayoutControlId);\r\n            }\r\n        });\r\n\r\n        if (window.addEventListener) {\r\n            window.addEventListener('load', WritePublishingPageRumOneEndEvent, false);\r\n        }");
		}
		if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingPerfDisableTopNavInMobileApp))
		{
			string disableControlKey = "disableTopNav";
			if (base.IsMobileAppRequest && PublishingCachablePage.IsControlDisabled(disableControlKey))
			{
				DisableTopNav();
			}
		}
		if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingPerfDisableSuiteNavInMobileApp))
		{
			string disableControlKey2 = "unsuitened";
			if (base.IsMobileAppRequest && PublishingCachablePage.IsControlDisabled(disableControlKey2))
			{
				HttpContext.Current.Response.Cookies.Add(new HttpCookie("WSS_FullScreenMode", "true"));
			}
		}
		if (PublishingCachablePage.IsFlightEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingShowMobileAppBanner) && ((Control)(object)this).Page != null)
		{
			MobileAppBanner.InjectMobileAppBanner(((Control)(object)this).Page);
		}
	}

	private void DisableTopNav()
	{
		try
		{
			Control control = ((Page)(object)this).Master.FindControl("PlaceHolderTopNavBar");
			if (control != null)
			{
				control.Visible = false;
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200669u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "DisableTopNav: Setting PlaceHolderTopNavBar Visible = false");
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200670u), ULSCat.msoulscat_CMS_Publishing, ex, "Unexpected Failure during DisableTopNav");
		}
	}
}
