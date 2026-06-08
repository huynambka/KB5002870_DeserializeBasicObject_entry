using System;
using System.Threading;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Server;

internal static class ULSUtilities
{
	private const string SessionIdCorrelationKey = "AccSrv SessionID";

	private const string UserNameCorrelationKey = "AccSrv UserName";

	private const string ApplicationUrlCorrelationKey = "AccSrv Application URL";

	private const string WebMethodCorrelationKey = "AccSrv WebMethod";

	private static readonly byte[] CorrelationIdSignature = new byte[8] { 0, 0, 0, 0, 147, 178, 110, 85 };

	private static int s_requestCount;

	internal static void SetCorrelationId()
	{
		int num = new Random(Environment.TickCount).Next();
		int a = Interlocked.Increment(ref s_requestCount);
		Guid guid = new Guid(a, (short)(num >> 16), (short)(num & 0xFFFF), CorrelationIdSignature);
		ULS.CorrelationStart(guid);
	}

	internal static void LogCurrentUserName()
	{
		CorrelationAdd("AccSrv UserName", Thread.CurrentPrincipal.Identity.Name);
	}

	internal static void LogApplicationUrl()
	{
		LogApplicationUrl(null);
	}

	internal static void LogApplicationUrl(string applicationUrl)
	{
		if (string.IsNullOrEmpty(applicationUrl))
		{
			HttpContext current = HttpContext.Current;
			SPWeb contextWeb = SPControl.GetContextWeb(current);
			applicationUrl = contextWeb.Url;
		}
		CorrelationAdd("AccSrv Application URL", applicationUrl);
	}

	internal static void LogSessionId(string sessionId)
	{
		CorrelationAdd("AccSrv SessionID", sessionId);
	}

	internal static void LogWebMethodName(string webMethodName)
	{
		CorrelationAdd("AccSrv WebMethod", webMethodName);
	}

	private static void CorrelationAdd(string key, string value)
	{
		ULS.CorrelationAdd(key, value ?? string.Empty);
	}
}
