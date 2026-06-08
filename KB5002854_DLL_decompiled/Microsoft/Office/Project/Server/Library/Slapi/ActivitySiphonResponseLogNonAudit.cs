using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ActivitySiphonResponseLogNonAudit : SPSimpleUsageEvent
{
	internal Guid EventId;

	internal DateTime EventTimestampUtc;

	internal bool Succeeded;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventId", EventId);
			dictionary.Add("EventTimestampUtc", EventTimestampUtc);
			dictionary.Add("Succeeded", Succeeded);
			return dictionary;
		}
	}

	public ActivitySiphonResponseLogNonAudit(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
	{
		EventId = pEventId;
		EventTimestampUtc = pEventTimestampUtc;
		Succeeded = pSucceeded;
	}

	internal ActivitySiphonResponseLogNonAudit()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLogNonAudit", PropertyDictionary);
	}

	public static void WriteLog(Guid pEventId, DateTime pEventTimestampUtc, bool pSucceeded)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventId", pEventId);
		dictionary.Add("EventTimestampUtc", pEventTimestampUtc);
		dictionary.Add("Succeeded", pSucceeded);
		SPSimpleUsageEventLog.WriteLog("ActivitySiphonResponseLogNonAudit", dictionary);
	}
}
