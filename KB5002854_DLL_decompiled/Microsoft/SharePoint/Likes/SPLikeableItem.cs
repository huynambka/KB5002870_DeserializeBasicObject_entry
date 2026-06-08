using System;

namespace Microsoft.SharePoint.Likes;

internal abstract class SPLikeableItem : ILikeableItem
{
	public abstract SPListItem ListItem { get; }

	public abstract LikeableItemType ItemType { get; }

	public abstract int LikeCount { get; }

	public virtual LikedByQueryResult GetLikedBy(LikedByQuery query)
	{
		ISPLikeableItemLikesStorage likesStorage = SPLikeableItemLikesStorageFactory.GetLikesStorage(this);
		return likesStorage.GetLikedBy(query);
	}

	public virtual bool Like()
	{
		return ToggleLikeStatus(isLike: true);
	}

	public virtual bool Unlike()
	{
		return ToggleLikeStatus(isLike: false);
	}

	private bool ToggleLikeStatus(bool isLike)
	{
		if (ListItem.Web == null || ListItem.Web.CurrentUser == null || ListItem.Web.CurrentUser.IsShareByLinkGuestUser)
		{
			throw new UnauthorizedAccessException("Information for the current user is unavailable in the current context");
		}
		SPUser currentUser = ListItem.Web.CurrentUser;
		ISPLikeableItemLikesStorage likesStorage = SPLikeableItemLikesStorageFactory.GetLikesStorage(this);
		if (!isLike)
		{
			return likesStorage.UnlikeItem(currentUser);
		}
		return likesStorage.LikeItem(currentUser);
	}
}
