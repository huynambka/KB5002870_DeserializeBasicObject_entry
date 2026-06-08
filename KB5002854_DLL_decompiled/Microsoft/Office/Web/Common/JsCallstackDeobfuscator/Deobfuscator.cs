using System;
using System.Collections.Concurrent;
using Common;

namespace Microsoft.Office.Web.Common.JsCallstackDeobfuscator;

public class Deobfuscator
{
	private class DeobfuscatorKey : IEquatable<DeobfuscatorKey>
	{
		private readonly string _version;

		private readonly ObfuscatedResourcesAppSubfolder _appSubfolder;

		public DeobfuscatorKey(string version, ObfuscatedResourcesAppSubfolder appSubfolder)
		{
			_version = version;
			_appSubfolder = appSubfolder;
		}

		public bool Equals(DeobfuscatorKey other)
		{
			if (other != null && _version == other._version)
			{
				return _appSubfolder == other._appSubfolder;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			return Equals(obj as DeobfuscatorKey);
		}

		public override int GetHashCode()
		{
			return (_version + _appSubfolder).GetHashCode();
		}
	}

	private readonly IVersionedAppDeobfuscatorFactory _deobfuscatorFactory;

	private readonly ConcurrentDictionary<DeobfuscatorKey, ICallstackDeobfuscator> _deobfuscators;

	public static Deobfuscator Instance { get; private set; }

	public static bool IsDeobfuscationEnabled => Config.GetValue("DeobfuscateJavascriptCallstacks", defaultValue: false);

	static Deobfuscator()
	{
		Instance = new Deobfuscator();
	}

	internal Deobfuscator(IVersionedAppDeobfuscatorFactory deobfuscatorFactory = null)
	{
		_deobfuscators = new ConcurrentDictionary<DeobfuscatorKey, ICallstackDeobfuscator>();
		_deobfuscatorFactory = deobfuscatorFactory ?? new VersionedAppDeobfuscatorFactory();
	}

	public string DeobfuscateCallstack(string callstack, string version, OfficeAppType appType, OfficeAppMode appMode, bool deobfuscateWithSourceMaps)
	{
		Log.TraceTag(6375195u, (LogCategory)385, Log.Level.Info, "Deobfuscation started [Callstack:{0}] [Version:{1}] [AppType:{2}] [AppMode:{3}]", callstack, version, appType, appMode);
		ObfuscatedResourcesAppSubfolder appSubfolder = AppSubfolderFromOfficeTypeAndMode(appType, appMode);
		if (appSubfolder == ObfuscatedResourcesAppSubfolder.Unknown)
		{
			Log.TraceTag(6099679u, (LogCategory)385, Log.Level.Warning, "Couldn't get subfolder for request [Version: {0}] [AppType: {1}] [AppMode: {2}]", version, appType, appMode);
			return string.Empty;
		}
		DeobfuscatorKey key = new DeobfuscatorKey(version, appSubfolder);
		return _deobfuscators.GetOrAdd(key, (DeobfuscatorKey deobfuscatorKey) => _deobfuscatorFactory.Build(version, appSubfolder)).Deobfuscate(callstack, deobfuscateWithSourceMaps);
	}

	private ObfuscatedResourcesAppSubfolder AppSubfolderFromOfficeTypeAndMode(OfficeAppType type, OfficeAppMode mode)
	{
		switch (type)
		{
		case OfficeAppType.Excel:
			return ObfuscatedResourcesAppSubfolder.Excel;
		case OfficeAppType.OneNote:
			return ObfuscatedResourcesAppSubfolder.OneNote;
		case OfficeAppType.PowerPoint:
			switch (mode)
			{
			case OfficeAppMode.Edit:
				return ObfuscatedResourcesAppSubfolder.PowerPointEditor;
			case OfficeAppMode.View:
				return ObfuscatedResourcesAppSubfolder.PowerPointViewer;
			}
			break;
		case OfficeAppType.Word:
			switch (mode)
			{
			case OfficeAppMode.Edit:
				return ObfuscatedResourcesAppSubfolder.WordEditor;
			case OfficeAppMode.View:
				return ObfuscatedResourcesAppSubfolder.WordViewer;
			}
			break;
		case OfficeAppType.Visio:
			switch (mode)
			{
			case OfficeAppMode.Edit:
				return ObfuscatedResourcesAppSubfolder.VisioEdit;
			case OfficeAppMode.View:
				return ObfuscatedResourcesAppSubfolder.VisioView;
			}
			break;
		}
		return ObfuscatedResourcesAppSubfolder.Unknown;
	}
}
