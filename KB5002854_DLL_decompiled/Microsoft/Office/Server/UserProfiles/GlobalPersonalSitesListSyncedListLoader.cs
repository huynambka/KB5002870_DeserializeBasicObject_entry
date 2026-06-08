using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class GlobalPersonalSitesListSyncedListLoader : SyncedAudienceListLoader
{
	[Obsolete("Use GlobalPersonalSitesListSyncedListLoader.Get(SPServiceContext) instead")]
	public GlobalPersonalSitesListSyncedListLoader(ServerContext serverContext)
	{
	}

	public GlobalPersonalSitesListSyncedListLoader(SPServiceContext serviceContext)
	{
	}

	[Obsolete("Use GlobalPersonalSitesListSyncedListLoader.Get() instead")]
	public GlobalPersonalSitesListSyncedListLoader()
	{
	}

	public static GlobalPersonalSitesListSyncedListLoader Get()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static GlobalPersonalSitesListSyncedListLoader Get(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static GlobalPersonalSitesListSyncedListLoader Get(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static GlobalPersonalSitesListSyncedListLoader GetInstanceForProxy(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetGlobalPersonalSiteUrlForUser(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetGlobalPersonalSiteUrlForUser(bool userIsSelf, string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
