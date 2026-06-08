using System;
using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal class ContentDBSynchronizer
{
	internal ContentDBSynchronizer(Microsoft.Office.Server.UserProfiles.LogObj.ELogType logType, SPContentDatabase cdb, SPJobState jobState, Microsoft.Office.Server.UserProfiles.SyncType syncType, WSSSyncUsageEntry usage, string[] excludedAccountsRegexStrings, SPPausableJobDefinition thisJob)
	{
	}

	internal ContentDBSynchronizer(Microsoft.Office.Server.UserProfiles.LogObj.ELogType logType, SPContentDatabase cdb, SPJobState jobState, Microsoft.Office.Server.UserProfiles.SyncType syncType, WSSSyncUsageEntry usage, string[] excludedAccountsRegexStrings)
	{
	}

	internal void GetChanges(string strChangeToken, SPChangeToken lastChangeToken, out List<Guid> sitesToSync, out List<Guid> deletedSitesList)
	{
	}

	public static byte[] ConvertSIDToWindowsClaimsSID(byte[] sid, bool isUser = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SynchContentDB()
	{
	}

	internal void SynchContentDB(Guid? contentDatabaseId)
	{
	}
}
