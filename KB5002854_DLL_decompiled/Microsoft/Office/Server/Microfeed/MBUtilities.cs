using System;
using System.Collections.Generic;
using Microsoft.Office.Server.FeedCache;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.Cache;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("This class is for internal use only.", false)]
public class MBUtilities
{
	internal static class PermissionsHelper
	{
		public delegate void RunElevatedDelegate();

		public static void RunElevated(SPListItem item, RunElevatedDelegate myDelegate)
		{
		}

		public static void RunElevated(SPList list, RunElevatedDelegate myDelegate)
		{
		}

		public static void RunElevated(SPSite site, RunElevatedDelegate myDelegate)
		{
		}

		public static void RunElevated(SPWeb web, RunElevatedDelegate myDelegate)
		{
		}
	}

	internal class SPSecCatchAccessDeniedException : IDisposable
	{
		protected virtual void OnDisposing()
		{
		}

		public void Dispose()
		{
		}

		protected virtual void Dispose(bool disposing)
		{
		}
	}

	internal static Guid HashTagsFieldGuid;

	internal static string HashTagsHTFieldName;

	internal static Uri GetUriAuthorityForUser(Microsoft.Office.Server.Microfeed.SPMicrofeedPostIdentifier postIdentifier, MicroBlogEntity currentUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri GetUriAuthorityForSiteId(Guid siteId, string postIdHint, MicroBlogEntity currentUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string SerializeUrlForStorage(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri DeserializeUrlFromStorage(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri DeserializeUrlFromStorage(Uri url, SPUrlZone zone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string DeserializeUrlFromStorage(string url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string DeserializeUrlFromStorage(string url, SPUrlZone zone)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetViewXmlForFieldList(string[] fieldList)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void ValidatePostURI(Uri uri)
	{
	}

	public static SPListItem GetItemById(SPList list, int itemId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public static DateTime GetUTCDateTimeFromListItem(SPListItem item, Guid fieldId, bool isAlreadyInUtc)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void Validate_ServiceContext(ref SPServiceContext context, string LogString)
	{
	}

	internal static void Validate_UserProfile(ref UserProfile userProfile, string LogString)
	{
	}

	internal static void Validate_PersonalSite(SPSite PersonalSite, string LogString)
	{
	}

	internal static void Validate_PersonalSite(SPSite PersonalSite, string LogString, SPMicrofeedStatusCode MBStatus)
	{
	}

	internal static SPList GetPublishedFeedListHelper(SPWeb web, string relativeUrl = "/Lists/PublishedFeed")
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetAskMeAboutUrl(string accountName, string displayName, Guid termGuid, string termName, string mySiteHostUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void UpdateSPAppPostCreationSource(ref string postSource, ref Uri postSourceUri)
	{
	}

	internal static void UpdatePostSourceUriToAbsoluteForFeed(SPMicrofeedPost post, string prefixUrl)
	{
	}

	internal static string UserProfileFeedIdentifier(SPWeb web, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool FeedIdentifier(string feedIdentifier, ref string siteUrl, ref string entityIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EntityGuidsToIdentifier(MicroBlogEntityType EntityType, Guid siteID, Guid webID, Guid uniqueID, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool EntityGuidsFromIdentifier(string entityIdentifier, ref MicroBlogEntityType EntityType, ref Guid SiteID, ref Guid WebID, ref Guid UniqueID, ref Guid PartitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheEntity FeedCacheEntityFromUserData(Microsoft.Office.Server.UserProfiles.Cache.UserData userData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.Microfeed.MicroBlogEntityIdentifierFormat EntityFormatFromIdentifier(string entityIdentifier, ref MicroBlogEntityType EntityType, ref Guid SiteID, ref Guid WebID, ref Guid UniqueID, ref Guid PartitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsDottedGuidIdentifier(string mbeIdentifier)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ToPostIdentifier(MicroBlogEntity mbThreadOwner, Guid mbPostUniqueID, int mbRootPostID, int mbPostID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ToPostIdentifier(string mbThreadOwnerID, string mbThreadOwnerSID, Guid mbPostUniqueID, int mbRootPostID, int mbPostID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool FromPostIdentifier(string identifier, ref string mbThreadOwnerID, ref string mbThreadOwnerSID, ref Guid mbPostUniqueID, ref int mbRootPostID, ref int mbPostID, ref MicroBlogEntityType entityType, ref Guid siteID, ref Guid webID, ref Guid uniqueID, ref Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateUniqueID(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateUniqueID(UserProfile userProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateUniqueID(Microsoft.Office.Server.UserProfiles.Cache.UserData miniUserProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateUniqueID(Guid? entityUniqueID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateUniqueID(Guid siteID, Guid webID, Guid entityUniqueID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateSocialGraphCacheIdentifier(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity, Guid? userProfileDbUniqueId = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateSocialGraphCacheIdentifier(Microsoft.Office.Server.UserProfiles.Cache.UserData miniUserProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string CreateSocialGraphCacheIdentifier(UserProfile fullUserProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EntityIdentifier(MicroBlogEntity mbEntity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string EntityIdentifier(FollowedItem followedItem, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetTagProfilePageUrl(string mySiteHostUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string ComposeTagProfileUrl(string tagProfileUrl, Guid termId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(string accountName, SPServiceContext context, MicrofeedLookupUserProfile lookupBy = MicrofeedLookupUserProfile.ByAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static UserProfile GetUserProfile(string accountName, SPServiceContext context, MicrofeedLookupUserProfile lookupBy, out bool isFullProfile)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetUserProfiles(List<string> accountList, SPServiceContext context, UserProfileManager profileManager = null, MicrofeedLookupUserProfile lookupBy = MicrofeedLookupUserProfile.ByAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetUserData(List<string> accountList, SPServiceContext context, UserProfileManager profileManager = null, MicrofeedLookupUserProfile lookupBy = MicrofeedLookupUserProfile.ByAccountName)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<UserProfile> GetUserProfiles(List<long> recordIdList, SPServiceContext context, UserProfileManager profileManager = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static List<Microsoft.Office.Server.UserProfiles.Cache.UserData> GetUserData(List<long> recordIdList, SPServiceContext context, UserProfileManager profileManager = null)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool IsSameServer(Uri a, Uri b)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetServerUrl(Uri url)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string UriToString(Uri uri)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Uri StringToUri(string uriString, UriKind uriKind = UriKind.Absolute)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool SendAtMentionEmail(SPMicrofeedPost post, SPMicrofeedThread thread, Dictionary<string, string> templatizedPostContent, MicroBlogEntity mentionedUser)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool PostAsyncReferencePost(SPMicrofeedThread thread, SPMicrofeedPostOptions postOptions)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool SendReplyNotificationEmails(SPMicrofeedPost post, SPMicrofeedThread thread, Dictionary<string, string> templatizedPostContent, IEnumerable<MicroBlogEntity> mentionedUsers)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool DoesRootPostAuthorWantNotificationEmails(SPMicrofeedPost threadRootPost)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static string GetMySiteHostWebUrl(SPServiceContext ctx, Guid partitionID)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheManager GetFeedCacheForObject(FollowedItem followedContent)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheManager GetFeedCacheForObject(MicroBlogEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static Microsoft.Office.Server.FeedCache.FeedCacheManager GetFeedCacheForObject(Microsoft.Office.Server.FeedCache.FeedCacheEntity entity)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPServiceContext GetContext(SPServiceContext context)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPServiceContext GetContextForObject(Microsoft.Office.Server.Microfeed.SPMicrofeedStoreIdentifier storeIdentifier, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPServiceContext GetContextForSite(Guid siteId, Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail onFail = Microsoft.Office.Server.Microfeed.ThrowExceptionOnFail.Yes)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static SPServiceContext GetContextForSite(SPSite contextSite)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static bool RunningWithinHTTPGetRequestContext()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
