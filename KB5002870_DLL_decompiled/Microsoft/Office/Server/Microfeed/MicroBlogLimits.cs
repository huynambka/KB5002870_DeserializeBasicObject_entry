using System;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.Microfeed;

internal class MicroBlogLimits
{
	internal static bool AsyncRefsSupported;

	internal static int CacheLookupTimeout_ms;

	internal static int CacheLookupTimeout_s;

	internal static int IncrementalSPReqsPerMentions;

	internal static int LimFeedCacheLikers;

	internal static int LimPostLikers;

	internal static int MaxAttachmentSize;

	internal static int MaxAttachmentsPerReply;

	internal static int MaxAttachmentsPerRootPost;

	internal static int MaxCacheItemsPerEntity;

	internal static int MaxContentLength;

	internal static int MaxFeedCacheLikers;

	internal static int MaxFollowedColleagues;

	internal static int MaxFollowedDocuments;

	internal static int MaxFollowedTags;

	internal static int MaxLikedPosts;

	internal static int MaxLikersInResponse;

	internal static int MaxMentionsPerReply;

	internal static int MaxRefThreadLookups;

	internal static int MaxRepliesPerThread;

	internal static int MaxSitePostLikers;

	internal static int MaxTagsPerPost;

	internal static int MaxThreadsPerCollection;

	internal static int MaxUpdateRetryAttempts;

	internal static int MinRepliesPerThread;

	internal static TimeSpan cacheLookupTimeout;

	internal static TimeSpan CacheLookupTimeout
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int MaxAttachmentsPerItem
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int MaxCacheTotalItems
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static int MaxFollowedEntities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static void SetLimitsFromUPA(Microsoft.Office.Server.Administration.UserProfileApplicationProxy upa)
	{
	}

	internal static int MaxAttachments(MicroBlogType type)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
