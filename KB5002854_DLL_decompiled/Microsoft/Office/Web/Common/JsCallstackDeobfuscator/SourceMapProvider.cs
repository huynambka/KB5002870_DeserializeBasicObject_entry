using System;
using System.IO;
using SourcemapToolkit.CallstackDeminifier;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class SourceMapProvider : ISourceMapProvider
{
	private readonly IDeobfuscatorResourcesLoader _deobfuscatorResourcesLoader;

	private readonly string _appSubfolderName;

	private readonly string _version;

	public SourceMapProvider(IDeobfuscatorResourcesLoader deobfuscatorResourcesLoader, string appSubfolderName, string version)
	{
		_deobfuscatorResourcesLoader = deobfuscatorResourcesLoader;
		_appSubfolderName = appSubfolderName;
		_version = version;
	}

	public StreamReader GetSourceMapContentsForCallstackUrl(string correspondingCallStackFileUrl)
	{
		string mapFilesFolderPathForVersion = _deobfuscatorResourcesLoader.GetMapFilesFolderPathForVersion(_version, _appSubfolderName);
		string fileName = Path.GetFileName(new Uri(correspondingCallStackFileUrl).LocalPath);
		string text = Path.Combine(mapFilesFolderPathForVersion, fileName + ".sourcemap");
		text = (File.Exists(text) ? text : Path.Combine(mapFilesFolderPathForVersion, fileName + ".map"));
		try
		{
			return new StreamReader(text);
		}
		catch (Exception ex)
		{
			Log.TraceTag(20486159u, (LogCategory)385, Log.Level.Verbose, "Unable to obtain sourcemap at location {0}. Exception message: {1}", text, ex.Message);
		}
		return null;
	}
}
