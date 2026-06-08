using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class DeletedBlobSizeByPartitionLog : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal int Partition;

	internal int count;

	internal long Size;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("Partition", Partition);
			dictionary.Add("count", count);
			dictionary.Add("Size", Size);
			return dictionary;
		}
	}

	public DeletedBlobSizeByPartitionLog(string pServerName, string pDatabaseName, int pPartition, int pcount, long pSize)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		Partition = pPartition;
		count = pcount;
		Size = pSize;
	}

	internal DeletedBlobSizeByPartitionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("DeletedBlobSizeByPartitionLog", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, int pPartition, int pcount, long pSize)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("Partition", pPartition);
		dictionary.Add("count", pcount);
		dictionary.Add("Size", pSize);
		SPSimpleUsageEventLog.WriteLog("DeletedBlobSizeByPartitionLog", dictionary);
	}
}
