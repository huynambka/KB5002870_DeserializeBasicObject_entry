using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class MonitoredScopeStatistics : SPSimpleUsageEvent
{
	internal Guid AppRequestId;

	internal int ClaimCount;

	internal long CpuCycles;

	internal int CurrentOperationCount;

	internal double ExecutionTimeMilliseconds;

	internal string FileLevel;

	internal int HostBlobDataCount;

	internal long MemoryUsage;

	internal string Name;

	internal string OtherData;

	internal int ServiceCallCount;

	internal int SPRequestCount;

	internal int SqlQueryCount;

	internal long SqlQueryTimeMilliseconds;

	internal int WebPartEventCount;

	internal long ULSTagId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("AppRequestId", AppRequestId);
			dictionary.Add("ClaimCount", ClaimCount);
			dictionary.Add("CpuCycles", CpuCycles);
			dictionary.Add("CurrentOperationCount", CurrentOperationCount);
			dictionary.Add("ExecutionTimeMilliseconds", ExecutionTimeMilliseconds);
			dictionary.Add("FileLevel", FileLevel);
			dictionary.Add("HostBlobDataCount", HostBlobDataCount);
			dictionary.Add("MemoryUsage", MemoryUsage);
			dictionary.Add("Name", Name);
			dictionary.Add("OtherData", OtherData);
			dictionary.Add("ServiceCallCount", ServiceCallCount);
			dictionary.Add("SPRequestCount", SPRequestCount);
			dictionary.Add("SqlQueryCount", SqlQueryCount);
			dictionary.Add("SqlQueryTimeMilliseconds", SqlQueryTimeMilliseconds);
			dictionary.Add("WebPartEventCount", WebPartEventCount);
			dictionary.Add("ULSTagId", ULSTagId);
			return dictionary;
		}
	}

	public MonitoredScopeStatistics(Guid pAppRequestId, int pClaimCount, long pCpuCycles, int pCurrentOperationCount, double pExecutionTimeMilliseconds, string pFileLevel, int pHostBlobDataCount, long pMemoryUsage, string pName, string pOtherData, int pServiceCallCount, int pSPRequestCount, int pSqlQueryCount, long pSqlQueryTimeMilliseconds, int pWebPartEventCount, long pULSTagId)
	{
		AppRequestId = pAppRequestId;
		ClaimCount = pClaimCount;
		CpuCycles = pCpuCycles;
		CurrentOperationCount = pCurrentOperationCount;
		ExecutionTimeMilliseconds = pExecutionTimeMilliseconds;
		FileLevel = pFileLevel;
		HostBlobDataCount = pHostBlobDataCount;
		MemoryUsage = pMemoryUsage;
		Name = pName;
		OtherData = pOtherData;
		ServiceCallCount = pServiceCallCount;
		SPRequestCount = pSPRequestCount;
		SqlQueryCount = pSqlQueryCount;
		SqlQueryTimeMilliseconds = pSqlQueryTimeMilliseconds;
		WebPartEventCount = pWebPartEventCount;
		ULSTagId = pULSTagId;
	}

	internal MonitoredScopeStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", PropertyDictionary);
	}

	public static void WriteLog(Guid pAppRequestId, int pClaimCount, long pCpuCycles, int pCurrentOperationCount, double pExecutionTimeMilliseconds, string pFileLevel, int pHostBlobDataCount, long pMemoryUsage, string pName, string pOtherData, int pServiceCallCount, int pSPRequestCount, int pSqlQueryCount, long pSqlQueryTimeMilliseconds, int pWebPartEventCount, long pULSTagId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("AppRequestId", pAppRequestId);
		dictionary.Add("ClaimCount", pClaimCount);
		dictionary.Add("CpuCycles", pCpuCycles);
		dictionary.Add("CurrentOperationCount", pCurrentOperationCount);
		dictionary.Add("ExecutionTimeMilliseconds", pExecutionTimeMilliseconds);
		dictionary.Add("FileLevel", pFileLevel);
		dictionary.Add("HostBlobDataCount", pHostBlobDataCount);
		dictionary.Add("MemoryUsage", pMemoryUsage);
		dictionary.Add("Name", pName);
		dictionary.Add("OtherData", pOtherData);
		dictionary.Add("ServiceCallCount", pServiceCallCount);
		dictionary.Add("SPRequestCount", pSPRequestCount);
		dictionary.Add("SqlQueryCount", pSqlQueryCount);
		dictionary.Add("SqlQueryTimeMilliseconds", pSqlQueryTimeMilliseconds);
		dictionary.Add("WebPartEventCount", pWebPartEventCount);
		dictionary.Add("ULSTagId", pULSTagId);
		SPSimpleUsageEventLog.WriteLog("MonitoredScopeStatistics", dictionary);
	}
}
