using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class VersionBreakdownLog : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal string extension;

	internal int partition;

	internal long TotalSizeOfCurrentVersion;

	internal long CountOfCurrentVersion;

	internal long TotalSize;

	internal long TotalBlobs;

	internal long TotalCompressedSize;

	internal long CurrentVersionCompressedSize;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("extension", extension);
			dictionary.Add("partition", partition);
			dictionary.Add("TotalSizeOfCurrentVersion", TotalSizeOfCurrentVersion);
			dictionary.Add("CountOfCurrentVersion", CountOfCurrentVersion);
			dictionary.Add("TotalSize", TotalSize);
			dictionary.Add("TotalBlobs", TotalBlobs);
			dictionary.Add("TotalCompressedSize", TotalCompressedSize);
			dictionary.Add("CurrentVersionCompressedSize", CurrentVersionCompressedSize);
			return dictionary;
		}
	}

	public VersionBreakdownLog(string pServerName, string pDatabaseName, string pextension, int ppartition, long pTotalSizeOfCurrentVersion, long pCountOfCurrentVersion, long pTotalSize, long pTotalBlobs, long pTotalCompressedSize, long pCurrentVersionCompressedSize)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		extension = pextension;
		partition = ppartition;
		TotalSizeOfCurrentVersion = pTotalSizeOfCurrentVersion;
		CountOfCurrentVersion = pCountOfCurrentVersion;
		TotalSize = pTotalSize;
		TotalBlobs = pTotalBlobs;
		TotalCompressedSize = pTotalCompressedSize;
		CurrentVersionCompressedSize = pCurrentVersionCompressedSize;
	}

	internal VersionBreakdownLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("VersionBreakdownLog", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, string pextension, int ppartition, long pTotalSizeOfCurrentVersion, long pCountOfCurrentVersion, long pTotalSize, long pTotalBlobs, long pTotalCompressedSize, long pCurrentVersionCompressedSize)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("extension", pextension);
		dictionary.Add("partition", ppartition);
		dictionary.Add("TotalSizeOfCurrentVersion", pTotalSizeOfCurrentVersion);
		dictionary.Add("CountOfCurrentVersion", pCountOfCurrentVersion);
		dictionary.Add("TotalSize", pTotalSize);
		dictionary.Add("TotalBlobs", pTotalBlobs);
		dictionary.Add("TotalCompressedSize", pTotalCompressedSize);
		dictionary.Add("CurrentVersionCompressedSize", pCurrentVersionCompressedSize);
		SPSimpleUsageEventLog.WriteLog("VersionBreakdownLog", dictionary);
	}
}
