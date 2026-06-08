using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SignalStoreDatabaseStatistics : SPSimpleUsageEvent
{
	internal string DatabaseName;

	internal double ServerTotalDiskMegabytes;

	internal double ServerFreeDiskMegabytes;

	internal double DatabaseLogTotalMegabytes;

	internal double DatabaseLogUsedMegabytes;

	internal double DatabaseLogFreeMegabytes;

	internal double DatabaseTotalMegabytes;

	internal double DatabaseFreeMegabytes;

	internal double SignalCount;

	internal double TotalMegabytes;

	internal double DataMegabytes;

	internal double IndexSizeMegabytes;

	internal double FreeMegabytes;

	internal int AvgSignalSizeInBytes;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("ServerTotalDiskMegabytes", ServerTotalDiskMegabytes);
			dictionary.Add("ServerFreeDiskMegabytes", ServerFreeDiskMegabytes);
			dictionary.Add("DatabaseLogTotalMegabytes", DatabaseLogTotalMegabytes);
			dictionary.Add("DatabaseLogUsedMegabytes", DatabaseLogUsedMegabytes);
			dictionary.Add("DatabaseLogFreeMegabytes", DatabaseLogFreeMegabytes);
			dictionary.Add("DatabaseTotalMegabytes", DatabaseTotalMegabytes);
			dictionary.Add("DatabaseFreeMegabytes", DatabaseFreeMegabytes);
			dictionary.Add("SignalCount", SignalCount);
			dictionary.Add("TotalMegabytes", TotalMegabytes);
			dictionary.Add("DataMegabytes", DataMegabytes);
			dictionary.Add("IndexSizeMegabytes", IndexSizeMegabytes);
			dictionary.Add("FreeMegabytes", FreeMegabytes);
			dictionary.Add("AvgSignalSizeInBytes", AvgSignalSizeInBytes);
			return dictionary;
		}
	}

	public SignalStoreDatabaseStatistics(string pDatabaseName, double pServerTotalDiskMegabytes, double pServerFreeDiskMegabytes, double pDatabaseLogTotalMegabytes, double pDatabaseLogUsedMegabytes, double pDatabaseLogFreeMegabytes, double pDatabaseTotalMegabytes, double pDatabaseFreeMegabytes, double pSignalCount, double pTotalMegabytes, double pDataMegabytes, double pIndexSizeMegabytes, double pFreeMegabytes, int pAvgSignalSizeInBytes)
	{
		DatabaseName = pDatabaseName;
		ServerTotalDiskMegabytes = pServerTotalDiskMegabytes;
		ServerFreeDiskMegabytes = pServerFreeDiskMegabytes;
		DatabaseLogTotalMegabytes = pDatabaseLogTotalMegabytes;
		DatabaseLogUsedMegabytes = pDatabaseLogUsedMegabytes;
		DatabaseLogFreeMegabytes = pDatabaseLogFreeMegabytes;
		DatabaseTotalMegabytes = pDatabaseTotalMegabytes;
		DatabaseFreeMegabytes = pDatabaseFreeMegabytes;
		SignalCount = pSignalCount;
		TotalMegabytes = pTotalMegabytes;
		DataMegabytes = pDataMegabytes;
		IndexSizeMegabytes = pIndexSizeMegabytes;
		FreeMegabytes = pFreeMegabytes;
		AvgSignalSizeInBytes = pAvgSignalSizeInBytes;
	}

	internal SignalStoreDatabaseStatistics()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SignalStoreDatabaseStatistics", PropertyDictionary);
	}

	public static void WriteLog(string pDatabaseName, double pServerTotalDiskMegabytes, double pServerFreeDiskMegabytes, double pDatabaseLogTotalMegabytes, double pDatabaseLogUsedMegabytes, double pDatabaseLogFreeMegabytes, double pDatabaseTotalMegabytes, double pDatabaseFreeMegabytes, double pSignalCount, double pTotalMegabytes, double pDataMegabytes, double pIndexSizeMegabytes, double pFreeMegabytes, int pAvgSignalSizeInBytes)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("ServerTotalDiskMegabytes", pServerTotalDiskMegabytes);
		dictionary.Add("ServerFreeDiskMegabytes", pServerFreeDiskMegabytes);
		dictionary.Add("DatabaseLogTotalMegabytes", pDatabaseLogTotalMegabytes);
		dictionary.Add("DatabaseLogUsedMegabytes", pDatabaseLogUsedMegabytes);
		dictionary.Add("DatabaseLogFreeMegabytes", pDatabaseLogFreeMegabytes);
		dictionary.Add("DatabaseTotalMegabytes", pDatabaseTotalMegabytes);
		dictionary.Add("DatabaseFreeMegabytes", pDatabaseFreeMegabytes);
		dictionary.Add("SignalCount", pSignalCount);
		dictionary.Add("TotalMegabytes", pTotalMegabytes);
		dictionary.Add("DataMegabytes", pDataMegabytes);
		dictionary.Add("IndexSizeMegabytes", pIndexSizeMegabytes);
		dictionary.Add("FreeMegabytes", pFreeMegabytes);
		dictionary.Add("AvgSignalSizeInBytes", pAvgSignalSizeInBytes);
		SPSimpleUsageEventLog.WriteLog("SignalStoreDatabaseStatistics", dictionary);
	}
}
