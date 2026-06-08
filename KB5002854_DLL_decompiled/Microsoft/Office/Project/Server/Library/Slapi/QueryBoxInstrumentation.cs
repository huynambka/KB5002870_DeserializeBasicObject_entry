using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class QueryBoxInstrumentation : SPSimpleUsageEvent
{
	internal string ClientType;

	internal string EncodedData;

	internal Guid QueryId;

	internal string JsonData;

	internal int ServerElapsedMillis;

	internal Guid SessionId;

	internal double SessionTime;

	internal string TypeName;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ClientType", ClientType);
			dictionary.Add("EncodedData", EncodedData);
			dictionary.Add("QueryId", QueryId);
			dictionary.Add("JsonData", JsonData);
			dictionary.Add("ServerElapsedMillis", ServerElapsedMillis);
			dictionary.Add("SessionId", SessionId);
			dictionary.Add("SessionTime", SessionTime);
			dictionary.Add("TypeName", TypeName);
			return dictionary;
		}
	}

	public QueryBoxInstrumentation(string pClientType, string pEncodedData, Guid pQueryId, string pJsonData, int pServerElapsedMillis, Guid pSessionId, double pSessionTime, string pTypeName)
	{
		ClientType = pClientType;
		EncodedData = pEncodedData;
		QueryId = pQueryId;
		JsonData = pJsonData;
		ServerElapsedMillis = pServerElapsedMillis;
		SessionId = pSessionId;
		SessionTime = pSessionTime;
		TypeName = pTypeName;
	}

	internal QueryBoxInstrumentation()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryBoxInstrumentation", PropertyDictionary);
	}

	public static void WriteLog(string pClientType, string pEncodedData, Guid pQueryId, string pJsonData, int pServerElapsedMillis, Guid pSessionId, double pSessionTime, string pTypeName)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ClientType", pClientType);
		dictionary.Add("EncodedData", pEncodedData);
		dictionary.Add("QueryId", pQueryId);
		dictionary.Add("JsonData", pJsonData);
		dictionary.Add("ServerElapsedMillis", pServerElapsedMillis);
		dictionary.Add("SessionId", pSessionId);
		dictionary.Add("SessionTime", pSessionTime);
		dictionary.Add("TypeName", pTypeName);
		SPSimpleUsageEventLog.WriteLog("QueryBoxInstrumentation", dictionary);
	}
}
