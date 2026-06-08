using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface IFeedCacheService
{
	bool AddFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry);

	bool AddFeedEntries(Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries);

	bool RemoveFeedEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry);

	bool RemoveEntityFeed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity);

	bool RemoveInternalRegions(string webAppUrl);

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetConsolidatedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions);

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetPublishedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcTargetEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcViewingEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions);

	Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetCategoricalFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions);

	Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetEntries(List<Microsoft.Office.Server.FeedCache.FeedCacheEntryIdentifierCollection> entryIdentifiers);

	bool NewEntityFollower(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity);

	bool IsEntityActivelyFollowed(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity);

	bool RefreshFollowedEntities(List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities);

	bool BulkLMTUpdate(Guid callerID, List<KeyValuePair<Microsoft.Office.Server.FeedCache.FeedCacheEntity, Microsoft.Office.Server.FeedCache.LMTEntry>> lastModifiedTimes);

	bool AddFeedEntriesForRepop(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries, DateTime? lastDeleted);

	bool IsRepopulationNeeded(Guid callerID);

	Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetFeeds(Guid callerID, Microsoft.Office.Server.FeedCache.FeedCacheEntity requestingEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntityDateTimePair> entityNewerThanPair, int maxItemsPerEntity);
}
