using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TenantLevelReportingHistogramStatistic : SPSimpleUsageEvent
{
	internal string Name;

	internal string TenantId;

	internal string Bucket;

	internal double Value;

	internal DateTime LoggerRunTime;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Name", Name);
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("Bucket", Bucket);
			dictionary.Add("Value", Value);
			dictionary.Add("LoggerRunTime", LoggerRunTime);
			return dictionary;
		}
	}

	public TenantLevelReportingHistogramStatistic(string pName, string pTenantId, string pBucket, double pValue, DateTime pLoggerRunTime)
	{
		Name = pName;
		TenantId = pTenantId;
		Bucket = pBucket;
		Value = pValue;
		LoggerRunTime = pLoggerRunTime;
	}

	internal TenantLevelReportingHistogramStatistic()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TenantLevelReportingHistogramStatistic", PropertyDictionary);
	}

	public static void WriteLog(string pName, string pTenantId, string pBucket, double pValue, DateTime pLoggerRunTime)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Name", pName);
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("Bucket", pBucket);
		dictionary.Add("Value", pValue);
		dictionary.Add("LoggerRunTime", pLoggerRunTime);
		SPSimpleUsageEventLog.WriteLog("TenantLevelReportingHistogramStatistic", dictionary);
	}
}
