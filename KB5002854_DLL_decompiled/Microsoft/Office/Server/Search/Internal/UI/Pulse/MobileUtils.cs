using System;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.UI.Pulse;

internal class MobileUtils
{
	private static Regex androidVerisonRegex = new Regex("Android (?<Version>\\d*\\.\\d*)", RegexOptions.Compiled);

	private static Version supportedAndroidVersion = new Version("4.1");

	internal static bool IsSupportedAndroidMobileRequest(HttpRequest httpRequest)
	{
		string userAgent = httpRequest.UserAgent;
		if (!string.IsNullOrEmpty(userAgent) && userAgent.Contains("Mobile") && androidVerisonRegex.IsMatch(userAgent))
		{
			Match match = androidVerisonRegex.Match(userAgent);
			if (match.Success)
			{
				Version version = new Version(match.Groups["Version"].Value);
				return version.CompareTo(supportedAndroidVersion) >= 0;
			}
		}
		return false;
	}

	internal static bool IsSupportedIOSMobileRequest(HttpRequest httpRequest)
	{
		string userAgent = httpRequest.UserAgent;
		if (!string.IsNullOrEmpty(userAgent))
		{
			if (!userAgent.Contains("iPod"))
			{
				return userAgent.Contains("iPhone");
			}
			return true;
		}
		return false;
	}

	internal static bool IsAndroidRequest(HttpRequest httpRequest)
	{
		string userAgent = httpRequest.UserAgent;
		if (!string.IsNullOrEmpty(userAgent))
		{
			return androidVerisonRegex.IsMatch(userAgent);
		}
		return false;
	}

	internal static bool RedirectCookieOrRequestParamSetToTNarrow(HttpRequest httpRequest)
	{
		if (httpRequest.Cookies["DelveAppShowPromoPage"] == null && !SPRequestParameterUtility.HasParameter(httpRequest, "DelveAppTNarrow"))
		{
			return false;
		}
		bool result = true;
		if (httpRequest.Cookies["DelveAppShowPromoPage"] != null && bool.TryParse(httpRequest.Cookies["DelveAppShowPromoPage"].Value, out result) && result)
		{
			return false;
		}
		return true;
	}

	internal static bool IsIOSRequest(HttpRequest httpRequest)
	{
		string userAgent = httpRequest.UserAgent;
		if (!string.IsNullOrEmpty(userAgent))
		{
			if (!userAgent.Contains("iPod") && !userAgent.Contains("iPhone"))
			{
				return userAgent.Contains("iPad");
			}
			return true;
		}
		return false;
	}

	internal static bool IsAndroidAppPromoEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.PulseWebAndroidPromoPage);
	}

	internal static bool IsIOSAppPromoEnabled()
	{
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.PulseWebIOSPromoPage);
	}

	internal static string GetLayoutsFullPath(SPSite site, string filename)
	{
		return SPUtility.ConcatUrls(site.ServerRelativeUrl, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, filename));
	}
}
