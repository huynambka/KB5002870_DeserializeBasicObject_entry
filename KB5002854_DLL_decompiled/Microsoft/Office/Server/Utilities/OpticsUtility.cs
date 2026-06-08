using System;
using System.Globalization;

namespace Microsoft.Office.Server.Utilities;

public sealed class OpticsUtility
{
	public static string GenerateLogString(string feature, string siteSubscriptionId, string siteId, string webId, string logMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "FeatureName={0}; SiteSubscriptionId={1}; SiteId={2}; WebId={3}; Has Message={4}.", feature.ToString(), siteSubscriptionId, siteId, webId, logMessage);
	}

	public static string GenerateLogString(string feature, string siteSubscriptionId, string siteId, string logMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "FeatureName={0}; SiteSubscriptionId={1}; SiteId={2}; Has Message={4}.", feature.ToString(), siteSubscriptionId, siteId, logMessage);
	}

	public static string GenerateErrorLog(Exception ex, string customMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "Exception={0}. {1}", new object[2]
		{
			ex.ToString(),
			customMessage
		});
	}

	public static string GenerateErrorLog(string feature, string component, string methodName, Exception ex, string customMessage)
	{
		string text = "";
		if (ex != null)
		{
			text = ex.ToString();
		}
		return string.Format(CultureInfo.InvariantCulture, "FeatureName={0}; Component={1}; MethodName={2}; Exception={3}. {4}", feature, component, methodName, text, customMessage);
	}

	public static string GeneratePerfLog(string component, int timeSpent, string customMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "Component={0}; TimeSpent={1}. {2}", new object[3] { component, timeSpent, customMessage });
	}

	public static string GeneratePerfLog(string feature, string component, string methodName, int timeSpent, string customMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "FeatureName={0}; Component={1}; MethodName={2}; TimeSpent={3}. {4}", feature, component, methodName, timeSpent, customMessage);
	}

	public static string GeneratePerfLog(string feature, string component, string methodName, string subscriptionId, int timeSpent, string customMessage)
	{
		return string.Format(CultureInfo.InvariantCulture, "FeatureName={0}; Component={1}; MethodName={2}; SiteSubscription={3}; TimeSpent={4}. {5}", feature, component, methodName, subscriptionId, timeSpent, customMessage);
	}
}
