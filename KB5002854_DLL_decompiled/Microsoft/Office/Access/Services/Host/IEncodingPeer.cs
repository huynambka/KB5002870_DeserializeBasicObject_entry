namespace Microsoft.Office.Access.Services.Host;

internal interface IEncodingPeer
{
	string HtmlEncode(string source);

	string HtmlDecode(string source);

	string UrlPathEncode(string source, bool allowHashParameter);

	string UrlPathEncode(string source, bool allowHashParameter, bool encodeUnicodeCharacters);

	string UrlKeyValueEncode(string source);

	string UrlKeyValueDecode(string source);

	string NoEncode(string source);

	string EcmaScriptStringLiteralEncode(string source);

	string HtmlUrlAttributeEncode(string source);
}
