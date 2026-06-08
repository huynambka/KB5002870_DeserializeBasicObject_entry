using System;

namespace Microsoft.SharePoint.Likes;

internal class SPLikeableListItem : SPLikeableItem
{
	private readonly SPListItem item;

	public override SPListItem ListItem => item;

	public override LikeableItemType ItemType => LikeableItemType.ListItem;

	public override int LikeCount => item.LikeCount;

	internal SPLikeableListItem(SPListItem listItem)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		item = listItem;
	}
}
