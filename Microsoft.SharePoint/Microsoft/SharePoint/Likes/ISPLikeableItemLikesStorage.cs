using System;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001175 RID: 4469
	internal interface ISPLikeableItemLikesStorage
	{
		// Token: 0x0600B31C RID: 45852
		LikedByQueryResult GetLikedBy(LikedByQuery query);

		// Token: 0x0600B31D RID: 45853
		bool LikeItem(SPUser user);

		// Token: 0x0600B31E RID: 45854
		bool UnlikeItem(SPUser user);
	}
}
