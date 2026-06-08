using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class PublishingCachablePage : WebPartPage, IFlushSupportedPage
{
	private static readonly Guid DisableCanUseAfterFlushInSPOKillSwitch = new Guid("{D11F1DE3-D67B-4A4D-980F-5B4B57A5D760}");

	private static readonly Regex iosWebViewRegEx = new Regex("(iPhone|iPod|iPad).*AppleWebKit(?!.*Safari)", RegexOptions.Compiled);

	private static readonly Regex androidLollipopWebViewRegEx = new Regex("(Android ).*; wv", RegexOptions.Compiled);

	private static readonly Regex androidOlderWebViewRegEx = new Regex("(Android ).* Version/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+))", RegexOptions.Compiled);

	private static readonly Regex windowsWebViewRegEx = new Regex("(Windows ).*; WebView/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+))", RegexOptions.Compiled);

	private static readonly Regex windowsJSWebViewRegEx = new Regex("(Windows ).*; MSAppHost/((?:(\\d+)\\.)?(?:(\\d+)\\.)?(?:(\\d+)\\.\\d+))", RegexOptions.Compiled);

	private bool? isMobileAppRequest = null;

	private static readonly Guid HandleExpectionSettingResponseFilterKillSwitch = new Guid("1D55DEF2-47CA-482D-8A91-F1C71407FB61");

	bool IFlushSupportedPage.CanUseAfterFlush
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null || !current.Response.Buffer || DeltaPage.IsRenderingDelta((Page)(object)this))
			{
				return false;
			}
			if (PublishingHttpModule.IsContextPageForOutputCache())
			{
				return false;
			}
			if (IsHtmlParserFeatureEnabled || IsPerformStreamFixupFeatureEnabled)
			{
				return false;
			}
			return true;
		}
	}

	internal bool IsHtmlParserFeatureEnabled => false;

	internal bool IsPerformStreamFixupFeatureEnabled => false;

	internal bool IsMobileAppRequest
	{
		get
		{
			if (!isMobileAppRequest.HasValue)
			{
				try
				{
					string userAgent = HttpContext.Current.Request.UserAgent;
					if (iosWebViewRegEx.Match(userAgent).Success)
					{
						SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp-iOS", (Dictionary<string, object>)null);
						isMobileAppRequest = true;
					}
					else if (androidLollipopWebViewRegEx.Match(userAgent).Success)
					{
						SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp-Android-Lollipop", (Dictionary<string, object>)null);
						isMobileAppRequest = true;
					}
					else if (androidOlderWebViewRegEx.Match(userAgent).Success)
					{
						SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp-Android-Older", (Dictionary<string, object>)null);
						isMobileAppRequest = true;
					}
					else if (windowsWebViewRegEx.Match(userAgent).Success)
					{
						SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp-Windows", (Dictionary<string, object>)null);
						isMobileAppRequest = true;
					}
					else if (windowsJSWebViewRegEx.Match(userAgent).Success)
					{
						SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp-Windows-JS", (Dictionary<string, object>)null);
						isMobileAppRequest = true;
					}
					else
					{
						isMobileAppRequest = false;
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200667u), ULSCat.msoulscat_CMS_Publishing, ex, "Unable to determine if this request was from the SharePoint MobileApp");
					isMobileAppRequest = false;
				}
			}
			return isMobileAppRequest ?? false;
		}
	}

	private event Action<HtmlTextWriter> flushHandlers;

	event Action<HtmlTextWriter> IFlushSupportedPage.AfterFlushHandlers
	{
		add
		{
			flushHandlers += value;
		}
		remove
		{
			flushHandlers -= value;
		}
	}

	internal static void SetContextProperties()
	{
		if (string.IsNullOrEmpty(HttpContext.Current.Items["ContextPropertiesSet"] as string))
		{
			HttpContext.Current.Items["ContextPropertiesSet"] = "true";
			PublishingHttpModule.DisableWSSCacheHeaders();
		}
	}

	internal static DisplayControlModes DetermineDisplayControlModes()
	{
		return DetermineDisplayControlModes(updateSPContext: true);
	}

	internal static DisplayControlModes DetermineDisplayControlModes(bool updateSPContext)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Invalid comparison between Unknown and I4
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		DisplayControlModes displayControlModes = new DisplayControlModes();
		displayControlModes.displayMode = (SPControlMode)1;
		displayControlModes.controlMode = (SPControlMode)1;
		if (HttpContext.Current.Request.Form["MSOLayout_InDesignMode"] == "1")
		{
			displayControlModes.displayMode = (SPControlMode)2;
		}
		else
		{
			string text = HttpContext.Current.Request.QueryString["DisplayMode"];
			if (!string.IsNullOrEmpty(text) && string.Compare(text, "DESIGN", StringComparison.OrdinalIgnoreCase) == 0)
			{
				displayControlModes.displayMode = (SPControlMode)2;
			}
		}
		if (ConsoleUtilities.GetPersonalizationScopeFromCurrentPage() != PersonalizationScope.User)
		{
			HttpRequest request = HttpContext.Current.Request;
			displayControlModes.controlMode = (SPControlMode)((!(request.Form.Get("MSOAuthoringConsole_FormContext") == "1")) ? 1 : 2);
			if ((int)displayControlModes.controlMode == 1 && request.QueryString.Get("ControlMode") == "Edit")
			{
				displayControlModes.controlMode = (SPControlMode)2;
			}
		}
		if (updateSPContext)
		{
			SPContext.Current.FormContext.FormMode = displayControlModes.controlMode;
		}
		return displayControlModes;
	}

	protected override void OnPreInit(EventArgs e)
	{
		((DeltaPage)this).OnPreInit(e);
		((DeltaPage)this).MainContentID = ((SPContext.Current.Web.UIVersion >= 15) ? "PlaceHolderMain" : null);
		SetContextProperties();
	}

	internal static bool IsFlightEnabled(SPContext ctx, ExpFeatureId flight)
	{
		bool flag = false;
		string text = flight.ToString("g");
		string text2 = HttpContext.Current.Request.QueryString[text];
		try
		{
			if (!string.IsNullOrWhiteSpace(text2))
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200663u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "IsFlightEnabled - Using FlightOverride {0} = {1}", text, text2);
				flag = Convert.ToBoolean(text2);
			}
			else
			{
				flag = VariantConfiguration.IsExpFeatureToggleEnabled(ctx, flight);
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(25200664u), ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "IsFlightEnabled {0} = {1}", text, flag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200665u), ULSCat.msoulscat_CMS_Publishing, ex, "Unexpected Failure during IsFlightEnabled: flightname:{0} flightOverrideValue:{1} flightValue:{2}", text, text2, flag);
			flag = false;
		}
		return flag;
	}

	protected static bool IsControlDisabled(string disableControlKey)
	{
		bool result = false;
		try
		{
			if (HttpContext.Current.Request.Cookies[disableControlKey] != null && string.Compare("1", HttpContext.Current.Request.Cookies[disableControlKey].Value, ignoreCase: true) == 0)
			{
				result = true;
			}
			else if (!string.IsNullOrEmpty(HttpContext.Current.Request.QueryString[disableControlKey]))
			{
				HttpContext.Current.Response.Cookies.Add(new HttpCookie(disableControlKey, "1"));
				result = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200666u), ULSCat.msoulscat_CMS_Publishing, ex, "Unexpected Failure during IsControlDisabled");
			result = false;
		}
		return result;
	}

	protected override void RenderChildren(HtmlTextWriter writer)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		((Control)this).RenderChildren(writer);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexClassicPublishingTelemetry))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("WexClassicPublishingTelemetry", TaggingUtilities.ReserveTag(19949701u), TaggingUtilities.ReserveTag(19949702u), TaggingUtilities.ReserveTag(19949703u), (SPLogType)0);
			try
			{
				if (SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.IsWebWelcomePage)
				{
					SPUserEngagement.WriteLog("RenderPagePortalPublishing-HomePage", (Dictionary<string, object>)null);
				}
				if (IsMobileAppRequest)
				{
					SPUserEngagement.WriteLog("RenderPagePortalPublishing-SharePointMobileApp", (Dictionary<string, object>)null);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19949704u), ex);
			}
		}
		Action<HtmlTextWriter> action = this.flushHandlers;
		if (action == null)
		{
			return;
		}
		HttpResponse response = HttpContext.Current.Response;
		AfterFlushResponseFilterStream afterFlushResponseFilterStream = new AfterFlushResponseFilterStream(response.Filter, response.ContentEncoding);
		if (!SPKillSwitch.IsActivated(HandleExpectionSettingResponseFilterKillSwitch, "7/13/2017", "HandleExpectionSettingResponseFilterKillSwitch"))
		{
			try
			{
				response.Filter = afterFlushResponseFilterStream;
			}
			catch (HttpException ex2)
			{
				ULS.SendExceptionTag(TaggingUtilities.ReserveTag(25200668u), ULSCat.msoulscat_CMS_Publishing, ex2, "Failed to set response.Filter. This is likely caused by the request using the custom Stream required for CDN rewriting (see IsPerformStreamFixupFeatureEnabled and IFlushSupportedPage.CanUseAfterFlush)");
			}
		}
		else
		{
			response.Filter = afterFlushResponseFilterStream;
		}
		if (!SPFarm.IsSPO)
		{
			SPMonitoredScope val = new SPMonitoredScope("PublishingCachablePage.RenderChildren.Flush", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				if (((IFlushSupportedPage)this).CanUseAfterFlush)
				{
					try
					{
						SPMonitoredScope val2 = new SPMonitoredScope("PublishingCachablePage.Response.Flush", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
						try
						{
							response.Flush();
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					catch (HttpException ex3)
					{
						ULS.SendTraceTag(7222661u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Failed to flush Http response: {0}", ex3.Message);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		afterFlushResponseFilterStream.DisableFiltering = true;
		action(writer);
		afterFlushResponseFilterStream.SendClosingTags();
	}
}
