using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class NTEventLogEntry : SPSimpleUsageEvent
{
	internal DateTime EventLogTimestamp;

	internal string MachineName;

	internal bool LogType;

	internal int Severity;

	internal string Source;

	internal long Event;

	internal string Category;

	internal string Description;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventLogTimestamp", EventLogTimestamp);
			dictionary.Add("MachineName", MachineName);
			dictionary.Add("LogType", LogType);
			dictionary.Add("Severity", Severity);
			dictionary.Add("Source", Source);
			dictionary.Add("Event", Event);
			dictionary.Add("Category", Category);
			dictionary.Add("Description", Description);
			return dictionary;
		}
	}

	public NTEventLogEntry(DateTime pEventLogTimestamp, string pMachineName, bool pLogType, int pSeverity, string pSource, long pEvent, string pCategory, string pDescription)
	{
		EventLogTimestamp = pEventLogTimestamp;
		MachineName = pMachineName;
		LogType = pLogType;
		Severity = pSeverity;
		Source = pSource;
		Event = pEvent;
		Category = pCategory;
		Description = pDescription;
	}

	internal NTEventLogEntry()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("NTEventLogEntry", PropertyDictionary);
	}

	public static void WriteLog(DateTime pEventLogTimestamp, string pMachineName, bool pLogType, int pSeverity, string pSource, long pEvent, string pCategory, string pDescription)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventLogTimestamp", pEventLogTimestamp);
		dictionary.Add("MachineName", pMachineName);
		dictionary.Add("LogType", pLogType);
		dictionary.Add("Severity", pSeverity);
		dictionary.Add("Source", pSource);
		dictionary.Add("Event", pEvent);
		dictionary.Add("Category", pCategory);
		dictionary.Add("Description", pDescription);
		SPSimpleUsageEventLog.WriteLog("NTEventLogEntry", dictionary);
	}
}
