using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Cache;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedFeedCacheService
{
	internal Microsoft.Office.Server.FeedCache.FeedCacheImplementation FeedCache
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplication UPA
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMicrofeedFeedCacheService(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
	}

	internal SPMicrofeedFeedCacheService(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication)
	{
	}

	internal static Microsoft.Office.Server.UserProfiles.Cache.UserData GetMiniUserProfile(string profileIdentifier, Guid partitionID, MicrofeedLookupUserProfile lookupBy = MicrofeedLookupUserProfile.ByAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetMiniUserProfiles(List<string> accountList, Guid partitionId, MicrofeedLookupUserProfile lookupBy = MicrofeedLookupUserProfile.ByAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetMiniUserProfiles(List<Microsoft.Office.Server.UserProfiles.ColleagueData> accountList, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetMiniUserProfiles(List<long> accountList, Guid partitionId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheEntity GetFeedCacheEntity(Microsoft.Office.Server.UserProfiles.Cache.UserData miniUserProfile, List<string> socialGraph = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetMiniUserProfilesForRepopulationBulkAddEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, IEnumerable<Microsoft.Office.Server.FeedCache.FeedCacheEntry> entries)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool ValidateRefEntryForRepopulation(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry, List<Microsoft.Office.Server.UserProfiles.Cache.UserData> retrievedUserData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetCategoricalFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetPublishedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcTargetEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcViewingEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetConsolidatedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
