using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsEventStore
{
	private const int ReturnAllEventTypes = -1;

	private SearchServiceApplication m_serviceApplication;

	public AnalyticsEventStore(SearchServiceApplication serviceApplication)
	{
		if ((SPPersistedObject)(object)serviceApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("serviceApplication");
		}
		m_serviceApplication = serviceApplication;
	}

	public List<string> GetFileList(int eventTypeId, DateTime startTime, DateTime endTime)
	{
		if (eventTypeId < 0 && eventTypeId != -1)
		{
			throw new ArgumentException("eventTypeId");
		}
		if (startTime > endTime)
		{
			throw new ArgumentOutOfRangeException("startTime");
		}
		ULS.SendTraceTag(1708487u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore.GetFileList: eventTypeId = {0}, startTime = {1}, endTime = {2}.", eventTypeId.ToString(CultureInfo.InvariantCulture), startTime.ToString(CultureInfo.InvariantCulture), endTime.ToString(CultureInfo.InvariantCulture));
		RawEventStoreFileConfiguration local = RawEventStoreFileConfiguration.GetLocal(m_serviceApplication);
		RawEventStoreLocationCollection locationCollection = local.LocationCollection;
		int num = (int)(endTime - startTime).TotalHours;
		List<string> list = new List<string>();
		DateTime time = startTime;
		for (int num2 = num; num2 >= 0; num2--)
		{
			GetFiles(eventTypeId, time, list, locationCollection);
			time = time.AddHours(1.0);
		}
		return list;
	}

	public List<string> GetFileList(DateTime startTime, DateTime endTime)
	{
		return GetFileList(-1, startTime, endTime);
	}

	private static void GetFiles(int eventTypeId, DateTime time, List<string> fileList, RawEventStoreLocationCollection locationCollection)
	{
		ULS.SendTraceTag(1708488u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore.GetFiles begin: eventTypeId = {0}, time = {1}.", eventTypeId.ToString(CultureInfo.InvariantCulture), time.ToString(CultureInfo.InvariantCulture));
		string path = time.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((eventTypeId == -1) ? "*" : eventTypeId.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("_");
		stringBuilder.Append(time.ToString("yyyyMMddHH", CultureInfo.InvariantCulture));
		stringBuilder.Append("*");
		string text = stringBuilder.ToString();
		string searchPattern = text + ".ext";
		string searchPattern2 = text + ".log";
		foreach (RawEventStoreLocation item in locationCollection)
		{
			string path2 = Path.Combine(item.UncPath, path);
			DirectoryInfo directoryInfo = new DirectoryInfo(path2);
			if (directoryInfo.Exists)
			{
				AddFilesToList(directoryInfo.GetFiles(searchPattern2, SearchOption.TopDirectoryOnly), fileList);
				AddFilesToList(directoryInfo.GetFiles(searchPattern, SearchOption.TopDirectoryOnly), fileList);
			}
		}
	}

	private static void AddFilesToList(FileInfo[] fileInfoArray, List<string> fileList)
	{
		for (int i = 0; i < fileInfoArray.Length; i++)
		{
			if (fileInfoArray[i].Length > 0)
			{
				if (fileInfoArray[i].IsReadOnly)
				{
					fileList.Add(fileInfoArray[i].FullName);
					ULS.SendTraceTag(1708489u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore.AddFilesToList file added: {0}.", fileInfoArray[i].FullName);
				}
				else
				{
					ULS.SendTraceTag(1708490u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "AnalyticsEventStore.AddFilesToList file rejected (not readOnly): {0}.", fileInfoArray[i].FullName);
				}
			}
		}
	}
}
