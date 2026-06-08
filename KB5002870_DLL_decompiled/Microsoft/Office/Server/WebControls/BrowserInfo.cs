using System;
using System.Web;

namespace Microsoft.Office.Server.WebControls;

internal class BrowserInfo
{
	internal static bool BrowserIsIE(HttpBrowserCapabilities browser)
	{
		return browser.Browser.IndexOf("IE", StringComparison.OrdinalIgnoreCase) > -1;
	}

	internal static bool BrowserIsIE60OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return browser.MajorVersion >= 6;
		}
		return false;
	}

	internal static bool BrowserIsIE55OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return (double)browser.MajorVersion + browser.MinorVersion >= 5.5;
		}
		return false;
	}

	internal static bool BrowserIsIE50OrAbove(HttpBrowserCapabilities browser)
	{
		if (BrowserIsIE(browser))
		{
			return browser.MajorVersion >= 5;
		}
		return false;
	}

	internal static bool NeedsExtraEncoding()
	{
		if (HttpContext.Current == null)
		{
			return true;
		}
		HttpBrowserCapabilities browser = HttpContext.Current.Request.Browser;
		bool result = true;
		try
		{
			if (browser.Type.Equals("Netscape6") || browser.Type.Equals("Netscape4"))
			{
				result = false;
			}
		}
		catch
		{
		}
		return result;
	}

	internal static string EncodeScriptParameter(string strToEncode)
	{
		if (strToEncode == null)
		{
			return strToEncode;
		}
		return strToEncode.Replace("%", "%25");
	}
}
