namespace Microsoft.SharePoint.Likes;

internal interface ISPLikeableItemLikesStorage
{
	LikedByQueryResult GetLikedBy(LikedByQuery query);

	bool LikeItem(SPUser user);

	bool UnlikeItem(SPUser user);
}
