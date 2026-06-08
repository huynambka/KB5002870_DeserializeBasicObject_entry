using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Microfeed;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.FeedCache;

internal sealed class FeedCacheManager
{
	internal class Constants
	{
		internal static readonly TimeSpan ConfigTTLTimeSpan;

		internal const int DataCacheCreationRetryTimeout = 30000;

		internal const int DataCacheLockTimeout = 100;

		internal const int DataCacheLogDuration = 1000;

		internal const int DefaultObjectCountLimit = 500;

		internal const int DefaultRemoteFarmQueryTimeoutMS = 20;

		internal const int DefaultRoomForGrowth = 200;

		internal const int DefaultTTLHours = 168;

		internal const string DeletionMarker = "Del";

		internal const string EmptyFeedMarker = "Empty";

		internal const int EntityCleanupLockSeconds = 120;

		internal const int GetFeedsTimeoutSecs = 10;

		internal const int GetPublishedFeedTagsDelta = 10;

		internal const string GuidFormatString = "N";

		internal const int LMTDeltaTTLHours = 168;

		internal const int LMTRepopulationBatchSize = 1000;

		internal const string LastModifiedTimeRegionPrefix = "LMT";

		internal const int MaxBulkPublishedFeedQueries = 60;

		internal const int MaxCategoricalVelocityFeedQueries = 100;

		internal const int MaxExternalIdentifierLength = 150;

		internal const int MaxRemoteFarmEntriesPerEntity = 20;

		internal const int MaxVelocityFeedQueries = 60;

		internal static Version MinSupportedRemoteFarmVersion;

		internal const string MinSupportedRemoteFarmVersionString = "15.0.20.0";

		internal const int NumBitsInBitMask = 64;

		internal const int NumHoursPerTag = 2;

		internal const int NumTagsInADay = 12;

		internal static long NumTicksPerBucket;

		internal const int PredefinedRegionCount = 1000;

		internal static string[] PredefinedRegionNames;

		internal const string PredefinedRegionPrefix = "NonUser_";

		internal const int RemoteFarmRepopulationMinutes = 60;

		internal static readonly TimeSpan RepFailMarkerValidity;

		internal const string RepMarker = "Rep";

		internal const int RepopulationRetryLimit = 3;

		internal const string RepopulationStatus = "RepStatus";

		internal const int SPDistributedCacheBulkGetLimit = 6000;

		internal const char Separator = '-';

		internal const int TargetCategoricalVelocityFeedQueries = 20;

		internal const string VelocityCachePrefix = "FeedCache";

		internal static bool CheckExternalIdentifierLength(string identifier)
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPServiceContext ServiceContext
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Administration.UserProfileApplicationProxy UPAProxy
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal FeedCacheManager()
	{
	}

	internal FeedCacheManager(SPServiceContext serviceContext)
	{
	}

	internal FeedCacheManager(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy, Guid partitionID)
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

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetPublishedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcTargetEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcViewingEntity, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetConsolidatedFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetCategoricalFeed(Microsoft.Office.Server.FeedCache.FeedCacheRetrievalEntity fcRetEntity, List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> followedEntities, Microsoft.Office.Server.FeedCache.FeedCacheRetrievalOptions fcRetOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetEntries(List<Microsoft.Office.Server.FeedCache.FeedCacheEntryIdentifierCollection> entryIdentifiersCollection)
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

	internal bool RepopulateEntity(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RepopulateLMT()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool RepopulateLMT(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upaProxy)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RemoveInternalRegions()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ValidateSecureHash(DateTime timeStamp, string secureHash)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
