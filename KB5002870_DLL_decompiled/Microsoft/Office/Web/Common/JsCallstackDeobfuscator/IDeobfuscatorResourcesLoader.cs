namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface IDeobfuscatorResourcesLoader
{
	MethodNameResolver LoadMethodNameResolverForVersion(string version, string subfolder);

	string GetMapFilesFolderPathForVersion(string version, string subfolder);
}
