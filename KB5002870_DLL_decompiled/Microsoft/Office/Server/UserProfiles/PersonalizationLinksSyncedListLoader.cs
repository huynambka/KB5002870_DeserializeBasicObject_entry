using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PersonalizationLinksSyncedListLoader : SyncedListLoader
{
	public override ArrayList Items
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	[Obsolete("Use PersonalizationLinksSyncedListLoader.Get(SPServiceContext) instead")]
	public PersonalizationLinksSyncedListLoader(ServerContext serverContext)
	{
	}

	public PersonalizationLinksSyncedListLoader(SPServiceContext serviceContext)
	{
	}

	[Obsolete("Use PersonalizationLinksSyncedListLoader.Get() instead")]
	public PersonalizationLinksSyncedListLoader()
	{
	}

	public static PersonalizationLinksSyncedListLoader Get()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static PersonalizationLinksSyncedListLoader Get(SPServiceContext serviceContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PersonalizationLinksSyncedListLoader Get(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static PersonalizationLinksSyncedListLoader GetInstanceForProxy(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override object GetOneListItem(long itemId, string strTitle, string uri, long exInt1, string strTargetTo)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
