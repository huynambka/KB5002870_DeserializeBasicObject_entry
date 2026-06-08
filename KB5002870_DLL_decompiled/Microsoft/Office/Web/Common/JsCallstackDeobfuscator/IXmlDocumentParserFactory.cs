namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IXmlDocumentParserFactory
{
	IMethodPositionToNameMap BuildMethodPositionToNameMap();

	IObfuscatedMethodNamesMap BuildObfuscatedMethodNamesMap();
}
