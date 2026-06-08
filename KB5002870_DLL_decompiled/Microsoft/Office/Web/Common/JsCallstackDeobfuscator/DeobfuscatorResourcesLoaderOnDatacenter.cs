using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class DeobfuscatorResourcesLoaderOnDatacenter : DeobfuscatorResourcesLoader
{
	private static readonly Regex DirectoryNameWithVersionRegex = new Regex("(?<FolderNameBeforeVersion>.*)(?<Version>\\d{2}\\.\\d\\.\\d+\\.\\d+)(?<FolderNameSuffix>[^\\\\]*).*", RegexOptions.Compiled);

	private static readonly string DirectoryNameReplacePattern = "${{FolderNameBeforeVersion}}{0}${{FolderNameSuffix}}";

	internal DeobfuscatorResourcesLoaderOnDatacenter(IXmlDocumentLoaderFactory xmlDocumentLoaderFactory = null, IXmlDocumentParserFactory xmlDocumentParserFactory = null, Func<string, bool> directoryExistsFunc = null, Func<string, string, SearchOption, string[]> directoryGetFilesFunc = null, Func<string> getRunningFolderFunc = null)
		: base(xmlDocumentLoaderFactory, xmlDocumentParserFactory, directoryExistsFunc, directoryGetFilesFunc, getRunningFolderFunc)
	{
	}

	protected override string ContentPathForVersion(string version)
	{
		string text = _getRunningFolderFunc() ?? "";
		if (!DirectoryNameWithVersionRegex.IsMatch(text))
		{
			Log.TraceTag(37507402u, (LogCategory)385, Log.Level.Info, "Containing directory does not match directory regex [Directory: {0}]", text);
			return null;
		}
		string replacement = string.Format(CultureInfo.InvariantCulture, DirectoryNameReplacePattern, new object[1] { version });
		return DirectoryNameWithVersionRegex.Replace(text, replacement);
	}

	protected override string GetSourceFilesFolderPath(string version, string scriptFolder)
	{
		return Path.Combine(ContentPathForVersion(version), "Website", scriptFolder);
	}
}
