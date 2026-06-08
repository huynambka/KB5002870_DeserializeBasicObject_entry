using System;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class SPCookieSameSiteLogic
{
	private const string CookieSameSiteNoneSupportKey = "CookieSameSiteNoneSupportKey";

	private static Regex s_IOsNoSameSiteSuportV1 = new Regex("CPU\\siPhone\\sOS\\s([1-9]|[1][0-2])([_]|\\s)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_IPadOsNoSameSiteSuportV1 = new Regex("iPad;\\sCPU\\sOS\\s([1-9]|[1][0-2])([_]|\\s)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_EdgeNoSameSiteSuportV1 = new Regex("(Edge|Edg)/([1-9]|[1-6][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_ChromeNoSameSiteSuportV1 = new Regex("Chrome/([1-9]|[1-6][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_FireFoxNoSameSiteSuportV1 = new Regex("Firefox/([1-9]|[1-5][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex s_MacOsNoSameSiteSuportV1 = new Regex("Macintosh;\\sIntel\\sMac\\sOS\\sX\\s10_([1-9]|[1][0-4])(\\)|_)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static Regex IOsNoSameSiteSuport => s_IOsNoSameSiteSuportV1;

	private static Regex IPadOsNoSameSiteSuportV1 => s_IPadOsNoSameSiteSuportV1;

	private static Regex EdgeNoSameSiteSuport => s_EdgeNoSameSiteSuportV1;

	private static Regex ChromeNoSameSiteSuport => s_ChromeNoSameSiteSuportV1;

	private static Regex FireFoxNoSameSiteSuport => s_FireFoxNoSameSiteSuportV1;

	private static Regex MacOsNoSameSiteSuport => s_MacOsNoSameSiteSuportV1;

	private static bool SupportsSameSiteNone(string userAgent)
	{
		if (string.IsNullOrWhiteSpace(userAgent))
		{
			return false;
		}
		if (IOsNoSameSiteSuport.IsMatch(userAgent) || IPadOsNoSameSiteSuportV1.IsMatch(userAgent))
		{
			return false;
		}
		if (EdgeNoSameSiteSuport.IsMatch(userAgent))
		{
			return false;
		}
		if (FireFoxNoSameSiteSuport.IsMatch(userAgent))
		{
			return false;
		}
		if (ChromeNoSameSiteSuport.IsMatch(userAgent))
		{
			return false;
		}
		if (userAgent.IndexOf("Safari", StringComparison.InvariantCultureIgnoreCase) != -1 && userAgent.IndexOf("Version/", StringComparison.InvariantCultureIgnoreCase) != -1 && MacOsNoSameSiteSuport.IsMatch(userAgent))
		{
			return false;
		}
		if (userAgent.IndexOf("MSIE", StringComparison.InvariantCultureIgnoreCase) != -1 || (userAgent.IndexOf("Trident/", StringComparison.InvariantCultureIgnoreCase) != -1 && userAgent.IndexOf("rv:11", StringComparison.InvariantCultureIgnoreCase) != -1))
		{
			return false;
		}
		return true;
	}

	private static bool CacheSupportsSameSiteNone(HttpContext context)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(0u), ULSCat.msoulscat_WSS_Auth, "context", context);
		bool flag = false;
		if (SupportsSameSiteNone(context.Request.UserAgent))
		{
			ULS.SendTraceTag(51401028u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The browser does support SameSite at revision 3 of RFC6265.");
			context.Items["CookieSameSiteNoneSupportKey"] = bool.TrueString;
			return true;
		}
		ULS.SendTraceTag(51401029u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The browser does not support SameSite at revision 3 of RFC6265.");
		context.Items["CookieSameSiteNoneSupportKey"] = bool.FalseString;
		return false;
	}

	public static bool SupportsSameSiteNone(HttpContext context)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51401030u), ULSCat.msoulscat_WSS_Auth, "context", context);
		bool result = false;
		try
		{
			if (context.Items == null)
			{
				ULS.SendTraceTag(51401031u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The HttpContext is has no items. Throwing.");
				throw new InvalidOperationException();
			}
			if (!context.Items.Contains("CookieSameSiteNoneSupportKey") || context.Items["CookieSameSiteNoneSupportKey"] == null)
			{
				result = CacheSupportsSameSiteNone(context);
			}
			else
			{
				string text = context.Items["CookieSameSiteNoneSupportKey"] as string;
				if (!bool.TryParse(text, out result))
				{
					ULS.SendTraceTag(51401032u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The cached value is invalid for SameSite support of RFC6265 revision 3. Value: '{0}'.", text);
					result = CacheSupportsSameSiteNone(context);
				}
				else
				{
					ULS.SendTraceTag(51401033u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.VerboseEx, "Got cached value is for SameSite support of RFC6265 revision 3. Value: '{0}'.", result);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(51401034u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The check for SameSite support of RFC6265 revision 3 failed. Exception: '{0}'.", ex);
			result = false;
		}
		return result;
	}

	public static bool SetSameSiteCookieValue(HttpContext context, HttpCookie cookie, SPSameSiteMode requestedMode)
	{
		SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51401035u), ULSCat.msoulscat_WSS_Cookies, "context", context);
		SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(51401036u), ULSCat.msoulscat_WSS_Cookies, "cookie", cookie);
		bool result = true;
		if (requestedMode == SPSameSiteMode.Unspecified)
		{
			ULS.SendTraceTag(51401037u, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Verbose, "The requested value for SameSite is to not include a value. Name: '{0}'.", cookie.Name);
			result = true;
		}
		else if (!SupportsSameSiteNone(context))
		{
			ULS.SendTraceTag(51401038u, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Verbose, "The cookie needs SameSite set but the browser doesn't support it. Name: '{0}', Value: '{1}'.", cookie.Name, requestedMode);
			result = false;
		}
		else
		{
			if (string.IsNullOrWhiteSpace(cookie.Path))
			{
				ULS.SendTraceTag(51401039u, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Unexpected, "The cookie has a null or empty path. Throwing. Name: '{0}'.", cookie.Name);
				throw new InvalidOperationException();
			}
			switch (requestedMode)
			{
			case SPSameSiteMode.None:
				cookie.Path += "; SameSite=None";
				break;
			case SPSameSiteMode.Lax:
				cookie.Path += "; SameSite=Lax";
				break;
			case SPSameSiteMode.Strict:
				cookie.Path += "; SameSite=Strict";
				break;
			default:
				ULS.SendTraceTag(51401040u, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Unexpected, "The SameSite value is unsupported. Throwing. Name: '{0}', Value: '{1}'.", cookie.Name, requestedMode);
				throw new InvalidOperationException();
			}
		}
		return result;
	}
}
