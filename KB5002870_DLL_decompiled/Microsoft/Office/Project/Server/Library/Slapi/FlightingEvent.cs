using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class FlightingEvent : SPSimpleUsageEvent
{
	internal Guid EventId;

	internal DateTime EventTimestampUtc;

	internal string EventType;

	internal string EventVersion;

	internal int EventSerializer;

	internal string FeatureId;

	internal string FlightId;

	internal string EventData;

	internal string EventProperties;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventId", EventId);
			dictionary.Add("EventTimestampUtc", EventTimestampUtc);
			dictionary.Add("EventType", EventType);
			dictionary.Add("EventVersion", EventVersion);
			dictionary.Add("EventSerializer", EventSerializer);
			dictionary.Add("FeatureId", FeatureId);
			dictionary.Add("FlightId", FlightId);
			dictionary.Add("EventData", EventData);
			dictionary.Add("EventProperties", EventProperties);
			return dictionary;
		}
	}

	public FlightingEvent(Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pFeatureId, string pFlightId, string pEventData, string pEventProperties)
	{
		EventId = pEventId;
		EventTimestampUtc = pEventTimestampUtc;
		EventType = pEventType;
		EventVersion = pEventVersion;
		EventSerializer = pEventSerializer;
		FeatureId = pFeatureId;
		FlightId = pFlightId;
		EventData = pEventData;
		EventProperties = pEventProperties;
	}

	internal FlightingEvent()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("FlightingEvent", PropertyDictionary);
	}

	public static void WriteLog(Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pFeatureId, string pFlightId, string pEventData, string pEventProperties)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventId", pEventId);
		dictionary.Add("EventTimestampUtc", pEventTimestampUtc);
		dictionary.Add("EventType", pEventType);
		dictionary.Add("EventVersion", pEventVersion);
		dictionary.Add("EventSerializer", pEventSerializer);
		dictionary.Add("FeatureId", pFeatureId);
		dictionary.Add("FlightId", pFlightId);
		dictionary.Add("EventData", pEventData);
		dictionary.Add("EventProperties", pEventProperties);
		SPSimpleUsageEventLog.WriteLog("FlightingEvent", dictionary);
	}
}
