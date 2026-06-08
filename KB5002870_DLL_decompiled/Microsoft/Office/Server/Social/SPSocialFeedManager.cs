using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Microfeed;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Social;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSocialFeedManager : Microsoft.Office.Server.Social.ISocialFeedManagerProxy, Microsoft.Office.Server.Social.ISocialOperationManager
{
	public SPSocialFollowingManager FollowingManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMicrofeedManager MFManager
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialActor Owner
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Uri PersonalSitePortalUri
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPSocialFeedManager()
	{
	}

	internal SPSocialFeedManager(bool loadProfile = true)
	{
	}

	public SPSocialFeedManager(UserProfile profile)
	{
	}

	public SPSocialFeedManager(UserProfile profile, SPServiceContext context)
	{
	}

	public SPSocialFeedManager(UserProfile profile, SPServiceContext context, SPUserToken userToken)
	{
	}

	public SPSocialThread CreatePost(string targetId, SPSocialPostCreationData creationData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialAttachment GetPreview(string itemUrl)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread LikePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread UnlikePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread DeletePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread LockThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread UnlockThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void SuppressThreadNotifications(string threadId)
	{
	}

	public SPSocialFeed GetFeed(SPSocialFeedType type, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialFeed GetFeedFor(string actorId, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialFeed GetMentions(bool clearUnreadMentions, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public int GetUnreadMentionCount()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialThread GetFullThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialActor[] GetAllLikers(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialAttachment CreateImageAttachment(string name, string description, Stream imageData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public SPSocialAttachment CreateFileAttachment(string name, string description, Stream fileData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public Stream GetPreviewImage(string url, string key, string iv)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal SPSocialActor[] GetFollowedSitesWithFeeds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void S2SInvokeWithTrustedFeedManager(string name, UserProfile profile, SPServiceContext serviceContext, Action<Microsoft.Office.Server.Social.ISocialFeedManagerProxy> func)
	{
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyCreatePost(string targetId, SPSocialPostCreationData creationData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyCreateReply(string targetId, SPSocialPostCreationData creationData)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyLikePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyUnlikePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyDeletePost(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyLockThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyUnlockThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	DBNull Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxySuppressThreadNotifications(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialFeed Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyGetFeed(SPSocialFeedType type, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialFeed Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyGetFeedFor(string actorId, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialFeed Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyGetMentions(bool clearUnreadMentions, SPSocialFeedOptions options)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialThread Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyGetFullThread(string threadId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	SPSocialActor[] Microsoft.Office.Server.Social.ISocialFeedManagerProxy.ProxyGetAllLikers(string postId)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
