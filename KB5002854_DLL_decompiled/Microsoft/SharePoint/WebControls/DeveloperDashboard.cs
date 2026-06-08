using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[NonVisualControl]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeveloperDashboard : Control
{
	internal const string DD_ENABLED_THREADCTX = "WSS_DeveloperDashboardIsEnabled";

	internal const string DD_ENABLED_COOKIE = "WSS_DeveloperDashboard";

	internal const string DD_ENABLED_QUERYPARAM = "DeveloperDashboard";

	internal const string DD_TRACEENABLED_COOKIE = "WSS_DeveloperDashboardTrace";

	internal const string DD_ENABLED_VALUE = "true";

	private static readonly Guid UseMethodsDefaultValueInputKillSwitch = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

	internal static SPDeveloperDashboardLevel s_DisplayLevel = SPDeveloperDashboardLevel.Off;

	internal static bool s_AutoLaunchEnabled = false;

	private static List<string> s_DefaultAlwaysOnUser = new List<string> { "i:0#.f|membership|admin@prepspo.msolctp-int.com", "i:0#.f|membership|sposyxuser2@spotxmon.ccsctp.net", "i:0#.f|membership|spoam@spotxmon.ccsctp.net" };

	internal static bool TraceIsEnabled
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return false;
			}
			HttpCookie httpCookie = current.Request.Cookies["WSS_DeveloperDashboardTrace"];
			if (httpCookie == null || httpCookie.Value != "true")
			{
				return false;
			}
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				return contentService.DeveloperDashboardSettings.TraceEnabled;
			}
			return false;
		}
	}

	public static bool IsEnabled
	{
		get
		{
			object obj = SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"];
			if (obj == null)
			{
				return SPMonitoredScope.Current?.IsDeveloperDashboardEnabled ?? false;
			}
			return (bool)obj;
		}
		set
		{
			SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = value;
		}
	}

	internal static bool IsVisibleToCurrentUser
	{
		get
		{
			if (HttpContext.Current == null)
			{
				return false;
			}
			SPWeb sPWeb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
			if (sPWeb == null)
			{
				return false;
			}
			SPWebService contentService = SPWebService.ContentService;
			if (contentService == null)
			{
				return false;
			}
			return sPWeb.DoesUserHavePermissions(contentService.DeveloperDashboardSettings.RequiredPermissions);
		}
	}

	private static bool IsOn(ref HttpContext reqCtx)
	{
		if (!SPKillSwitch.IsActivated(UseMethodsDefaultValueInputKillSwitch, "10/06/2017", "Use new version of IsOn with default value input."))
		{
			return IsOn(ref reqCtx, defaultValue: false);
		}
		bool flag = false;
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return false;
		}
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			return false;
		}
		SPDeveloperDashboardSettings developerDashboardSettings = contentService.DeveloperDashboardSettings;
		if (null == developerDashboardSettings)
		{
			return false;
		}
		SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
		flag = ((!developerDashboardSettings.UseDisplayLevelForEnabled || SPUtility.ContextCompatibilityLevel >= 15) ? developerDashboardSettings.DiagnosticsConditions.Matches(current.Request) : ((displayLevel != SPDeveloperDashboardLevel.OnDemand) ? (displayLevel == SPDeveloperDashboardLevel.On) : developerDashboardSettings.DiagnosticsConditions.Matches(current.Request)));
		if (s_DisplayLevel != displayLevel)
		{
			s_DisplayLevel = displayLevel;
		}
		if (flag && current.Request != null && current.Request.Path != null && current.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
		{
			flag = false;
		}
		reqCtx = current;
		return flag;
	}

	internal static bool Initialize()
	{
		if (!SPKillSwitch.IsActivated(UseMethodsDefaultValueInputKillSwitch, "10/06/2017", "Use new version of Initialize with default value input."))
		{
			return Initialize(defaultValue: false);
		}
		HttpContext reqCtx = null;
		bool flag = IsOn(ref reqCtx);
		if (flag)
		{
			ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
			if (TraceIsEnabled)
			{
				reqCtx.Trace.IsEnabled = true;
			}
		}
		SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = flag;
		return flag;
	}

	internal static bool MatchUserULSConditions(string userName)
	{
		bool flag = false;
		if (SPWebService.ContentService == null || SPWebService.ContentService.DeveloperDashboardSettings == null)
		{
			return false;
		}
		SPDeveloperDashboardSettings developerDashboardSettings = SPWebService.ContentService.DeveloperDashboardSettings;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			flag = developerDashboardSettings.DiagnosticsConditions.Matches(userName);
		}
		if (flag)
		{
			ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
		}
		return flag;
	}

	internal static void AutoLaunch()
	{
		if (ShouldAutoLaunch())
		{
			IsEnabled = true;
		}
	}

	private static bool ShouldAutoLaunch()
	{
		bool result = false;
		if (AutoLaunchEnabled() && SPMonitoredScope.Current is SPRequestUsageMonitoredScope { FirstBrowseHasOccured: not false } sPRequestUsageMonitoredScope && ScopeContainsExcessiveValues(sPRequestUsageMonitoredScope))
		{
			result = true;
		}
		return result;
	}

	private static bool AutoLaunchEnabled()
	{
		return s_DisplayLevel == SPDeveloperDashboardLevel.OnDemand && s_AutoLaunchEnabled;
	}

	private static bool ScopeContainsExcessiveValues(SPMonitoredScope scope)
	{
		if (scope == null)
		{
			return false;
		}
		if (scope is SPResourceBudget)
		{
			foreach (ISPPerformanceMonitor monitor in scope.Monitors)
			{
				if (monitor.ValueIsExcessive)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool IsCurrentUserAlwaysOnUser(SPDeveloperDashboardSettings settings)
	{
		bool result = false;
		string currentThreadUserLogin = SPUtility.GetCurrentThreadUserLogin();
		if (string.IsNullOrEmpty(currentThreadUserLogin))
		{
			return false;
		}
		IList<string> alwaysOnUsers = settings.AlwaysOnUsers;
		if (alwaysOnUsers == null || alwaysOnUsers.Count == 0)
		{
			alwaysOnUsers = s_DefaultAlwaysOnUser;
		}
		foreach (string item in alwaysOnUsers)
		{
			if (item.Equals(currentThreadUserLogin, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			Render14Mode(writer);
		}
		else
		{
			Render15Mode(writer);
		}
	}

	private static bool IsOn(ref HttpContext reqCtx, bool defaultValue)
	{
		bool result = defaultValue;
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return result;
		}
		SPWebService contentService = SPWebService.ContentService;
		if (null == contentService)
		{
			return result;
		}
		SPDeveloperDashboardSettings developerDashboardSettings = contentService.DeveloperDashboardSettings;
		if (null == developerDashboardSettings)
		{
			return result;
		}
		SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
		result = ((!developerDashboardSettings.UseDisplayLevelForEnabled || SPUtility.ContextCompatibilityLevel >= 15) ? developerDashboardSettings.DiagnosticsConditions.Matches(current.Request) : ((displayLevel != SPDeveloperDashboardLevel.OnDemand) ? (displayLevel == SPDeveloperDashboardLevel.On) : developerDashboardSettings.DiagnosticsConditions.Matches(current.Request)));
		if (s_DisplayLevel != displayLevel)
		{
			s_DisplayLevel = displayLevel;
		}
		if (result && current.Request != null && current.Request.Path != null && current.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
		{
			result = false;
		}
		reqCtx = current;
		return result;
	}

	internal static bool Initialize(bool defaultValue)
	{
		HttpContext reqCtx = null;
		bool flag = IsOn(ref reqCtx, defaultValue);
		if (flag)
		{
			ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
			if (TraceIsEnabled)
			{
				reqCtx.Trace.IsEnabled = true;
			}
		}
		SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = flag;
		return flag;
	}

	private void Render15Mode(HtmlTextWriter writer)
	{
		if (IsEnabled && IsVisibleToCurrentUser)
		{
			base.Render(writer);
			SPMonitoredScope sPMonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (sPMonitoredScope != null)
			{
				while (sPMonitoredScope.Parent != null)
				{
					sPMonitoredScope = sPMonitoredScope.Parent;
				}
			}
		}
		else if (TraceIsEnabled)
		{
			HttpContext.Current.Trace.IsEnabled = false;
		}
	}

	private void Render14Mode(HtmlTextWriter writer)
	{
		if ((IsEnabled || ShouldAutoLaunch()) && IsVisibleToCurrentUser)
		{
			base.Render(writer);
			SPMonitoredScope sPMonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (sPMonitoredScope == null)
			{
				return;
			}
			while (sPMonitoredScope.Parent != null)
			{
				sPMonitoredScope = sPMonitoredScope.Parent;
			}
			RenderPrimaryTable(writer, sPMonitoredScope);
			RenderLoadingScript(writer);
		}
		else if (TraceIsEnabled)
		{
			HttpContext.Current.Trace.IsEnabled = false;
		}
		ULS.TraceLevelOverrideStop();
	}

	private static void RenderPrimaryTable(HtmlTextWriter writer, SPMonitoredScope requestScope)
	{
		writer.Write("<div id=\"DeveloperDashboard\" class=\"ms-developerdashboard\"><table width=\"100%\" style=\"border-color:");
		if (ScopeContainsExcessiveValues(requestScope))
		{
			writer.Write("red");
		}
		else if ((double)requestScope.m_ExecutionTime.Value > 1000.0)
		{
			writer.Write("yellow");
		}
		else
		{
			writer.Write("green");
		}
		writer.Write(";\"><tr><td colspan=\"2\" style=\"font-weight:bold;\">");
		writer.Write("<span style=\"");
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			writer.Write("height:17px;width:17px;position:relative;display:inline-block;overflow:hidden;");
			writer.Write("\"><img style=\"");
			writer.Write("left:-144px !important;top:-195px !important;position:absolute;");
			writer.Write("\" alt=\"" + SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:wss,multipages_launchdevdashalt_text;", "wss", SPContext.Current.Web.Language)));
			writer.Write("\" src=\"/_layouts/15/images/spcommon.png?rev=43");
		}
		else
		{
			writer.Write("height:16px;width:16px;position:relative;display:inline-block;overflow:hidden;");
			writer.Write("\"><img style=\"");
			writer.Write("left:-0px !important;top:-222px !important;position:absolute;");
			writer.Write("\" alt=\"" + SPHttpUtility.HtmlEncode(SPUtility.GetLocalizedString("$Resources:wss,multipages_launchdevdashalt_text;", "wss", SPContext.Current.Web.Language)));
			writer.Write("\" src=\"/_layouts/images/fgimg.png");
		}
		writer.Write("\"/></span>");
		writer.Write(SPResource.GetString("DevDashTitle"));
		writer.WriteLine("</td></tr><tr>");
		writer.WriteLine("<td valign=\"top\" width=\"25%\" class=\"ms-developerdashboardnav\"><ul>");
		RenderNavigationTable(writer, requestScope);
		writer.WriteLine("</ul></td>");
		writer.WriteLine("<td valign=\"top\"><div id=\"CurrentScopeValues\" />");
		RenderData(writer, requestScope);
		writer.WriteLine("</td></tr>");
		SPWebService contentService = SPWebService.ContentService;
		if (contentService != null && contentService.DeveloperDashboardSettings.TraceEnabled)
		{
			writer.WriteLine("<tr><td colspan=\"2\"><a href=\"javascript:ToggleTrace();\" style=\"background:transparent;\">");
			writer.Write(SPResource.GetString("DevDashTraceLinkText"));
			writer.WriteLine("</a></td></tr>");
		}
		writer.WriteLine("</table></div>");
	}

	private static void RenderLoadingScript(HtmlTextWriter writer)
	{
		writer.WriteLine("<script id=\"DeveloperDashboardScript\" type=\"text/javascript\">");
		writer.WriteLine(" // <![CDATA[ ");
		writer.WriteLine("function _spInitDevDash()");
		writer.WriteLine("{");
		writer.WriteLine("DevDashMoveTrace();");
		writer.WriteLine("}");
		writer.WriteLine("if (typeof(_spBodyOnLoadFunctionNames) != 'undefined'){");
		writer.WriteLine("    _spBodyOnLoadFunctionNames.push('_spInitDevDash'); ");
		writer.WriteLine("}");
		writer.WriteLine("// ]]>");
		writer.WriteLine("</script>");
	}

	private static void RenderNavigationTable(HtmlTextWriter writer, SPMonitoredScope scope)
	{
		writer.Write("<li>");
		writer.Write(SPEncode.HtmlEncode(scope.Name));
		writer.Write("&nbsp;(");
		writer.Write(scope.m_ExecutionTime.RenderValueForWeb());
		writer.Write(")</a></li>");
		if (scope.Children == null)
		{
			return;
		}
		foreach (SPMonitoredScope child in scope.Children)
		{
			writer.Write("<ul>");
			RenderNavigationTable(writer, child);
			writer.Write("</ul>");
		}
	}

	private static void RenderData(HtmlTextWriter writer, SPMonitoredScope scope)
	{
		List<ISPPerformanceMonitor> list = new List<ISPPerformanceMonitor>();
		List<ISPPerformanceMonitor> list2 = new List<ISPPerformanceMonitor>();
		List<ISPPerformanceMonitor> list3 = new List<ISPPerformanceMonitor>();
		List<ISPPerformanceMonitor> list4 = new List<ISPPerformanceMonitor>();
		List<ISPPerformanceMonitor> list5 = new List<ISPPerformanceMonitor>();
		List<ISPPerformanceMonitor> list6 = new List<ISPPerformanceMonitor>();
		foreach (ISPPerformanceMonitor monitor in scope.Monitors)
		{
			if (monitor is SPSqlQueryCounter)
			{
				list3.Add(monitor);
			}
			else if (monitor is SPRequestUsageCounter)
			{
				list5.Add(monitor);
			}
			else if (monitor is SPCriticalTraceCounter)
			{
				list2.Add(monitor);
			}
			else if (monitor is SPServiceCallCounter)
			{
				list4.Add(monitor);
			}
			else if (monitor is SPWebPartEventTimeCounter)
			{
				list6.Add(monitor);
			}
			else
			{
				list.Add(monitor);
			}
		}
		RenderSection(writer, SPResource.GetString("WebServerSectionName"), list);
		RenderSection(writer, SPResource.GetString("CriticalTraceSectionName"), list2);
		RenderSection(writer, SPResource.GetString("SqlSectionName"), list3);
		RenderSection(writer, SPResource.GetString("SPServiceCallCounterName"), list4);
		RenderSection(writer, SPResource.GetString("SPRequestSectionName"), list5);
		RenderSection(writer, SPResource.GetString("SPWebPartEventOffsetSectionName"), list6);
	}

	private static void RenderSection(HtmlTextWriter writer, string scopeName, IList<ISPPerformanceMonitor> monitors)
	{
		if (monitors.Count == 0)
		{
			return;
		}
		writer.WriteLine("<table width=\"49%\">");
		writer.WriteLine("<tr><th colspan=\"2\">");
		writer.WriteLine(SPEncode.HtmlEncode(scopeName));
		writer.WriteLine("</th></tr>");
		foreach (ISPPerformanceMonitor monitor in monitors)
		{
			AppendMonitorValue(writer, monitor);
		}
		writer.WriteLine("</table>");
	}

	private static void AppendMonitorValue(HtmlTextWriter writer, ISPPerformanceMonitor monitor)
	{
		writer.WriteLine("<tr>");
		string toolTip = SPEncode.HtmlEncode(monitor.Description);
		bool valueIsExcessive = monitor.ValueIsExcessive;
		if (!(monitor is SPSqlQueryCounter) && !(monitor is SPCriticalTraceCounter) && !(monitor is SPRequestUsageCounter) && !(monitor is SPServiceCallCounter) && !(monitor is SPWebPartEventTimeCounter))
		{
			AppendMonitorText(writer, toolTip, valueIsExcessive, monitor, header: true);
		}
		AppendMonitorText(writer, toolTip, valueIsExcessive, monitor, header: false);
		writer.WriteLine("</tr>");
	}

	private static void AppendMonitorText(HtmlTextWriter writer, string toolTip, bool highlight, ISPPerformanceMonitor monitor, bool header)
	{
		writer.WriteLine("<td nowrap><span title=\"");
		writer.Write(toolTip);
		writer.Write("\" ");
		if (highlight)
		{
			writer.Write("style=\"color:red\"");
		}
		writer.WriteLine(">");
		if (header)
		{
			writer.WriteLine(SPEncode.HtmlEncode(monitor.Name));
		}
		else
		{
			writer.WriteLine(monitor.RenderValueForWeb());
		}
		writer.WriteLine("</span></td>");
	}
}
