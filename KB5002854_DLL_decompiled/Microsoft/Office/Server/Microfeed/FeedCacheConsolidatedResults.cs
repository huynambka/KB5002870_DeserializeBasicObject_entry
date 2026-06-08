using System;
using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles.Cache;

namespace Microsoft.Office.Server.Microfeed;

internal class FeedCacheConsolidatedResults
{
	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection ConsolidatedFeed;

	internal List<Microsoft.Office.Server.FeedCache.FeedCacheEntityTypeCountPair> FollowedCounts;

	internal List<Guid?> FollowedTags;

	internal bool Incomplete;

	internal DateTime? NewestProcessed;

	internal DateTime? OldestProcessed;

	internal List<Microsoft.Office.Server.UserProfiles.Cache.UserData> Participants;

	internal List<string> SocialGraph;

	internal List<Microsoft.Office.Server.UserProfiles.Cache.UserData> followedColleagues;

	internal void TrackTimeRange(DateTime time)
	{
	}
}
