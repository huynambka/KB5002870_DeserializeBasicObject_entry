using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class PJContentDatabaseVersionLog : SPSimpleUsageEvent
{
	internal Guid ContentDatabaseId;

	internal string ContentDatabaseName;

	internal string NormalizedDataSource;

	internal string BuildVersion;

	internal string DatabaseVersion;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ContentDatabaseId", ContentDatabaseId);
			dictionary.Add("ContentDatabaseName", ContentDatabaseName);
			dictionary.Add("NormalizedDataSource", NormalizedDataSource);
			dictionary.Add("BuildVersion", BuildVersion);
			dictionary.Add("DatabaseVersion", DatabaseVersion);
			return dictionary;
		}
	}

	public PJContentDatabaseVersionLog(Guid pContentDatabaseId, string pContentDatabaseName, string pNormalizedDataSource, string pBuildVersion, string pDatabaseVersion)
	{
		ContentDatabaseId = pContentDatabaseId;
		ContentDatabaseName = pContentDatabaseName;
		NormalizedDataSource = pNormalizedDataSource;
		BuildVersion = pBuildVersion;
		DatabaseVersion = pDatabaseVersion;
	}

	internal PJContentDatabaseVersionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PJContentDatabaseVersionLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pContentDatabaseId, string pContentDatabaseName, string pNormalizedDataSource, string pBuildVersion, string pDatabaseVersion)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ContentDatabaseId", pContentDatabaseId);
		dictionary.Add("ContentDatabaseName", pContentDatabaseName);
		dictionary.Add("NormalizedDataSource", pNormalizedDataSource);
		dictionary.Add("BuildVersion", pBuildVersion);
		dictionary.Add("DatabaseVersion", pDatabaseVersion);
		SPSimpleUsageEventLog.WriteLog("PJContentDatabaseVersionLog", dictionary);
	}
}
