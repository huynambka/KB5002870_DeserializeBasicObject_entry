using System;
using System.Collections;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.UserProfiles;

public abstract class SyncedAudienceListLoader : SyncedListLoader
{
	public override ArrayList Items
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SyncedAudienceListLoader(SPServiceContext sPServiceContext, Guid listId)
	{
	}

	internal SyncedAudienceListLoader(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionID, Guid listId)
	{
	}

	internal string GetUrlForUser(UserProfile user)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string GetUrlForUser(bool userIsSelf, string accountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected override object GetOneListItem(long itemId, string strTitle, string uri, long exInt1, string strTargetTo)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
