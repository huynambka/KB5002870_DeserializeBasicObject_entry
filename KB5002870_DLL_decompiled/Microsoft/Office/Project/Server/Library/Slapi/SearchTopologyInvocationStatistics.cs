using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SearchTopologyInvocationStatistics : SPSimpleUsageEvent
{
	internal DateTime CounterResetTime;

	internal string NodeName;

	internal string EndpointId;

	internal int InvocationCount;

	internal long MinExecutionMilliseconds;

	internal long MaxExecutionMilliseconds;

	internal double AvgExecutionMilliseconds;

	internal double AvgNetworkMilliseconds;

	internal long MinTxDataSize;

	internal long MaxTxDataSize;

	internal double AvgTxDataSize;

	internal long AggregateTxDataSize;

	internal long MinRxDataSize;

	internal long MaxRxDataSize;

	internal double AvgRxDataSize;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CounterResetTime", CounterResetTime);
			dictionary.Add("NodeName", NodeName);
			dictionary.Add("EndpointId", EndpointId);
			dictionary.Add("InvocationCount", InvocationCount);
			dictionary.Add("MinExecutionMilliseconds", MinExecutionMilliseconds);
			dictionary.Add("MaxExecutionMilliseconds", MaxExecutionMilliseconds);
			dictionary.Add("AvgExecutionMilliseconds", AvgExecutionMilliseconds);
			dictionary.Add("AvgNetworkMilliseconds", AvgNetworkMilliseconds);
			dictionary.Add("MinTxDataSize", MinTxDataSize);
			dictionary.Add("MaxTxDataSize", MaxTxDataSize);
			dictionary.Add("AvgTxDataSize", AvgTxDataSize);
			dictionary.Add("AggregateTxDataSize", AggregateTxDataSize);
			dictionary.Add("MinRxDataSize", MinRxDataSize);
			dictionary.Add("MaxRxDataSize", MaxRxDataSize);
			dictionary.Add("AvgRxDataSize", AvgRxDataSize);
			return dictionary;
		}
	}

	public SearchTopologyInvocationStatistics(DateTime pCounterResetTime, string pNodeName, string pEndpointId, int pInvocationCount, long pMinExecutionMilliseconds, long pMaxExecutionMilliseconds, double pAvgExecutionMilliseconds, double pAvgNetworkMilliseconds, long pMinTxDataSize, long pMaxTxDataSize, double pAvgTxDataSize, long pAggregateTxDataSize, long pMinRxDataSize, long pMaxRxDataSize, double pAvgRxDataSize)
	{
		CounterResetTime = pCounterResetTime;
		NodeName = pNodeName;
		EndpointId = pEndpointId;
		InvocationCount = pInvocationCount;
		MinExecutionMilliseconds = pMinExecutionMilliseconds;
		MaxExecutionMilliseconds = pMaxExecutionMilliseconds;
		AvgExecutionMilliseconds = pAvgExecutionMilliseconds;
		AvgNetworkMilliseconds = pAvgNetworkMilliseconds;
		MinTxDataSize = pMinTxDataSize;
		MaxTxDataSize = pMaxTxDataSize;
		AvgTxDataSize = pAvgTxDataSize;
		AggregateTxDataSize = pAggregateTxDataSize;
		MinRxDataSize = pMinRxDataSize;
		MaxRxDataSize = pMaxRxDataSize;
		AvgRxDataSize = pAvgRxDataSize;
	}

	internal SearchTopologyInvocationStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SearchTopologyInvocationStatistics", PropertyDictionary);
	}

	public static void WriteLog(DateTime pCounterResetTime, string pNodeName, string pEndpointId, int pInvocationCount, long pMinExecutionMilliseconds, long pMaxExecutionMilliseconds, double pAvgExecutionMilliseconds, double pAvgNetworkMilliseconds, long pMinTxDataSize, long pMaxTxDataSize, double pAvgTxDataSize, long pAggregateTxDataSize, long pMinRxDataSize, long pMaxRxDataSize, double pAvgRxDataSize)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CounterResetTime", pCounterResetTime);
		dictionary.Add("NodeName", pNodeName);
		dictionary.Add("EndpointId", pEndpointId);
		dictionary.Add("InvocationCount", pInvocationCount);
		dictionary.Add("MinExecutionMilliseconds", pMinExecutionMilliseconds);
		dictionary.Add("MaxExecutionMilliseconds", pMaxExecutionMilliseconds);
		dictionary.Add("AvgExecutionMilliseconds", pAvgExecutionMilliseconds);
		dictionary.Add("AvgNetworkMilliseconds", pAvgNetworkMilliseconds);
		dictionary.Add("MinTxDataSize", pMinTxDataSize);
		dictionary.Add("MaxTxDataSize", pMaxTxDataSize);
		dictionary.Add("AvgTxDataSize", pAvgTxDataSize);
		dictionary.Add("AggregateTxDataSize", pAggregateTxDataSize);
		dictionary.Add("MinRxDataSize", pMinRxDataSize);
		dictionary.Add("MaxRxDataSize", pMaxRxDataSize);
		dictionary.Add("AvgRxDataSize", pAvgRxDataSize);
		SPSimpleUsageEventLog.WriteLog("SearchTopologyInvocationStatistics", dictionary);
	}
}
