using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TenantLevelReportingStatistic : SPSimpleUsageEvent
{
	internal string Name;

	internal string TenantId;

	internal double Value;

	internal DateTime LoggerRunTime;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Name", Name);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("Value", Value);
			dictionary.Add("LoggerRunTime", LoggerRunTime);
			return dictionary;
		}
	}

	public TenantLevelReportingStatistic(string pName, string pTenantId, double pValue, DateTime pLoggerRunTime)
	{
		Name = pName;
		TenantId = pTenantId;
		Value = pValue;
		LoggerRunTime = pLoggerRunTime;
	}

	internal TenantLevelReportingStatistic()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantLevelReportingStatistic", PropertyDictionary);
	}

	public static void WriteLog(string pName, string pTenantId, double pValue, DateTime pLoggerRunTime)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Name", pName);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("Value", pValue);
		dictionary.Add("LoggerRunTime", pLoggerRunTime);
		SPSimpleUsageEventLog.WriteLog("TenantLevelReportingStatistic", dictionary);
	}
}
