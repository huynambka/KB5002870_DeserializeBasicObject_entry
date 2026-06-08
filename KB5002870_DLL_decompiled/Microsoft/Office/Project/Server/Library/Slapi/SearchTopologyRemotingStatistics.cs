using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SearchTopologyRemotingStatistics : SPSimpleUsageEvent
{
	internal DateTime CounterResetTime;

	internal string NodeName;

	internal long ConnectionRetries;

	internal long ConnectionTimeouts;

	internal long EndpointRetries;

	internal long StaleServiceReferenceExceptions;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CounterResetTime", CounterResetTime);
			dictionary.Add("NodeName", NodeName);
			dictionary.Add("ConnectionRetries", ConnectionRetries);
			dictionary.Add("ConnectionTimeouts", ConnectionTimeouts);
			dictionary.Add("EndpointRetries", EndpointRetries);
			dictionary.Add("StaleServiceReferenceExceptions", StaleServiceReferenceExceptions);
			return dictionary;
		}
	}

	public SearchTopologyRemotingStatistics(DateTime pCounterResetTime, string pNodeName, long pConnectionRetries, long pConnectionTimeouts, long pEndpointRetries, long pStaleServiceReferenceExceptions)
	{
		CounterResetTime = pCounterResetTime;
		NodeName = pNodeName;
		ConnectionRetries = pConnectionRetries;
		ConnectionTimeouts = pConnectionTimeouts;
		EndpointRetries = pEndpointRetries;
		StaleServiceReferenceExceptions = pStaleServiceReferenceExceptions;
	}

	internal SearchTopologyRemotingStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SearchTopologyRemotingStatistics", PropertyDictionary);
	}

	public static void WriteLog(DateTime pCounterResetTime, string pNodeName, long pConnectionRetries, long pConnectionTimeouts, long pEndpointRetries, long pStaleServiceReferenceExceptions)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CounterResetTime", pCounterResetTime);
		dictionary.Add("NodeName", pNodeName);
		dictionary.Add("ConnectionRetries", pConnectionRetries);
		dictionary.Add("ConnectionTimeouts", pConnectionTimeouts);
		dictionary.Add("EndpointRetries", pEndpointRetries);
		dictionary.Add("StaleServiceReferenceExceptions", pStaleServiceReferenceExceptions);
		SPSimpleUsageEventLog.WriteLog("SearchTopologyRemotingStatistics", dictionary);
	}
}
