namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal interface ISourceFilePathLookup
{
	string GetSourceFilesFolderPathForVersion(string version, string scriptFolder);
}
