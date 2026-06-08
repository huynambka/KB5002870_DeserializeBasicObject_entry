using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class AverageResourceUtilizationLog : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal string SPROCName;

	internal string QueryHash;

	internal string SQLQueryText;

	internal long IntervalId;

	internal long PlanId;

	internal long QueryId;

	internal DateTime QueryStartTime;

	internal DateTime QueryEndTime;

	internal double AverageLogBytesUsed;

	internal double AverageNumPhysicalIOReads;

	internal double AverageQueryMaxUsedMemory;

	internal double AverageLogicalIOReads;

	internal double AverageDuration;

	internal long CountofCompiles;

	internal long CountofExecutions;

	internal double AverageCompileDuration;

	internal double AverageCPUUsage;

	internal double AverageLogicalWrites;

	internal double AverageTempDBSpaceUsed;

	internal double AverageRowCount;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("SPROCName", SPROCName);
			dictionary.Add("QueryHash", QueryHash);
			dictionary.Add("SQLQueryText", SQLQueryText);
			dictionary.Add("IntervalId", IntervalId);
			dictionary.Add("PlanId", PlanId);
			dictionary.Add("QueryId", QueryId);
			dictionary.Add("QueryStartTime", QueryStartTime);
			dictionary.Add("QueryEndTime", QueryEndTime);
			dictionary.Add("AverageLogBytesUsed", AverageLogBytesUsed);
			dictionary.Add("AverageNumPhysicalIOReads", AverageNumPhysicalIOReads);
			dictionary.Add("AverageQueryMaxUsedMemory", AverageQueryMaxUsedMemory);
			dictionary.Add("AverageLogicalIOReads", AverageLogicalIOReads);
			dictionary.Add("AverageDuration", AverageDuration);
			dictionary.Add("CountofCompiles", CountofCompiles);
			dictionary.Add("CountofExecutions", CountofExecutions);
			dictionary.Add("AverageCompileDuration", AverageCompileDuration);
			dictionary.Add("AverageCPUUsage", AverageCPUUsage);
			dictionary.Add("AverageLogicalWrites", AverageLogicalWrites);
			dictionary.Add("AverageTempDBSpaceUsed", AverageTempDBSpaceUsed);
			dictionary.Add("AverageRowCount", AverageRowCount);
			return dictionary;
		}
	}

	public AverageResourceUtilizationLog(string pServerName, string pDatabaseName, string pSPROCName, string pQueryHash, string pSQLQueryText, long pIntervalId, long pPlanId, long pQueryId, DateTime pQueryStartTime, DateTime pQueryEndTime, double pAverageLogBytesUsed, double pAverageNumPhysicalIOReads, double pAverageQueryMaxUsedMemory, double pAverageLogicalIOReads, double pAverageDuration, long pCountofCompiles, long pCountofExecutions, double pAverageCompileDuration, double pAverageCPUUsage, double pAverageLogicalWrites, double pAverageTempDBSpaceUsed, double pAverageRowCount)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		SPROCName = pSPROCName;
		QueryHash = pQueryHash;
		SQLQueryText = pSQLQueryText;
		IntervalId = pIntervalId;
		PlanId = pPlanId;
		QueryId = pQueryId;
		QueryStartTime = pQueryStartTime;
		QueryEndTime = pQueryEndTime;
		AverageLogBytesUsed = pAverageLogBytesUsed;
		AverageNumPhysicalIOReads = pAverageNumPhysicalIOReads;
		AverageQueryMaxUsedMemory = pAverageQueryMaxUsedMemory;
		AverageLogicalIOReads = pAverageLogicalIOReads;
		AverageDuration = pAverageDuration;
		CountofCompiles = pCountofCompiles;
		CountofExecutions = pCountofExecutions;
		AverageCompileDuration = pAverageCompileDuration;
		AverageCPUUsage = pAverageCPUUsage;
		AverageLogicalWrites = pAverageLogicalWrites;
		AverageTempDBSpaceUsed = pAverageTempDBSpaceUsed;
		AverageRowCount = pAverageRowCount;
	}

	internal AverageResourceUtilizationLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("AverageResourceUtilizationLog", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, string pSPROCName, string pQueryHash, string pSQLQueryText, long pIntervalId, long pPlanId, long pQueryId, DateTime pQueryStartTime, DateTime pQueryEndTime, double pAverageLogBytesUsed, double pAverageNumPhysicalIOReads, double pAverageQueryMaxUsedMemory, double pAverageLogicalIOReads, double pAverageDuration, long pCountofCompiles, long pCountofExecutions, double pAverageCompileDuration, double pAverageCPUUsage, double pAverageLogicalWrites, double pAverageTempDBSpaceUsed, double pAverageRowCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("SPROCName", pSPROCName);
		dictionary.Add("QueryHash", pQueryHash);
		dictionary.Add("SQLQueryText", pSQLQueryText);
		dictionary.Add("IntervalId", pIntervalId);
		dictionary.Add("PlanId", pPlanId);
		dictionary.Add("QueryId", pQueryId);
		dictionary.Add("QueryStartTime", pQueryStartTime);
		dictionary.Add("QueryEndTime", pQueryEndTime);
		dictionary.Add("AverageLogBytesUsed", pAverageLogBytesUsed);
		dictionary.Add("AverageNumPhysicalIOReads", pAverageNumPhysicalIOReads);
		dictionary.Add("AverageQueryMaxUsedMemory", pAverageQueryMaxUsedMemory);
		dictionary.Add("AverageLogicalIOReads", pAverageLogicalIOReads);
		dictionary.Add("AverageDuration", pAverageDuration);
		dictionary.Add("CountofCompiles", pCountofCompiles);
		dictionary.Add("CountofExecutions", pCountofExecutions);
		dictionary.Add("AverageCompileDuration", pAverageCompileDuration);
		dictionary.Add("AverageCPUUsage", pAverageCPUUsage);
		dictionary.Add("AverageLogicalWrites", pAverageLogicalWrites);
		dictionary.Add("AverageTempDBSpaceUsed", pAverageTempDBSpaceUsed);
		dictionary.Add("AverageRowCount", pAverageRowCount);
		SPSimpleUsageEventLog.WriteLog("AverageResourceUtilizationLog", dictionary);
	}
}
