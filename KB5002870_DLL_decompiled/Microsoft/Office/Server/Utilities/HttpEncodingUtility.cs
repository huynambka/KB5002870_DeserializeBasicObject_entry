using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

internal sealed class HttpEncodingUtility : SPHttpUtility
{
	private const string c_strHref = "href";

	private const string c_strSrc = "src";

	private const string c_strBackground = "background";

	private HttpEncodingUtility()
	{
	}

	private static bool IsURLTypeAttributeName(string strAttributeName)
	{
		string value = strAttributeName.Trim();
		if (!"href".Equals(value, StringComparison.OrdinalIgnoreCase) && !"src".Equals(value, StringComparison.OrdinalIgnoreCase))
		{
			return "background".Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static bool IsAllowedAttributeName(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		return !Regex.IsMatch(value, "[^a-zA-Z_0-9.:-]+", RegexOptions.Compiled);
	}

	public static string HtmlAttributeEncode(string attributeToEncode)
	{
		return SPHttpUtility.HtmlEncode(attributeToEncode);
	}

	public static void HtmlAttributeEncode(string attributeToEncode, TextWriter output)
	{
		SPHttpUtility.HtmlEncode(attributeToEncode, output);
	}

	public static void HtmlAttributeEncode(string attributeName, string attributeToEncode, TextWriter output)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		output.Write(' ');
		output.Write(attributeName);
		output.Write("=\"");
		SPHttpUtility.HtmlEncode(attributeToEncode, output);
		output.Write('"');
	}

	public static string HtmlAttributeDecode(string attributeToDecode)
	{
		return SPHttpUtility.HtmlDecode(attributeToDecode);
	}

	public static void HtmlUrlAttributeEncode(string attributeName, string urlAttributeToEncode, TextWriter output)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		output.Write(' ');
		output.Write(attributeName);
		output.Write("=\"");
		SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode, output);
		output.Write('"');
	}

	public static string UrlPathEncode(string urlToEncode)
	{
		return SPHttpUtility.UrlPathEncode(urlToEncode, false);
	}

	public static void UrlPathEncode(string urlToEncode, TextWriter output)
	{
		SPHttpUtility.UrlPathEncode(urlToEncode, false, output);
	}

	public static string UrlPathDecode(string urlToDecode)
	{
		return SPHttpUtility.UrlPathDecode(urlToDecode, false);
	}
}
