using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPLocalFileInfo
{
	private const string webServerExtensionPrefix = "\\web server extensions\\";

	private string _physicalPath;

	private bool _exists;

	private string _hash;

	private string _cacheKey;

	private string _name;

	private string _virtualPathProviderCacheKeyPrefix;

	private byte _setupPathVersion;

	private static Hashtable _SPMonitoredDirectories = new Hashtable(StringComparer.OrdinalIgnoreCase);

	private static Hashtable _SPMappedPaths = new Hashtable(StringComparer.OrdinalIgnoreCase);

	private static Regex s_PhysicalPathRegex = new Regex("\\\\web server extensions\\\\(\\d{2})\\\\", RegexOptions.Compiled);

	internal bool Exists => _exists;

	internal byte SetupPathVersion => _setupPathVersion;

	internal string CacheKey
	{
		get
		{
			if (!Exists)
			{
				throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
			}
			return _cacheKey;
		}
	}

	internal string Hash
	{
		get
		{
			if (!Exists)
			{
				throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
			}
			return _hash;
		}
	}

	internal string Name
	{
		get
		{
			if (!Exists)
			{
				throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
			}
			return _name;
		}
	}

	internal string VirtualPathProviderCacheKeyPrefix
	{
		get
		{
			if (_virtualPathProviderCacheKeyPrefix == null)
			{
				_virtualPathProviderCacheKeyPrefix = Name.ToUpperInvariant();
			}
			return _virtualPathProviderCacheKeyPrefix;
		}
	}

	internal string PhysicalPath => _physicalPath;

	private SPLocalFileInfo(string physicalPath, byte setupPathVersion)
	{
		_physicalPath = physicalPath;
		_setupPathVersion = setupPathVersion;
		FileInfo fileInfo = new FileInfo(physicalPath);
		_exists = fileInfo.Exists;
		if (_exists)
		{
			_cacheKey = physicalPath.ToUpperInvariant();
			_hash = fileInfo.LastWriteTimeUtc.Ticks.ToString(NumberFormatInfo.InvariantInfo);
			_name = fileInfo.Name;
		}
	}

	internal Stream OpenRead()
	{
		FileInfo fileInfo = new FileInfo(_physicalPath);
		if (!fileInfo.Exists)
		{
			throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
		}
		return fileInfo.OpenRead();
	}

	private static SPLocalFileInfo GetFromMonitoredDirectories(string physicalPath)
	{
		SPLocalFileInfo result = null;
		string directoryName = Path.GetDirectoryName(physicalPath);
		string fileName = Path.GetFileName(physicalPath);
		Hashtable sPMonitoredDirectories = _SPMonitoredDirectories;
		if (sPMonitoredDirectories != null && sPMonitoredDirectories[directoryName] is Hashtable hashtable)
		{
			result = hashtable[fileName] as SPLocalFileInfo;
		}
		return result;
	}

	private static void SaveToMonitoredDirectories(SPLocalFileInfo spLocalFileInfo)
	{
		string physicalPath = spLocalFileInfo.PhysicalPath;
		string directoryName = Path.GetDirectoryName(physicalPath);
		string fileName = Path.GetFileName(physicalPath);
		Hashtable sPMonitoredDirectories = _SPMonitoredDirectories;
		if (sPMonitoredDirectories == null)
		{
			return;
		}
		Hashtable hashtable = sPMonitoredDirectories[directoryName] as Hashtable;
		if (hashtable == null)
		{
			lock (sPMonitoredDirectories.SyncRoot)
			{
				hashtable = sPMonitoredDirectories[directoryName] as Hashtable;
				if (hashtable == null && MonitorDirectory(directoryName))
				{
					hashtable = (Hashtable)(sPMonitoredDirectories[directoryName] = new Hashtable(StringComparer.OrdinalIgnoreCase));
				}
			}
		}
		if (hashtable != null)
		{
			lock (hashtable.SyncRoot)
			{
				hashtable[fileName] = spLocalFileInfo;
			}
		}
	}

	internal static SPLocalFileInfo GetSPLocalFileInfo(string physicalPath, bool useFallBackLogic)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		string text = physicalPath.ToLowerInvariant();
		int contextCompatibilityLevel = SPUtility.ContextCompatibilityLevel;
		int num = 0;
		byte setupPathVersion = (byte)SPUtility.GetSetupPathVersionFromCompatibilityLevel((VcompatibilityLevel)contextCompatibilityLevel);
		Match match = s_PhysicalPathRegex.Match(text);
		if (match != null && match.Success && match.Groups.Count == 2)
		{
			string value = match.Groups[1].Value;
			if (!string.IsNullOrEmpty(value))
			{
				num = int.Parse(value, CultureInfo.InvariantCulture);
			}
		}
		if (num == 16)
		{
			num = 15;
		}
		if (num > contextCompatibilityLevel)
		{
			ULS.SendTraceTag(2195978u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "physicalPath {0} not aligned with site compatibilityLevel {1}", text, contextCompatibilityLevel);
			throw new ArgumentException(SPResource.GetString("ArgumentExceptionPhysicalPath"), "physicalPath");
		}
		if (num == 0)
		{
			useFallBackLogic = false;
		}
		if (_SPMappedPaths.Contains(text))
		{
			physicalPath = (string)_SPMappedPaths[text];
			ULS.SendTraceTag(2195979u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "physicalPath {0} mapped to {1}", text, physicalPath);
		}
		SPLocalFileInfo sPLocalFileInfo = GetFromMonitoredDirectories(physicalPath);
		if (sPLocalFileInfo == null)
		{
			if (useFallBackLogic)
			{
				string value2 = match.Groups[0].Value;
				int[] array = new int[3] { 15, 14, 12 };
				byte[] array2 = new byte[3] { 16, 4, 3 };
				string text2 = physicalPath.ToLowerInvariant();
				int num2 = 0;
				for (num2 = 0; num2 < array.Length; num2++)
				{
					int num3 = array[num2];
					if (num3 > contextCompatibilityLevel)
					{
						continue;
					}
					if (num3 == 15)
					{
						num3 = 16;
					}
					string newValue = "\\web server extensions\\" + num3 + "\\";
					string text3 = text2.Replace(value2, newValue);
					FileInfo fileInfo = new FileInfo(text3);
					if (!fileInfo.Exists)
					{
						continue;
					}
					string directoryName = Path.GetDirectoryName(text2);
					string directoryName2 = Path.GetDirectoryName(text3);
					if (string.Compare(directoryName, directoryName2, StringComparison.OrdinalIgnoreCase) != 0)
					{
						lock (_SPMappedPaths.SyncRoot)
						{
							ULS.SendTraceTag(2195980u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "add physicalPath map from {0} to {1}", text, text3);
							_SPMappedPaths[text] = text3;
						}
					}
					setupPathVersion = array2[num2];
					physicalPath = text3;
					break;
				}
				if (num2 == array.Length)
				{
					throw new FileNotFoundException(SPResource.GetString("FileNotFound"));
				}
			}
			sPLocalFileInfo = new SPLocalFileInfo(physicalPath, setupPathVersion);
			SaveToMonitoredDirectories(sPLocalFileInfo);
		}
		return sPLocalFileInfo;
	}

	private static void DeleteSPFileInfo(string physicalPath)
	{
		Hashtable sPMonitoredDirectories = _SPMonitoredDirectories;
		if (sPMonitoredDirectories == null)
		{
			return;
		}
		string directoryName = Path.GetDirectoryName(physicalPath);
		string fileName = Path.GetFileName(physicalPath);
		if (sPMonitoredDirectories[directoryName] is Hashtable hashtable)
		{
			lock (hashtable.SyncRoot)
			{
				hashtable.Remove(fileName);
			}
		}
	}

	private static bool MonitorDirectory(string path)
	{
		FileSystemWatcher fileSystemWatcher = new FileSystemWatcher();
		try
		{
			fileSystemWatcher.Path = path;
		}
		catch
		{
			return false;
		}
		fileSystemWatcher.IncludeSubdirectories = false;
		fileSystemWatcher.Filter = "*.*";
		fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.DirectoryName | NotifyFilters.LastWrite | NotifyFilters.CreationTime | NotifyFilters.Security;
		fileSystemWatcher.Changed += OnFileChangedEvent;
		fileSystemWatcher.Renamed += OnFileRenameEvent;
		fileSystemWatcher.Created += OnFileChangedEvent;
		fileSystemWatcher.Deleted += OnFileChangedEvent;
		fileSystemWatcher.Error += OnFileErrorEvent;
		fileSystemWatcher.EnableRaisingEvents = true;
		return true;
	}

	private static void OnFileChangedEvent(object sender, FileSystemEventArgs e)
	{
		DeleteSPFileInfo(e.FullPath);
	}

	private static void OnFileErrorEvent(object sender, ErrorEventArgs e)
	{
		Hashtable sPMonitoredDirectories = _SPMonitoredDirectories;
		if (sPMonitoredDirectories != null)
		{
			lock (sPMonitoredDirectories.SyncRoot)
			{
				sPMonitoredDirectories.Clear();
			}
		}
	}

	private static void OnFileRenameEvent(object sender, RenamedEventArgs e)
	{
		DeleteSPFileInfo(e.OldFullPath);
		DeleteSPFileInfo(e.FullPath);
	}
}
