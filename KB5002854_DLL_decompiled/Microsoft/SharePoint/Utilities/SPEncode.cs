using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPEncode
{
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncode(HttpResponse response, string str)
	{
		response.Write(NoEncode(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncode(HttpResponse response, int number)
	{
		response.Write(number);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncode(HttpResponse response, decimal number)
	{
		response.Write(number);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteHtmlEncode(HttpResponse response, string str)
	{
		response.Write(HtmlEncode(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteHtmlEncodePreserveSpaces(HttpResponse response, string str)
	{
		response.Write(HtmlEncodePreserveSpaces(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteUrlEncode(HttpResponse response, string str)
	{
		response.Write(UrlEncode(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteUrlEncodeAsUrl(HttpResponse response, string str)
	{
		response.Write(UrlEncodeAsUrl(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteScriptEncode(HttpResponse response, string str)
	{
		response.Write(ScriptEncode(str));
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncodeWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(NoEncode(str));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncodeWithQuote(HttpResponse response, int number, char quoteChar)
	{
		response.Write(quoteChar + number.ToString(CultureInfo.InvariantCulture) + quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteNoEncodeWithQuote(HttpResponse response, decimal number, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(number.ToString(CultureInfo.InvariantCulture));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteHtmlEncodePreserveSpacesWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(HtmlEncodePreserveSpaces(str));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteHtmlEncodeWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(HtmlEncode(str));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteUrlEncodeWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(UrlEncode(str));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteUrlEncodeAsUrlWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(UrlEncodeAsUrl(str));
		response.Write(quoteChar);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static void WriteScriptEncodeWithQuote(HttpResponse response, string str, char quoteChar)
	{
		response.Write(quoteChar);
		response.Write(ScriptEncode(str));
		response.Write(quoteChar);
	}

	public static string NoEncode(string str)
	{
		return str;
	}

	public static string HtmlEncode(string str)
	{
		return SPHttpUtility.HtmlEncode(str);
	}

	public static string HtmlDecode(string str)
	{
		return SPHttpUtility.HtmlDecode(str);
	}

	public static string HtmlEncodePreserveSpaces(string str)
	{
		return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(str);
	}

	public static string UrlEncode(string str)
	{
		return SPHttpUtility.UrlKeyValueEncode(str);
	}

	public static string UrlEncodeAsUrl(string str)
	{
		return UrlEncodeAsUrl(str, encodeUnicodeCharacters: false);
	}

	public static string UrlEncodeAsUrl(string str, bool encodeUnicodeCharacters)
	{
		return SPHttpUtility.UrlPathEncode(str, allowHashParameter: true, encodeUnicodeCharacters);
	}

	public static string UrlEncodeAsUrl(string str, bool encodeUnicodeCharacters, bool rfcCompliant)
	{
		return SPHttpUtility.UrlPathEncode(str, allowHashParameter: true, encodeUnicodeCharacters, rfcCompliant);
	}

	public static string ScriptEncode(string str)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(str);
	}

	public static string XmlRemoveControlChars(string str)
	{
		return SPStringUtility.RemoveControlChars(str);
	}

	public static bool IsLegalCharInUrl(char ch)
	{
		return SPUrlUtility.IsLegalCharInUrl(ch);
	}

	public static string UrlDecodeAsUrl(string strEncodedUrl)
	{
		return SPHttpUtility.UrlPathDecode(strEncodedUrl, allowHashParameter: true);
	}
}
