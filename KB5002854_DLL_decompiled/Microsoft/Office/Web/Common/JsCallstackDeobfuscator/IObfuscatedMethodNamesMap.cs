namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IObfuscatedMethodNamesMap : IXmlDocumentParser
{
	bool TryGetDeobfuscatedName(string obfuscatedName, out string deobfuscatedName);
}
