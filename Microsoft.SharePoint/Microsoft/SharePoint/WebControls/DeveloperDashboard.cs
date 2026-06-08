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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002281 RID: 8833
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DeveloperDashboard : Control
	{
		// Token: 0x17006724 RID: 26404
		// (get) Token: 0x06015B1A RID: 88858 RVA: 0x008505D4 File Offset: 0x0084E7D4
		internal static bool TraceIsEnabled
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					return false;
				}
				HttpCookie httpCookie = httpContext.Request.Cookies["WSS_DeveloperDashboardTrace"];
				if (httpCookie == null || httpCookie.Value != "true")
				{
					return false;
				}
				SPWebService contentService = SPWebService.ContentService;
				return contentService != null && contentService.DeveloperDashboardSettings.TraceEnabled;
			}
		}

		// Token: 0x17006725 RID: 26405
		// (get) Token: 0x06015B1B RID: 88859 RVA: 0x00850638 File Offset: 0x0084E838
		// (set) Token: 0x06015B1C RID: 88860 RVA: 0x00850675 File Offset: 0x0084E875
		public static bool IsEnabled
		{
			get
			{
				object obj = SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"];
				bool flag;
				if (obj == null)
				{
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					flag = spmonitoredScope != null && spmonitoredScope.IsDeveloperDashboardEnabled;
				}
				else
				{
					flag = (bool)obj;
				}
				return flag;
			}
			set
			{
				SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = value;
			}
		}

		// Token: 0x17006726 RID: 26406
		// (get) Token: 0x06015B1D RID: 88861 RVA: 0x0085068C File Offset: 0x0084E88C
		internal static bool IsVisibleToCurrentUser
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return false;
				}
				SPWeb spweb = (SPWeb)HttpContext.Current.Items["HttpHandlerSPWeb"];
				if (spweb == null)
				{
					return false;
				}
				SPWebService contentService = SPWebService.ContentService;
				return !(contentService == null) && spweb.DoesUserHavePermissions(contentService.DeveloperDashboardSettings.RequiredPermissions);
			}
		}

		// Token: 0x06015B1E RID: 88862 RVA: 0x008506E4 File Offset: 0x0084E8E4
		private static bool IsOn(ref HttpContext reqCtx)
		{
			if (!SPKillSwitch.IsActivated(DeveloperDashboard.UseMethodsDefaultValueInputKillSwitch, "10/06/2017", "Use new version of IsOn with default value input."))
			{
				return DeveloperDashboard.IsOn(ref reqCtx, false);
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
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
			bool flag;
			if (developerDashboardSettings.UseDisplayLevelForEnabled && SPUtility.ContextCompatibilityLevel < 15)
			{
				if (displayLevel == SPDeveloperDashboardLevel.OnDemand)
				{
					flag = developerDashboardSettings.DiagnosticsConditions.Matches(httpContext.Request);
				}
				else
				{
					flag = displayLevel == SPDeveloperDashboardLevel.On;
				}
			}
			else
			{
				flag = developerDashboardSettings.DiagnosticsConditions.Matches(httpContext.Request);
			}
			if (DeveloperDashboard.s_DisplayLevel != displayLevel)
			{
				DeveloperDashboard.s_DisplayLevel = displayLevel;
			}
			if (flag && httpContext.Request != null && httpContext.Request.Path != null && httpContext.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			reqCtx = httpContext;
			return flag;
		}

		// Token: 0x06015B1F RID: 88863 RVA: 0x008507D4 File Offset: 0x0084E9D4
		internal static bool Initialize()
		{
			if (!SPKillSwitch.IsActivated(DeveloperDashboard.UseMethodsDefaultValueInputKillSwitch, "10/06/2017", "Use new version of Initialize with default value input."))
			{
				return DeveloperDashboard.Initialize(false);
			}
			HttpContext httpContext = null;
			bool flag = DeveloperDashboard.IsOn(ref httpContext);
			if (flag)
			{
				ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
				if (DeveloperDashboard.TraceIsEnabled)
				{
					httpContext.Trace.IsEnabled = true;
				}
			}
			SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = flag;
			return flag;
		}

		// Token: 0x06015B20 RID: 88864 RVA: 0x00850840 File Offset: 0x0084EA40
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

		// Token: 0x06015B21 RID: 88865 RVA: 0x0085089F File Offset: 0x0084EA9F
		internal static void AutoLaunch()
		{
			if (DeveloperDashboard.ShouldAutoLaunch())
			{
				DeveloperDashboard.IsEnabled = true;
			}
		}

		// Token: 0x06015B22 RID: 88866 RVA: 0x008508B0 File Offset: 0x0084EAB0
		private static bool ShouldAutoLaunch()
		{
			bool flag = false;
			if (DeveloperDashboard.AutoLaunchEnabled())
			{
				SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = SPMonitoredScope.Current as SPRequestUsageMonitoredScope;
				if (sprequestUsageMonitoredScope != null && sprequestUsageMonitoredScope.FirstBrowseHasOccured && DeveloperDashboard.ScopeContainsExcessiveValues(sprequestUsageMonitoredScope))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06015B23 RID: 88867 RVA: 0x008508E8 File Offset: 0x0084EAE8
		private static bool AutoLaunchEnabled()
		{
			return DeveloperDashboard.s_DisplayLevel == SPDeveloperDashboardLevel.OnDemand && DeveloperDashboard.s_AutoLaunchEnabled;
		}

		// Token: 0x06015B24 RID: 88868 RVA: 0x00850908 File Offset: 0x0084EB08
		private static bool ScopeContainsExcessiveValues(SPMonitoredScope scope)
		{
			if (scope == null)
			{
				return false;
			}
			if (scope is SPResourceBudget)
			{
				foreach (ISPPerformanceMonitor ispperformanceMonitor in scope.Monitors)
				{
					if (ispperformanceMonitor.ValueIsExcessive)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06015B25 RID: 88869 RVA: 0x0085096C File Offset: 0x0084EB6C
		internal static bool IsCurrentUserAlwaysOnUser(SPDeveloperDashboardSettings settings)
		{
			bool flag = false;
			string currentThreadUserLogin = SPUtility.GetCurrentThreadUserLogin();
			if (string.IsNullOrEmpty(currentThreadUserLogin))
			{
				return false;
			}
			IList<string> alwaysOnUsers = settings.AlwaysOnUsers;
			if (alwaysOnUsers == null || alwaysOnUsers.Count == 0)
			{
				alwaysOnUsers = DeveloperDashboard.s_DefaultAlwaysOnUser;
			}
			foreach (string text in alwaysOnUsers)
			{
				if (text.Equals(currentThreadUserLogin, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x06015B26 RID: 88870 RVA: 0x008509EC File Offset: 0x0084EBEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				this.Render14Mode(writer);
				return;
			}
			this.Render15Mode(writer);
		}

		// Token: 0x06015B27 RID: 88871 RVA: 0x00850A08 File Offset: 0x0084EC08
		private static bool IsOn(ref HttpContext reqCtx, bool defaultValue)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return defaultValue;
			}
			SPWebService contentService = SPWebService.ContentService;
			if (null == contentService)
			{
				return defaultValue;
			}
			SPDeveloperDashboardSettings developerDashboardSettings = contentService.DeveloperDashboardSettings;
			if (null == developerDashboardSettings)
			{
				return defaultValue;
			}
			SPDeveloperDashboardLevel displayLevel = developerDashboardSettings.DisplayLevel;
			bool flag;
			if (developerDashboardSettings.UseDisplayLevelForEnabled && SPUtility.ContextCompatibilityLevel < 15)
			{
				if (displayLevel == SPDeveloperDashboardLevel.OnDemand)
				{
					flag = developerDashboardSettings.DiagnosticsConditions.Matches(httpContext.Request);
				}
				else
				{
					flag = displayLevel == SPDeveloperDashboardLevel.On;
				}
			}
			else
			{
				flag = developerDashboardSettings.DiagnosticsConditions.Matches(httpContext.Request);
			}
			if (DeveloperDashboard.s_DisplayLevel != displayLevel)
			{
				DeveloperDashboard.s_DisplayLevel = displayLevel;
			}
			if (flag && httpContext.Request != null && httpContext.Request.Path != null && httpContext.Request.Path.StartsWith("/_vti_bin/diagnosticsdata.svc", StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
			}
			reqCtx = httpContext;
			return flag;
		}

		// Token: 0x06015B28 RID: 88872 RVA: 0x00850AD8 File Offset: 0x0084ECD8
		internal static bool Initialize(bool defaultValue)
		{
			HttpContext httpContext = null;
			bool flag = DeveloperDashboard.IsOn(ref httpContext, defaultValue);
			if (flag)
			{
				ULS.TraceLevelOverrideStart(ULSTraceLevel.VerboseEx);
				if (DeveloperDashboard.TraceIsEnabled)
				{
					httpContext.Trace.IsEnabled = true;
				}
			}
			SPThreadContext.Items["WSS_DeveloperDashboardIsEnabled"] = flag;
			return flag;
		}

		// Token: 0x06015B29 RID: 88873 RVA: 0x00850B28 File Offset: 0x0084ED28
		private void Render15Mode(HtmlTextWriter writer)
		{
			if (!DeveloperDashboard.IsEnabled || !DeveloperDashboard.IsVisibleToCurrentUser)
			{
				if (DeveloperDashboard.TraceIsEnabled)
				{
					HttpContext.Current.Trace.IsEnabled = false;
				}
				return;
			}
			base.Render(writer);
			SPMonitoredScope spmonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
			if (spmonitoredScope == null)
			{
				return;
			}
			while (spmonitoredScope.Parent != null)
			{
				spmonitoredScope = spmonitoredScope.Parent;
			}
		}

		// Token: 0x06015B2A RID: 88874 RVA: 0x00850B7C File Offset: 0x0084ED7C
		private void Render14Mode(HtmlTextWriter writer)
		{
			if ((DeveloperDashboard.IsEnabled || DeveloperDashboard.ShouldAutoLaunch()) && DeveloperDashboard.IsVisibleToCurrentUser)
			{
				base.Render(writer);
				SPMonitoredScope spmonitoredScope = SPThreadContext.GetWithoutCreating<SPMonitoredScope>();
				if (spmonitoredScope == null)
				{
					return;
				}
				while (spmonitoredScope.Parent != null)
				{
					spmonitoredScope = spmonitoredScope.Parent;
				}
				DeveloperDashboard.RenderPrimaryTable(writer, spmonitoredScope);
				DeveloperDashboard.RenderLoadingScript(writer);
			}
			else if (DeveloperDashboard.TraceIsEnabled)
			{
				HttpContext.Current.Trace.IsEnabled = false;
			}
			ULS.TraceLevelOverrideStop();
		}

		// Token: 0x06015B2B RID: 88875 RVA: 0x00850BEC File Offset: 0x0084EDEC
		private static void RenderPrimaryTable(HtmlTextWriter writer, SPMonitoredScope requestScope)
		{
			writer.Write("<div id=\"DeveloperDashboard\" class=\"ms-developerdashboard\"><table width=\"100%\" style=\"border-color:");
			if (DeveloperDashboard.ScopeContainsExcessiveValues(requestScope))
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
			writer.Write(SPResource.GetString("DevDashTitle", new object[0]));
			writer.WriteLine("</td></tr><tr>");
			writer.WriteLine("<td valign=\"top\" width=\"25%\" class=\"ms-developerdashboardnav\"><ul>");
			DeveloperDashboard.RenderNavigationTable(writer, requestScope);
			writer.WriteLine("</ul></td>");
			writer.WriteLine("<td valign=\"top\"><div id=\"CurrentScopeValues\" />");
			DeveloperDashboard.RenderData(writer, requestScope);
			writer.WriteLine("</td></tr>");
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null && contentService.DeveloperDashboardSettings.TraceEnabled)
			{
				writer.WriteLine("<tr><td colspan=\"2\"><a href=\"javascript:ToggleTrace();\" style=\"background:transparent;\">");
				writer.Write(SPResource.GetString("DevDashTraceLinkText", new object[0]));
				writer.WriteLine("</a></td></tr>");
			}
			writer.WriteLine("</table></div>");
		}

		// Token: 0x06015B2C RID: 88876 RVA: 0x00850DE4 File Offset: 0x0084EFE4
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

		// Token: 0x06015B2D RID: 88877 RVA: 0x00850E6C File Offset: 0x0084F06C
		private static void RenderNavigationTable(HtmlTextWriter writer, SPMonitoredScope scope)
		{
			writer.Write("<li>");
			writer.Write(SPEncode.HtmlEncode(scope.Name));
			writer.Write("&nbsp;(");
			writer.Write(scope.m_ExecutionTime.RenderValueForWeb());
			writer.Write(")</a></li>");
			if (scope.Children != null)
			{
				foreach (SPMonitoredScope spmonitoredScope in scope.Children)
				{
					writer.Write("<ul>");
					DeveloperDashboard.RenderNavigationTable(writer, spmonitoredScope);
					writer.Write("</ul>");
				}
			}
		}

		// Token: 0x06015B2E RID: 88878 RVA: 0x00850F1C File Offset: 0x0084F11C
		private static void RenderData(HtmlTextWriter writer, SPMonitoredScope scope)
		{
			List<ISPPerformanceMonitor> list = new List<ISPPerformanceMonitor>();
			List<ISPPerformanceMonitor> list2 = new List<ISPPerformanceMonitor>();
			List<ISPPerformanceMonitor> list3 = new List<ISPPerformanceMonitor>();
			List<ISPPerformanceMonitor> list4 = new List<ISPPerformanceMonitor>();
			List<ISPPerformanceMonitor> list5 = new List<ISPPerformanceMonitor>();
			List<ISPPerformanceMonitor> list6 = new List<ISPPerformanceMonitor>();
			foreach (ISPPerformanceMonitor ispperformanceMonitor in scope.Monitors)
			{
				if (ispperformanceMonitor is SPSqlQueryCounter)
				{
					list3.Add(ispperformanceMonitor);
				}
				else if (ispperformanceMonitor is SPRequestUsageCounter)
				{
					list5.Add(ispperformanceMonitor);
				}
				else if (ispperformanceMonitor is SPCriticalTraceCounter)
				{
					list2.Add(ispperformanceMonitor);
				}
				else if (ispperformanceMonitor is SPServiceCallCounter)
				{
					list4.Add(ispperformanceMonitor);
				}
				else if (ispperformanceMonitor is SPWebPartEventTimeCounter)
				{
					list6.Add(ispperformanceMonitor);
				}
				else
				{
					list.Add(ispperformanceMonitor);
				}
			}
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("WebServerSectionName", new object[0]), list);
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("CriticalTraceSectionName", new object[0]), list2);
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("SqlSectionName", new object[0]), list3);
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("SPServiceCallCounterName", new object[0]), list4);
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("SPRequestSectionName", new object[0]), list5);
			DeveloperDashboard.RenderSection(writer, SPResource.GetString("SPWebPartEventOffsetSectionName", new object[0]), list6);
		}

		// Token: 0x06015B2F RID: 88879 RVA: 0x00851084 File Offset: 0x0084F284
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
			foreach (ISPPerformanceMonitor ispperformanceMonitor in monitors)
			{
				DeveloperDashboard.AppendMonitorValue(writer, ispperformanceMonitor);
			}
			writer.WriteLine("</table>");
		}

		// Token: 0x06015B30 RID: 88880 RVA: 0x00851110 File Offset: 0x0084F310
		private static void AppendMonitorValue(HtmlTextWriter writer, ISPPerformanceMonitor monitor)
		{
			writer.WriteLine("<tr>");
			string text = SPEncode.HtmlEncode(monitor.Description);
			bool valueIsExcessive = monitor.ValueIsExcessive;
			if (!(monitor is SPSqlQueryCounter) && !(monitor is SPCriticalTraceCounter) && !(monitor is SPRequestUsageCounter) && !(monitor is SPServiceCallCounter) && !(monitor is SPWebPartEventTimeCounter))
			{
				DeveloperDashboard.AppendMonitorText(writer, text, valueIsExcessive, monitor, true);
			}
			DeveloperDashboard.AppendMonitorText(writer, text, valueIsExcessive, monitor, false);
			writer.WriteLine("</tr>");
		}

		// Token: 0x06015B31 RID: 88881 RVA: 0x00851184 File Offset: 0x0084F384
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

		// Token: 0x0400DFBC RID: 57276
		internal const string DD_ENABLED_THREADCTX = "WSS_DeveloperDashboardIsEnabled";

		// Token: 0x0400DFBD RID: 57277
		internal const string DD_ENABLED_COOKIE = "WSS_DeveloperDashboard";

		// Token: 0x0400DFBE RID: 57278
		internal const string DD_ENABLED_QUERYPARAM = "DeveloperDashboard";

		// Token: 0x0400DFBF RID: 57279
		internal const string DD_TRACEENABLED_COOKIE = "WSS_DeveloperDashboardTrace";

		// Token: 0x0400DFC0 RID: 57280
		internal const string DD_ENABLED_VALUE = "true";

		// Token: 0x0400DFC1 RID: 57281
		private static readonly Guid UseMethodsDefaultValueInputKillSwitch = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

		// Token: 0x0400DFC2 RID: 57282
		internal static SPDeveloperDashboardLevel s_DisplayLevel = SPDeveloperDashboardLevel.Off;

		// Token: 0x0400DFC3 RID: 57283
		internal static bool s_AutoLaunchEnabled = false;

		// Token: 0x0400DFC4 RID: 57284
		private static List<string> s_DefaultAlwaysOnUser = new List<string> { "i:0#.f|membership|admin@prepspo.msolctp-int.com", "i:0#.f|membership|sposyxuser2@spotxmon.ccsctp.net", "i:0#.f|membership|spoam@spotxmon.ccsctp.net" };
	}
}
