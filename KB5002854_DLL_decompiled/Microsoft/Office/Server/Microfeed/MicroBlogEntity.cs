using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialActor instead", false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MicroBlogEntity
{
	internal enum Placeholder
	{
		Document = 4,
		Farm = 5,
		UserAccount = 0,
		UserEmail = 1,
		UserGuid = 2,
		UserSid = 3
	}

	internal int EmailOptIn;

	internal string MySiteHostUrl;

	internal bool? m_HasPersistedPubFeed;

	internal bool m_IsFullProfile;

	public string AccountName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntryCollection AggregratedCacheEntries
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool CanFollow
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string Description
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string DisplayName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string Email
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool EmailNotificationsEnabled
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public MicroBlogEntityType EntityType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Uri EntityURI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Uri FollowedContentURI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string Identifier
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool IsAdmin
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsFeedActivityPublic
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public bool IsFollowedByMe
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal bool IsLookedUp
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal bool IsSelf
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string LatestPost
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public string LibraryName
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Uri LibraryUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal Guid ListID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMicrofeedManager Manager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int MentionsCount
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal int NumCacheEntries
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid PartitionID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMicrofeedStatusCode PersonalSiteNotFoundCode
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri PersonalURI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	public Uri PictureURI
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal SPMFPDManager PostDefinitionManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal UserProfile Profile
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal long RecordID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal string SID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Microsoft.Office.Server.Microfeed.SPMicrofeedSecurityTrimmer SecurityTrimmer
	{
		get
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
		set
		{
		}
	}

	internal bool SetAsSelfForPrivateProfileOperation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Guid SiteID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPMicrofeedStatusCode Status
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal string TagProfileUrl
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public string Title
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		internal set
		{
		}
	}

	internal Guid UniqueID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal PersonalSiteCapabilities UserCapabilities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal Microsoft.Office.Server.Microfeed.MicrofeedEntityDictionary UserDictionary
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal Guid WebID
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int? WebTemplateId
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal MicroBlogEntity(Microsoft.Office.Server.Microfeed.SPMicrofeedEntityData entityData, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(UserProfile userProfile, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(string mySiteHost, Microsoft.Office.Server.UserProfiles.Cache.UserData userData, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(string accountName, Placeholder tempEntity, Guid partitionId, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(Guid userGuid, Guid partitionId, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(Guid siteId, Guid webId, Guid uniqueId, Guid partitionId, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(Guid siteId, Guid webId, Guid partitionId, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(FollowedItem followedItem, Guid partitionId, MicroBlogEntity currentUser = null)
	{
	}

	internal MicroBlogEntity(Guid termId, string displayText, MicroBlogEntity currentUser)
	{
	}

	internal static MicroBlogEntity ToServer(MicroBlogEntity clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsRemoteUPA(SPServiceContext serviceContext, MicroBlogEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetPartitionID(Guid partitionID)
	{
	}

	internal Microsoft.Office.Server.FeedCache.FeedCacheEntity FeedCacheEntity()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheEntity FeedCacheEntity(FollowedItem followedContent, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode FeedIdentifierHelper(UserProfile userProfile, string profileSource, ref string siteUrl, ref string entityIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetStatusWithPostContent(string content, string postId, bool isNewStatus)
	{
	}

	internal static bool IsNullOrPlaceholder(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool HasPersistedPubfeed(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static int MaxParticipantListSize(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsType(MicroBlogEntityType type, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsUser(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsContent(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsDocument(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsSite(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsTag(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsCompanyFeedTag()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsValid(Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsIdentifierEmptyOrPlaceholder()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.MicroBlogList GetPublishedFeed()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal Microsoft.Office.Server.Microfeed.MicroBlogFeedCache GetConsolidatedFeed(MicroBlogEntity feedViewer = null, SPServiceContext context = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode GetPersonalSiteNotFoundCodeEx()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsCurrentFarm(Microsoft.Office.Server.Microfeed.SPMicrofeedContext currentContext)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsSameFarm(MicroBlogEntity otherUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPSite Site(bool elevated = false)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetPropertiesFromUserData(string mySiteHost, Microsoft.Office.Server.UserProfiles.Cache.UserData userData)
	{
	}

	internal void SetPropertiesFromUserProfile(UserProfile userProfile)
	{
	}

	internal void SetCanFollow(MicroBlogEntity CurrentUser)
	{
	}

	internal void SetPropertiesFromEntityData(Microsoft.Office.Server.Microfeed.SPMicrofeedEntityData entityData)
	{
	}

	internal void UpdateTagPlaceholder(string displayText, Guid termId, MicroBlogEntity currentUser)
	{
	}

	internal void SetTagURI(string displayText, Guid termId, MicroBlogEntity currentUser)
	{
	}

	internal bool IsCurrentUser()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool SetCurrentUser(SPMicrofeedManager manager, Microsoft.Office.Server.Microfeed.SocialAdminCapability socialAdminCapability, bool isFullProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EnsureProfileIsFullIfCurrentUser()
	{
	}

	internal bool AddCacheEntry(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Microsoft.Office.Server.FeedCache.FeedCacheEntry entry)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPMicrofeedStatusCode SubmitCacheEntries()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SecurityTrimMicroFeed(List<SPMicrofeedThread> mbThreads, SPMicrofeedRetrievalOptions retrievalOptions)
	{
	}

	internal bool AddUriToSecurityTrimAccessCache(Uri TrimmableURI)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void IncrementUnreadMentionsCount()
	{
	}

	internal SPMicrofeedStatusCode ResetUnreadMentionsCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool IsLikedPost(string postIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void SetLikedPost(string postIdentifier, Microsoft.Office.Server.Microfeed.SPMicrofeedLikeOperation operation)
	{
	}

	internal bool EnsureSocialDataAvailable()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<MicroBlogEntity> GetFollowedSitesWithFeeds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.FeedCache.FeedCacheEntity> GetFollowedEntities(Microsoft.Office.Server.FeedCache.FeedCacheEntityType requestedTypes = Microsoft.Office.Server.FeedCache.FeedCacheEntityType.DefaultFollowedTypes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal int FollowingCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void EnsureFollowDataLoadedForEntityType(MicroBlogEntityType type)
	{
	}

	public bool IsPublisher()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool MakePublisher()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static void MakePublisher(Guid PartitionID, FollowedItem[] followedItems)
	{
	}

	public override string ToString()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override bool Equals(object obj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool Equals(MicroBlogEntity p)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public override int GetHashCode()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public bool DecodedClaimsNameIs(string name)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator ==(MicroBlogEntity a, MicroBlogEntity b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static bool operator !=(MicroBlogEntity a, MicroBlogEntity b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal string AskMeAboutUri(Guid termId, string askMeAbout)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ConvertToCurrentZone()
	{
	}

	internal void ConvertToZone(SPUrlZone zone)
	{
	}
}
