using System;
using System.IO;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal sealed class DeobfuscatorResourcesLoaderOnAutopilot : DeobfuscatorResourcesLoader
{
	private readonly Regex DirectoryNameWithVersionRegex;

	private readonly string DirectoryNameReplacePattern;

	private readonly string SourceDirectoryNameReplacePattern;

	private static string StaticContentServiceLocalPath => Config.GetClusterSpecificValueWithFallback("StaticContentServiceLocalPath", Path.Combine(Config.DataDirectory, "StaticContentService"));

	internal DeobfuscatorResourcesLoaderOnAutopilot()
	{
		string fullPath = Path.GetFullPath(Environment.ExpandEnvironmentVariables(StaticContentServiceLocalPath));
		DirectoryNameWithVersionRegex = new Regex(".*\\\\(?<AppName>.*).(?<MajorVer>\\d{2})_\\d_(?<MinorVer>\\d+)_(?<Revision>\\d+)[^\\\\]*.*", RegexOptions.Compiled);
		DirectoryNameReplacePattern = fullPath + "\\${AppName}\\MapFiles\\${MajorVer}${MinorVer}${Revision}";
		SourceDirectoryNameReplacePattern = fullPath + "\\${AppName}\\${MajorVer}${MinorVer}${Revision}_";
	}

	protected override string ContentPathForVersion(string version)
	{
		return GetFolderPathFromRegex(DirectoryNameReplacePattern);
	}

	protected override string GetMapFilesFolderPath(string rootFolder, string subFolder)
	{
		return Path.Combine(rootFolder, subFolder);
	}

	protected override string GetSourceFilesFolderPath(string version, string scriptFolder)
	{
		return GetFolderPathFromRegex(SourceDirectoryNameReplacePattern + scriptFolder);
	}

	private string GetFolderPathFromRegex(string folderPathReplacement)
	{
		string text = _getRunningFolderFunc() ?? "";
		if (!DirectoryNameWithVersionRegex.IsMatch(text))
		{
			Log.TraceTag(8941827u, (LogCategory)385, Log.Level.Info, "On Autopilot:Containing directory does not match directory regex [Directory: {0}]", text);
			return null;
		}
		return DirectoryNameWithVersionRegex.Replace(text, folderPathReplacement);
	}
}
