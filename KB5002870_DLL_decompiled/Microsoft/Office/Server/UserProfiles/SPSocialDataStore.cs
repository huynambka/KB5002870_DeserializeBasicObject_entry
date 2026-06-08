using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.UserProfiles;

internal sealed class SPSocialDataStore : IDisposable
{
	internal SPList List
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPSite Site
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPWeb Web
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string WebUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPList OpenList(string name)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ThrowIfListIsNull()
	{
	}

	internal static bool TryGetForUrl(Uri url, out Microsoft.Office.Server.UserProfiles.SPSocialDataStore dataStore)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPSocialDataStore(UserProfile userProfile)
	{
	}

	internal SPSocialDataStore(string url)
	{
	}

	internal SPSocialDataStore(SPWeb web, string url = null, bool bOwnDisposal = false)
	{
	}

	internal static Uri SerializeUrlForStorageAsUri(Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SerializeUrlForStorage(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SerializeUrlForStorage(Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri DeserializeUrlFromStorage(Uri url, SPUrlZone zone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri DeserializeUrlFromStorage(string url, SPUrlZone zone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.MicroBlogInfo GetMicroblogInfo()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.UserProfiles.MicroBlogInfo GetMicroblogConsolidatedInfo()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool HasGroupMembershipChangedAndSyncChanges(IEnumerable<Group> groups)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal FollowedItem[] GetFollowedItems(FollowedContentQueryOptions queryOptions = FollowedContentQueryOptions.DefaultOptions, int subType = -1)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal FollowedItem[] GetOrderedGroups(int rowLimit)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsFollowed(FollowedItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsFollowedWithLimit(FollowedItem item, out int currentCount)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int GetFollowCount(FollowedItemType type)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool Load(FollowedItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal FollowResultType Follow(FollowedItem item, FollowedItemData data, bool checkLimit = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Unfollow(FollowedItem item)
	{
	}

	internal void UpdateItemData(FollowedItem item, FollowedItem itemUpdated, FollowedItemData data, bool forceUpdate = false)
	{
	}

	internal int ResetUnreadMentions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int IncrementUnreadMentions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetLastPostId(string postId)
	{
	}

	internal void SetSocialProperties(string socialProperties)
	{
	}

	internal FollowedItem ReadFollowedItem(SPListItem item)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ReadFollowedItem(SPListItem item, FollowedItem followedItem)
	{
	}

	internal static void ReadFollowedItem(SPListItem item, IEnumerable<string> queryFields, FollowedItem followedItem)
	{
	}

	internal void OnDisposing()
	{
	}

	public void Dispose()
	{
	}

	internal void Dispose(bool disposing)
	{
	}
}
