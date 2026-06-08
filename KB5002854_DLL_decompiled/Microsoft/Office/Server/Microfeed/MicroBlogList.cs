using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.FeedCache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class MicroBlogList
{
	internal MicroBlogList(MicroBlogEntity mbEntity)
	{
	}

	internal void DeleteMicroBlogItem(int mbPostID, bool fElevate)
	{
	}

	internal void DeleteMicroBlogItems(string strQuery, bool fElevate)
	{
	}

	internal bool CanUserAddToList()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<SPMicrofeedPost> GetPublishedMicroBlogItems(SPMicrofeedRetrievalOptions retOptions, string strQuery, string[] viewFields = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedDataCollection ExecuteRepopulationCamlQuery(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier targetIdentifier, int microBlogPostTTLDays)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetMicroBlogPostsForRePopulation(SPServiceContext context, Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, TimeSpan feedCacheTTL, out DateTime? lastDeleted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedData GetMicrofeedDataItem(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier itemId, bool forUpdate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedData GetMicrofeedDataItem(int mbItemID, bool forUpdate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedPost GetMicrofeedPost(SPMicrofeedRetrievalOptions retOptions, int mbItemID, bool forUpdate = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedParticipantList GetLikers(int mbItemID, int nMax = 0)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
