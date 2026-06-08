using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class RawEventStoreFileCollection
{
	private const int FutureEntriesNum = -1;

	internal static void WriteDataIntoFiles(Dictionary<string, RawEventStoreFileData> filesDataCollection, SearchServiceApplication serviceApplication)
	{
		if (filesDataCollection == null)
		{
			throw new ArgumentNullException("filesDataCollection");
		}
		RawEventStoreFileConfiguration local = RawEventStoreFileConfiguration.GetLocal(serviceApplication);
		if (local.LocationCollection.HasValidLocations)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime currentDateTime = new DateTime(utcNow.Year, utcNow.Month, utcNow.Day, utcNow.Hour, 0, 0);
			{
				foreach (RawEventStoreFileData value in filesDataCollection.Values)
				{
					if (AcceptFileData(value, currentDateTime))
					{
						RawEventStoreFile file = GetFile(value, currentDateTime, local);
						IList<string> dataList = value.DataList;
						int index = 0;
						while (index < dataList.Count && local.LocationCollection.HasValidLocations)
						{
							file.AddFileData(local, dataList, ref index);
						}
						if (index < dataList.Count)
						{
							ULS.SendTraceTag(99544u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: Due to previous errors, there are no more valid locations to send the files to.");
						}
					}
				}
				return;
			}
		}
		ULS.SendTraceTag(1337302u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: There are no valid locations to send the files to.");
	}

	private static bool AcceptFileData(RawEventStoreFileData fileData, DateTime currentDateTime)
	{
		TimeSpan timeSpan = currentDateTime - fileData.FileDate;
		if (timeSpan.TotalHours < -1.0)
		{
			ULS.SendTraceTag(99546u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "RawEventStoreFileCollection: The data won't be logged. The timestamp {0} refers to a time in the future.", fileData.FileDate);
			return false;
		}
		if (timeSpan.TotalDays > (double)AnalyticsEventStoreConfiguration.EntryValidDayWindow)
		{
			ULS.SendTraceTag(99547u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "RawEventStoreFileCollection: The data won't be logged. The timestamp {0} is too old.", fileData.FileDate);
			return false;
		}
		return true;
	}

	private static RawEventStoreFile GetFile(RawEventStoreFileData fileData, DateTime currentDateTime, RawEventStoreFileConfiguration configData)
	{
		string fileKey2;
		DateTime fileTime;
		bool fileKey = GetFileKey(fileData, currentDateTime, out fileKey2, out fileTime);
		return configData.GetFile(fileKey2, fileData.EventTypeId, fileTime, fileKey);
	}

	private static bool GetFileKey(RawEventStoreFileData fileData, DateTime currentDateTime, out string fileKey, out DateTime fileTime)
	{
		fileKey = fileData.EventTypeId.ToString(CultureInfo.InvariantCulture) + '_';
		bool result = false;
		TimeSpan timeSpan = currentDateTime - fileData.FileDate;
		int num = (int)Math.Floor(timeSpan.TotalHours);
		int minutes = timeSpan.Minutes;
		if (num > 0)
		{
			if (num >= AnalyticsEventStoreConfiguration.HoursToCreateExtensionFile)
			{
				result = true;
				fileTime = fileData.FileDate;
				fileKey = fileKey + fileTime.ToString("yyyyMMddHH", CultureInfo.InvariantCulture) + "e";
			}
			else if (minutes < AnalyticsEventStoreConfiguration.ToleranceWindow)
			{
				fileTime = fileData.FileDate;
				fileKey += fileTime.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
			}
			else
			{
				fileTime = currentDateTime;
				fileKey += fileTime.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
			}
		}
		else
		{
			fileTime = currentDateTime;
			fileKey += fileTime.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
		}
		return result;
	}
}
