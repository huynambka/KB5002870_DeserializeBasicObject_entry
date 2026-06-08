using System;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Likes.Storage;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C8A RID: 7306
	internal class SPLikeableItemLikesStorageFactory
	{
		// Token: 0x06012104 RID: 73988 RVA: 0x006F35CC File Offset: 0x006F17CC
		public static ISPLikeableItemLikesStorage GetLikesStorage(ILikeableItem item)
		{
			SPSiteSubscription siteSubscription = item.ListItem.Web.Site.SiteSubscription;
			Guid guid = ((siteSubscription != null) ? siteSubscription.Id.Id : Guid.Empty);
			if (!item.ListItem.Web.Site.ContentDatabase.SupportsComments || !VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.CommentsTable, guid))
			{
				return new SPCommentList(item, false);
			}
			if ((item.ItemType == LikeableItemType.ListItem && item.LikeCount > 0) || (item.ListItem.CommentFlags & 2) > 0)
			{
				return new SPLikesStorage(item);
			}
			return new SPCommentList(item, true);
		}
	}
}
