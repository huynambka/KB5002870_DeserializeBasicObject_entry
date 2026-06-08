using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ABSLocatorStatsLog : SPSimpleUsageEvent
{
	internal string ServerName;

	internal string DatabaseName;

	internal string ABSLocatorId;

	internal int Count;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ServerName", ServerName);
			dictionary.Add("DatabaseName", DatabaseName);
			dictionary.Add("ABSLocatorId", ABSLocatorId);
			dictionary.Add("Count", Count);
			return dictionary;
		}
	}

	public ABSLocatorStatsLog(string pServerName, string pDatabaseName, string pABSLocatorId, int pCount)
	{
		ServerName = pServerName;
		DatabaseName = pDatabaseName;
		ABSLocatorId = pABSLocatorId;
		Count = pCount;
	}

	internal ABSLocatorStatsLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ABSLocatorStatsLog", PropertyDictionary);
	}

	public static void WriteLog(string pServerName, string pDatabaseName, string pABSLocatorId, int pCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ServerName", pServerName);
		dictionary.Add("DatabaseName", pDatabaseName);
		dictionary.Add("ABSLocatorId", pABSLocatorId);
		dictionary.Add("Count", pCount);
		SPSimpleUsageEventLog.WriteLog("ABSLocatorStatsLog", dictionary);
	}
}
