using System;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library.Slapi;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

public static class ServerWarmUp
{
	private const string ServerRelativeSiteUrl = "sites/pwa";

	private static bool s_warmUpAttempted;

	internal static void EnsureWarmServerOnCircuitBreakerRequest(HttpContext context)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		try
		{
			if (s_warmUpAttempted || !IsCircuitBreakerRequest(context))
			{
				return;
			}
			SPMonitoredScope val = new SPMonitoredScope("Detected Circuit Breaker request; performing additional warmup", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				s_warmUpAttempted = true;
				ProjectCircuitBreakerWarmUpLog.WriteLog(Environment.MachineName, context.Request.UserHostName, context.Request.Url.AbsoluteUri);
				WarmUpAdditionalPages(context);
				WarmUpUtil.WarmUpAll();
				QueueServiceProxy.WarmUp();
				ServerEventProvider.WarmUp();
				CalcServiceProxy.WarmUp();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7369092u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Failed to warm up server. Exception: {0}", ex);
		}
	}

	private static void WarmUpAdditionalPages(HttpContext context)
	{
		string[] array = new string[35]
		{
			"Approvals.aspx", "default.aspx", "IssuesAndRisks.aspx", "MyJobs.aspx", "ResourceAssignments.aspx", "ResourcePlans.aspx", "ResourceRequests.aspx", "Resources.aspx", "ReviewTSDetail.aspx", "TaskDetails.aspx",
			"Tasks.aspx", "Timesheet.aspx", "_layouts/pwa/Admin/Admin.aspx", "_layouts/15/pwa/Admin/AddModifyUser.aspx", "_layouts/15/pwa/Admin/EditCustomField.aspx", "_layouts/15/pwa/Admin/EnterpriseProjectTypes.aspx", "_layouts/15/pwa/Admin/EnterpriseProjectTypeDetails.aspx", "_layouts/15/pwa/Admin/WorkflowStages.aspx", "_layouts/15/pwa/common/CustomFilterDlg.aspx", "_layouts/15/pwa/PortfolioStrategy/Analyses.aspx",
			"_layouts/15/pwa/PortfolioStrategy/CostConstraintAnalysis.aspx", "_layouts/15/pwa/project/NewProjectDialog.aspx", "_layouts/15/pwa/RM/BuildTeam.aspx", "_layouts/15/pwa/RM/CapacityPlanning.aspx", "_layouts/15/pwa/RM/ResAvailability.aspx", "_layouts/15/pwa/Timesheet/MyTSSummary.aspx", "_layouts/15/pwa/Timesheet/SelectTaskDlg.aspx", "_layouts/15/pwa/userdelegation/ManageDelegations.aspx", "_layouts/15/pwa/Views/projectpermissions.aspx", "Project%20Detail%20Pages/Forms/AllItems.aspx",
			"Project%20Detail%20Pages/ProjectDetails.aspx", "Project%20Detail%20Pages/ProjectInformation.aspx", "Project%20Detail%20Pages/Schedule.aspx", "Project%20Detail%20Pages/StrategicImpact.aspx", "Project%20Detail%20Pages/WorkflowStageStatus.aspx"
		};
		try
		{
			string[] array2 = array;
			foreach (string siteRelativePageUrl in array2)
			{
				StartAsyncPageNavigation(context, siteRelativePageUrl);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25809233u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Exception thrown while warming up PWA pages: {0}", ex);
		}
	}

	private static bool IsCircuitBreakerRequest(HttpContext context)
	{
		if (context != null && context.Request != null)
		{
			return context.Request.UserAgent == "CBHealthValidationProjectServerPageProbe";
		}
		return false;
	}

	private static string GetTenantUrl(Uri uri)
	{
		Regex regex = new Regex("(?<tenantUrl>.*)sites/pwa/Projects.aspx", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
		Match match = regex.Match(uri.AbsoluteUri);
		if (!match.Success)
		{
			throw new ArgumentException("Failed to parse the warmup url '" + uri.AbsoluteUri + "' for the tenant url.");
		}
		return match.Groups["tenantUrl"].Value;
	}

	private static void StartAsyncPageNavigation(HttpContext context, string siteRelativePageUrl)
	{
		string tenantUrl = GetTenantUrl(context.Request.Url);
		string text = SPUrlUtility.CombineUrl(tenantUrl, "sites/pwa");
		Uri uri = new Uri(SPUrlUtility.CombineUrl(text, siteRelativePageUrl));
		Uri uri2 = new Uri(SPUrlUtility.CombineUrl("http://localhost", uri.PathAndQuery));
		if (!(WebRequest.Create(uri2.AbsoluteUri) is HttpWebRequest httpWebRequest))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unable to create HttpWebRequest to http://localhost for [tenantUrl={0}, siteUrl={1}, uri={2}, localUri={3}]", tenantUrl, text, uri, uri2));
		}
		httpWebRequest.CookieContainer = new CookieContainer();
		string[] allKeys = context.Request.Cookies.AllKeys;
		foreach (string name in allKeys)
		{
			HttpCookie httpCookie = context.Request.Cookies[name];
			Cookie cookie = new Cookie(httpCookie.Name, httpCookie.Value);
			cookie.Path = httpCookie.Path;
			cookie.Domain = uri.Host;
			cookie.Secure = false;
			cookie.Expires = httpCookie.Expires;
			cookie.HttpOnly = httpCookie.HttpOnly;
			Cookie cookie2 = cookie;
			httpWebRequest.CookieContainer.Add(cookie2);
		}
		httpWebRequest.Headers.Add("front-end-https", "on");
		httpWebRequest.UseDefaultCredentials = false;
		httpWebRequest.Method = context.Request.HttpMethod;
		httpWebRequest.ContentType = "text/xml;charset=\"utf-8\"";
		httpWebRequest.Accept = "text/xml";
		httpWebRequest.Timeout = 60000;
		httpWebRequest.Proxy = null;
		httpWebRequest.Headers.Add("Accept-Language", "en-US");
		httpWebRequest.UserAgent = context.Request.UserAgent + ".ChildRequest";
		httpWebRequest.Host = uri.Host;
		Guid correlationId = ULS.CorrelationGetVisibleID();
		DateTime startTime = DateTime.UtcNow;
		httpWebRequest.GetResponseAsync().ContinueWith(delegate(Task<WebResponse> task)
		{
			ULS.CorrelationStart(correlationId);
			HttpWebResponse httpWebResponse = task.Result as HttpWebResponse;
			if (httpWebResponse.StatusCode == HttpStatusCode.OK)
			{
				ULS.SendTraceTag(7369093u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "Completed warmup navigation request to {0} in {1} ms", uri, (DateTime.UtcNow - startTime).TotalMilliseconds);
			}
			else
			{
				ULS.SendTraceTag(7369094u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "Completed warmup navigation request to {0} with response code {1} in {2} ms", uri, httpWebResponse.StatusCode, (DateTime.UtcNow - startTime).TotalMilliseconds);
			}
			ULS.CorrelationEnd();
		});
	}
}
