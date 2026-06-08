using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class WSSProfileSynch
{
	public static void SynchronizeWebApplication(SPWebApplication wa)
	{
	}

	[Obsolete("This method is spelled wrong. Use SynchronizeContentDatabase instead")]
	public static void SynchronizeContentDatabse(SPContentDatabase cdb)
	{
	}

	public static void SynchronizeContentDatabase(SPContentDatabase cdb)
	{
	}

	public static void ScheduleSiteForFullSynchronization(SPSite site)
	{
	}

	public static void ClearSyncDataForContentDatabase(SPContentDatabase cdb)
	{
	}

	internal static void ClearSyncDataForContentDatabase(SPContentDatabase cdb, Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy)
	{
	}
}
