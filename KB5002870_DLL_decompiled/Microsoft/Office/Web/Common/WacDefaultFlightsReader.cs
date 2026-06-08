using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.Office.Web.Common;

public class WacDefaultFlightsReader : IWacDefaultFlightsReader, IDisposable
{
	private static readonly string[] DefaultFlightsFilenames = new string[3] { "WacDefaultFlights.xml", "PptDefaultFlights.xml", "ExcelServerDefaultFlights.xml" };

	private readonly string _settingsDirectory;

	private readonly string[] _defaultFlightsFileFullPaths;

	private IEnumerable<string> _defaultFlights = new List<string>();

	private FileSystemWatcher[] _defaultFlightsFileWatchers;

	private bool _hasDefaultFlightsFileChanged;

	private bool _disposed;

	public WacDefaultFlightsReader(string settingDataPath)
	{
		_settingsDirectory = settingDataPath;
		_defaultFlightsFileFullPaths = DefaultFlightsFilenames.Select((string fn) => Path.Combine(settingDataPath, fn)).ToArray();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}
		if (disposing)
		{
			if (_defaultFlightsFileWatchers != null)
			{
				FileSystemWatcher[] defaultFlightsFileWatchers = _defaultFlightsFileWatchers;
				for (int i = 0; i < defaultFlightsFileWatchers.Length; i++)
				{
					defaultFlightsFileWatchers[i].Dispose();
				}
			}
			_defaultFlightsFileWatchers = null;
		}
		_disposed = true;
	}

	public IEnumerable<string> GetDefaultFlights()
	{
		StartFileWatcher();
		if (!_hasDefaultFlightsFileChanged)
		{
			return _defaultFlights;
		}
		_defaultFlights = LoadDefaultFlightsFile();
		return _defaultFlights;
	}

	private IEnumerable<string> LoadDefaultFlightsFile()
	{
		try
		{
			_hasDefaultFlightsFileChanged = false;
			return _defaultFlightsFileFullPaths.Select((string fp) => XElement.Load(fp).Elements()).SelectMany((IEnumerable<XElement> els) => els.Select((XElement el) => el.Value)).ToArray();
		}
		catch (XmlException ex)
		{
			Log.TraceTag(21251914u, (LogCategory)822, Log.Level.Warning, "Exception thrown while reading default flights file. Returning flights from cache instead. {0}", ex.ToString());
			return _defaultFlights;
		}
	}

	private void StartFileWatcher()
	{
		if (_defaultFlightsFileWatchers != null)
		{
			return;
		}
		_hasDefaultFlightsFileChanged = true;
		if (!Directory.Exists(_settingsDirectory) || !_defaultFlightsFileFullPaths.All((string fp) => File.Exists(fp)))
		{
			Log.TraceTag(21251915u, (LogCategory)822, Log.Level.Warning, "Data file or directory does not exist for resource {0}. Not listening for changes", _defaultFlightsFileFullPaths);
			return;
		}
		_defaultFlightsFileWatchers = DefaultFlightsFilenames.Select((string fn) => new FileSystemWatcher(_settingsDirectory, fn)).ToArray();
		FileSystemWatcher[] defaultFlightsFileWatchers = _defaultFlightsFileWatchers;
		foreach (FileSystemWatcher obj in defaultFlightsFileWatchers)
		{
			obj.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
			obj.Changed += OnDataFileChanged;
			obj.EnableRaisingEvents = true;
		}
		Log.TraceTag(21251916u, (LogCategory)822, Log.Level.Info, "FileSystemWatcher creatd and started.");
	}

	private void OnDataFileChanged(object source, FileSystemEventArgs e)
	{
		Log.TraceTag(21251917u, (LogCategory)822, Log.Level.Info, "File {0} was changed: {1}", e.FullPath, e.ChangeType);
		_hasDefaultFlightsFileChanged = true;
	}
}
