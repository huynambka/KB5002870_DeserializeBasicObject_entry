using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.FeedCache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialThread[] instead", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMicrofeedThreadCollection : IEnumerable<SPMicrofeedThread>, IEnumerable
{
	internal bool CanCurrentUserAddToThreadOwner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public int CurrentUserUnreadMentionCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal List<Microsoft.Office.Server.FeedCache.FeedCacheEntityTypeCountPair> FollowedCounts
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedThread this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime NewestProcessed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal DateTime OldestProcessed
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal static SPMicrofeedThreadCollection ToServer(MicrofeedThreadCollection clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThreadCollection(MicroBlogEntity mbThreadOwner, MicroBlogEntity mbCurrentUser)
	{
	}

	public SPMicrofeedThreadCollection()
	{
	}

	public void Add(SPMicrofeedThread mbThread)
	{
	}

	public SPMicrofeedThread At(int index)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPMicrofeedThread> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ApplyPostDefinitions(SPMicrofeedContentFormattingOption formattingOptions = SPMicrofeedContentFormattingOption.ReplaceTemplateVariablesWithPlaceHolders, bool useContentTemplateForRefs = true)
	{
	}

	internal void Populate(SPMicrofeedRetrievalOptions retrievalOptions, Microsoft.Office.Server.Microfeed.SPMicrofeedContext context)
	{
	}

	internal void ResolveThreadCollectionUsers()
	{
	}

	internal void ResolveUserEntities(SPServiceContext callerContext)
	{
	}

	internal void Sort(MicrofeedSortOrder sortOrder)
	{
	}

	internal void SecurityTrimMicroFeed(SPMicrofeedRetrievalOptions retrievalOptions)
	{
	}

	internal void RemoveAllSecurityTrimmableThreads()
	{
	}
}
