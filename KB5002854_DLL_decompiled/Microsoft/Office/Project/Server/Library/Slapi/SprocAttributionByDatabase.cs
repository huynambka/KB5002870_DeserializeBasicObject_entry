using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SprocAttributionByDatabase : SPSimpleUsageEvent
{
	internal string DatabaseName;

	internal string SprocName;

	internal string Type;

	internal string TypeDescription;

	internal string SqlHandle;

	internal DateTime CacheTime;

	internal DateTime LastExecutionTime;

	internal long ExecutionCount;

	internal long TotalWorkerTime;

	internal long LastWorkerTime;

	internal long MinWorkerTime;

	internal long MaxWorkerTime;

	internal long TotalPhysicalReads;

	internal long LastPhysicalReads;

	internal long MinPhysicalReads;

	internal long MaxPhysicalReads;

	internal long TotalLogicalWrites;

	internal long LastLogicalWrites;

	internal long MinLogicalWrites;

	internal long MaxLogicalWrites;

	internal long TotalLogicalReads;

	internal long LastLogicalReads;

	internal long MinLogicalReads;

	internal long MaxLogicalReads;

	internal long TotalElapsedTime;

	internal long LastElapsedTIme;

	internal long MinElapsedTime;

	internal long MaxElapsedTIme;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("SprocName", SprocName);
			dictionary.Add("Type", Type);
			dictionary.Add("TypeDescription", TypeDescription);
			dictionary.Add("SqlHandle", SqlHandle);
			dictionary.Add("CacheTime", CacheTime);
			dictionary.Add("LastExecutionTime", LastExecutionTime);
			dictionary.Add("ExecutionCount", ExecutionCount);
			dictionary.Add("TotalWorkerTime", TotalWorkerTime);
			dictionary.Add("LastWorkerTime", LastWorkerTime);
			dictionary.Add("MinWorkerTime", MinWorkerTime);
			dictionary.Add("MaxWorkerTime", MaxWorkerTime);
			dictionary.Add("TotalPhysicalReads", TotalPhysicalReads);
			dictionary.Add("LastPhysicalReads", LastPhysicalReads);
			dictionary.Add("MinPhysicalReads", MinPhysicalReads);
			dictionary.Add("MaxPhysicalReads", MaxPhysicalReads);
			dictionary.Add("TotalLogicalWrites", TotalLogicalWrites);
			dictionary.Add("LastLogicalWrites", LastLogicalWrites);
			dictionary.Add("MinLogicalWrites", MinLogicalWrites);
			dictionary.Add("MaxLogicalWrites", MaxLogicalWrites);
			dictionary.Add("TotalLogicalReads", TotalLogicalReads);
			dictionary.Add("LastLogicalReads", LastLogicalReads);
			dictionary.Add("MinLogicalReads", MinLogicalReads);
			dictionary.Add("MaxLogicalReads", MaxLogicalReads);
			dictionary.Add("TotalElapsedTime", TotalElapsedTime);
			dictionary.Add("LastElapsedTIme", LastElapsedTIme);
			dictionary.Add("MinElapsedTime", MinElapsedTime);
			dictionary.Add("MaxElapsedTIme", MaxElapsedTIme);
			return dictionary;
		}
	}

	public SprocAttributionByDatabase(string pDatabaseName, string pSprocName, string pType, string pTypeDescription, string pSqlHandle, DateTime pCacheTime, DateTime pLastExecutionTime, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMinWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMinPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMinLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMinLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMinElapsedTime, long pMaxElapsedTIme)
	{
		DatabaseName = pDatabaseName;
		SprocName = pSprocName;
		Type = pType;
		TypeDescription = pTypeDescription;
		SqlHandle = pSqlHandle;
		CacheTime = pCacheTime;
		LastExecutionTime = pLastExecutionTime;
		ExecutionCount = pExecutionCount;
		TotalWorkerTime = pTotalWorkerTime;
		LastWorkerTime = pLastWorkerTime;
		MinWorkerTime = pMinWorkerTime;
		MaxWorkerTime = pMaxWorkerTime;
		TotalPhysicalReads = pTotalPhysicalReads;
		LastPhysicalReads = pLastPhysicalReads;
		MinPhysicalReads = pMinPhysicalReads;
		MaxPhysicalReads = pMaxPhysicalReads;
		TotalLogicalWrites = pTotalLogicalWrites;
		LastLogicalWrites = pLastLogicalWrites;
		MinLogicalWrites = pMinLogicalWrites;
		MaxLogicalWrites = pMaxLogicalWrites;
		TotalLogicalReads = pTotalLogicalReads;
		LastLogicalReads = pLastLogicalReads;
		MinLogicalReads = pMinLogicalReads;
		MaxLogicalReads = pMaxLogicalReads;
		TotalElapsedTime = pTotalElapsedTime;
		LastElapsedTIme = pLastElapsedTIme;
		MinElapsedTime = pMinElapsedTime;
		MaxElapsedTIme = pMaxElapsedTIme;
	}

	internal SprocAttributionByDatabase()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SprocAttributionByDatabase", PropertyDictionary);
	}

	public static void WriteLog(string pDatabaseName, string pSprocName, string pType, string pTypeDescription, string pSqlHandle, DateTime pCacheTime, DateTime pLastExecutionTime, long pExecutionCount, long pTotalWorkerTime, long pLastWorkerTime, long pMinWorkerTime, long pMaxWorkerTime, long pTotalPhysicalReads, long pLastPhysicalReads, long pMinPhysicalReads, long pMaxPhysicalReads, long pTotalLogicalWrites, long pLastLogicalWrites, long pMinLogicalWrites, long pMaxLogicalWrites, long pTotalLogicalReads, long pLastLogicalReads, long pMinLogicalReads, long pMaxLogicalReads, long pTotalElapsedTime, long pLastElapsedTIme, long pMinElapsedTime, long pMaxElapsedTIme)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("SprocName", pSprocName);
		dictionary.Add("Type", pType);
		dictionary.Add("TypeDescription", pTypeDescription);
		dictionary.Add("SqlHandle", pSqlHandle);
		dictionary.Add("CacheTime", pCacheTime);
		dictionary.Add("LastExecutionTime", pLastExecutionTime);
		dictionary.Add("ExecutionCount", pExecutionCount);
		dictionary.Add("TotalWorkerTime", pTotalWorkerTime);
		dictionary.Add("LastWorkerTime", pLastWorkerTime);
		dictionary.Add("MinWorkerTime", pMinWorkerTime);
		dictionary.Add("MaxWorkerTime", pMaxWorkerTime);
		dictionary.Add("TotalPhysicalReads", pTotalPhysicalReads);
		dictionary.Add("LastPhysicalReads", pLastPhysicalReads);
		dictionary.Add("MinPhysicalReads", pMinPhysicalReads);
		dictionary.Add("MaxPhysicalReads", pMaxPhysicalReads);
		dictionary.Add("TotalLogicalWrites", pTotalLogicalWrites);
		dictionary.Add("LastLogicalWrites", pLastLogicalWrites);
		dictionary.Add("MinLogicalWrites", pMinLogicalWrites);
		dictionary.Add("MaxLogicalWrites", pMaxLogicalWrites);
		dictionary.Add("TotalLogicalReads", pTotalLogicalReads);
		dictionary.Add("LastLogicalReads", pLastLogicalReads);
		dictionary.Add("MinLogicalReads", pMinLogicalReads);
		dictionary.Add("MaxLogicalReads", pMaxLogicalReads);
		dictionary.Add("TotalElapsedTime", pTotalElapsedTime);
		dictionary.Add("LastElapsedTIme", pLastElapsedTIme);
		dictionary.Add("MinElapsedTime", pMinElapsedTime);
		dictionary.Add("MaxElapsedTIme", pMaxElapsedTIme);
		SPSimpleUsageEventLog.WriteLog("SprocAttributionByDatabase", dictionary);
	}
}
