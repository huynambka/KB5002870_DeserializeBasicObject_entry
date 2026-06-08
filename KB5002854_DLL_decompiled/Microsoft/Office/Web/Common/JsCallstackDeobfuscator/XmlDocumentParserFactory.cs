namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class XmlDocumentParserFactory : IXmlDocumentParserFactory
{
	public IMethodPositionToNameMap BuildMethodPositionToNameMap()
	{
		return new MethodPositionToNameMap();
	}

	public IObfuscatedMethodNamesMap BuildObfuscatedMethodNamesMap()
	{
		return new ObfuscatedMethodNamesMap();
	}
}
