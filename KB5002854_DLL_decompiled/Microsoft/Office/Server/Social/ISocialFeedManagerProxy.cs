using System;

namespace Microsoft.Office.Server.Social;

internal interface ISocialFeedManagerProxy
{
	SPSocialThread ProxyCreatePost(string targetId, SPSocialPostCreationData creationData);

	SPSocialThread ProxyCreateReply(string targetId, SPSocialPostCreationData creationData);

	SPSocialThread ProxyLikePost(string postId);

	SPSocialThread ProxyUnlikePost(string postId);

	SPSocialThread ProxyDeletePost(string postId);

	SPSocialThread ProxyLockThread(string threadId);

	SPSocialThread ProxyUnlockThread(string threadId);

	DBNull ProxySuppressThreadNotifications(string threadId);

	SPSocialFeed ProxyGetFeed(SPSocialFeedType type, SPSocialFeedOptions options);

	SPSocialFeed ProxyGetFeedFor(string actorId, SPSocialFeedOptions options);

	SPSocialFeed ProxyGetMentions(bool clearUnreadMentions, SPSocialFeedOptions options);

	SPSocialThread ProxyGetFullThread(string threadId);

	SPSocialActor[] ProxyGetAllLikers(string postId);
}
