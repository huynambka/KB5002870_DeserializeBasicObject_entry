using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class PSIForwarderHandler : IHttpHandler
{
	private static HashSet<string> ignoredHeaders = new HashSet<string> { "REFERER", "CONNECTION", "HOST", "USER-AGENT", "CONTENT-LENGTH", "ACCEPT", "EXPECT" };

	public bool IsReusable => true;

	internal PSIForwarderHandler()
	{
	}

	public void ProcessRequest(HttpContext context)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Expected O, but got Unknown
		string value = "/_vti_bin/psi/";
		HttpRequest request = HttpContext.Current.Request;
		string text = request.Url.PathAndQuery.ToUpper(CultureInfo.InvariantCulture);
		if (!text.StartsWith(value, StringComparison.OrdinalIgnoreCase))
		{
			HttpContext.Current.Response.StatusCode = 404;
			return;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "PSI Forwarder ({0})", new object[1] { context.Request.RawUrl });
		SPMonitoredScope val = new SPMonitoredScope(text2);
		try
		{
			NameValueCollection headers = new NameValueCollection();
			context.Request.Headers.AllKeys.Apply(delegate(string key)
			{
				if (!ignoredHeaders.Contains(key.ToUpperInvariant()))
				{
					headers.Add(key, context.Request.Headers[key]);
				}
			});
			headers.Add("PjOriginalTarget", context.Request.RawUrl);
			headers.Add("AsmxRoutedCall", "true");
			HttpServerUtility server = HttpContext.Current.Server;
			string serviceInvocationPath = GetServiceInvocationPath(HttpContext.Current);
			try
			{
				server.TransferRequest(serviceInvocationPath, preserveForm: true, null, headers);
			}
			catch (PlatformNotSupportedException ex)
			{
				ULS.SendExceptionTag(1731420516u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex);
				throw;
			}
			catch (HttpException ex2)
			{
				GeneralExceptionHandler.SendExceptionTag(1731420517u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex2, null);
				throw;
			}
			catch (Exception ex3)
			{
				GeneralExceptionHandler.SendExceptionTag(1731420518u, ULSCat.msoulscat_PS_ProjectServerGeneral, ex3, null);
				throw;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPMonitoredScope current = SPMonitoredScope.Current;
		if (current != null && ((object)current).GetType().Name.Equals("SPRequestUsageMonitoredScope") && current.Parent == null)
		{
			ULS.SendTraceTag(1909892u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "Disposing of monitored scope '{0}' to prevent double collection of usage data.", current.Name);
			current.Dispose();
		}
	}

	private static string GetServiceInvocationPath(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string applicationPath = context.Request.ApplicationPath;
		string rawUrl = context.Request.RawUrl;
		if (!rawUrl.StartsWith(applicationPath, StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Invalid appPath");
		}
		string text = null;
		text = ((!(applicationPath == "/")) ? ("~/" + rawUrl.Substring(applicationPath.Length)) : ("~" + rawUrl));
		string appRelativeCurrentExecutionFilePath = context.Request.AppRelativeCurrentExecutionFilePath;
		string oldValue = appRelativeCurrentExecutionFilePath.Substring(appRelativeCurrentExecutionFilePath.LastIndexOf('/') + 1);
		return text.Replace(oldValue, "ProjectServer.svc");
	}
}
