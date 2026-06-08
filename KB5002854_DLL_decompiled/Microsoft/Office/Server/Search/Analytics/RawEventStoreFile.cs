using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal sealed class RawEventStoreFile : IDisposable
{
	internal const string _normalFileExtension = ".log";

	internal const string _extensionFileExtension = ".ext";

	private readonly object _lock = new object();

	private RawEventStoreLocation _location;

	private readonly string _fileName;

	private string _dirName;

	private string _locationPath;

	private FileStream _fileStream;

	private StreamWriter _writer;

	private DateTime _currentTime;

	private DateTime _timeStamp;

	private bool _isExtensionFile;

	private bool _isInitialized;

	private FileInfo _fileInfo;

	private uint _numberOfRows;

	private int _maxFileSize;

	internal DateTime TimeStamp => _timeStamp;

	internal DateTime TimeOpened => _currentTime;

	internal RawEventStoreFile(int eventTypeId, bool isExtensionFile, DateTime timeStamp, int maxFileSize)
	{
		_currentTime = DateTime.UtcNow;
		_timeStamp = timeStamp;
		_maxFileSize = maxFileSize;
		_dirName = timeStamp.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		_isExtensionFile = isExtensionFile;
		string text = eventTypeId.ToString(CultureInfo.InvariantCulture) + '_' + timeStamp.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
		_fileName = text + '_' + Environment.MachineName;
		_numberOfRows = 0u;
	}

	~RawEventStoreFile()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (disposing)
		{
			CloseFile();
		}
		else if (_isInitialized && _fileInfo != null)
		{
			ULS.SendTraceTag(1585695u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Leaving a file w/o marking it as read-only. The data in this file will be ignored. File: {0}", _fileInfo.FullName);
		}
	}

	private void EnsureInitialized(RawEventStoreFileConfiguration configData)
	{
		if (!_isInitialized)
		{
			bool useLocalStorage = AnalyticsEventStoreConfiguration.UseLocalStorage;
			RawEventStoreLocation roundRobinedLocation = configData.LocationCollection.GetRoundRobinedLocation(useLocalStorage);
			InitializeFile(roundRobinedLocation);
		}
	}

	private void InitializeFile(RawEventStoreLocation location)
	{
		if (location == null)
		{
			throw new ArgumentNullException("location");
		}
		_location = location;
		_locationPath = _location.UncPath;
		string text = Path.Combine(_locationPath, _dirName);
		DirectoryInfo directory = GetDirectory(text);
		string searchPattern = _fileName + "*" + (_isExtensionFile ? ".ext" : ".log");
		FileInfo[] files = directory.GetFiles(searchPattern, SearchOption.TopDirectoryOnly);
		string text2 = string.Empty;
		if (files.Length > 0)
		{
			text2 = "_" + files.Length.ToString(CultureInfo.InvariantCulture);
		}
		string text3 = _fileName + text2 + (_isExtensionFile ? ".ext" : ".log");
		text = Path.Combine(text, text3);
		_fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
		_writer = new StreamWriter(_fileStream);
		_fileInfo = directory.GetFiles(text3)[0];
		_isInitialized = true;
		ULS.SendTraceTag(1913985u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore: Creating a new file '{0}'.", _fileName);
	}

	private static DirectoryInfo GetDirectory(string path)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		return directoryInfo;
	}

	internal void AddFileData(RawEventStoreFileConfiguration configData, IList<string> fileData, ref int index)
	{
		if (fileData == null)
		{
			throw new ArgumentNullException("fileData");
		}
		if (index < 0 || index >= fileData.Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		lock (_lock)
		{
			AddFileDataCore(configData, fileData, ref index);
		}
	}

	private void AddFileDataCore(RawEventStoreFileConfiguration configData, IList<string> fileData, ref int index)
	{
		try
		{
			if (_isInitialized && _fileStream.Length >= _maxFileSize)
			{
				CloseFile();
			}
			EnsureInitialized(configData);
			while (index < fileData.Count)
			{
				_writer.Write(fileData[index]);
				_numberOfRows++;
				index++;
			}
			_writer.Flush();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(99588u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: There was an error writing the data into the file. Error: {0}", ex.ToString());
			if (_location != null)
			{
				configData.LocationCollection.MarkLocationDown(_location);
			}
			CloseFile();
		}
	}

	private void CloseFile()
	{
		CloseFile(immediate: false);
	}

	internal void CloseFile(bool immediate)
	{
		try
		{
			FileInfo fileInfo = null;
			lock (_lock)
			{
				ULS.SendTraceTag(1913986u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore: Closing file '{0}' with {1} rows (immediate={2}).", _fileName, _numberOfRows, immediate);
				if (_writer != null)
				{
					_writer.Dispose();
					_writer = null;
				}
				if (_fileStream != null)
				{
					_fileStream.Dispose();
					_fileStream = null;
				}
				if (_fileInfo != null)
				{
					fileInfo = _fileInfo;
					_fileInfo = null;
				}
				_isInitialized = false;
			}
			if (fileInfo != null)
			{
				if (!immediate)
				{
					fileInfo.Refresh();
					if (!fileInfo.IsReadOnly)
					{
						fileInfo.IsReadOnly = true;
					}
				}
				else
				{
					ULS.SendTraceTag(2209236u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Potentially leaving a file w/o marking it as read-only during immediate shutdown. The data in this file would be ignored if left r/o. File: {0}", fileInfo.FullName);
				}
			}
			ULS.SendTraceTag(2209237u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore: Closed file '{0}' (immediate={1}).", _fileName, immediate);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1337303u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: There was an error flushing and/or closing the file '{0}'. Error: {1}", _fileName, ex.ToString());
		}
	}
}
