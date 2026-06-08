using System;
using System.Threading;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal static class ULSUtilities
{
	private const string SessionIdCorrelationKey = "AccSrv SessionID";

	private const string CacheIdCorrelationKey = "AccSrv CacheID";

	private const string UserNameCorrelationKey = "AccSrv UserName";

	private const string ApplicationUrlCorrelationKey = "AccSrv Application URL";

	private const string WebMethodCorrelationKey = "AccSrv WebMethod";

	internal static void LogCurrentUserName()
	{
		CorrelationAdd("AccSrv UserName", Thread.CurrentPrincipal.Identity.Name);
	}

	internal static void LogApplicationUrl(Uri applicationUrl)
	{
		if (applicationUrl == null || string.IsNullOrEmpty(applicationUrl.OriginalString))
		{
			Application application = ContextScope.Current.Application;
			applicationUrl = application.Url;
		}
		CorrelationAdd("AccSrv Application URL", applicationUrl.OriginalString);
	}

	internal static void LogSessionId(string sessionId)
	{
		CorrelationAdd("AccSrv SessionID", sessionId);
	}

	internal static void LogCacheId(string cacheId)
	{
		CorrelationAdd("AccSrv CacheID", cacheId);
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
