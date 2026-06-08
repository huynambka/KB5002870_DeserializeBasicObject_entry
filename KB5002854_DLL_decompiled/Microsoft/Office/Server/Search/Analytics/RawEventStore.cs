using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RawEventStore
{
	internal const string KeyTimestampFormat = "yyyyMMddHH";

	internal const string EventStoreFolderFormat = "yyyyMMdd";

	private readonly SearchServiceApplication m_serviceApplication;

	internal RawEventStore(SearchServiceApplication serviceApplication)
	{
		m_serviceApplication = serviceApplication;
	}

	internal void AddAnalyticsDataBatch(IList<AnalyticsUsageEvent> rawEventsList)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		ULS.SendTraceTag(930496u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "RawEventStore: Start processing received events.");
		SPMonitoredScope val = new SPMonitoredScope("RawEventStore.AddAnalyticsDataBatch");
		try
		{
			if (rawEventsList == null)
			{
				throw new ArgumentNullException("rawEventsList");
			}
			try
			{
				Dictionary<string, RawEventStoreFileData> dictionary = new Dictionary<string, RawEventStoreFileData>();
				foreach (AnalyticsUsageEvent rawEvents in rawEventsList)
				{
					AddEntryToFileData(dictionary, rawEvents);
				}
				RawEventStoreFileCollection.WriteDataIntoFiles(dictionary, m_serviceApplication);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(930497u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The batch couldn't be logged into the raw event store. Exception: {0}", ex.ToString());
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(930498u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "RawEventStore: Finished processing received events.");
	}

	private static void AddEntryToFileData(Dictionary<string, RawEventStoreFileData> fileDataCollection, AnalyticsUsageEvent entry)
	{
		string fileDataKey = GetFileDataKey(entry);
		if (!fileDataCollection.TryGetValue(fileDataKey, out var value))
		{
			value = new RawEventStoreFileData(entry.EventTypeId, entry.TimeStamp, fileDataKey);
			fileDataCollection.Add(fileDataKey, value);
		}
		value.AddEntry(entry);
	}

	private static string GetFileDataKey(AnalyticsUsageEvent entry)
	{
		return entry.EventTypeId.ToString(CultureInfo.InvariantCulture) + '_' + entry.TimeStamp.ToString("yyyyMMddHH", CultureInfo.InvariantCulture);
	}
}
