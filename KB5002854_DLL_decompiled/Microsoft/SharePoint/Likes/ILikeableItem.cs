namespace Microsoft.SharePoint.Likes;

internal interface ILikeableItem
{
	SPListItem ListItem { get; }

	LikeableItemType ItemType { get; }

	int LikeCount { get; }

	LikedByQueryResult GetLikedBy(LikedByQuery query);

	bool Like();

	bool Unlike();
}
