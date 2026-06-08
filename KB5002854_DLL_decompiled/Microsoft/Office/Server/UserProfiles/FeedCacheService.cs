using System;
using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.Microfeed;

namespace Microsoft.Office.Server.UserProfiles;

internal class FeedCacheService : Microsoft.Office.Server.UserProfiles.IFeedCacheService
{
	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.AddFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.AddFeedEntries(Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.RemoveFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.RemoveEntityFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.RemoveInternalRegions(string webAppUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults Microsoft.Office.Server.UserProfiles.IFeedCacheService.GetPublishedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcTargetEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcViewingEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults Microsoft.Office.Server.UserProfiles.IFeedCacheService.GetConsolidatedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults Microsoft.Office.Server.UserProfiles.IFeedCacheService.GetCategoricalFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection Microsoft.Office.Server.UserProfiles.IFeedCacheService.GetEntries(List<Microsoft.Office.Server.FeedCache.FeedCacheEntryIdentifierCollection> entryIdentifiers)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.NewEntityFollower(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.IsEntityActivelyFollowed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.RefreshFollowedEntities(List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.BulkLMTUpdate(Guid callerID, List<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>> lastModifiedTimes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.AddFeedEntriesForRepop(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries, DateTime? lastDeleted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	bool Microsoft.Office.Server.UserProfiles.IFeedCacheService.IsRepopulationNeeded(Guid callerID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection Microsoft.Office.Server.UserProfiles.IFeedCacheService.GetFeeds(Guid callerID, Microsoft.Office.Server.FeedCache.FeedCacheEntity requestingEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> entityNewerThanPair, int maxItemsPerEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
