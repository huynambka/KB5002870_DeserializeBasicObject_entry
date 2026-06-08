using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SCInsightsSharePointLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal string DataType;

	internal long Data;

	internal long TotalSize;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("DataType", DataType);
			dictionary.Add("Data", Data);
			dictionary.Add("TotalSize", TotalSize);
			return dictionary;
		}
	}

	public SCInsightsSharePointLog(Guid pTenantId, string pDataType, long pData, long pTotalSize)
	{
		TenantId = pTenantId;
		DataType = pDataType;
		Data = pData;
		TotalSize = pTotalSize;
	}

	internal SCInsightsSharePointLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SCInsightsSharePointLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, string pDataType, long pData, long pTotalSize)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("DataType", pDataType);
		dictionary.Add("Data", pData);
		dictionary.Add("TotalSize", pTotalSize);
		SPSimpleUsageEventLog.WriteLog("SCInsightsSharePointLog", dictionary);
	}
}
