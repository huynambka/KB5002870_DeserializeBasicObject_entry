using System;
using System.IO;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal sealed class DeobfuscatorResourcesLoaderOnLocal : DeobfuscatorResourcesLoader
{
	private readonly string _appName;

	internal DeobfuscatorResourcesLoaderOnLocal()
	{
		_appName = FolderNameUnderAppDirectory(_getRunningFolderFunc());
	}

	protected override string ContentPathForVersion(string version)
	{
		return Path.Combine(Config.AppDirectory, _appName);
	}

	protected override string GetSourceFilesFolderPath(string version, string scriptFolder)
	{
		return Path.Combine(Config.DataDirectory, "StaticContentService", _appName, Config.ContentVersion + "_" + scriptFolder);
	}

	private static string FolderNameUnderAppDirectory(string path)
	{
		string text = Config.AppDirectory;
		if (text[checked(text.Length - 1)] != Path.DirectorySeparatorChar)
		{
			text += Path.DirectorySeparatorChar;
		}
		Uri uri = new Uri(text);
		Uri uri2 = new Uri(path);
		if (!uri.IsBaseOf(uri2))
		{
			throw new ArgumentException(string.Format("{0} is not relative to {1}", "path", "AppDirectory"));
		}
		return uri.MakeRelativeUri(uri2).ToString().Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries)[0];
	}
}
