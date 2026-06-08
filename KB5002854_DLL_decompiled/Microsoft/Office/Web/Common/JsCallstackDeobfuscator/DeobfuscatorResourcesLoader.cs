using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal abstract class DeobfuscatorResourcesLoader : IDeobfuscatorResourcesLoader, ISourceFilePathLookup
{
	private static readonly Regex VersionRegex = new Regex("\\d{2}\\.\\d\\.\\d+\\.\\d+", RegexOptions.Compiled);

	private readonly IXmlDocumentLoaderFactory _xmlDocumentLoaderFactory;

	private readonly IXmlDocumentParserFactory _xmlDocumentParserFactory;

	private readonly Func<string, bool> _directoryExistsFunc;

	private readonly Func<string, string, SearchOption, string[]> _directoryGetFilesFunc;

	protected readonly Func<string> _getRunningFolderFunc;

	internal DeobfuscatorResourcesLoader()
		: this(null, null, null, null, null)
	{
	}

	internal DeobfuscatorResourcesLoader(IXmlDocumentLoaderFactory xmlDocumentLoaderFactory, IXmlDocumentParserFactory xmlDocumentParserFactory, Func<string, bool> directoryExistsFunc, Func<string, string, SearchOption, string[]> directoryGetFilesFunc, Func<string> getRunningFolderFunc)
	{
		_xmlDocumentLoaderFactory = xmlDocumentLoaderFactory ?? new XmlDocumentLoaderFactory();
		_xmlDocumentParserFactory = xmlDocumentParserFactory ?? new XmlDocumentParserFactory();
		_directoryExistsFunc = directoryExistsFunc ?? new Func<string, bool>(Directory.Exists);
		_directoryGetFilesFunc = directoryGetFilesFunc ?? new Func<string, string, SearchOption, string[]>(Directory.GetFiles);
		_getRunningFolderFunc = getRunningFolderFunc ?? ((Func<string>)(() => PathFinder.GetAbsolutePathForAuxilliaryFiles(Assembly.GetExecutingAssembly().Location)));
	}

	public MethodNameResolver LoadMethodNameResolverForVersion(string version, string subfolder)
	{
		if (version == null || !VersionRegex.IsMatch(version))
		{
			Log.TraceTag(6099680u, (LogCategory)385, Log.Level.Warning, "Version is invalid [Version: {0}]", version);
			return null;
		}
		string mapFilesFolderPathForVersion = GetMapFilesFolderPathForVersion(version, subfolder);
		if (mapFilesFolderPathForVersion == null)
		{
			return null;
		}
		Dictionary<string, IObfuscatedMethodNamesMap> dictionary = LoadMapFiles(mapFilesFolderPathForVersion, "*.map", _xmlDocumentParserFactory.BuildObfuscatedMethodNamesMap);
		Dictionary<string, IMethodPositionToNameMap> dictionary2 = LoadMapFiles(mapFilesFolderPathForVersion, "*.minmap", _xmlDocumentParserFactory.BuildMethodPositionToNameMap);
		if (dictionary.Count == 0 && dictionary2.Count == 0)
		{
			Log.TraceTag(6099712u, (LogCategory)385, Log.Level.Warning, "The generated maps were empty: [Directory: {0}] [Version: {1}] [Subfolder: {2}]", mapFilesFolderPathForVersion, version, subfolder);
			return null;
		}
		return new MethodNameResolver(dictionary, dictionary2);
	}

	public string GetSourceFilesFolderPathForVersion(string version, string scriptFolder)
	{
		string sourceFilesFolderPath;
		try
		{
			sourceFilesFolderPath = GetSourceFilesFolderPath(version, scriptFolder);
		}
		catch (ArgumentException)
		{
			Log.TraceTag(20486161u, (LogCategory)385, Log.Level.Warning, "Couldn't get a valid source folder: [Version: {0}, ScriptFolder: {1}]", version, scriptFolder);
			return null;
		}
		if (!_directoryExistsFunc(sourceFilesFolderPath))
		{
			Log.TraceTag(20486162u, (LogCategory)385, Log.Level.Warning, "Source directory does not exist: [Directory: {0}] [Version: {1}, ScriptFolder: {2}]", sourceFilesFolderPath, version, scriptFolder);
			return null;
		}
		return sourceFilesFolderPath;
	}

	public string GetMapFilesFolderPathForVersion(string version, string subfolder)
	{
		string text = ContentPathForVersion(version);
		if (text == null)
		{
			Log.TraceTag(6099681u, (LogCategory)385, Log.Level.Warning, "Couldn't get a valid root folder: [Version: {0}] [Subfolder: {1}]", version, subfolder);
			return null;
		}
		string mapFilesFolderPath;
		try
		{
			mapFilesFolderPath = GetMapFilesFolderPath(text, subfolder);
		}
		catch (ArgumentException)
		{
			Log.TraceTag(6099682u, (LogCategory)385, Log.Level.Warning, "Couldn't get a valid root folder: [RootFolder: {0}] [Subfolder: {1}]", text, subfolder);
			return null;
		}
		if (!_directoryExistsFunc(mapFilesFolderPath))
		{
			Log.TraceTag(6099683u, (LogCategory)385, Log.Level.Warning, "Maps directory does not exist: [Directory: {0}] [Version: {1}] [Subfolder: {2}]", mapFilesFolderPath, version, subfolder);
			return null;
		}
		return mapFilesFolderPath;
	}

	private Dictionary<string, TMap> LoadMapFiles<TMap>(string mapsFolder, string fileSearchPattern, Func<TMap> buildParserFunc) where TMap : IXmlDocumentParser
	{
		Dictionary<string, TMap> dictionary = new Dictionary<string, TMap>();
		string[] array = _directoryGetFilesFunc(mapsFolder, fileSearchPattern, SearchOption.TopDirectoryOnly);
		foreach (string text in array)
		{
			string filePath = text;
			IXmlDocumentLoader documentLoader = _xmlDocumentLoaderFactory.Build(text, () => new StreamReader(filePath));
			TMap value = buildParserFunc();
			if (value.Parse(documentLoader))
			{
				dictionary.Add(FileUtil.StripFileExtension(Path.GetFileName(filePath)), value);
			}
		}
		return dictionary;
	}

	protected virtual string GetMapFilesFolderPath(string rootFolder, string subfolder)
	{
		return Path.Combine(rootFolder, "MapFiles", subfolder);
	}

	protected abstract string ContentPathForVersion(string version);

	protected abstract string GetSourceFilesFolderPath(string version, string scriptFolder);
}
