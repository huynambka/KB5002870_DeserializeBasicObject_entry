using System;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Client.Social;

namespace Microsoft.Office.Server.Social;

internal class SPSocialFeedManagerProxy : Microsoft.Office.Server.UserProfiles.IClientAppInterface, Microsoft.Office.Server.Social.ISocialFeedManagerProxy
{
	internal SocialFeedManager ClientFeedManager
	{
		set
		{
		}
	}

	void Microsoft.Office.Server.UserProfiles.IClientAppInterface.SetContext(Microsoft.Office.Server.UserProfiles.SPS2SAppExecutionContextBase appContext)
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
