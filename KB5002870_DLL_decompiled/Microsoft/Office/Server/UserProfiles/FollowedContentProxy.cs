using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.UserProfiles;

namespace Microsoft.Office.Server.UserProfiles;

internal class FollowedContentProxy : Microsoft.Office.Server.UserProfiles.IClientAppInterface
{
	protected FollowedContent m_followedContent;

	protected ClientContext ClientContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected FollowedContent FollowedContent
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri FollowedDocumentsUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri FollowedSitesUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	void Microsoft.Office.Server.UserProfiles.IClientAppInterface.SetContext(Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase context)
	{
	}

	public FollowResult Follow(Uri url, FollowedItemData data)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void UpdateFollowedGroupForUser(Uri groupUri, Guid groupId, string loginName)
	{
	}

	public FollowResult FollowItem(FollowedItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public FollowedItem FindAndUpdateFollowedItem(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void StopFollowing(Uri url)
	{
	}

	public bool IsFollowed(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public FollowedStatus GetFollowedStatus(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public FollowedItem GetItem(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public FollowedItem[] GetItems(FollowedContentQueryOptions options, int subtype)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public FollowedItem[] GetGroups(int rowLimit)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void UpdateData(Uri url, FollowedItemData data)
	{
	}

	public FollowedItem RefreshFollowedItem(FollowedItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
