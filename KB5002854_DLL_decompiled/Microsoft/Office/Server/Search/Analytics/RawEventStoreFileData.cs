using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics;

internal class RawEventStoreFileData
{
	private int _eventTypeId;

	private string _fileKey;

	private DateTime _fileDateTime;

	private IList<string> _dataList;

	internal int EventTypeId => _eventTypeId;

	internal string FileKey => _fileKey;

	internal DateTime FileDate => _fileDateTime;

	internal IList<string> DataList => _dataList;

	internal RawEventStoreFileData(int eventTypeId, DateTime fileDateTime, string fileKey)
	{
		_dataList = new List<string>();
		_eventTypeId = eventTypeId;
		_fileKey = fileKey;
		_fileDateTime = new DateTime(fileDateTime.Year, fileDateTime.Month, fileDateTime.Day, fileDateTime.Hour, 0, 0);
	}

	internal void AddEntry(AnalyticsUsageEvent entry)
	{
		string text = entry.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			_dataList.Add(text);
		}
	}
}
