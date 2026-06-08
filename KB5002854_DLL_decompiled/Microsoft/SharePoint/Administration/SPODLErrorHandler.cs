using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal class SPODLErrorHandler
{
	private const string EVENT_ERROR_LOG_KEY_EVENTID = "EventID";

	private const string EVENT_ERROR_LOG_KEY_CREATEDTIME = "CreatedTime";

	private string eventApplicationName;

	private DateTime logStartCaptureTime;

	private List<Dictionary<string, object>> errorODLEventLogs;

	private HashSet<int> whiteListEventIds;

	internal SPODLErrorHandler(string eventApplicationName)
	{
		this.eventApplicationName = eventApplicationName;
		logStartCaptureTime = DateTime.UtcNow;
		errorODLEventLogs = new List<Dictionary<string, object>>();
		whiteListEventIds = null;
	}

	internal bool ReadAndHandleErrorLogs(DateTime logStartCaptureTime)
	{
		SetLogStartCaptureTime(logStartCaptureTime);
		ClearAllErrorLogsCache();
		bool flag = true;
		if (!ReadLogsFromEventViewer(new List<EventLevel>
		{
			EventLevel.Critical,
			EventLevel.Error
		}, logStartCaptureTime))
		{
			ULS.SendTraceTag(20800469u, ULSCat.msoulscat_WSS_ODL, ULSTraceLevel.High, "Failed to read error logs from Event Viewer.");
			return false;
		}
		return true;
	}

	internal bool ReadLogsFromEventViewer(params object[] arguments)
	{
		List<string> list = new List<string>();
		foreach (object obj in arguments)
		{
			if (obj.GetType().IsAssignableFrom(typeof(EventLevel)))
			{
				list.Add($"(Level={(int)obj})");
			}
			else if (obj.GetType().IsAssignableFrom(typeof(List<EventLevel>)))
			{
				List<EventLevel> list2 = (List<EventLevel>)obj;
				List<string> levels = new List<string>();
				list2.ForEach(delegate(EventLevel x)
				{
					levels.Add($"Level={(int)x}");
				});
				list.Add("(" + string.Join(" or ", levels.ToArray()) + ")");
			}
			else if (obj.GetType().IsAssignableFrom(typeof(int)))
			{
				list.Add($"(EventID={(int)obj})");
			}
			else if (obj.GetType().IsAssignableFrom(typeof(List<int>)))
			{
				List<int> list3 = (List<int>)obj;
				List<string> ids = new List<string>();
				list3.ForEach(delegate(int x)
				{
					ids.Add($"EventID={x}");
				});
				list.Add("(" + string.Join(" or ", ids.ToArray()) + ")");
			}
			else
			{
				if (!obj.GetType().IsAssignableFrom(typeof(DateTime)))
				{
					throw new ArgumentException("Invalid argument type: " + obj.GetType().FullName);
				}
				list.Add(string.Format("(TimeCreated/@SystemTime>='{0}')", ((DateTime)obj).ToString("o")));
			}
		}
		string query = string.Format("*[System[{0}]]", string.Join(" and ", list.ToArray()));
		EventLogQuery eventQuery = new EventLogQuery(eventApplicationName, PathType.LogName, query);
		try
		{
			using EventLogReader eventLogReader = new EventLogReader(eventQuery);
			for (EventRecord eventRecord = eventLogReader.ReadEvent(); eventRecord != null; eventRecord = eventLogReader.ReadEvent())
			{
				try
				{
					if (!IsInWhiteList(eventRecord.Id))
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary["EventID"] = eventRecord.Id.ToString();
						dictionary["CreatedTime"] = eventRecord.TimeCreated.Value.ToUniversalTime().ToString("o");
						errorODLEventLogs.Add(dictionary);
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20800471u, ULSCat.msoulscat_WSS_ODL, ex, "Unexpected exception when parse XML strings of event viewer logs.");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(20800470u, ULSCat.msoulscat_WSS_ODL, ex2, "Unexpected exception when query error logs from Event Viewer.");
			return false;
		}
		return true;
	}

	internal List<Dictionary<string, object>> GetODLUploaderErrors()
	{
		return errorODLEventLogs;
	}

	internal void SetLogStartCaptureTime(DateTime logStartCaptureTime)
	{
		this.logStartCaptureTime = logStartCaptureTime;
	}

	internal DateTime GetLastLogCreatedTime()
	{
		int count = errorODLEventLogs.Count;
		DateTime result = DateTime.UtcNow;
		if (count > 0)
		{
			Dictionary<string, object> dictionary = errorODLEventLogs[count - 1];
			if (dictionary.ContainsKey("CreatedTime"))
			{
				DateTime.TryParse((string)dictionary["CreatedTime"], out result);
				result = result.ToUniversalTime();
			}
		}
		return result;
	}

	internal void ClearAllErrorLogsCache()
	{
		errorODLEventLogs.Clear();
	}

	private bool IsInWhiteList(int eventId)
	{
		if (whiteListEventIds != null)
		{
			return whiteListEventIds.Contains(eventId);
		}
		whiteListEventIds = new HashSet<int>();
		whiteListEventIds.Add(8004);
		whiteListEventIds.Add(8600);
		whiteListEventIds.Add(8602);
		whiteListEventIds.Add(8603);
		whiteListEventIds.Add(8606);
		whiteListEventIds.Add(8608);
		whiteListEventIds.Add(8610);
		whiteListEventIds.Add(8612);
		whiteListEventIds.Add(8614);
		whiteListEventIds.Add(8620);
		whiteListEventIds.Add(8621);
		whiteListEventIds.Add(8624);
		whiteListEventIds.Add(8626);
		whiteListEventIds.Add(8628);
		whiteListEventIds.Add(8629);
		whiteListEventIds.Add(8628);
		whiteListEventIds.Add(8631);
		whiteListEventIds.Add(8634);
		whiteListEventIds.Add(8635);
		whiteListEventIds.Add(8636);
		return whiteListEventIds.Contains(eventId);
	}
}
