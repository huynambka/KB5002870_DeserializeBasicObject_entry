using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SPUnifiedAuditEntry : SPSimpleUsageEvent
{
	internal string OrgId;

	internal string Workload;

	internal string Operation;

	internal string UserKey;

	internal string SerializedData;

	internal Guid EventId;

	internal DateTime EventTimestampUtc;

	internal string EventType;

	internal string EventVersion;

	internal int EventSerializer;

	internal string EventData;

	internal string EventProperties;

	internal long SequenceNumber;

	internal string ProcessAuditingIdentity;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("OrgId", OrgId);
			dictionary.Add("Workload", Workload);
			dictionary.Add("Operation", Operation);
			dictionary.Add("UserKey", UserKey);
			dictionary.Add("SerializedData", SerializedData);
			dictionary.Add("EventId", EventId);
			dictionary.Add("EventTimestampUtc", EventTimestampUtc);
			dictionary.Add("EventType", EventType);
			dictionary.Add("EventVersion", EventVersion);
			dictionary.Add("EventSerializer", EventSerializer);
			dictionary.Add("EventData", EventData);
			dictionary.Add("EventProperties", EventProperties);
			dictionary.Add("SequenceNumber", SequenceNumber);
			dictionary.Add("ProcessAuditingIdentity", ProcessAuditingIdentity);
			return dictionary;
		}
	}

	public SPUnifiedAuditEntry(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties, long pSequenceNumber, string pProcessAuditingIdentity)
	{
		OrgId = pOrgId;
		Workload = pWorkload;
		Operation = pOperation;
		UserKey = pUserKey;
		SerializedData = pSerializedData;
		EventId = pEventId;
		EventTimestampUtc = pEventTimestampUtc;
		EventType = pEventType;
		EventVersion = pEventVersion;
		EventSerializer = pEventSerializer;
		EventData = pEventData;
		EventProperties = pEventProperties;
		SequenceNumber = pSequenceNumber;
		ProcessAuditingIdentity = pProcessAuditingIdentity;
	}

	internal SPUnifiedAuditEntry()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntry", PropertyDictionary);
	}

	public static void WriteLog(string pOrgId, string pWorkload, string pOperation, string pUserKey, string pSerializedData, Guid pEventId, DateTime pEventTimestampUtc, string pEventType, string pEventVersion, int pEventSerializer, string pEventData, string pEventProperties, long pSequenceNumber, string pProcessAuditingIdentity)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("OrgId", pOrgId);
		dictionary.Add("Workload", pWorkload);
		dictionary.Add("Operation", pOperation);
		dictionary.Add("UserKey", pUserKey);
		dictionary.Add("SerializedData", pSerializedData);
		dictionary.Add("EventId", pEventId);
		dictionary.Add("EventTimestampUtc", pEventTimestampUtc);
		dictionary.Add("EventType", pEventType);
		dictionary.Add("EventVersion", pEventVersion);
		dictionary.Add("EventSerializer", pEventSerializer);
		dictionary.Add("EventData", pEventData);
		dictionary.Add("EventProperties", pEventProperties);
		dictionary.Add("SequenceNumber", pSequenceNumber);
		dictionary.Add("ProcessAuditingIdentity", pProcessAuditingIdentity);
		SPSimpleUsageEventLog.WriteLog("SPUnifiedAuditEntry", dictionary);
	}
}
