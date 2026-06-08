using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossEncodingPeer : IEncodingPeer
{
	public string HtmlEncode(string source)
	{
		return SPHttpUtility.HtmlEncode(source);
	}

	public string HtmlDecode(string source)
	{
		return SPHttpUtility.HtmlDecode(source);
	}

	public string UrlPathEncode(string source, bool allowHashParameter)
	{
		return SPHttpUtility.UrlPathEncode(source, allowHashParameter);
	}

	public string UrlPathEncode(string source, bool allowHashParameter, bool encodeUnicodeCharacters)
	{
		return SPHttpUtility.UrlPathEncode(source, allowHashParameter, encodeUnicodeCharacters);
	}

	public string UrlKeyValueEncode(string source)
	{
		return SPHttpUtility.UrlKeyValueEncode(source);
	}

	public string UrlKeyValueDecode(string source)
	{
		return SPHttpUtility.UrlKeyValueDecode(source);
	}

	public string NoEncode(string source)
	{
		return SPHttpUtility.NoEncode(source);
	}

	public string EcmaScriptStringLiteralEncode(string source)
	{
		return SPHttpUtility.EcmaScriptStringLiteralEncode(source);
	}

	public string HtmlUrlAttributeEncode(string source)
	{
		return SPHttpUtility.HtmlUrlAttributeEncode(source);
	}
}
