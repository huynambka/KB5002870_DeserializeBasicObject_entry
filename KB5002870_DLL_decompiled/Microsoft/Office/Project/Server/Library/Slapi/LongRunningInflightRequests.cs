using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class LongRunningInflightRequests : SPSimpleUsageEvent
{
	internal string AppPool;

	internal long TimeElapsed;

	internal string Host;

	internal string Url;

	internal string Verb;

	internal Guid RequestCorrelationId;

	internal long Duration;

	internal long CPUDuration;

	internal long IISLatency;

	internal long ManagedMemoryBytes;

	internal long LOH;

	internal int QueryCount;

	internal long QueryDurationSum;

	internal int ServiceCallCount;

	internal long ServiceCallDurationSum;

	internal string IISModule;

	internal long TimeInModule;

	internal string RequestId;

	internal DateTime RequestStartTimeUTC;

	internal DateTime CBLogTimeUTC;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("AppPool", AppPool);
			dictionary.Add("TimeElapsed", TimeElapsed);
			dictionary.Add("Host", Host);
			dictionary.Add("Url", Url);
			dictionary.Add("Verb", Verb);
			dictionary.Add("RequestCorrelationId", RequestCorrelationId);
			dictionary.Add("Duration", Duration);
			dictionary.Add("CPUDuration", CPUDuration);
			dictionary.Add("IISLatency", IISLatency);
			dictionary.Add("ManagedMemoryBytes", ManagedMemoryBytes);
			dictionary.Add("LOH", LOH);
			dictionary.Add("QueryCount", QueryCount);
			dictionary.Add("QueryDurationSum", QueryDurationSum);
			dictionary.Add("ServiceCallCount", ServiceCallCount);
			dictionary.Add("ServiceCallDurationSum", ServiceCallDurationSum);
			dictionary.Add("IISModule", IISModule);
			dictionary.Add("TimeInModule", TimeInModule);
			dictionary.Add("RequestId", RequestId);
			dictionary.Add("RequestStartTimeUTC", RequestStartTimeUTC);
			dictionary.Add("CBLogTimeUTC", CBLogTimeUTC);
			return dictionary;
		}
	}

	public LongRunningInflightRequests(string pAppPool, long pTimeElapsed, string pHost, string pUrl, string pVerb, Guid pRequestCorrelationId, long pDuration, long pCPUDuration, long pIISLatency, long pManagedMemoryBytes, long pLOH, int pQueryCount, long pQueryDurationSum, int pServiceCallCount, long pServiceCallDurationSum, string pIISModule, long pTimeInModule, string pRequestId, DateTime pRequestStartTimeUTC, DateTime pCBLogTimeUTC)
	{
		AppPool = pAppPool;
		TimeElapsed = pTimeElapsed;
		Host = pHost;
		Url = pUrl;
		Verb = pVerb;
		RequestCorrelationId = pRequestCorrelationId;
		Duration = pDuration;
		CPUDuration = pCPUDuration;
		IISLatency = pIISLatency;
		ManagedMemoryBytes = pManagedMemoryBytes;
		LOH = pLOH;
		QueryCount = pQueryCount;
		QueryDurationSum = pQueryDurationSum;
		ServiceCallCount = pServiceCallCount;
		ServiceCallDurationSum = pServiceCallDurationSum;
		IISModule = pIISModule;
		TimeInModule = pTimeInModule;
		RequestId = pRequestId;
		RequestStartTimeUTC = pRequestStartTimeUTC;
		CBLogTimeUTC = pCBLogTimeUTC;
	}

	internal LongRunningInflightRequests()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("LongRunningInflightRequests", PropertyDictionary);
	}

	public static void WriteLog(string pAppPool, long pTimeElapsed, string pHost, string pUrl, string pVerb, Guid pRequestCorrelationId, long pDuration, long pCPUDuration, long pIISLatency, long pManagedMemoryBytes, long pLOH, int pQueryCount, long pQueryDurationSum, int pServiceCallCount, long pServiceCallDurationSum, string pIISModule, long pTimeInModule, string pRequestId, DateTime pRequestStartTimeUTC, DateTime pCBLogTimeUTC)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AppPool", pAppPool);
		dictionary.Add("TimeElapsed", pTimeElapsed);
		dictionary.Add("Host", pHost);
		dictionary.Add("Url", pUrl);
		dictionary.Add("Verb", pVerb);
		dictionary.Add("RequestCorrelationId", pRequestCorrelationId);
		dictionary.Add("Duration", pDuration);
		dictionary.Add("CPUDuration", pCPUDuration);
		dictionary.Add("IISLatency", pIISLatency);
		dictionary.Add("ManagedMemoryBytes", pManagedMemoryBytes);
		dictionary.Add("LOH", pLOH);
		dictionary.Add("QueryCount", pQueryCount);
		dictionary.Add("QueryDurationSum", pQueryDurationSum);
		dictionary.Add("ServiceCallCount", pServiceCallCount);
		dictionary.Add("ServiceCallDurationSum", pServiceCallDurationSum);
		dictionary.Add("IISModule", pIISModule);
		dictionary.Add("TimeInModule", pTimeInModule);
		dictionary.Add("RequestId", pRequestId);
		dictionary.Add("RequestStartTimeUTC", pRequestStartTimeUTC);
		dictionary.Add("CBLogTimeUTC", pCBLogTimeUTC);
		SPSimpleUsageEventLog.WriteLog("LongRunningInflightRequests", dictionary);
	}
}
