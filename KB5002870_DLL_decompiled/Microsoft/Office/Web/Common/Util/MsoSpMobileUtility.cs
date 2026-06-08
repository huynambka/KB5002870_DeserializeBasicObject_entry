using System;
using System.Web;
using System.Web.Mobile;

namespace Microsoft.Office.Web.Common.Util;

public static class MsoSpMobileUtility
{
	public enum DBCSQueryStringEncoding
	{
		UTF8,
		Unicode
	}

	public const string DBCSQueryStringEncodingKey = "preferredDBCSQueryStringEncoding";

	internal static string UrlEncodeUnicode(string filename)
	{
		string oldValue = HttpUtility.UrlEncode(" ");
		string newValue = "%20";
		return HttpUtility.UrlEncode(filename).Replace(oldValue, newValue);
	}

	internal static string UrlDecodeUnicode(string filename)
	{
		return HttpUtility.UrlDecode(filename);
	}

	public static string EncodeQueryString(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request == null || current.Request.Browser == null)
		{
			return str;
		}
		string result = str;
		if (current.Request.Browser is MobileCapabilities mobileCapabilities)
		{
			string text = mobileCapabilities["preferredDBCSQueryStringEncoding"];
			string b = "UTF-8";
			if (string.IsNullOrEmpty(text) || string.Equals(text, b, StringComparison.OrdinalIgnoreCase) || string.Equals(text, DBCSQueryStringEncoding.UTF8.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				result = MsoSpHttpUtility.UrlKeyValueEncode(str);
			}
			else if (string.Equals(text, DBCSQueryStringEncoding.Unicode.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				result = UrlEncodeUnicode(str);
			}
		}
		return result;
	}

	public static string DecodeQueryString(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request == null || current.Request.Browser == null)
		{
			return str;
		}
		string result = str;
		if (current.Request.Browser is MobileCapabilities mobileCapabilities)
		{
			string text = mobileCapabilities["preferredDBCSQueryStringEncoding"];
			string b = "UTF-8";
			if (string.IsNullOrEmpty(text) || string.Equals(text, b, StringComparison.OrdinalIgnoreCase) || string.Equals(text, DBCSQueryStringEncoding.UTF8.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				result = MsoSpHttpUtility.UrlKeyValueDecode(str);
			}
			else if (string.Equals(text, DBCSQueryStringEncoding.Unicode.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				result = UrlDecodeUnicode(str);
			}
		}
		return result;
	}
}
