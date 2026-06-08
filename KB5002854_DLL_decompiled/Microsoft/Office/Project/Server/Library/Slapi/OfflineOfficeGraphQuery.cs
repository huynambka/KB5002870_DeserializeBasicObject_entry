using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class OfflineOfficeGraphQuery : SPSimpleUsageEvent
{
	internal long UserId;

	internal DateTime QueryTime;

	internal string QueryId;

	internal Guid TenantId;

	internal string QueryString;

	internal string ClientType;

	internal string SourcePageName;

	internal string ImpressionElement;

	internal DateTime AggregationTime;

	internal Guid ModelId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UserId", UserId);
			dictionary.Add("QueryTime", QueryTime);
			dictionary.Add("QueryId", QueryId);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("QueryString", QueryString);
			dictionary.Add("ClientType", ClientType);
			dictionary.Add("SourcePageName", SourcePageName);
			dictionary.Add("ImpressionElement", ImpressionElement);
			dictionary.Add("AggregationTime", AggregationTime);
			dictionary.Add("ModelId", ModelId);
			return dictionary;
		}
	}

	public OfflineOfficeGraphQuery(long pUserId, DateTime pQueryTime, string pQueryId, Guid pTenantId, string pQueryString, string pClientType, string pSourcePageName, string pImpressionElement, DateTime pAggregationTime, Guid pModelId)
	{
		UserId = pUserId;
		QueryTime = pQueryTime;
		QueryId = pQueryId;
		TenantId = pTenantId;
		QueryString = pQueryString;
		ClientType = pClientType;
		SourcePageName = pSourcePageName;
		ImpressionElement = pImpressionElement;
		AggregationTime = pAggregationTime;
		ModelId = pModelId;
	}

	internal OfflineOfficeGraphQuery()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphQuery", PropertyDictionary);
	}

	public static void WriteLog(long pUserId, DateTime pQueryTime, string pQueryId, Guid pTenantId, string pQueryString, string pClientType, string pSourcePageName, string pImpressionElement, DateTime pAggregationTime, Guid pModelId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UserId", pUserId);
		dictionary.Add("QueryTime", pQueryTime);
		dictionary.Add("QueryId", pQueryId);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("QueryString", pQueryString);
		dictionary.Add("ClientType", pClientType);
		dictionary.Add("SourcePageName", pSourcePageName);
		dictionary.Add("ImpressionElement", pImpressionElement);
		dictionary.Add("AggregationTime", pAggregationTime);
		dictionary.Add("ModelId", pModelId);
		SPSimpleUsageEventLog.WriteLog("OfflineOfficeGraphQuery", dictionary);
	}
}
