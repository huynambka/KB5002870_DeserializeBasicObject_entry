using System;
using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Microfeed;

internal class MicroBlogFeedCache
{
	internal MicroBlogFeedCache(MicroBlogEntity mbEntity, MicroBlogEntity mbViewer = null, SPServiceContext context = null)
	{
	}

	internal SPMicrofeedPost GetMicrofeedPost(SPMicrofeedRetrievalOptions retOptions, string mbPostUniqueID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedPost GetMicroBlogPost(MicroBlogEntity mbCurrentUser, Microsoft.Office.Server.FeedCache.FeedCacheEntry mbCacheEntry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPMicrofeedPost GetMicroBlogPost(SPMicrofeedRetrievalOptions retOptions, Microsoft.Office.Server.FeedCache.FeedCacheEntry mbCacheEntry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode PublishPost(SPMicrofeedPost mbPost)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool Commit(Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection entries)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode DeletePost(SPMicrofeedPost mbPost)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode DeletePost(string uniqueID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.FeedCacheConsolidatedResults GetPublishedItems(SPMicrofeedRetrievalOptions retOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetPublishedThreads(List<Microsoft.Office.Server.FeedCache.FeedCacheEntryIdentifierCollection> entryIdentifiers)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool RepopulateLMT()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ValidateSecureHash(DateTime timeStamp, string secureHash)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
