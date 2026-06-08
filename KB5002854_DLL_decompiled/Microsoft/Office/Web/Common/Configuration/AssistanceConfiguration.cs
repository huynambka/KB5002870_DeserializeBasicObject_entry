using System;
using System.Web;

namespace Microsoft.Office.Web.Common.Configuration;

public class AssistanceConfiguration
{
	public bool AssistanceIsEnabled { get; private set; }

	public bool AssistancePaneIsEnabled { get; private set; }

	public string AssistanceSearchUrl { get; private set; }

	public AssistanceConfiguration(string appConfigKey, HttpRequest httpRequest)
	{
		AssistanceIsEnabled = IsAssistanceEnabled(appConfigKey, httpRequest);
		AssistancePaneIsEnabled = IsAssistancePaneEnabled(httpRequest);
		AssistanceSearchUrl = GetAssistanceSearchUrl(httpRequest);
	}

	private static bool IsAssistancePaneEnabledOverridden(HttpRequest httpRequest)
	{
		if (Config.IsProductionEnvironment())
		{
			return false;
		}
		string text = httpRequest.Headers["X-UseAssistancePane"] ?? "";
		text = (string.IsNullOrEmpty(httpRequest.QueryString["wduseassistancepane"]) ? text : httpRequest.QueryString["wduseassistancepane"]);
		return text == "1";
	}

	private static bool IsAssistancePaneEnabled(HttpRequest httpRequest)
	{
		if (!Config.GetClusterSpecificValueWithFallback("AssistancePaneIsEnabled", defaultValue: false))
		{
			return IsAssistancePaneEnabledOverridden(httpRequest);
		}
		return true;
	}

	private static bool IsAssistanceEnabled(string appConfigKey, HttpRequest httpRequest)
	{
		if (!Config.GetClusterSpecificValueWithFallback(appConfigKey, defaultValue: false))
		{
			return IsAssistanceEnabledOverridden(httpRequest);
		}
		return true;
	}

	private static bool IsAssistanceEnabledOverridden(HttpRequest httpRequest)
	{
		if (Config.IsProductionEnvironment())
		{
			return false;
		}
		string text = httpRequest.Headers["X-UseAssistance"] ?? "";
		text = (string.IsNullOrEmpty(httpRequest.QueryString["wduseassistance"]) ? text : httpRequest.QueryString["wduseassistance"]);
		return text == "1";
	}

	private static string GetAssistanceSearchUrl(HttpRequest httpRequest)
	{
		return new Uri(new Uri(GetAssistanceServiceBaseUrl(httpRequest)), GetAssistanceEndpointForSearchResults(httpRequest)).ToString();
	}

	private static string GetAssistanceServiceBaseUrl(HttpRequest httpRequest)
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("AssistanceServiceBaseUrl", "");
		return ConfigManagementUtils.UserOverWrittenSetting(httpRequest, "X-AssistanceServiceUrl", "wdassistanceserviceurl", clusterSpecificValueWithFallback);
	}

	private static string GetAssistanceEndpointForSearchResults(HttpRequest httpRequest)
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("AssistanceEndpointForSearchResults", "");
		return ConfigManagementUtils.UserOverWrittenSetting(httpRequest, "X-AssistanceSearchEndpoint", "wdassistancesearchendpoint", clusterSpecificValueWithFallback);
	}
}
