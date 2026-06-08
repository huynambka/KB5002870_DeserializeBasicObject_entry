using System;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x0200116D RID: 4461
	internal interface ILikeableItem
	{
		// Token: 0x170035A6 RID: 13734
		// (get) Token: 0x0600B28A RID: 45706
		SPListItem ListItem { get; }

		// Token: 0x170035A7 RID: 13735
		// (get) Token: 0x0600B28B RID: 45707
		LikeableItemType ItemType { get; }

		// Token: 0x170035A8 RID: 13736
		// (get) Token: 0x0600B28C RID: 45708
		int LikeCount { get; }

		// Token: 0x0600B28D RID: 45709
		LikedByQueryResult GetLikedBy(LikedByQuery query);

		// Token: 0x0600B28E RID: 45710
		bool Like();

		// Token: 0x0600B28F RID: 45711
		bool Unlike();
	}
}
