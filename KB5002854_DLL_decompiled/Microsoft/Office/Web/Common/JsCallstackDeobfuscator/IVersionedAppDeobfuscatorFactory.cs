namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IVersionedAppDeobfuscatorFactory
{
	ICallstackDeobfuscator Build(string version, ObfuscatedResourcesAppSubfolder appSubfolder);
}
