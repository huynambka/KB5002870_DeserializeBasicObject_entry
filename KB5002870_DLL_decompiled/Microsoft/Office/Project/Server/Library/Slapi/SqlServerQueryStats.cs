using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SqlServerQueryStats : SPSimpleUsageEvent
{
	internal string SqlServerName;

	internal string DatabaseName;

	internal int IsSqlAzure;

	internal int IsReadOnlyIntent;

	internal string SprocName;

	internal string QueryName;

	internal string SqlHandle;

	internal int StartOffset;

	internal int EndOffset;

	internal string QueryHash;

	internal string QueryPlanHash;

	internal long PlanGenerationNum;

	internal DateTime CreationTime;

	internal DateTime LastExecutionTime;

	internal int TimezoneOffsetSeconds;

	internal long ExecutionCount;

	internal long TotalWorkerTime;

	internal long LastWorkerTime;

	internal long MaxWorkerTime;

	internal long TotalPhysicalReads;

	internal long LastPhysicalReads;

	internal long MaxPhysicalReads;

	internal long TotalLogicalWrites;

	internal long LastLogicalWrites;

	internal long MaxLogicalWrites;

	internal long TotalLogicalReads;

	internal long LastLogicalReads;

	internal long MaxLogicalReads;

	internal long TotalElapsedTime;

	internal long LastElapsedTIme;

	internal long MaxElapsedTIme;

	internal long TotalRows;

	internal long LastRows;

	internal long MaxRows;

	internal string UnhashedQueryText;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SqlServerName", SqlServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("IsSqlAzure", IsSqlAzure);
			dictionary.Add("IsReadOnlyIntent", IsReadOnlyIntent);
			dictionary.Add("SprocName", SprocName);
			dictionary.Add("QueryName", QueryName);
			dictionary.Add("SqlHandle", SqlHandle);
			dictionary.Add("StartOffset", StartOffset);
			dictionary.Add("EndOffset", EndOffset);
			dictionary.Add("QueryHash", QueryHash);
			dictionary.Add("QueryPlanHash", QueryPlanHash);
			dictionary.Add("PlanGenerationNum", PlanGenerationNum);
			dictionary.Add("CreationTime", CreationTime);
			dictionary.Add("LastExecutionTime", LastExecutionTime);
			dictionary.Add("TimezoneOffsetSeconds", TimezoneOffsetSeconds);
			dictionary.Add("ExecutionCount", ExecutionCount);
			dictionary.Add("TotalWorkerTime", TotalWorkerTime);
			dictionary.Add("LastWorkerTime", LastWorkerTime);
			dictionary.Add("MaxWorkerTime", MaxWorkerTime);
			dictionary.Add("TotalPhysicalReads", TotalPhysicalReads);
			dictionary.Add("LastPhysicalReads", LastPhysicalReads);
			dictionary.Add("MaxPhysicalReads", MaxPhysicalReads);
			dictionary.Add("TotalLogicalWrites", TotalLogicalWrites);
			dictionary.Add("LastLogicalWrites", LastLogicalWrites);
			dictionary.Add("MaxLogicalWrites", MaxLogicalWrites);
			dictionary.Add("TotalLogicalReads", TotalLogicalReads);
			dictionary.Add("LastLogicalReads", LastLogicalReads);
			dictionary.Add("MaxLogicalReads", MaxLogicalReads);
			dictionary.Add("TotalElapsedTime", TotalElapsedTime);
			dictionary.Add("LastElapsedTIme", LastElapsedTIme);
			dictionary.Add("MaxElapsedTIme", MaxElapsedTIme);
			dictionary.Add("TotalRows", TotalRows);
			dictionary.Add("LastRows", LastRows);
			dictionary.Add("MaxRows", MaxRows);
			dictionary.Add("UnhashedQueryText", UnhashedQueryText);
			return dictionary;
		}
	}

	public SqlServerQueryStats(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, string pSprocName, string pQueryName, string pSqlHandle, int pStartOffset, int pEndOffset, string pQueryHash, string pQueryPlanHash, long pPlanGenerationNum, DateTime pCreationTime, DateTime pLastExecutionTime, int pTimezoneOffsetSeconds, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMaxElapsedTIme, long pTotalRows, long pLastRows, long pMaxRows, string pUnhashedQueryText)
	{
		SqlServerName = pSqlServerName;
		DatabaseName = pDatabaseName;
		IsSqlAzure = pIsSqlAzure;
		IsReadOnlyIntent = pIsReadOnlyIntent;
		SprocName = pSprocName;
		QueryName = pQueryName;
		SqlHandle = pSqlHandle;
		StartOffset = pStartOffset;
		EndOffset = pEndOffset;
		QueryHash = pQueryHash;
		QueryPlanHash = pQueryPlanHash;
		PlanGenerationNum = pPlanGenerationNum;
		CreationTime = pCreationTime;
		LastExecutionTime = pLastExecutionTime;
		TimezoneOffsetSeconds = pTimezoneOffsetSeconds;
		ExecutionCount = pExecutionCount;
		TotalWorkerTime = pTotalWorkerTime;
		LastWorkerTime = pLastWorkerTime;
		MaxWorkerTime = pMaxWorkerTime;
		TotalPhysicalReads = pTotalPhysicalReads;
		LastPhysicalReads = pLastPhysicalReads;
		MaxPhysicalReads = pMaxPhysicalReads;
		TotalLogicalWrites = pTotalLogicalWrites;
		LastLogicalWrites = pLastLogicalWrites;
		MaxLogicalWrites = pMaxLogicalWrites;
		TotalLogicalReads = pTotalLogicalReads;
		LastLogicalReads = pLastLogicalReads;
		MaxLogicalReads = pMaxLogicalReads;
		TotalElapsedTime = pTotalElapsedTime;
		LastElapsedTIme = pLastElapsedTIme;
		MaxElapsedTIme = pMaxElapsedTIme;
		TotalRows = pTotalRows;
		LastRows = pLastRows;
		MaxRows = pMaxRows;
		UnhashedQueryText = pUnhashedQueryText;
	}

	internal SqlServerQueryStats()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SqlServerQueryStats", PropertyDictionary);
	}

	public static void WriteLog(string pSqlServerName, string pDatabaseName, int pIsSqlAzure, int pIsReadOnlyIntent, string pSprocName, string pQueryName, string pSqlHandle, int pStartOffset, int pEndOffset, string pQueryHash, string pQueryPlanHash, long pPlanGenerationNum, DateTime pCreationTime, DateTime pLastExecutionTime, int pTimezoneOffsetSeconds, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMaxElapsedTIme, long pTotalRows, long pLastRows, long pMaxRows, string pUnhashedQueryText)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SqlServerName", pSqlServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("IsSqlAzure", pIsSqlAzure);
		dictionary.Add("IsReadOnlyIntent", pIsReadOnlyIntent);
		dictionary.Add("SprocName", pSprocName);
		dictionary.Add("QueryName", pQueryName);
		dictionary.Add("SqlHandle", pSqlHandle);
		dictionary.Add("StartOffset", pStartOffset);
		dictionary.Add("EndOffset", pEndOffset);
		dictionary.Add("QueryHash", pQueryHash);
		dictionary.Add("QueryPlanHash", pQueryPlanHash);
		dictionary.Add("PlanGenerationNum", pPlanGenerationNum);
		dictionary.Add("CreationTime", pCreationTime);
		dictionary.Add("LastExecutionTime", pLastExecutionTime);
		dictionary.Add("TimezoneOffsetSeconds", pTimezoneOffsetSeconds);
		dictionary.Add("ExecutionCount", pExecutionCount);
		dictionary.Add("TotalWorkerTime", pTotalWorkerTime);
		dictionary.Add("LastWorkerTime", pLastWorkerTime);
		dictionary.Add("MaxWorkerTime", pMaxWorkerTime);
		dictionary.Add("TotalPhysicalReads", pTotalPhysicalReads);
		dictionary.Add("LastPhysicalReads", pLastPhysicalReads);
		dictionary.Add("MaxPhysicalReads", pMaxPhysicalReads);
		dictionary.Add("TotalLogicalWrites", pTotalLogicalWrites);
		dictionary.Add("LastLogicalWrites", pLastLogicalWrites);
		dictionary.Add("MaxLogicalWrites", pMaxLogicalWrites);
		dictionary.Add("TotalLogicalReads", pTotalLogicalReads);
		dictionary.Add("LastLogicalReads", pLastLogicalReads);
		dictionary.Add("MaxLogicalReads", pMaxLogicalReads);
		dictionary.Add("TotalElapsedTime", pTotalElapsedTime);
		dictionary.Add("LastElapsedTIme", pLastElapsedTIme);
		dictionary.Add("MaxElapsedTIme", pMaxElapsedTIme);
		dictionary.Add("TotalRows", pTotalRows);
		dictionary.Add("LastRows", pLastRows);
		dictionary.Add("MaxRows", pMaxRows);
		dictionary.Add("UnhashedQueryText", pUnhashedQueryText);
		SPSimpleUsageEventLog.WriteLog("SqlServerQueryStats", dictionary);
	}
}
