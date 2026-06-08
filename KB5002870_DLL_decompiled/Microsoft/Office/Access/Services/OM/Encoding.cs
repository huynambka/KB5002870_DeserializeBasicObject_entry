using Microsoft.Office.Access.Services.Host;

namespace Microsoft.Office.Access.Services.OM;

internal class Encoding
{
	private static readonly IEncodingPeer s_encodingPeer = CreateEncodingInstance();

	private static IEncodingPeer CreateEncodingInstance()
	{
		return HostManager.GetInstance<IEncodingPeer>(null);
	}

	public static string HtmlEncode(string source)
	{
		return s_encodingPeer.HtmlEncode(source);
	}

	public static string HtmlDecode(string source)
	{
		return s_encodingPeer.HtmlDecode(source);
	}

	public static string UrlPathEncode(string source, bool allowHashParameter)
	{
		return s_encodingPeer.UrlPathEncode(source, allowHashParameter);
	}

	public static string UrlPathEncode(string source, bool allowHashParameter, bool encodeUnicodeCharacters)
	{
		return s_encodingPeer.UrlPathEncode(source, allowHashParameter, encodeUnicodeCharacters);
	}

	public static string UrlKeyValueEncode(string source)
	{
		return s_encodingPeer.UrlKeyValueEncode(source);
	}

	public static string UrlKeyValueDecode(string source)
	{
		return s_encodingPeer.UrlKeyValueDecode(source);
	}

	public static string NoEncode(string source)
	{
		return s_encodingPeer.NoEncode(source);
	}

	public static string EcmaScriptStringLiteralEncode(string source)
	{
		return s_encodingPeer.EcmaScriptStringLiteralEncode(source);
	}

	public static string HtmlUrlAttributeEncode(string source)
	{
		return s_encodingPeer.HtmlUrlAttributeEncode(source);
	}
}
