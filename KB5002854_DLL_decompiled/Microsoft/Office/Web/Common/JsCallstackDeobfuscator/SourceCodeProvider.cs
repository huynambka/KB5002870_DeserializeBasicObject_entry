using System;
using System.IO;
using SourcemapToolkit.CallstackDeminifier;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class SourceCodeProvider : ISourceCodeProvider
{
	private readonly ISourceFilePathLookup _sourceFilePathComposer;

	private readonly string _appSubfolderName;

	private readonly string _scriptFolderName;

	private readonly string _version;

	public SourceCodeProvider(ISourceFilePathLookup sourceFilePathComposer, string appSubfolderName, string scriptFolderName, string version)
	{
		_sourceFilePathComposer = sourceFilePathComposer;
		_appSubfolderName = appSubfolderName;
		_scriptFolderName = scriptFolderName;
		_version = version;
	}

	public StreamReader GetSourceCode(string sourceCodeUrl)
	{
		try
		{
			string fileName = Path.GetFileName(new Uri(sourceCodeUrl).LocalPath);
			return new StreamReader(Path.Combine(_sourceFilePathComposer.GetSourceFilesFolderPathForVersion(_version, _scriptFolderName), fileName));
		}
		catch (Exception ex)
		{
			Log.TraceTag(20486158u, (LogCategory)385, Log.Level.Warning, "Unable to read source code file at location {0}. Exception message: {1}", sourceCodeUrl, ex.Message);
		}
		return null;
	}
}
