using System;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.Util;

public static class StaticContentResourceFlighting
{
	private static readonly Regex StaticContentHost = new Regex("^s(\\d-.*)");

	public static string ModifyHostNameToUseHttp2Cdn(string url)
	{
		UriBuilder uriBuilder = new UriBuilder(url);
		uriBuilder.Host = StaticContentHost.Replace(uriBuilder.Host, "c$1");
		url = uriBuilder.ToString();
		return url;
	}

	public static string QueryParameterToUseBroliCompression(string url)
	{
		if (url.Contains("UseBrotli=true"))
		{
			return url;
		}
		url += ((url.IndexOf('?') == -1) ? "?UseBrotli=true" : "&UseBrotli=true");
		return url;
	}

	public static string MutateUrlToInvalidateCachce(string url, StaticContentUrlOnFlightType flightType)
	{
		if (string.IsNullOrEmpty(url))
		{
			return url;
		}
		switch (flightType)
		{
		case StaticContentUrlOnFlightType.OnHttp2:
			return ModifyHostNameToUseHttp2Cdn(url);
		case StaticContentUrlOnFlightType.OnBrotli:
		case StaticContentUrlOnFlightType.OnHttp2AndBrotli:
			url = ModifyHostNameToUseHttp2Cdn(url);
			return QueryParameterToUseBroliCompression(url);
		default:
			return url;
		}
	}
}
