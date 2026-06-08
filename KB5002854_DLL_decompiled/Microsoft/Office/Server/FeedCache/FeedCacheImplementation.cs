using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.FeedCache;

internal sealed class FeedCacheImplementation
{
	internal FeedCacheImplementation(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy)
	{
	}

	internal FeedCacheImplementation(Microsoft.Office.Server.Administration.UserProfileApplication userProfileApplication)
	{
	}

	internal bool AddFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool AddFeedEntries(Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RemoveFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RemoveEntityFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetPublishedFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity viewingEntity, Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, int maxItemsPerEntity, DateTime? newerThan, DateTime? olderThan)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetConsolidatedFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, int maxItemsPerEntity, int maxNumberEntities, int maxTotalItems, TimeSpan timeout, DateTime? newerThan, DateTime? olderThan)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetCategoricalFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, DateTime? newerThanRequested, DateTime? olderThanRequested, TimeSpan? timeout)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetEntries(List<Microsoft.Office.Server.FeedCache.FeedCacheEntryIdentifierCollection> listEntryIdentifiersCollection)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool NewEntityFollower(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsEntityActivelyFollowed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RefreshFollowedEntities(List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RemoveInternalRegions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool BulkLMTUpdate(Guid callerID, List<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>> lastModifiedTimes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool AddFeedEntriesForRepop(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries, DateTime? lastDeleted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsRepopulationNeeded(Guid callerID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void GetRemoteFeedsThreaded(object threadParams)
	{
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetFeeds(Guid callerID, Microsoft.Office.Server.FeedCache.FeedCacheEntity requestingEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> entityNewerThanPair, int maxItemsPerEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string ComputeSecureHash(DateTime timeStamp)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ValidateSecureHash(DateTime timeStamp, string secureHash)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetTagMarkerForEntity(string marker, Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsLocal(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
