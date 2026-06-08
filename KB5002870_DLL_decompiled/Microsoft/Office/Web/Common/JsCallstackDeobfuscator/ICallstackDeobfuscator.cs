namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface ICallstackDeobfuscator
{
	string Deobfuscate(string callstack, bool deobfuscateWithSourceMaps);
}
