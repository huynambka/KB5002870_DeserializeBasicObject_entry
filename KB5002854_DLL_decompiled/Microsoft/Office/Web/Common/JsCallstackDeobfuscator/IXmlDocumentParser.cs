namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IXmlDocumentParser
{
	bool Parse(IXmlDocumentLoader documentLoader);
}
