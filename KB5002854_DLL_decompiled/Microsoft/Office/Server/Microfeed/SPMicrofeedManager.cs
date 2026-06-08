using System;
using System.Security.Permissions;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialFeedManager instead", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMicrofeedManager
{
	public MicroBlogEntity CurrentUser
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public bool IsFeedActivityPublic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string StaticThreadLink
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public SPMicrofeedManager()
	{
	}

	internal SPMicrofeedManager(bool loadUserProfile = true)
	{
	}

	public SPMicrofeedManager(UserProfile userProfile, SPServiceContext context = null)
	{
	}

	internal SPMicrofeedManager(UserProfile userProfile, SPServiceContext context, Microsoft.Office.Server.Microfeed.SocialAdminCapability socialAdminCapability)
	{
	}

	internal SPMicrofeedManager(string userAccountName, Guid partitionId, SPServiceContext context = null, Microsoft.Office.Server.Microfeed.SocialAdminCapability socialAdminCapability = Microsoft.Office.Server.Microfeed.SocialAdminCapability.DoAdminCheck)
	{
	}

	public SPMicrofeedManager(string userAccountName, MicrofeedLookupUserProfile lookup, SPServiceContext context = null)
	{
	}

	internal SPMicrofeedManager(SPServiceContext serviceContext, Guid siteId, Guid webId, Guid uniqueId, Guid partitionId)
	{
	}

	internal bool IsPublisher()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool MakePublisher()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool MakePublisher(Guid PartitionID, FollowedItem followedItem)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool MakePublisher(Guid PartitionID, FollowedItem[] followedItems)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateStaticThreadLink(string mySiteHostUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsFeatureEnabledOnPersonalSite(MicroBlogEntity callingUserEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool IsFeatureEnabledOnMySiteHost()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread Post(SPMicrofeedPostOptions postOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread PostReply(string postIdentifier, SPMicrofeedPostOptions postReplyOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread DeleteById(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread LockThreadById(string threadIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread UnLockThreadById(string threadIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsOsc(SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType typeOfPubFeed)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThreadCollection GetMyPublishedFeed(SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType typeOfPubFeed, bool ShowPublicView = true)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThreadCollection GetPublishedFeed(string feedOwner, SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType typeOfPubFeed)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedThreadCollection CommonPubFeedGetter(SPMicrofeedRetrievalOptions feedOptions, SPMicrofeedRetrievalOptions.MicrofeedPublishedFeedType feedType, bool publicView)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread GetThread(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThreadCollection GetMyConsolidatedFeed(SPMicrofeedRetrievalOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThreadCollection GetMyCategoricalFeed(SPMicrofeedRetrievalOptions feedOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void UnsubscribeFromEMail(string postIdentifier)
	{
	}

	public SPMicrofeedThread Like(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedThread UnLike(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal MicroBlogEntityCollection GetLikers(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int GetUnreadMentionsCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedStatusCode ClearUnreadMentionsCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.IFeedCacheLMTRepopulationCollection GetLastModifiedTimes(Microsoft.Office.Server.FeedCache.FeedCacheLMTRepopulationStatus status)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection GetRecentEntries(SPServiceContext context, Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, TimeSpan feedCacheTTL, out DateTime? lastDeleted)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedStatusCode RepopulateLMT(DateTime timeStamp, string secureHash)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPMicrofeedStatusCode AddUserToPostPeopleList(string postIdentifier, string UserLoginName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void AddUserToPostPeopleList(SPMicrofeedThread thread, SPMicrofeedPost post, string UserLoginName)
	{
	}

	public SPMicrofeedStatusCode DeleteUserFromPostPeopleList(string postIdentifier, string UserLoginName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void EnsureOperationIsNotDeprecated(string target)
	{
	}

	internal void ValidateSocialGraphForTargetSite(string target)
	{
	}
}
