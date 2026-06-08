using System.Web;

namespace Microsoft.Office.Web.Common.Configuration;

public static class ConfigManagementUtils
{
	public static string UserOverWrittenSetting(HttpRequest httpRequest, string headerName, string queryParam, string defaultValue)
	{
		if (Config.IsProductionEnvironment())
		{
			return defaultValue;
		}
		return UserOverWrittenSetting_SkipProductionEnvironmentCheck(httpRequest, headerName, queryParam, defaultValue);
	}

	public static string UserOverWrittenSetting(string overrideAllowedSettingName, HttpRequest httpRequest, string headerName, string queryParam, string defaultValue)
	{
		if (!Config.GetClusterSpecificValueWithFallback(overrideAllowedSettingName, defaultValue: false))
		{
			return defaultValue;
		}
		return UserOverWrittenSetting_SkipProductionEnvironmentCheck(httpRequest, headerName, queryParam, defaultValue);
	}

	public static bool UserEnabledSetting(HttpRequest httpRequest, string headerName, string queryParam, bool defaultValue)
	{
		string text = UserOverWrittenSetting(httpRequest, headerName, queryParam, "");
		if (!string.IsNullOrEmpty(text))
		{
			return text == "1";
		}
		return defaultValue;
	}

	public static bool UserEnabledSetting(string overrideAllowedSettingName, HttpRequest httpRequest, string headerName, string queryParam, bool defaultValue)
	{
		string text = UserOverWrittenSetting(overrideAllowedSettingName, httpRequest, headerName, queryParam, "");
		if (!string.IsNullOrEmpty(text))
		{
			return text == "1";
		}
		return defaultValue;
	}

	private static string UserOverWrittenSetting_SkipProductionEnvironmentCheck(HttpRequest httpRequest, string headerName, string queryParam, string defaultValue)
	{
		if (!string.IsNullOrEmpty(headerName) && !string.IsNullOrEmpty(httpRequest.Headers[headerName]))
		{
			return httpRequest.Headers[headerName];
		}
		if (!string.IsNullOrEmpty(queryParam) && !string.IsNullOrEmpty(httpRequest.QueryString[queryParam]))
		{
			return httpRequest.QueryString[queryParam];
		}
		return defaultValue;
	}
}
