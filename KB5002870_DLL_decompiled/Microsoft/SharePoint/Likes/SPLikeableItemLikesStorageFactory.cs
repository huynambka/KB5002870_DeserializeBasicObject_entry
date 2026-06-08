using System;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Likes.Storage;

namespace Microsoft.SharePoint.Likes;

internal class SPLikeableItemLikesStorageFactory
{
	public static ISPLikeableItemLikesStorage GetLikesStorage(ILikeableItem item)
	{
		Guid subscriptionId = item.ListItem.Web.Site.SiteSubscription?.Id.Id ?? Guid.Empty;
		if (item.ListItem.Web.Site.ContentDatabase.SupportsComments && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsTable, subscriptionId))
		{
			if ((item.ItemType == LikeableItemType.ListItem && item.LikeCount > 0) || (item.ListItem.CommentFlags & 2) > 0)
			{
				return new SPLikesStorage(item);
			}
			return new SPCommentList(item, fallbackToDBStorage: true);
		}
		return new SPCommentList(item);
	}
}
