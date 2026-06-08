using System.Collections.Generic;
using System.Text;
using System.Web.Script.Serialization;
using SourcemapToolkit.CallstackDeminifier;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

internal class VersionedAppDeobfuscator : ICallstackDeobfuscator
{
	private const int MaxResourceLoadTries = 5;

	private readonly IDeobfuscatorResourcesLoader _resourcesLoader;

	private XmlStyleCallstackDeobfuscator _xmlStyleCallstackDeobfuscator;

	private PlainCallstackDeobfuscator _plainCallstackDeobfuscator;

	private readonly StackTraceDeminifier _sourceMapCallstackDeminifier;

	private volatile int _resourceLoadTries;

	private readonly object _loadLock = new object();

	private readonly string _version;

	private readonly ObfuscatedResourcesAppSubfolder _appSubfolder;

	public VersionedAppDeobfuscator(string version, ObfuscatedResourcesAppSubfolder appSubfolder, IDeobfuscatorResourcesLoader resourcesLoader, ISourceFilePathLookup sourceFilePathComposer)
	{
		_version = version;
		_appSubfolder = appSubfolder;
		_resourcesLoader = resourcesLoader;
		_resourceLoadTries = 0;
		_sourceMapCallstackDeminifier = StackTraceDeminfierFactory.GetMethodNameOnlyStackTraceDeminfier((ISourceMapProvider)(object)new SourceMapProvider(resourcesLoader, SubfolderFromEnum(_appSubfolder), version), (ISourceCodeProvider)(object)new SourceCodeProvider(sourceFilePathComposer, SubfolderFromEnum(_appSubfolder), ScriptfolderFromEnum(_appSubfolder), version));
	}

	public string Deobfuscate(string callstack, bool deobfuscateUsingSourceMaps = false)
	{
		if (deobfuscateUsingSourceMaps)
		{
			callstack = callstack.Replace("<stack>", "").Replace("</stack>", "");
			return DeminifiedStackFrameToUlsString(_sourceMapCallstackDeminifier.DeminifyStackTrace(callstack));
		}
		if (EnsureResourcesLoaded())
		{
			string text = (_xmlStyleCallstackDeobfuscator.IsXmlStyleCallstack(callstack) ? _xmlStyleCallstackDeobfuscator.Deobfuscate(callstack) : _plainCallstackDeobfuscator.Deobfuscate(callstack));
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		return string.Empty;
	}

	private string DeminifiedStackFrameToUlsString(DeminifyStackTraceResult deminifyStackTraceResult)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		List<StackFrameDeminificationResult> list = new List<StackFrameDeminificationResult>();
		for (int i = 0; i < deminifyStackTraceResult.DeminifiedStackFrameResults.Count; i = checked(i + 1))
		{
			if ((int)deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminificationError == 0)
			{
				if (deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.MethodName != null)
				{
					string methodName = deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.MethodName;
					stringBuilder.AppendLine(methodName);
				}
				else
				{
					Log.TraceTag(20764193u, (LogCategory)385, Log.Level.Warning, "The following stack frame was not deobfuscated despite SourceMapToolKit not returning an error [Callstack {0}]", deminifyStackTraceResult.MinifiedStackFrames[i].MethodName);
				}
				continue;
			}
			if (deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.MethodName == null)
			{
				deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.MethodName = deminifyStackTraceResult.MinifiedStackFrames[i].MethodName;
			}
			if (deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.FilePath == null)
			{
				deminifyStackTraceResult.DeminifiedStackFrameResults[i].DeminifiedStackFrame.FilePath = deminifyStackTraceResult.MinifiedStackFrames[i].FilePath;
			}
			list.Add(deminifyStackTraceResult.DeminifiedStackFrameResults[i]);
		}
		if (list.Count > 0)
		{
			Log.TraceTag(20764194u, (LogCategory)385, Log.Level.Warning, "Unable to deminify the following frames {0}.", new JavaScriptSerializer().Serialize(list));
		}
		return stringBuilder.ToString();
	}

	private bool EnsureResourcesLoaded()
	{
		if (!ShouldAttemptResourcesLoad(out var alreadyLoaded))
		{
			return alreadyLoaded;
		}
		lock (_loadLock)
		{
			return LoadResourcesUnsafe();
		}
	}

	private bool LoadResourcesUnsafe()
	{
		if (!ShouldAttemptResourcesLoad(out var alreadyLoaded))
		{
			return alreadyLoaded;
		}
		MethodNameResolver methodNameResolver = _resourcesLoader.LoadMethodNameResolverForVersion(_version, SubfolderFromEnum(_appSubfolder));
		if (methodNameResolver != null)
		{
			_xmlStyleCallstackDeobfuscator = new XmlStyleCallstackDeobfuscator(methodNameResolver);
			_plainCallstackDeobfuscator = new PlainCallstackDeobfuscator(methodNameResolver);
			return true;
		}
		checked
		{
			_resourceLoadTries++;
			return false;
		}
	}

	private bool ShouldAttemptResourcesLoad(out bool alreadyLoaded)
	{
		if (_xmlStyleCallstackDeobfuscator != null && _plainCallstackDeobfuscator != null)
		{
			alreadyLoaded = true;
			return false;
		}
		alreadyLoaded = false;
		if (_resourceLoadTries <= 5)
		{
			return true;
		}
		Log.TraceTag(6375196u, (LogCategory)385, Log.Level.Info, "Not trying to load Map resources as max number of tries was reached. [Version: {0}] [AppSubfolder: {1}]", _version, _appSubfolder);
		return false;
	}

	private string SubfolderFromEnum(ObfuscatedResourcesAppSubfolder subfolder)
	{
		switch (subfolder)
		{
		case ObfuscatedResourcesAppSubfolder.Excel:
			return "xls";
		case ObfuscatedResourcesAppSubfolder.OneNote:
			return "on";
		case ObfuscatedResourcesAppSubfolder.PowerPointEditor:
			return "ppte";
		case ObfuscatedResourcesAppSubfolder.PowerPointViewer:
			return "pptv";
		case ObfuscatedResourcesAppSubfolder.WordEditor:
			return "we";
		case ObfuscatedResourcesAppSubfolder.WordViewer:
			return "wv";
		case ObfuscatedResourcesAppSubfolder.VisioView:
		case ObfuscatedResourcesAppSubfolder.VisioEdit:
			return "v";
		case ObfuscatedResourcesAppSubfolder.Clipboard:
			return "clipboard";
		default:
			return null;
		}
	}

	private string ScriptfolderFromEnum(ObfuscatedResourcesAppSubfolder subfolder)
	{
		if (subfolder == ObfuscatedResourcesAppSubfolder.PowerPointEditor)
		{
			return "pptscripts";
		}
		return "App_Scripts";
	}
}
