using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PublishedLinksSyncedListLoader : SyncedListLoader
{
	[Obsolete("ServerContext parameter is obsolete, use PublishedLinksSyncedListLoader.Get(SPServiceContext) instead.")]
	public PublishedLinksSyncedListLoader(ServerContext serverContext)
	{
	}

	public PublishedLinksSyncedListLoader(SPServiceContext serviceContext)
	{
	}

	[Obsolete("Use PublishedLinksSyncedListLoader.Get() instead")]
	public PublishedLinksSyncedListLoader()
	{
	}

	public static PublishedLinksSyncedListLoader Get()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static PublishedLinksSyncedListLoader Get(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PublishedLinksSyncedListLoader Get(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PublishedLinksSyncedListLoader GetInstanceForProxy(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override object GetOneListItem(long itemId, string strTitle, string uri, long exInt1, string strTargetTo)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
